#nullable disable

using osu.Framework.Allocation;
using osu.Framework.Graphics;
using osu.Framework.Timing;
using osu.Game.Beatmaps;
using osu.Game.Skinning;
using osu.Game.Storyboards.Drawables;

namespace osu.Game.Rulesets.Hikariii.Features.Player.Plugins.v2.Plugins.Bundled.Storyboard.Storyboard
{
    public partial class BackgroundStoryboardContainer : BeatmapSkinProvidingContainer
    {
        public IFrameBasedClock RunningClock;
        private DrawableStoryboard drawableStoryboard;

        public readonly WorkingBeatmap BindingBeatmap;
        //private readonly int id;

        public BackgroundStoryboardContainer(WorkingBeatmap beatmap)
            : base(beatmap.Skin)
        {
            //id = beatmap.BeatmapInfo.ID;
            BindingBeatmap = beatmap;
        }

        [BackgroundDependencyLoader]
        private void load()
        {
            //Logging.Log($"{id} - 创建{working}的故事版", LoggingTarget.Performance);

            drawableStoryboard = BindingBeatmap.Storyboard.CreateDrawable();
            drawableStoryboard.Clock = RunningClock;

            //Logging.Log($"{id} - 加载{working}", LoggingTarget.Performance);
            LoadComponent(drawableStoryboard);
            //Logging.Log($"{id} - 添加...", LoggingTarget.Performance);
            Add(drawableStoryboard);

            //Logging.Log($"{id} - 完成", LoggingTarget.Performance);
        }

        public Drawable StoryboardProxy() => drawableStoryboard.OverlayLayer.CreateProxy();

        protected override void Dispose(bool isDisposing)
        {
            //Logging.Log($"{id} - 处理", LoggingTarget.Performance);
            drawableStoryboard?.Dispose();
            base.Dispose(isDisposing);
        }
    }
}
