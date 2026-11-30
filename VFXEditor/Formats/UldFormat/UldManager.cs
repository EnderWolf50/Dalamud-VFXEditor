using VfxEditor.FileManager;
using VfxEditor.Select.Formats;
using VfxEditor.Utils;

namespace VfxEditor.UldFormat {
    public unsafe class UldManager : FileManager<UldDocument, UldFile, WorkspaceMetaRenamed> {
        public UldManager() : base( Loc.T( "Uld Editor" ), "Uld" ) {
            SourceSelect = new UldSelectDialog( Loc.T( "Uld Select [LOADED]" ), this, true );
            ReplaceSelect = new UldSelectDialog( Loc.T( "Uld Select [REPLACED]" ), this, false );
        }

        protected override UldDocument GetNewDocument() => new( this, NewWriteLocation );

        protected override UldDocument GetWorkspaceDocument( WorkspaceMetaRenamed data, string localPath ) => new( this, NewWriteLocation, localPath, data );
    }
}
