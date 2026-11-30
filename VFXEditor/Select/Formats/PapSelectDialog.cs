using VfxEditor.PapFormat;
using VfxEditor.Select.Tabs.Actions;
using VfxEditor.Select.Tabs.Character;
using VfxEditor.Select.Tabs.Common;
using VfxEditor.Select.Tabs.Emotes;
using VfxEditor.Select.Tabs.Event;
using VfxEditor.Select.Tabs.EventBase;
using VfxEditor.Select.Tabs.Items;
using VfxEditor.Select.Tabs.Job;
using VfxEditor.Select.Tabs.Mounts;
using VfxEditor.Select.Tabs.Npc;

namespace VfxEditor.Select.Formats {
    public class PapSelectDialog : SelectDialog {
        public PapSelectDialog( string id, PapManager manager, bool isSourceDialog ) : base( id, "pap", manager, isSourceDialog ) {
            GameTabs.AddRange( [
                new ItemTabPap( this, Loc.T( "Weapon" ) ),
                new ActionTabPap( this, Loc.T( "Action" ) ),
                new ActionTabPapNonPlayer( this, Loc.T( "Non-Player Action" ) ),
                new EmoteTabPap( this, Loc.T( "Emote" ) ),
                new NpcTabPap( this, Loc.T( "Npc" ) ),
                new MountTabPap( this, Loc.T( "Mount" ) ),
                new CharacterTabPap( this, Loc.T( "Character" ) ),
                new JobTab( this, Loc.T( "Job" ) ),
                new EventTab (this, Loc.T( "Cutscene (Human)" ) ),
                new EventBaseTab (this, Loc.T( "Ambient NPC (Human)" ) ),
                new CommonTabPap (this, Loc.T( "Common" ) ),
            ] );
        }
    }
}