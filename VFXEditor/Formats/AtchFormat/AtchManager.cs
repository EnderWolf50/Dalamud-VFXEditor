using VfxEditor.FileManager;
using VfxEditor.Select.Formats;
using VfxEditor.Utils;

namespace VfxEditor.Formats.AtchFormat {
    public unsafe class AtchManager : FileManager<AtchDocument, AtchFile, WorkspaceMetaBasic> {
        public AtchManager() : base( Loc.T( "Atch Editor" ), "Atch" ) {
            SourceSelect = new AtchSelectDialog( Loc.T( "Atch Select [LOADED]" ), this, true );
            ReplaceSelect = new AtchSelectDialog( Loc.T( "Atch Select [REPLACED]" ), this, false );
        }

        protected override AtchDocument GetNewDocument() => new( this, NewWriteLocation );

        protected override AtchDocument GetWorkspaceDocument( WorkspaceMetaBasic data, string localPath ) => new( this, NewWriteLocation, localPath, data );
    }
}