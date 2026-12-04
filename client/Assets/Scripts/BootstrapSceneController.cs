using UnityEngine;
using UnityEngine.UI;

public sealed class BootstrapSceneController : MonoBehaviour
{
    [SerializeField] private SandKingsApiConfig apiConfig;
    [SerializeField] private Text statusText;
    [SerializeField] private InputField playerNameInput;
    [SerializeField] private Text resultText;

    private SandKingsApiClient api;

    private async void Start()
    {
        if (apiConfig == null)
        {
            if (statusText != null)
                statusText.text = "لم تُعيّن إعدادات API";
            return;
        }

        api = new SandKingsApiClient(apiConfig.ApiBaseUrl);

        var healthy = await api.CheckHealthAsync();
        if (statusText != null)
            statusText.text = healthy ? "الخادم متصل" : "الخادم غير متصل";
    }

    public async void OnCreatePlayerPressed()
    {
        if (api == null || playerNameInput == null)
            return;

        try
        {
            var player = await api.CreatePlayerAsync(playerNameInput.text);
            if (resultText != null)
                resultText.text = "تم إنشاء اللاعب: " + player.displayName;
        }
        catch (System.Exception exception)
        {
            if (resultText != null)
                resultText.text = exception.Message;
        }
    }
}
