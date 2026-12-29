using System.Text.Json;

namespace F1Predict.Api.Authentication;

public static class JsonElementExtensions
{
    /// <summary>
    /// Значение JSON как строка (числа и булевы значения в исходном виде)
    /// </summary>
    public static string AsString(this JsonElement element) => element.ValueKind switch
    {
        JsonValueKind.String => element.GetString() ?? "",
        JsonValueKind.Number or JsonValueKind.True or JsonValueKind.False => element.GetRawText(),
        _ => ""
    };
}