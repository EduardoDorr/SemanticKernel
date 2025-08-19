using System.ComponentModel;

using Microsoft.SemanticKernel;

namespace SemanticKernel;

public class LightPlugin
{
    private bool _lightState = false;

    [KernelFunction("get_light_state")]
    [Description("Gets the light current state")]
    public async Task<bool> GetLightStateAsync()
    {
        return _lightState;
    }

    [KernelFunction("change_state")]
    [Description("Changes the state of the light")]
    public async Task<bool> ChangeStateAsync(bool isOn)
    {
        _lightState = isOn;

        return _lightState;
    }
}