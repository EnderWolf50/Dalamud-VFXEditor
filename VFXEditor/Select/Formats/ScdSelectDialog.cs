using VfxEditor.ScdFormat;
using VfxEditor.Select.Tabs.Actions;
using VfxEditor.Select.Tabs.Bgm;
using VfxEditor.Select.Tabs.BgmQuest;
using VfxEditor.Select.Tabs.Common;
using VfxEditor.Select.Tabs.Instance;
using VfxEditor.Select.Tabs.Mounts;
using VfxEditor.Select.Tabs.Orchestrions;
using VfxEditor.Select.Tabs.Voice;
using VfxEditor.Select.Tabs.Zone;

namespace VfxEditor.Select.Formats {
    public class ScdSelectDialog : SelectDialog {
        public ScdSelectDialog( string id, ScdManager manager, bool isSourceDialog ) : base( id, "scd", manager, isSourceDialog ) {
            GameTabs.AddRange( [
                new ActionTabScd( this, Loc.T( "Actions" ) ),
                new MountTabScd( this, Loc.T( "Mount" ) ),
                new OrchestrionTab( this, Loc.T( "Orchestrion" ) ),
                new ZoneTabScd( this, Loc.T( "Zone" ) ),
                new BgmTab( this, "BGM" ),
                new BgmQuestTab( this, Loc.T( "Quest BGM" ) ),
                new InstanceTab( this, Loc.T( "Instance" ) ),
                new VoiceTab( this, Loc.T( "Voice" ) ),
                new CommonTabScd( this, Loc.T( "Common" ) ),
            ] );
        }
    }
}
