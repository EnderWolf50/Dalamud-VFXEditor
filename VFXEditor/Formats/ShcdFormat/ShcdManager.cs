using VfxEditor.FileManager;
using VfxEditor.Select.Formats;
using VfxEditor.Utils;

namespace VfxEditor.Formats.ShcdFormat {
    public unsafe class ShcdManager : FileManager<ShcdDocument, ShcdFile, WorkspaceMetaBasic> {
        public ShcdManager() : base( Loc.T( "Shcd Editor" ), "Shcd" ) {
            SourceSelect = new ShcdSelectDialog( Loc.T( "Shcd Select [LOADED]" ), this, true );
            ReplaceSelect = new ShcdSelectDialog( Loc.T( "Shcd Select [REPLACED]" ), this, false );
        }

        protected override ShcdDocument GetNewDocument() => new( this, NewWriteLocation );

        protected override ShcdDocument GetWorkspaceDocument( WorkspaceMetaBasic data, string localPath ) => new( this, NewWriteLocation, localPath, data );
    }
}
