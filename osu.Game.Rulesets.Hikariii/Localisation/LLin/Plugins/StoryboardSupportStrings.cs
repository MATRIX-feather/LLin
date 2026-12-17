using osu.Framework.Localisation;

namespace osu.Game.Rulesets.Hikariii.Localisation.LLin.Plugins
{
    public class StoryboardSupportStrings
    {
        private const string prefix = "M.Resources.Localisation.LLin.Plugins.StoryboardSupportStrings";

        public static LocalisableString LoadingStoryboard(LocalisableString beatmapName) =>
            new TranslatableString(getKey(@"loading_storyboard"), @"Loading storyboard for beatmap: {0}", beatmapName);

        private static string getKey(string key) => $@"{prefix}:{key}";
    }
}
