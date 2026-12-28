using System.Linq;
using osu.Framework.Allocation;
using osu.Framework.Bindables;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Game.Beatmaps;
using osu.Game.Collections;
using osu.Game.Graphics.Containers;
using osu.Game.Rulesets.Hikariii.Features.Player.Interfaces;
using osu.Game.Rulesets.Hikariii.Localisation.LLin.Plugins;
using osuTK;

namespace osu.Game.Rulesets.Hikariii.Features.Player.Plugins.v2.Plugins.Bundled.Collection.Sidebar
{
    public partial class CollectionPluginPage : Container
    {
        [Resolved]
        private IImplementLLin mvisScreen { get; set; } = null!;

        [Resolved]
        private DrawableCollectionHelper collectionHelper { get; set; } = null!;

        private readonly Bindable<BeatmapCollection> selectedCollection = new Bindable<BeatmapCollection>();
        private readonly Bindable<CollectionPanel> selectedPanel = new Bindable<CollectionPanel>();

        private FillFlowContainer<CollectionPanel> collectionsFillFlow = null!;
        private CollectionPanel? selectedpanel;
        private CollectionPanel? prevPanel;
        private OsuScrollContainer collectionScroll = null!;
        private Container scrollContainer = null!;
        private DrawableCollectionInfo info = null!;

        private readonly IBindable<PlayerVisibility> playerVisibility = new Bindable<PlayerVisibility>();

        [BackgroundDependencyLoader]
        private void load()
        {
            RelativeSizeAxes = Axes.Both;

            Children = new Drawable[]
            {
                scrollContainer = new Container
                {
                    Name = "收藏夹选择界面",
                    RelativeSizeAxes = Axes.Both,
                    Width = 0.3f,
                    Anchor = Anchor.TopLeft,
                    Origin = Anchor.TopLeft,
                    Children = new Drawable[]
                    {
                        collectionScroll = new OsuScrollContainer
                        {
                            RelativeSizeAxes = Axes.Both,
                            Child = collectionsFillFlow = new FillFlowContainer<CollectionPanel>
                            {
                                AutoSizeAxes = Axes.Y,
                                RelativeSizeAxes = Axes.X,
                                Spacing = new Vector2(10),
                                Padding = new MarginPadding(25)
                            }
                        }
                    }
                },
                info = new DrawableCollectionInfo
                {
                    Name = "收藏夹信息界面",
                    RelativeSizeAxes = Axes.Both,
                    Width = 0.7f,
                    Anchor = Anchor.TopRight,
                    Origin = Anchor.TopRight,
                }
            };

            playerVisibility.BindTo(mvisScreen.Visibility);
        }

        protected override void LoadComplete()
        {
            base.LoadComplete();

            collectionHelper.CurrentCollection.BindValueChanged(OnCurrentCollectionChanged);
            selectedCollection.BindValueChanged(updateSelection);
            selectedPanel.BindValueChanged(updateSelectedPanel);

            scrollContainer.Anchor = scrollContainer.Origin = Anchor.TopLeft;
            info.Anchor = info.Origin = Anchor.TopRight;

            RefreshCollectionList();
            playerVisibility.BindValueChanged(v => playerVisibilityChanged(v.NewValue));
        }

        private void playerVisibilityChanged(PlayerVisibility newState)
        {
            if (newState == PlayerVisibility.Visible)
                RefreshCollectionList();
        }

        private void OnCurrentCollectionChanged(ValueChangedEvent<BeatmapCollection> v)
        {
            if (v.NewValue == null) return;

            info.UpdateCollection(v.NewValue, true);

            searchForCurrentSelection();
        }

        /// <summary>
        /// 当<see cref="CollectionPanel"/>被选中时执行
        /// </summary>
        private void updateSelection(ValueChangedEvent<BeatmapCollection> v)
        {
            if (v.NewValue == null) return;

            //如果选择的收藏夹为正在播放的收藏夹，则更新isCurrent为true
            info.UpdateCollection(v.NewValue, v.NewValue == collectionHelper.CurrentCollection.Value);
        }

        private void updateSelectedPanel(ValueChangedEvent<CollectionPanel> v)
        {
            if (v.NewValue == null) return;

            selectedpanel?.Reset();
            selectedpanel = v.NewValue;
        }

        [Resolved]
        private BeatmapManager bm { get; set; } = null!;

        private void searchForCurrentSelection()
        {
            prevPanel?.Reset(true);

            foreach (var p in collectionsFillFlow)
            {
                if (p.Collection == collectionHelper.CurrentCollection.Value)
                    selectedpanel = prevPanel = p;
            }

            if (selectedpanel != null
                && collectionHelper.CurrentCollection.Value.BeatmapMD5Hashes.Count != 0)
                selectedpanel.State.Value = ActiveState.Active;
        }

        private void triggerRefresh(ValueChangedEvent<BeatmapCollection> v)
            => RefreshCollectionList();

        public void RefreshCollectionList()
        {
            if (collectionHelper == null) return;

            var oldCollection = collectionHelper.CurrentCollection.Value;

            //清空界面
            collectionsFillFlow.Clear();
            info.UpdateCollection(DrawableCollectionHelper.DEFAULT_COLLECTION, false);
            selectedpanel = null;

            selectedCollection.Value = DrawableCollectionHelper.DEFAULT_COLLECTION;

            //如果收藏夹被删除，则留null
            if (!collectionHelper.AvaliableCollections.Contains(oldCollection))
                oldCollection = null;

            //如果收藏夹为0，则淡出sollectionScroll
            //否则，添加CollectionPanel
            if (collectionHelper.AvaliableCollections.Count == 0)
            {
                collectionScroll.FadeOut(300);
            }
            else
            {
                collectionsFillFlow.AddRange(collectionHelper.AvaliableCollections.Select(c => new CollectionPanel(c, makeCurrentSelected)
                {
                    SelectedCollection = { BindTarget = selectedCollection },
                    SelectedPanel = { BindTarget = selectedPanel }
                }));
                collectionScroll.FadeIn(300);
            }

            //重新赋值
            collectionHelper.CurrentCollection.Value = selectedCollection.Value = oldCollection ?? DrawableCollectionHelper.DEFAULT_COLLECTION;

            //根据选中的收藏夹寻找对应的BeatmapPanel
            searchForCurrentSelection();
        }

        private bool requestedOnce;

        private void makeCurrentSelected()
        {
            collectionHelper.CurrentCollection.Value = selectedCollection.Value;

            if (!requestedOnce)
            {
                requestedOnce = true;

                mvisScreen?.RequestAudioControl(CollectionHelperProvider.ID, CollectionStrings.AudioControlRequest, null, null);
            }
        }

        protected override void Dispose(bool isDisposing)
        {
            //单线程下会有概率在这里报System.NullReferenceException
            if (collectionHelper != null)
                collectionHelper.CurrentCollection.ValueChanged -= triggerRefresh;

            base.Dispose(isDisposing);
        }
    }
}
