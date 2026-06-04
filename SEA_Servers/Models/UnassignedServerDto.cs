using System.Text.Json.Serialization;

public class UnassignedServerDto
{
    [JsonPropertyName("Id")]
    public int Id { get; set; }

    [JsonPropertyName("SEA_IP")]
    public string SEA_IP { get; set; } = "";

    [JsonPropertyName("SEA_APPLICATIONS")]
    public string SEA_APPLICATIONS { get; set; } = "";

    [JsonPropertyName("SEA_USERS")]
    public string SEA_USERS { get; set; } = "";

    [JsonPropertyName("SEA_APPDB")]
    public string SEA_APPDB { get; set; } = "";

    [JsonPropertyName("SEA_COMMENT")]
    public string SEA_COMMENT { get; set; } = "";

    [JsonPropertyName("SEA_Delegate_Email")]
    public string SEA_Delegate_Email { get; set; } = "";

    [JsonPropertyName("ServerType")]
    public string ServerType { get; set; } = "";

    [JsonPropertyName("CreatedDate")]
    public string CreatedDate { get; set; } = "";

    [JsonPropertyName("ModifiedDate")]
    public string ModifiedDate { get; set; } = "";

    [JsonPropertyName("ConfirmDismantled")]
    public bool ConfirmDismantled { get; set; }

    [JsonPropertyName("ConfirmInactive")]
    public bool ConfirmInactive { get; set; }
}