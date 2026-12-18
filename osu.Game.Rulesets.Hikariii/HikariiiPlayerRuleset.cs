using System;
using System.Collections.Generic;
using osu.Framework.Allocation;
using osu.Framework.Extensions.Color4Extensions;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Graphics.Shapes;
using osu.Framework.Graphics.Sprites;
using osu.Framework.Input.Bindings;
using osu.Framework.Logging;
using osu.Framework.Platform;
using osu.Game.Beatmaps;
using osu.Game.Database;
using osu.Game.Online.API;
using osu.Game.Overlays.Settings;
using osu.Game.Rulesets.Difficulty;
using osu.Game.Rulesets.Hikariii.Features.ListenerLoader;
using osu.Game.Rulesets.Hikariii.Graphics.Settings;
using osu.Game.Rulesets.Hikariii.ppyStuffs;
using osu.Game.Rulesets.Hikariii.ppyStuffs.Beatmaps;
using osu.Game.Rulesets.Hikariii.ppyStuffs.Mods;
using osu.Game.Rulesets.Hikariii.ppyStuffs.UI;
using osu.Game.Rulesets.Mods;
using osu.Game.Rulesets.UI;
using osuTK;
using osuTK.Graphics;

namespace osu.Game.Rulesets.Hikariii
{
    public partial class HikariiiPlayerRuleset : Ruleset
    {
        public override string Description => "Hikariii";

        public static readonly string SHORT_NAME = "igplayerruleset";

        public override string ShortName => SHORT_NAME;

        public override string PlayingVerb => "正在听歌";

        public override RulesetSettingsSubsection? CreateSettings()
        {
            return new HikariiiMainSection(this);
        }

        public override DrawableRuleset CreateDrawableRulesetWith(IBeatmap beatmap, IReadOnlyList<Mod>? mods) =>
            new DrawableIGPlayerRuleset(this, beatmap, mods);

        public override IBeatmapConverter CreateBeatmapConverter(IBeatmap beatmap) =>
            new IGPlayerBeatmapConverter(beatmap, this);

        public override DifficultyCalculator CreateDifficultyCalculator(IWorkingBeatmap beatmap) =>
            new IGPlayerDifficultyCalculator(RulesetInfo, beatmap);

        public HikariiiPlayerRuleset()
        {
            rsInfo = this.RulesetInfo;
        }

        private static RulesetInfo? rsInfo;

        public static RulesetInfo? GetRulesetInfo()
        {
            return rsInfo;
        }

        public override IEnumerable<Mod> GetModsFor(ModType type)
        {
            switch (type)
            {
                case ModType.Automation:
                    return new[] { new IGPlayerModAutoplay() };

                default:
                    return Array.Empty<Mod>();
            }
        }

        public override IEnumerable<KeyBinding> GetDefaultKeyBindings(int variant = 0) => new KeyBinding[]
        {
            new KeyBinding(InputKey.Left, HikariiiRulesetAction.MusicPrev),
            new KeyBinding(InputKey.Right, HikariiiRulesetAction.MusicNext),
            new KeyBinding(InputKey.Space, HikariiiRulesetAction.TogglePause),

            new KeyBinding(InputKey.Enter, HikariiiRulesetAction.OpenInSongSelect),
            new KeyBinding(InputKey.Tab, HikariiiRulesetAction.ToggleOverlayLock),
            new KeyBinding(InputKey.L, HikariiiRulesetAction.TrackLoop),

            new KeyBinding(InputKey.Comma, HikariiiRulesetAction.TogglePluginPage),
            new KeyBinding(InputKey.Slash, HikariiiRulesetAction.TogglePlayList),

            new KeyBinding(InputKey.H, HikariiiRulesetAction.LockOverlays)
        };

        public override Drawable CreateIcon() => new HikariiiIcon()
        {
        };

        public partial class HikariiiIcon : CompositeDrawable
        {
            public HikariiiIcon()
            {
                RelativeSizeAxes = Axes.Both;
                Masking = false;
            }

            [BackgroundDependencyLoader(permitNulls: true)]
            private void load(OsuGame game, Storage storage, IModelImporter<BeatmapSetInfo> beatmapImporter, IAPIProvider api)
            {
                try
                {
                    Size = new Vector2(20);
                    InternalChildren = new Drawable[]
                    {
                        new Circle
                        {
                            Size = new Vector2(1),
                            Colour = Color4.White,
                            Anchor = Anchor.Centre,
                            Origin = Anchor.Centre,
                            RelativeSizeAxes = Axes.Both,
                            Child = new Box
                            {
                                RelativeSizeAxes = Axes.Both,
                                Colour = Color4.Black.Opacity(0)
                            },
                            BorderColour = Color4.White,
                            BorderThickness = 45
                        },
                        new SpriteIcon
                        {
                            Size = new Vector2(0.6f),
                            Anchor = Anchor.Centre,
                            Origin = Anchor.Centre,
                            Icon = FontAwesome.Solid.YinYang,
                            RelativeSizeAxes = Axes.Both,
                        }
                    };

                    Logging.Log("Begin init ListenerLoader");
                    Logging.Log($"Deps: Game = '{game}' :: Storage = '{storage}' :: Importer = '{beatmapImporter}' :: IAPIProvider = '{api}'");

                    if (ListenerLoader.INSTANCE.BeginInject(storage, game, this.Scheduler))
                        return;

                    Logging.Log("Inject failed!", level: LogLevel.Error);
                    return;
                }
                catch (Exception e)
                {
                    Logging.LogError(e, "??");
                }
            }
        }

        // Leave this line intact. It will bake the correct version into the ruleset on each build/release.
        public override string RulesetAPIVersionSupported => CURRENT_RULESET_API_VERSION;
    }
}
