using Dalamud.Interface;
using Dalamud.Interface.Utility.Raii;
using Dalamud.Bindings.ImGui;
using VfxEditor.AvfxFormat;
using VfxEditor.Select.Tabs.Actions;
using VfxEditor.Select.Tabs.Common;
using VfxEditor.Select.Tabs.Cutscenes;
using VfxEditor.Select.Tabs.Emotes;
using VfxEditor.Select.Tabs.Gimmick;
using VfxEditor.Select.Tabs.Housing;
using VfxEditor.Select.Tabs.Items;
using VfxEditor.Select.Tabs.JournalCutscene;
using VfxEditor.Select.Tabs.Mounts;
using VfxEditor.Select.Tabs.Npc;
using VfxEditor.Select.Tabs.Statuses;
using VfxEditor.Select.Tabs.Zone;
using VfxEditor.Spawn;

namespace VfxEditor.Select.Formats {
    public class VfxSelectDialog : SelectDialog {
        public VfxSelectDialog( string id, AvfxManager manager, bool isSourceDialog ) : base( id, "avfx", manager, isSourceDialog ) {
            GameTabs.AddRange( [
                new ItemTabVfx( this, Loc.T( "Item" ) ),
                new ItemTabVfxAccessory( this, Loc.T( "Accessory" )),
                new StatusTabVfx( this, Loc.T( "Status" ) ),
                new ActionTabVfx( this, Loc.T( "Action" ) ),
                new ActionTabVfxNonPlayer( this, Loc.T( "Non-Player Action" ) ),
                new EmoteTabVfx( this, Loc.T( "Emote" ) ),
                new ZoneTabVfx( this, Loc.T( "Zone" ) ),
                new GimmickTab( this, Loc.T( "Gimmick" ) ),
                new HousingTab( this, Loc.T( "Housing" ) ),
                new NpcTabVfx( this, Loc.T( "Npc" ) ),
                new MountTabVfx( this, Loc.T( "Mount" ) ),
                new CutsceneTab( this, Loc.T( "Cutscene" ) ),
                new JournalCutsceneTab( this, Loc.T( "Journal Cutscene" ) ),
                new CommonTabVfx( this, Loc.T( "Common" ) )
            ] );
        }

        public override bool CanPlay => true;

        public override void PlayButton( string path ) {
            using var font = ImRaii.PushFont( UiBuilder.IconFont );

            if( VfxSpawn.IsActive ) {
                if( ImGui.Button( FontAwesomeIcon.Pause.ToIconString() ) ) VfxSpawn.Clear();
            }
            else {
                if( ImGui.Button( FontAwesomeIcon.Play.ToIconString() ) ) VfxSpawn.OnSelf( path, false );
            }
        }

        public override void PlayPopupItems( string path ) {
            ImGui.Separator();
            if( ImGui.Selectable( Loc.T( "Spawn" ) ) ) VfxSpawn.OnSelf( path, false );
        }
    }
}