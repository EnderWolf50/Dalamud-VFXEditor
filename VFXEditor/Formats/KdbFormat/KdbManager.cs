using VfxEditor.FileManager;
using VfxEditor.Select.Formats;
using VfxEditor.Utils;

namespace VfxEditor.Formats.KdbFormat {
    public class KdbManager : FileManager<KdbDocument, KdbFile, WorkspaceMetaBasic> {
        public KdbManager() : base( Loc.T( "Kdb Editor" ), "Kdb" ) {
            SourceSelect = new KdbSelectDialog( Loc.T( "Kdb Select [LOADED]" ), this, true );
            ReplaceSelect = new KdbSelectDialog( Loc.T( "Kdb Select [REPLACED]" ), this, false );
        }

        protected override KdbDocument GetNewDocument() => new( this, NewWriteLocation );

        protected override KdbDocument GetWorkspaceDocument( WorkspaceMetaBasic data, string localPath ) => new( this, NewWriteLocation, localPath, data );
    }
}
