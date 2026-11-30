using VfxEditor.FileManager;
using VfxEditor.Select;
using VfxEditor.Select.Formats;
using VfxEditor.Spawn;
using VfxEditor.Utils;

namespace VfxEditor.TmbFormat {
    public partial class TmbManager : FileManager<TmbDocument, TmbFile, WorkspaceMetaBasic> {
        public TmbManager() : base( Loc.T( "Tmb Editor" ), "Tmb" ) {
            SourceSelect = new TmbSelectDialog( Loc.T( "Tmb Select [LOADED]" ), this, true );
            ReplaceSelect = new TmbSelectDialog( Loc.T( "Tmb Select [REPLACED]" ), this, false );
        }

        public override void SetReplace( SelectResult result ) {
            base.SetReplace( result );
            if( ActiveDocument != null ) ActiveDocument.AnimationId = TmbSpawn.GetIdFromTmbPath( result.Path );
        }

        protected override TmbDocument GetNewDocument() => new( this, NewWriteLocation );

        protected override TmbDocument GetWorkspaceDocument( WorkspaceMetaBasic data, string localPath ) => new( this, NewWriteLocation, localPath, data );
    }
}
