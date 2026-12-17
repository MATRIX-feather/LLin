using System;
using System.Threading;
using osu.Framework.Bindables;
using osu.Framework.Graphics.Audio;
using osu.Framework.Graphics.Sprites;
using osu.Framework.Localisation;
using osu.Framework.Timing;
using osu.Game.Beatmaps;
using osu.Game.Rulesets.Hikariii.Features.Player.Interfaces.Plugins;
using osu.Game.Rulesets.Hikariii.Features.Player.Misc;
using osu.Game.Rulesets.Hikariii.Features.Player.Plugins;
using osu.Game.Rulesets.Hikariii.Features.Player.Plugins.v2.Plugins;

namespace osu.Game.Rulesets.Hikariii.Features.Player.Interfaces
{
    /// <summary>
    /// LLin播放器通用接口
    /// </summary>
    /// <remarks>实现与插件相关的接口时最好验证传入的插件是否合法（如：插件是否在MvisPluginmanager.GetAllPlugins(false)给出的列表中）</remarks>
    public interface IImplementLLin
    {
        #region 音频、音频控制

        /// <summary>
        /// 当前播放的曲目
        /// </summary>
        public DrawableTrack CurrentTrack { get; }

        /// <summary>
        /// 切换暂停时调用。<br/><br/>
        /// 传递: 当前音乐是否暂停<br/>
        /// true: 暂停<br/>
        /// false: 播放<br/>
        /// </summary>
        public Action<bool>? OnTrackRunningToggle { get; set; }

        /// <summary>
        /// 播放器屏幕退出时调用
        /// </summary>
        public Action? Exiting { get; set; }

        /// <summary>
        /// 播放器屏幕进入后台时调用
        /// </summary>
        public Action? Suspending { get; set; }

        /// <summary>
        /// 播放器屏幕进入前台时调用
        /// </summary>
        public Action? Resuming { get; set; }

        /// <summary>
        /// 进入空闲状态(长时间没有输入)时调用
        /// </summary>
        public Action? OnIdle { get; set; }

        /// <summary>
        /// 从空闲状态退出时调用
        /// </summary>
        public Action? OnActive { get; set; }

        /// <summary>
        /// 拖动歌曲进度条时调用<br/><br/>
        /// 传递: 拖动的目标时间
        /// </summary>
        public Action<double>? OnSeek { get; set; }

        /// <summary>
        /// 调整歌曲进度
        /// </summary>
        /// <param name="position">目标进度（毫秒）</param>
        /// <returns>操作是否被允许</returns>
        public bool SeekTo(double position);

        public void Next();

        public void Previous();

        public void Play();

        public void Pause();

        #endregion

        #region 其他API

        //public Container RequestContainer();

        /// <summary>
        /// 订阅谱面变更事件
        /// </summary>
        /// <param name="action">要调用的Action</param>
        /// <param name="sender">订阅方</param>
        /// <param name="runOnce">是否立即执行一次</param>
        public void OnBeatmapChanged(Action<WorkingBeatmap> action, object sender, bool runOnce = false);

        /// <summary>
        /// 注册插件KeyBind
        /// </summary>
        /// <param name="plugin">发起插件</param>
        /// <param name="keybind">目标KeyBind</param>
        public void RegisterPluginKeybind(DrawableHikariiiPlugin plugin, PluginKeybind keybind);

        /// <summary>
        /// 撤销一个插件的KeyBind绑定
        /// </summary>
        /// <param name="plugin">发起插件</param>
        /// <param name="keybind">目标KeyBind, 如果是null则撤销该插件的所有按键绑定</param>
        public void UnRegisterPluginKeybind(DrawableHikariiiPlugin plugin, PluginKeybind? keybind = null);

        /// <summary>
        /// 获取当前播放器信息
        /// </summary>
        /// <returns>播放器信息</returns>
        public PlayerInfo GetInfo();

        #endregion

        public int SessionMagicCode { get; }

        /// <summary>
        /// 播放器是否处于界面隐藏状态
        /// </summary>
        public bool IsIdle { get; }

        #region 音频插件控制

        public DecouplingFramedClock AudioClock { get; }

        /// <summary>
        /// 请求接手音频控制
        /// </summary>
        /// <param name="name">要使用的插件</param>
        /// <param name="message">要显示的消息</param>
        /// <param name="onDeny">请求拒绝时的动作</param>
        /// <param name="onAllow">请求接受时的动作</param>
        public void RequestAudioControl(string name, LocalisableString message, Action? onDeny, Action? onAllow);

        /// <summary>
        /// 释放音频控制插件
        /// </summary>
        /// <param name="name">要释放的插件</param>
        public void ReleaseAudioControlFrom(string name);

        #endregion

        /// <summary>
        /// 底栏高度，可用于避免插件内容与当前底栏插件冲突
        /// </summary>
        public IBindable<float> BottomSafeAreaPadding { get; }

        public void AddBottomSafeArea(DrawableHikariiiPlugin plugin, float amount);

        public void RemoveBottomSafeArea(DrawableHikariiiPlugin plugin);

        /// <summary>
        /// 当前谱面
        /// </summary>
        public Bindable<WorkingBeatmap> Beatmap { get; }

        #region 播放器背景控制

        /// <summary>
        /// 请求背景黑屏
        /// </summary>
        /// <param name="sender">请求发起方</param>
        /// <returns>请求是否被接受</returns>
        public bool RequestBlackBackground(DrawableHikariiiPlugin sender);

        /// <summary>
        /// 请求去除背景黑屏
        /// </summary>
        /// <param name="sender">请求发起方</param>
        /// <returns>请求是否被接受</returns>
        public bool RequestNonBlackBackground(DrawableHikariiiPlugin sender);

        /// <summary>
        /// 请求去除背景动画
        /// </summary>
        /// <param name="sender">请求发起方</param>
        /// <returns>请求是否被接受</returns>
        public bool RequestCleanBackground(DrawableHikariiiPlugin sender);

        /// <summary>
        /// 请求恢复背景动画
        /// </summary>
        /// <param name="sender">请求发起方</param>
        /// <returns>请求是否被接受</returns>
        public bool RequestNonCleanBackground(DrawableHikariiiPlugin sender);

        #endregion

        #region 对话框

        /// <summary>
        /// 向用户推送对话框
        /// </summary>
        /// <param name="sender">对话框发起方</param>
        /// <param name="icon">对话框图标</param>
        /// <param name="title">要显示的对话框标题</param>
        /// <param name="text">要显示的对话框文本</param>
        /// <param name="options">对话框的选项</param>
        /// <remarks>实现时最好在title前加上"来自插件xxx"这类的字样</remarks>
        /// <remarks>如果发起方不合法(如：不在MvisPluginmanager.GetAllPlugins(false)给出的列表中)，则抛出InvaildOperationException</remarks>
        /// <exception cref="InvalidOperationException">插件不合法</exception>
        public void PushDialog(LLinPlugin sender, IconUsage icon, LocalisableString title, LocalisableString text, DialogOption[] options);

        #endregion

        #region 通知

        /// <summary>
        /// 发送一条通知
        /// </summary>
        /// <param name="sender">通知发送方</param>
        /// <param name="icon">通知图标</param>
        /// <param name="message">要显示的消息内容</param>
        /// <exception cref="InvalidOperationException">插件不合法</exception>
        public void PostNotification(LLinPlugin sender, IconUsage icon, LocalisableString message);

        /// <summary>
        /// 发送一条进度通知
        /// </summary>
        /// <param name="sender">通知发送方</param>
        /// <param name="icon">通知图标</param>
        /// <param name="message">要显示的消息内容</param>
        /// <param name="completionMessage">完成时显示的内容</param>
        /// <returns>id: 通知Id, cancellationToken用于取消进度/任务的<see cref="CancellationToken"/>></returns>
        /// <remarks>实现IImplementLLin的对象可以不具备设置通知图标的功能</remarks>
        /// <exception cref="InvalidOperationException">插件不合法</exception>
        public (uint id, CancellationToken cancellationToken) PostProgressNotification(LLinPlugin sender, IconUsage icon, LocalisableString message, LocalisableString completionMessage);

        /// <summary>
        /// 更新一条进度通知
        /// </summary>
        /// <param name="sender">更新请求发起方</param>
        /// <param name="targetID">通知ID</param>
        /// <param name="progress">新的进度，在0~1(0%~100%)之间</param>
        /// <returns>更新是否成功</returns>
        /// <exception cref="InvalidOperationException">插件不合法</exception>
        public bool UpdateProgressNotification(LLinPlugin sender, uint targetID, float progress);

        /// <summary>
        /// 更新一条进度通知
        /// </summary>
        /// <param name="sender">更新请求发起方</param>
        /// <param name="targetID">通知ID</param>
        /// <param name="state">新的状态</param>
        /// <returns>更新是否成功</returns>
        /// <exception cref="InvalidOperationException">插件不合法</exception>
        public bool UpdateProgressNotification(LLinPlugin sender, uint targetID, ProgressState state);

        #endregion

        /// <summary>
        /// Request the player to display a "Now Loading" indicator
        /// </summary>
        /// <param name="drawableHikariiiPlugin">The request source</param>\
        /// <returns>FALSE if the player already knows that this plugin is busy, otherwise TRUE</returns>
        void ShowBusy(DrawableHikariiiPlugin drawableHikariiiPlugin, string componentID, LocalisableString description);

        /// <summary>
        /// Tell the player that the given source is no longer busy
        /// </summary>
        /// <param name="drawableHikariiiPlugin">The request source</param>
        /// <returns>FALSE if the player already knows that this plugin is **NOT** busy, otherwise TRUE</returns>
        void HideBusy(DrawableHikariiiPlugin drawableHikariiiPlugin, string componentID);
    }
}
