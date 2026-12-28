using System.Net;
using System.Text.Json;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Moq;
using Sidekick.Apis.Poe.Trade;
using Sidekick.Apis.Poe.Trade.Clients;
using Sidekick.Common;
using Sidekick.Common.Debugging;
using Sidekick.Common.Settings;
using Sidekick.Game.Parser.Items;
using Sidekick.Game.Parser.Tests.Mocks;
using Sidekick.Game.Providers;
using Sidekick.Game.Providers.Languages;
using Xunit;

namespace Sidekick.Game.Parser.Tests.Trade;

/// <summary>
/// Tests the site and league ID used by the PoE 2 trade client.
/// </summary>
public class ItemTradeServiceTests
{
    /// <summary>
    /// Search requests and trade links must use the same site-specific league ID without changing setup data.
    /// </summary>
    [Theory]
    [InlineData("zh", "Conquerors of Wraeclast", "pathofexile.tw", "瓦爾克拉斯征服者")]
    [InlineData("zh", "HC Conquerors of Wraeclast", "pathofexile.tw", "專家模式 瓦爾克拉斯征服者")]
    [InlineData("en", "Conquerors of Wraeclast", "www.pathofexile.com", "Conquerors of Wraeclast")]
    public async Task UsesTradeSiteLeagueIdAsync(string languageCode, string leagueId, string host, string tradeId)
    {
        var configuration = Options.Create(new SidekickConfiguration { ApplicationType = SidekickApplicationType.Test });
        var settings = new TestSettingsService(configuration);
        await settings.SetAsync(SettingKeys.LanguageParser, languageCode);
        await settings.SetAsync(SettingKeys.LeagueId, $"poe2.{leagueId}");

        var languages = new GameLanguageProvider();
        var language = new CurrentGameLanguage(settings, languages);
        var leagues = new LeagueProvider(new DataProvider(configuration, new DebugService()), languages, settings);
        await language.Initialize();
        await leagues.Initialize();

        var handler = new TradeRequestHandler();
        using var client = new HttpClient(handler);
        var clientFactory = new Mock<IHttpClientFactory>();
        clientFactory.Setup(x => x.CreateClient(TradeApiHandler.ClientName)).Returns(client);
        var service = new ItemTradeService(NullLogger<ItemTradeService>.Instance, language, clientFactory.Object, leagues);

        var result = await service.Search(new Item(GameType.Poe2, new OriginalText(string.Empty)));
        var link = await service.GetTradeUri(GameType.Poe2, "query-id");

        Assert.Equal("query-id", result.Id);
        Assert.Equal(HttpMethod.Post, handler.Method);
        Assert.Equal($"https://{host}/api/trade2/search/{Uri.EscapeDataString(tradeId)}", handler.Uri?.AbsoluteUri);
        Assert.Equal($"https://{host}/trade2/search/{Uri.EscapeDataString(tradeId)}/query-id", link.AbsoluteUri);
        Assert.DoesNotContain("TaiwanTradeId", JsonSerializer.Serialize(leagues.Current), StringComparison.Ordinal);
    }

    private sealed class TradeRequestHandler : HttpMessageHandler
    {
        public HttpMethod? Method { get; private set; }
        public Uri? Uri { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Method = request.Method;
            Uri = request.RequestUri;
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("""{"id":"query-id"}"""),
            });
        }
    }
}
