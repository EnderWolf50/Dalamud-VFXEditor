using VfxEditor.Formats.MdlFormat;
using VfxEditor.Select.Tabs.Character;
using VfxEditor.Select.Tabs.Items;
using VfxEditor.Select.Tabs.Npc;

namespace VfxEditor.Select.Formats {
    public class MdlSelectDialog : SelectDialog {
        public MdlSelectDialog( string id, MdlManager manager, bool isSourceDialog ) : base( id, "mdl", manager, isSourceDialog ) {
            GameTabs.AddRange( [
                new ItemTabMdl( this, Loc.T( "Item" ) ),
                new CharacterTabMdl( this, Loc.T( "Character" ) ),
                new NpcTabMdl( this, Loc.T( "Npc" ) ),
            ] );
        }
    }
}
