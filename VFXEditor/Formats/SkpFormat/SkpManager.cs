using VfxEditor.FileManager;
using VfxEditor.Select.Formats;
using VfxEditor.Utils;

namespace VfxEditor.Formats.SkpFormat {
    public unsafe class SkpManager : FileManager<SkpDocument, SkpFile, WorkspaceMetaBasic> {
        public SkpManager() : base( Loc.T( "Skp Editor" ), "Skp" ) {
            SourceSelect = new SkpSelectDialog( Loc.T( "Skp Select [LOADED]" ), this, true );
            ReplaceSelect = new SkpSelectDialog( Loc.T( "Skp Select [REPLACED]" ), this, false );
        }

        protected override SkpDocument GetNewDocument() => new( this, NewWriteLocation );

        protected override SkpDocument GetWorkspaceDocument( WorkspaceMetaBasic data, string localPath ) => new( this, NewWriteLocation, localPath, data );
    }
}
