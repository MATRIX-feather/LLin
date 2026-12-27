using osu.Framework.Localisation;
using osu.Game.Beatmaps;

namespace osu.Game.Rulesets.Hikariii.Localisation.LLin.Plugins
{
    public class StoryboardSupportStrings
    {
        private const string prefix = "M.Resources.Localisation.LLin.Plugins.StoryboardSupportStrings";

        public static LocalisableString LoadingStoryboard(WorkingBeatmap beatmap) =>
            new TranslatableString(getKey(@"loading_storyboard"), @"Loading storyboard for beatmap: {0}", beatmap.Metadata.GetDisplayTitleRomanisable());

        private static string getKey(string key) => $@"{prefix}:{key}";
    }
}
