using UnrealBuildTool;

public class Assignment_2144GFSEditorTarget : TargetRules
{
	public Assignment_2144GFSEditorTarget(TargetInfo Target) : base(Target)
	{
		DefaultBuildSettings = BuildSettingsVersion.Latest;
		IncludeOrderVersion = EngineIncludeOrderVersion.Latest;
		Type = TargetType.Editor;
		ExtraModuleNames.Add("Assignment_2144GFS");
	}
}
