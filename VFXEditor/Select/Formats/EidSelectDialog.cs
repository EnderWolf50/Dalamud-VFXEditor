using VfxEditor.EidFormat;
using VfxEditor.Select.Tabs.Character;
using VfxEditor.Select.Tabs.Skeleton;

namespace VfxEditor.Select.Formats {
    public class EidSelectDialog : SelectDialog {
        public EidSelectDialog( string id, EidManager manager, bool isSourceDialog ) : base( id, "eid", manager, isSourceDialog ) {
            GameTabs.AddRange( [
                new SkeletonTabNpc( this, Loc.T( "Npc" ), "eid", "eid"),
                new CharacterTabSkeleton( this, Loc.T( "Character" ), "eid", "eid", false ),
                new SkeletonTabMount( this, Loc.T( "Mount" ), "eid", "eid"),
            ] );
        }
    }
}