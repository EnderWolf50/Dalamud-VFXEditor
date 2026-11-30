using VfxEditor.PhybFormat;
using VfxEditor.Select.Tabs.Character;
using VfxEditor.Select.Tabs.Skeleton;

namespace VfxEditor.Select.Formats {
    public class PhybSelectDialog : SelectDialog {
        public PhybSelectDialog( string id, PhybManager manager, bool isSourceDialog ) : base( id, "phyb", manager, isSourceDialog ) {
            GameTabs.AddRange( [
                new SkeletonTabArmor( this, Loc.T( "Armor" ), "phy", "phyb" ),
                new SkeletonTabWeapon( this, Loc.T( "Weapon" ), "phy", "phyb" ),
                new SkeletonTabNpc( this, Loc.T( "Npc" ) , "phy", "phyb"),
                new CharacterTabSkeleton( this, Loc.T( "Character" ), "phy", "phyb", true ),
                new SkeletonTabMount( this, Loc.T( "Mount" ), "phy", "phyb")
            ] );
        }
    }
}