using System.Threading.Tasks;
using UnityEngine;

public sealed class GameBootstrap : MonoBehaviour
{
    [SerializeField] private SandKingsApiConfig apiConfig;

    private async void Start()
    {
        if (apiConfig == null)
        {
            Debug.LogError("SandKingsApiConfig is not assigned.");
            return;
        }

        var client = new SandKingsApiClient(apiConfig.ApiBaseUrl);
        var healthy = await client.CheckHealthAsync();
        Debug.Log(healthy ? "Sand Kings API: Healthy" : "Sand Kings API: Unhealthy");
    }
}
