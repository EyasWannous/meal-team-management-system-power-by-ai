using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace MEALTeam.KoboToolBoxClients.DTOs;

public class Prediction
{
    [JsonPropertyName("original_text")]
    public string OriginalText { get; set; }

    [JsonPropertyName("text")]
    public string Text { get; set; }

    [JsonPropertyName("predicted_label")]
    public string PredictedLabel { get; set; }

    [JsonPropertyName("confidence")]
    public double Confidence { get; set; }
}


public class PredictionResponse
{
    [JsonPropertyName("predictions")]
    public List<Prediction> Predictions { get; set; }
}