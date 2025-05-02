using UnrealBuildTool;

public class Assignment_2144GFSClientTarget : TargetRules
{
	public Assignment_2144GFSClientTarget(TargetInfo Target) : base(Target)
	{
		DefaultBuildSettings = BuildSettingsVersion.Latest;
		IncludeOrderVersion = EngineIncludeOrderVersion.Latest;
		Type = TargetType.Client;
		ExtraModuleNames.Add("Assignment_2144GFS");
	}
}
