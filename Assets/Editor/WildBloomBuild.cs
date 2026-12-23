using UnityEditor;

public static class WildBloomBuild
{
    [MenuItem("WildBloom/Build CrazyGames Desktop")]
    public static void Desktop()
    {
        new CrazyGames.Builder().DoReleaseBuild(new CrazyGames.AdditionalBuildOptions { supportsMobile = false });
    }
}
