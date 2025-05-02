using UnrealBuildTool;

public class Assignment_2144GFSServerTarget : TargetRules
{
	public Assignment_2144GFSServerTarget(TargetInfo Target) : base(Target)
	{
		DefaultBuildSettings = BuildSettingsVersion.Latest;
		IncludeOrderVersion = EngineIncludeOrderVersion.Latest;
		Type = TargetType.Server;
		ExtraModuleNames.Add("Assignment_2144GFS");
	}
}
