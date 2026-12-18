using System.Collections.Generic;
using osu.Framework.Input.Bindings;

namespace osu.Game.Rulesets.Hikariii.Features.Player.Input;

public interface IPluginKeybindContainer
{
    void SetBindings(IEnumerable<KeyBinding> keyBindings);
}
