using Content.Shared.DetailExaminable;
using Content.Shared.GameTicking;
using Content.Shared.Traits.Assorted;

namespace Content.Server.Traits.Assorted;

public sealed class ERPTraitSystem : EntitySystem
{
    public override void Initialize()
    {
        base.Initialize();
        SubscribeLocalEvent<PlayerSpawnCompleteEvent>(OnPlayerSpawnComplete);
    }

    private void OnPlayerSpawnComplete(PlayerSpawnCompleteEvent args)
    {
        if (!args.Profile.TraitPreferences.Contains("ERPTrait"))
            return;

        EnsureComp<ERPTraitComponent>(args.Mob);

        var detail = EnsureComp<DetailExaminableComponent>(args.Mob);
        var badge = Loc.GetString("erp-trait-examined");
        detail.Content = string.IsNullOrWhiteSpace(detail.Content)
            ? badge
            : $"{badge}\n\n{detail.Content}";
    }
}
