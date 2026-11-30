using VfxEditor.FileManager;
using VfxEditor.Select.Formats;
using VfxEditor.Utils;

namespace VfxEditor.PapFormat {
    public class PapManager : FileManager<PapDocument, PapFile, WorkspaceMetaBasic> {
        public PapManager() : base( Loc.T( "Pap Editor" ), "Pap" ) {
            SourceSelect = new PapSelectDialog( Loc.T( "Pap Select [LOADED]" ), this, true );
            ReplaceSelect = new PapSelectDialog( Loc.T( "Pap Select [REPLACED]" ), this, false );
        }

        protected override PapDocument GetNewDocument() => new( this, NewWriteLocation );

        protected override PapDocument GetWorkspaceDocument( WorkspaceMetaBasic data, string localPath ) => new( this, NewWriteLocation, localPath, data );
    }
}
