using Sidekick.Apis.Poe.Account.Clients;
using Sidekick.Apis.Poe.Account.Leagues.Models;

namespace Sidekick.Apis.Poe.Account.Leagues;

public class LeagueService
(
    IAccountApiClient client
)
{
    private record LeagueResult(List<LeagueDto> Leagues);

    public async Task<List<LeagueDto>> GetLeagues()
    {
        var response = await client.Fetch<LeagueResult>("league");
        if (response == null) return [];

        return response.Leagues;
    }
}
