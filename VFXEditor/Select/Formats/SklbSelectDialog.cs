using VfxEditor.Select.Tabs.Character;
using VfxEditor.Select.Tabs.Skeleton;
using VfxEditor.SklbFormat;

namespace VfxEditor.Select.Formats {
    public class SklbSelectDialog : SelectDialog {
        public SklbSelectDialog( string id, SklbManager manager, bool isSourceDialog ) : base( id, "sklb", manager, isSourceDialog ) {
            GameTabs.AddRange( [
                new SkeletonTabArmor( this, Loc.T( "Armor" ), "skl", "sklb" ),
                new SkeletonTabWeapon( this, Loc.T( "Weapon" ), "skl", "sklb" ),
                new SkeletonTabNpc( this, Loc.T( "Npc" ) , "skl", "sklb"),
                new CharacterTabSkeleton( this, Loc.T( "Character" ), "skl", "sklb", true ),
                new SkeletonTabMount( this, Loc.T( "Mount" ), "skl", "sklb")
            ] );
        }
    }
}