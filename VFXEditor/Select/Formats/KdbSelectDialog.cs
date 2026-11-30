using VfxEditor.Formats.KdbFormat;
using VfxEditor.Select.Tabs.Character;
using VfxEditor.Select.Tabs.Skeleton;

namespace VfxEditor.Select.Formats {
    public class KdbSelectDialog : SelectDialog {
        public KdbSelectDialog( string id, KdbManager manager, bool isSourceDialog ) : base( id, "kdb", manager, isSourceDialog ) {
            GameTabs.AddRange( [
                new SkeletonTabArmor( this, Loc.T( "Armor" ), "kdi", "kdb" ),
                new SkeletonTabWeapon( this, Loc.T( "Weapon" ), "kdi", "kdb" ),
                new SkeletonTabNpc( this, Loc.T( "Npc" ) , "kdi", "kdb"),
                new CharacterTabSkeleton( this, Loc.T( "Character" ), "kdi", "kdb", true ),
                new SkeletonTabMount( this, Loc.T( "Mount" ), "kdi", "kdb")
            ] );
        }
    }
}
