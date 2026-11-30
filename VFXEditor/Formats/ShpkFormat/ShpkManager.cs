using VfxEditor.FileManager;
using VfxEditor.Select.Formats;
using VfxEditor.Utils;

namespace VfxEditor.Formats.ShpkFormat {
    public unsafe class ShpkManager : FileManager<ShpkDocument, ShpkFile, WorkspaceMetaBasic> {
        public ShpkManager() : base( Loc.T( "Shpk Editor" ), "Shpk" ) {
            SourceSelect = new ShpkSelectDialog( Loc.T( "Shpk Select [LOADED]" ), this, true );
            ReplaceSelect = new ShpkSelectDialog( Loc.T( "Shpk Select [REPLACED]" ), this, false );
        }

        protected override ShpkDocument GetNewDocument() => new( this, NewWriteLocation );

        protected override ShpkDocument GetWorkspaceDocument( WorkspaceMetaBasic data, string localPath ) => new( this, NewWriteLocation, localPath, data );
    }
}
