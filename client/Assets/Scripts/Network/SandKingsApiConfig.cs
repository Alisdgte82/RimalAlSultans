using UnityEngine;

[CreateAssetMenu(menuName = "Sand Kings/API Config", fileName = "SandKingsApiConfig")]
public sealed class SandKingsApiConfig : ScriptableObject
{
    [SerializeField] private string apiBaseUrl = "https://api.example.invalid";

    public string ApiBaseUrl => apiBaseUrl.TrimEnd('/');
}
