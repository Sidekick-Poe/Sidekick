namespace Sidekick.Apis.Poe.Account.Stash.Models;

public enum StashType
{
    Unknown,

    [StashTypeImage("_content/Sidekick.Common.Ui/images/stashes/CurrencyStash.png")]
    Currency,

    [StashTypeImage("_content/Sidekick.Common.Ui/images/stashes/EssenceStash.png")]
    Essences,

    [StashTypeImage("_content/Sidekick.Common.Ui/images/stashes/UltimatumStash.png")]
    Ultimatum,

    Folder,

    Metamorph,

    [StashTypeImage("_content/Sidekick.Common.Ui/images/stashes/DelveStash.png")]
    Delve,

    [StashTypeImage("_content/Sidekick.Common.Ui/images/stashes/MapStash.png")]
    Map,

    Blight,

    [StashTypeImage("_content/Sidekick.Common.Ui/images/stashes/FragmentStash.png")]
    Fragment,

    [StashTypeImage("_content/Sidekick.Common.Ui/images/stashes/DeliriumStash.png")]
    Delirium,

    [StashTypeImage("_content/Sidekick.Common.Ui/images/stashes/DivinationCardStash.png")]
    DivinationCard,

    [StashTypeImage("_content/Sidekick.Common.Ui/images/stashes/FlaskStash.png")]
    Flask,

    [StashTypeImage("_content/Sidekick.Common.Ui/images/stashes/GemStash.png")]
    Gem,

    [StashTypeImage("_content/Sidekick.Common.Ui/images/stashes/UniqueStash.png")]
    Unique,

    [StashTypeImage("_content/Sidekick.Common.Ui/images/stashes/PremiumStash.png")]
    Premium,

    [StashTypeImage("_content/Sidekick.Common.Ui/images/stashes/QuadStash.png")]
    Quad,
}
