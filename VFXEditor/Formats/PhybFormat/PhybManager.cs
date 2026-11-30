using VfxEditor.FileManager;
using VfxEditor.Select.Formats;
using VfxEditor.Utils;

namespace VfxEditor.PhybFormat {
    public class PhybManager : FileManager<PhybDocument, PhybFile, WorkspaceMetaBasic> {
        public PhybManager() : base( Loc.T( "Phyb Editor" ), "Phyb" ) {
            SourceSelect = new PhybSelectDialog( Loc.T( "Phyb Select [LOADED]" ), this, true );
            ReplaceSelect = new PhybSelectDialog( Loc.T( "Phyb Select [REPLACED]" ), this, false );
        }

        protected override PhybDocument GetNewDocument() => new( this, NewWriteLocation );

        protected override PhybDocument GetWorkspaceDocument( WorkspaceMetaBasic data, string localPath ) => new( this, NewWriteLocation, localPath, data );
    }
}