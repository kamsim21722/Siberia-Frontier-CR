using Content.Shared.Examine;

namespace Content.Shared.Traits.Assorted;

public sealed class ERPTraitSystem : EntitySystem
{
    public override void Initialize()
    {
        base.Initialize();
        SubscribeLocalEvent<ERPTraitComponent, ExaminedEvent>(OnExamined);
    }

    private void OnExamined(Entity<ERPTraitComponent> ent, ref ExaminedEvent args)
    {
        args.PushMarkup(Loc.GetString("erp-trait-examined", ("target", ent.Owner)));
    }
}
