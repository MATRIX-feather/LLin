using osu.Framework.Localisation;

namespace osu.Game.Rulesets.Hikariii.Localisation.LLin
{
    public static class LLinBaseStrings
    {
        private const string prefix = @"M.Resources.Localisation.LLin.BaseStrings";

        public static LocalisableString Exit => new TranslatableString(getKey(@"exit"), @"Exit");

        public static LocalisableString Manual => new TranslatableString(getKey(@"manual"), @"User manual");

        public static LocalisableString PrevOrRestart => new TranslatableString(getKey(@"prev_restart"), @"Previous / Restart");

        public static LocalisableString Next => new TranslatableString(getKey(@"next"), @"Next");

        public static LocalisableString TogglePause => new TranslatableString(getKey(@"toggle_pause"), @"Toggle pause");

        public static LocalisableString ViewPlugins => new TranslatableString(getKey(@"view_plugins"), @"View plugins");

        public static LocalisableString HideAndLockInterface => new TranslatableString(getKey(@"hide_and_lock_interface"), @"Hide and lock interface");

        public static LocalisableString LockInterface => new TranslatableString(getKey(@"lock_interface"), @"Lock interface");

        public static LocalisableString ToggleLoop => new TranslatableString(getKey(@"toggle_loop"), @"Toggle loop");

        public static LocalisableString ViewInSongSelect => new TranslatableString(getKey(@"view_in_song_select"), @"View in song select");

        public static LocalisableString OpenSidebar => new TranslatableString(getKey(@"open_sidebar"), @"Open sidebar");

        public static LocalisableString AudioControlRequestedMain(LocalisableString source) =>
            new TranslatableString(getKey(@"audio_control_requested_main"), @"{0} requested audio control", source);

        public static LocalisableString AudioControlRequestedSub(LocalisableString reason) => new TranslatableString(getKey(@"audio_control_requested_sub"), @"Reason: {0}", reason);

        public static LocalisableString Okay => new TranslatableString(getKey(@"okay"), "Okay");

        public static LocalisableString ComponentLoading(LocalisableString componentName) => new TranslatableString(getKey(@"component_loading"), @"{0} is loading its contents:", componentName);

        public static LocalisableString ComponentLoadingMany(int count) => new TranslatableString(getKey(@"component_loading_many"), @"{0} loading tasks running", count);

        public static LocalisableString LoadingPluginX(LocalisableString pluginName) => new TranslatableString(getKey(@"loading_plugin_x"), @"Loading plugin: {0}", pluginName);

        private static string getKey(string key) => $@"{prefix}:{key}";
    }
}
