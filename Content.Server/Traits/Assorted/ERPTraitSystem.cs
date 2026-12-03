using Content.Shared.Examine;
using Content.Shared.Traits.Assorted;

namespace Content.Server.Traits.Assorted;

public sealed class ERPTraitSystem : EntitySystem
{
    public override void Initialize()
    {
        base.Initialize();
        SubscribeLocalEvent<ERPTraitComponent, ExaminedEvent>(OnExamined);
    }

    private void OnExamined(Entity<ERPTraitComponent> ent, ref ExaminedEvent args)
    {
        args.PushMarkup(Loc.GetString("erp-trait-examined"));
    }
}
