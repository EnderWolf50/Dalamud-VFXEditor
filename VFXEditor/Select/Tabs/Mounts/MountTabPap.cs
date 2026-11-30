using System.Collections.Generic;

namespace VfxEditor.Select.Tabs.Mounts {
    public class MountTabPap : MountTab<Dictionary<string, Dictionary<string, string>>> {
        public MountTabPap( SelectDialog dialog, string name ) : base( dialog, name ) { }

        public override void LoadSelection( MountRow item, out Dictionary<string, Dictionary<string, string>> loaded ) {
            loaded = [];
            foreach( var (value, idx) in item.GetSeatPaps().WithIndex() ) {
                loaded.Add( Loc.F( "Seat {0}", idx + 1 ), SelectDataUtils.FileExistsFilter( SelectDataUtils.GetAllSkeletonPaths( value ) ) );
            }
        }

        protected override void DrawSelected() {
            Dialog.DrawPaths( Selected.Pap, Loc.F( "{0} Mount", Selected.Name ), SelectResultType.GameMount );
            Dialog.DrawPaths( Loaded, Selected.Name, SelectResultType.GameMount );
        }
    }
}