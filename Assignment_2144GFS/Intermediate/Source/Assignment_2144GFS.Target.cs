using UnrealBuildTool;

public class Assignment_2144GFSTarget : TargetRules
{
	public Assignment_2144GFSTarget(TargetInfo Target) : base(Target)
	{
		DefaultBuildSettings = BuildSettingsVersion.Latest;
		IncludeOrderVersion = EngineIncludeOrderVersion.Latest;
		Type = TargetType.Game;
		ExtraModuleNames.Add("Assignment_2144GFS");
	}
}
