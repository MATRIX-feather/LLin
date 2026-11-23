using System;
using System.Collections.Generic;
using System.Linq;
using osu.Framework.Allocation;
using osu.Framework.Extensions.Color4Extensions;
using osu.Framework.Graphics;
using osu.Framework.Input.Events;
using osu.Framework.Localisation;
using osu.Game.Rulesets.Hikariii.Localisation.LLin;
using osuTK.Graphics;
using Box = osu.Framework.Graphics.Shapes.Box;

namespace osu.Game.Rulesets.Hikariii.Features.Player.Graphics;

public partial class MultiBusyIndicator : BusyIndicator
{
    private readonly List<(string id, LocalisableString component, LocalisableString description)> busyMap = new();
    private string? currentId = "";
    private Box hoverBox;

    [BackgroundDependencyLoader]
    private void load()
    {
        AddInternal(hoverBox = new Box
        {
            RelativeSizeAxes = Axes.Both,
            Depth = -1,
            Colour = Color4.White.Opacity(0.1f),
            Alpha = 0
        });
    }

    public bool ContainsBusy(string id)
    {
        return busyMap.Any(x => x.id == id);
    }

    public void PutBusy(string id, LocalisableString component, LocalisableString description)
    {
        if (string.IsNullOrEmpty(id))
            throw new ArgumentException("Illegal argument: Null or empty ID for MultiBusyIndicator#PutBusy");

        if (ContainsBusy(id))
            throw new ArgumentException($"Illegal argument: MultiBusy already contains such id '{id}'");

        busyMap.Add((id, component, description));

        if (busyMap.Count > 1)
        {
            this.UpdateTextMany(busyMap.Count);
            currentId = "";
        }
        else
        {
            currentId = id;
            this.UpdateText(component, description);
        }
    }

    /// <returns>Remaining "busy" count added to this indicator</returns>
    public int RemoveBusy(string id)
    {
        busyMap.Where(x => x.id == id).ToList().ForEach(x => busyMap.Remove(x));

        if (busyMap.Count == 1)
        {
            var kvp = busyMap.First();
            currentId = kvp.id;
            this.UpdateText(kvp.component, kvp.description);
        }
        else
        {
            UpdateTextMany(busyMap.Count);
        }

        return busyMap.Count;
    }

    public void NextLoading()
    {
        if (busyMap.Count == 0) return;

        int index = busyMap.FindIndex(x => x.id == currentId);
        int targetIndex = index + 1;

        Logging.Log($"Index is {index} for id {currentId} -> target is {targetIndex}/{busyMap.Count}");

        if (targetIndex >= busyMap.Count)
        {
            currentId = "";
            this.UpdateTextMany(busyMap.Count);
            return;
        }

        var pair = busyMap[targetIndex];
        currentId = pair.id;
        this.UpdateText(pair.component, pair.description);
    }

    protected override bool OnHover(HoverEvent e)
    {
        hoverBox.FadeIn(300, Easing.OutQuint);
        return base.OnHover(e);
    }

    protected override void OnHoverLost(HoverLostEvent e)
    {
        hoverBox.FadeOut(300, Easing.OutQuint);
        base.OnHoverLost(e);
    }

    protected override bool OnMouseDown(MouseDownEvent e)
    {
        this.ScaleTo(0.8f, 3000, Easing.OutQuint);
        return base.OnMouseDown(e);
    }

    protected override void OnMouseUp(MouseUpEvent e)
    {
        this.ScaleTo(1, 1000, Easing.OutElastic);
        base.OnMouseUp(e);
    }

    protected override bool OnClick(ClickEvent e)
    {
        this.NextLoading();
        return base.OnClick(e);
    }

    protected void UpdateTextMany(int count)
    {
        this.ComponentName.Text = LLinBaseStrings.ComponentLoadingMany(count);
        this.ContentDescription.Text = "";
    }
}
