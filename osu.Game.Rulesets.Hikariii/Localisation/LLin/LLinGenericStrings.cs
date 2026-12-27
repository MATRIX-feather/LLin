using osu.Framework.Localisation;
using osu.Game.Beatmaps;

namespace osu.Game.Rulesets.Hikariii.Localisation.LLin
{
    public static class LLinGenericStrings
    {
        private const string prefix = @"M.Resources.Localisation.LLin.GenericStrings";

        public static LocalisableString EnablePlugin => new TranslatableString(getKey(@"enable_plugin"), @"Enable Plugin");

        public static LocalisableString DisablePlugin => new TranslatableString(getKey(@"disable_plugin"), @"Disable Plugin");

        public static LocalisableString WaitingForBeatmapToLoad(WorkingBeatmap beatmap) =>
            new TranslatableString(getKey(@"waiting_for_beatmap_to_load"), @"Waiting for beatmap to load: {0}", beatmap.Metadata.GetDisplayTitleRomanisable());

        private static string getKey(string key) => $@"{prefix}:{key}";
    }
}
