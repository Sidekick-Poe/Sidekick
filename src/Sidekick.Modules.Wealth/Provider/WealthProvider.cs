using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Sidekick.Apis.Poe.Account.Stash;
using Sidekick.Apis.Poe.Account.Stash.Models;
using Sidekick.Apis.PoeNinja.Exchange;
using Sidekick.Apis.PoeNinja.Exchange.Models;
using Sidekick.Apis.PoeNinja.Stash;
using Sidekick.Common.Database;
using Sidekick.Common.Database.Tables;
using Sidekick.Common.Settings;
using Sidekick.Game;
using Sidekick.Game.Parser;
using ApiItem=Sidekick.Apis.Poe.Trade.Models.ApiItem;

namespace Sidekick.Modules.Wealth.Provider;

internal class WealthProvider
(
    ILogger<WealthProvider> logger,
    ISettingsService settingsService,
    IStashService stashService,
    INinjaExchangeProvider ninjaExchangeProvider,
    INinjaStashProvider ninjaStashProvider,
    ItemDefinitionParser itemDefinitionParser,
    DbContextOptions<SidekickDbContext> dbContextOptions
)
{
    public event Action? OnSelectedStashesChanged;

    public event Action<string>? OnStashChanged;

    public event Action? OnStatusChanged;

    public WealthRunStatus Status { get; set; } = WealthRunStatus.Stopped;

    public List<string> PendingStashIds { get; } = [];

    public void SelectedStashesChanged()
    {
        OnSelectedStashesChanged?.Invoke();
    }

    public void PriceSelectedTabs()
    {
        if (Status == WealthRunStatus.Running) return;
        _ = PriceSelectedTabs_Exec();
    }

    public void PriceSpecificTab(string id)
    {
        _ = PriceSpecificTab_Exec(id);
    }

    private async Task PriceSelectedTabs_Exec()
    {
        logger.LogInformation("[WealthProvider] Pricing selected tabs.");
        Status = WealthRunStatus.Running;
        PendingStashIds.Clear();
        OnStatusChanged?.Invoke();

        try
        {
            var leagueId = await settingsService.GetStringAsync(SettingKeys.LeagueId);
            if (leagueId == null)
            {
                logger.LogError("[WealthProvider] The league id is not set.");
                return;
            }

            var game = await settingsService.GetGameAsync();

            await using var database = new SidekickDbContext(dbContextOptions);
            var tabs = await database.WealthStashes
                .Where(x => x.League == leagueId && x.Selected)
                .ToListAsync();

            PendingStashIds.AddRange(tabs.Select(x => x.Id));
            foreach (var stash in PendingStashIds)
            {
                OnStashChanged?.Invoke(stash);
            }

            var date = DateTimeOffset.Now;
            foreach (var tab in tabs)
            {
                await PriceTab(database, game, leagueId, tab, date);
            }

            logger.LogInformation("[WealthProvider] Taking full snapshot");
            await TakeFullSnapshot(database, leagueId);

            Status = WealthRunStatus.Completed;
            OnStatusChanged?.Invoke();
        }
        catch (Exception e)
        {
            logger.LogError(e, "[WealthProvider] Run failed.");
            Status = WealthRunStatus.Failed;
            OnStatusChanged?.Invoke();
        }
    }

    private async Task PriceSpecificTab_Exec(string tabId)
    {
        logger.LogInformation("[WealthProvider] Pricing specific tab.");
        try
        {
            var leagueId = await settingsService.GetStringAsync(SettingKeys.LeagueId);
            if (leagueId == null)
            {
                logger.LogError("[WealthProvider] The league id is not set.");
                return;
            }

            var game = await settingsService.GetGameAsync();

            await using var database = new SidekickDbContext(dbContextOptions);
            var tabs = await database.WealthStashes
                .Where(x => x.League == leagueId && x.Selected)
                .Where(x => x.Id == tabId)
                .ToListAsync();

            PendingStashIds.RemoveAll(x => x == tabId);
            PendingStashIds.Add(tabId);
            OnStashChanged?.Invoke(tabId);

            var date = DateTimeOffset.Now;
            foreach (var tab in tabs)
            {
                await PriceTab(database, game, leagueId, tab, date);
            }
        }
        catch (Exception e)
        {
            logger.LogError(e, "[WealthProvider] Run failed.");
            Status = WealthRunStatus.Failed;
            OnStatusChanged?.Invoke();
        }
    }

    private async Task PriceTab(SidekickDbContext database, GameType game, string leagueId, WealthStash tab, DateTimeOffset date)
    {
        try
        {
            var stash = await stashService.GetStashDetails(tab.Id);
            if (stash == null) return;

            logger.LogInformation($"[WealthProvider] Parsing {stash.Name}");
            await ParseStash(database, game, leagueId, stash);

            logger.LogInformation($"[WealthProvider] Taking stash snapshot {stash.Name}");
            await TakeStashSnapshot(database, leagueId, stash, date);

            logger.LogInformation($"[WealthProvider] Stash completed {stash.Name}");
            PendingStashIds.Remove(stash.Id);
            OnStashChanged?.Invoke(stash.Id);
        }
        catch (Exception e)
        {
            logger.LogError(e, "[WealthProvider] Run failed.");
            Status = WealthRunStatus.Failed;
            OnStatusChanged?.Invoke();
        }
    }

    private async Task ParseStash(SidekickDbContext database, GameType game, string leagueId, StashTab stash)
    {
        var dbStash = await database.WealthStashes.FirstOrDefaultAsync(x => x.Id == stash.Id);
        if (dbStash == null)
        {
            dbStash = new WealthStash()
            {
                Id = stash.Id,
                Name = stash.Name,
                Parent = stash.Parent,
                League = leagueId,
                Type = stash.Type.ToString(),
                Total = 0,
                LastUpdate = DateTimeOffset.Now,
            };
            database.WealthStashes.Add(dbStash);
        }
        else
        {
            dbStash.Name = stash.Name;
            dbStash.Parent = stash.Parent;
            dbStash.League = leagueId;
            dbStash.Type = stash.Type.ToString();
            dbStash.Total = 0;
            dbStash.LastUpdate = DateTimeOffset.Now;
        }

        // Game Item Removed (Traded, Used, Destroyed, etc.)
        var dbItems = await database.WealthItems.Where(x => x.StashId == stash.Id).ToListAsync();
        database.WealthItems.RemoveRange(dbItems);
        await database.SaveChangesAsync();

        if (stash.Items == null) return;

        // Add / Update Items
        var items = new List<WealthItem>();
        foreach (var item in stash.Items)
        {
            var parsedItem = await ParseItem(game, leagueId, stash, item);
            if (parsedItem == null) continue;
            items.Add(parsedItem);
        }

        dbStash.Total = items.Sum(x => x.Total);
        database.WealthItems.AddRange(items);
        await database.SaveChangesAsync();
    }

    private async Task<WealthItem?> ParseItem(GameType game, string leagueId, StashTab stash, ApiItem item)
    {
        if (string.IsNullOrEmpty(item.Id))
        {
            logger.LogError("[WealthProvider] Could not parse item due to missing id.");
            return null;
        }

        var name = string.IsNullOrEmpty(item.Name) ? item.Type : item.Name;
        if (string.IsNullOrEmpty(name))
        {
            logger.LogError("[WealthProvider] Could not parse item due to missing name.");
            return null;
        }

        var price = await GetItemPrice(game, item);
        if (!price.HasValue || price.Value.Value == 0) return null;

        var dbItem = new WealthItem
        {
            Id = item.Id,
            Count = item.StackSize ?? 1,
            Icon = item.Icon,
            League = leagueId,
            ItemLevel = item.ItemLevel,
            GemLevel = item.GemLevel,
            MapTier = item.MapTier,
            MaxLinks = item.MaxLinks,
            Name = name,
            StashId = stash.Id,
            Price = price.Value.Value,
            SparklineTotalChange = price.Value.SparkLine?.TotalChange ?? 0,
            Sparklines = [],
        };

        dbItem.Total = dbItem.Count * dbItem.Price;

        if (price.Value.SparkLine != null)
        {
            dbItem.Sparklines = price.Value.SparkLine.Data.Select((x, index) => new WealthSparkline()
            {
                ItemId = item.Id,
                Index = index,
                Value = x,
            }).ToList();
        }

        return dbItem;
    }

    private async Task<(decimal Value, ApiSparkline? SparkLine)?> GetItemPrice(GameType game, ApiItem item)
    {
        decimal price = 0;
        ApiSparkline? sparkLine = null;
        var itemDefinition = itemDefinitionParser.GetInvariant(item.Rarity, item.TypeLine, item.Name);
        if (itemDefinition == null)
        {
            logger.LogWarning($"[WealthProvider] Could not price: {item.Name ?? item.Type}.");
            return (price, sparkLine);
        }

        if (itemDefinition.NinjaExchangeItems?.Any() ?? false)
        {
            var info = await ninjaExchangeProvider.GetInfo(itemDefinition);
            var trade = info.FirstOrDefault();
            price = trade?.Trades.FirstOrDefault(x => x.ExchangeId == "chaos")?.Value ?? 0;
            sparkLine = trade?.Sparkline;
        }
        else
        {
            var stashes = await ninjaStashProvider.GetInfo(game, itemDefinition, item);
            var info = stashes.FirstOrDefault();
            price = info?.ChaosValue ?? 0;
            sparkLine = info?.Sparkline;
        }

        if (price == 0)
        {
            logger.LogWarning($"[WealthProvider] Could not price: {item.Name ?? item.Type}.");
        }

        return (price, sparkLine);
    }

    private static async Task TakeStashSnapshot(SidekickDbContext database, string leagueId, StashTab stash, DateTimeOffset date)
    {
        var totals = await database.WealthItems.Where(x => x.League == leagueId).Where(x => x.StashId == stash.Id).Select(x => x.Total).ToListAsync();

        database.WealthStashSnapshots.Add(new WealthStashSnapshot()
        {
            Date = date,
            League = leagueId,
            StashId = stash.Id,
            Total = totals.Sum(),
        });

        await database.SaveChangesAsync();
    }

    private static async Task TakeFullSnapshot(SidekickDbContext database, string leagueId)
    {
        var totals = await database.WealthItems.Where(x => x.League == leagueId).Select(x => x.Total).ToListAsync();

        database.WealthFullSnapshots.Add(new WealthFullSnapshot()
        {
            Date = DateTimeOffset.Now,
            League = leagueId,
            Total = totals.Sum(),
        });

        await database.SaveChangesAsync();
    }


    public async Task FetchTabsFromApi()
    {
        await using var database = new SidekickDbContext(dbContextOptions);
        var leagueId = await settingsService.GetStringAsync(SettingKeys.LeagueId);
        if (leagueId == null) return;

        var apiTabs = await stashService.GetStashTabList();
        var stashTabs = await database.WealthStashes
            .AsQueryable()
            .Where(x => x.League == leagueId)
            .ToListAsync();

        foreach (var stashTab in stashTabs.ToList())
        {
            if (apiTabs.Any(x => x.Id == stashTab.Id)) continue;
            database.WealthStashes.Remove(stashTab);
        }

        await database.SaveChangesAsync();

        foreach (var apiTab in apiTabs)
        {
            if (stashTabs.All(x => x.Id != apiTab.Id))
            {
                database.WealthStashes.Add(new WealthStash()
                {
                    Id = apiTab.Id,
                    Name = apiTab.Name,
                    League = leagueId,
                    Type = apiTab.Type.ToString(),
                    Total = 0,
                    LastUpdate = DateTimeOffset.Now,
                    Selected = false,
                });
            }
        }

        await database.SaveChangesAsync();
        OnSelectedStashesChanged?.Invoke();
    }

    public async Task ClearAllData()
    {
        var leagueId = await settingsService.GetStringAsync(SettingKeys.LeagueId);
        if (leagueId == null)
        {
            logger.LogError("[WealthProvider] The league id is not set.");
            return;
        }

        await using var database = new SidekickDbContext(dbContextOptions);

        var items = await database.WealthItems.Where(x => x.League == leagueId).ToListAsync();
        var itemIds = items.Select(x => x.Id).ToList();

        var sparlines = await database.WealthSparklines.Where(x => itemIds.Contains(x.ItemId)).ToListAsync();
        database.WealthSparklines.RemoveRange(sparlines);
        await database.SaveChangesAsync();

        database.WealthItems.RemoveRange(items);
        await database.SaveChangesAsync();

        var stashes = await database.WealthStashes.Where(x => x.League == leagueId).ToListAsync();
        database.WealthStashes.RemoveRange(stashes);
        await database.SaveChangesAsync();

        var stashSnapshots = await database.WealthStashSnapshots.Where(x => x.League == leagueId).ToListAsync();
        database.WealthStashSnapshots.RemoveRange(stashSnapshots);
        await database.SaveChangesAsync();

        var fullSnapshots = await database.WealthFullSnapshots.Where(x => x.League == leagueId).ToListAsync();
        database.WealthFullSnapshots.RemoveRange(fullSnapshots);
        await database.SaveChangesAsync();

        OnStatusChanged?.Invoke();
        OnSelectedStashesChanged?.Invoke();
    }
}
