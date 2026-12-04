using System;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

public sealed class SandKingsApiClient
{
    private readonly string baseUrl;

    public SandKingsApiClient(string baseUrl)
    {
        if (string.IsNullOrWhiteSpace(baseUrl))
            throw new ArgumentException("API base URL is required.", nameof(baseUrl));
        this.baseUrl = baseUrl.TrimEnd('/');
    }

    public async Task<bool> CheckHealthAsync()
    {
        using var request = UnityWebRequest.Get(baseUrl + "/health");
        await request.SendWebRequest();
        return request.result == UnityWebRequest.Result.Success;
    }

    public async Task<PlayerProfileDto> CreatePlayerAsync(string displayName)
    {
        if (string.IsNullOrWhiteSpace(displayName))
            throw new ArgumentException("Display name is required.", nameof(displayName));

        var payload = JsonUtility.ToJson(new CreatePlayerRequest { displayName = displayName });
        using var request = new UnityWebRequest(baseUrl + "/api/players", "POST")
        {
            uploadHandler = new UploadHandlerRaw(Encoding.UTF8.GetBytes(payload)),
            downloadHandler = new DownloadHandlerBuffer()
        };
        request.SetRequestHeader("Content-Type", "application/json");

        await request.SendWebRequest();
        if (request.result != UnityWebRequest.Result.Success)
            throw new InvalidOperationException($"Create player failed: {request.responseCode} {request.error}");

        return JsonUtility.FromJson<PlayerProfileDto>(request.downloadHandler.text);
    }
}
