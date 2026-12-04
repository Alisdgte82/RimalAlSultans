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
        api = new SandKingsApiClient(apiConfig != null
            ? apiConfig.ApiBaseUrl
            : "https://api.example.invalid");

        var healthy = await api.CheckHealthAsync();
        statusText.text = healthy ? "الخادم متصل" : "الخادم غير متصل";
    }

    public async void OnCreatePlayerPressed()
    {
        if (api == null)
            return;

        try
        {
            var player = await api.CreatePlayerAsync(playerNameInput.text);
            resultText.text = "تم إنشاء اللاعب: " + player.displayName;
        }
        catch (System.Exception exception)
        {
            resultText.text = exception.Message;
        }
    }
}
