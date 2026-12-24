using System.Collections.Generic;
using System.Linq;
using RimWorld;
using RimWorld.Planet;
using Verse;

namespace BarGroups.UI
{
    public static class GroupActions
    {
        public static int MemberCount(BarGroup group) => group.members.Count(p =>
            p != null && !p.Discarded && (p.IsColonist || p.IsColonySubhumanPlayerControlled) &&
            (!p.Dead || (p.Corpse != null && !p.Corpse.Destroyed)));

        public static List<Pawn> SelectedColonists() => Find.Selector.SelectedObjects
            .Select(o => o is Corpse corpse ? corpse.InnerPawn : o as Pawn)
            .Where(p => p != null && (p.IsColonist || p.IsColonySubhumanPlayerControlled))
            .ToList();

        public static void CreateFromSelection(BarGroupsComponent component)
        {
            var pawns = SelectedColonists();
            if (pawns.Count == 0)
                Messages.Message("BarGroups.SelectFirst".Translate(), MessageTypeDefOf.RejectInput, false);
            else
                component.Create(pawns);
        }

        public static void Select(BarGroup group)
        {
            var here = group.members.Where(p => p != null && !p.Dead && p.Spawned && p.Map == Find.CurrentMap &&
                (p.IsColonist || p.IsColonySubhumanPlayerControlled)).ToList();
            if (here.Count == 0)
            {
                Messages.Message("BarGroups.NoneHere".Translate(group.name), MessageTypeDefOf.RejectInput, false);
                return;
            }
            CameraJumper.TryHideWorld();
            Find.Selector.ClearSelection();
            foreach (var pawn in here) Find.Selector.Select(pawn, playSound: false, forceDesignatorDeselect: false);
        }

        public static void OpenMenu(BarGroup group, BarGroupsComponent component)
        {
            var selected = SelectedColonists();
            var toAdd = selected.Where(p => !group.members.Contains(p)).ToList();
            var toRemove = selected.Where(p => group.members.Contains(p)).ToList();
            var options = new List<FloatMenuOption>
            {
                new FloatMenuOption((group.hidden ? "BarGroups.MenuShow" : "BarGroups.MenuHide").Translate(),
                    () => component.ToggleHidden(group)),
                new FloatMenuOption("BarGroups.MenuAdd".Translate(toAdd.Count),
                    toAdd.Count == 0 ? null : () => component.Add(group, toAdd)),
                new FloatMenuOption("BarGroups.MenuRemove".Translate(toRemove.Count),
                    toRemove.Count == 0 ? null : () => component.Remove(group, toRemove)),
                new FloatMenuOption("BarGroups.MenuRename".Translate(),
                    () => Find.WindowStack.Add(new Dialog_RenameGroup(group))),
                new FloatMenuOption("BarGroups.MenuDelete".Translate(), () => component.Delete(group)),
            };
            // FloatMenu moves disabled options to the bottom; restore our order so entries stay in place.
            Find.WindowStack.Add(new FloatMenu(options) { options = options });
        }
    }

    public class Dialog_RenameGroup : Dialog_Rename<BarGroup>
    {
        public Dialog_RenameGroup(BarGroup group) : base(group) { }
    }
}
