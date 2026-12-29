using System.Text.Json;
using System.Text.Json.Serialization;

namespace MendChem.Data.Json;

public sealed class JsonElementSource
{
    private readonly string _path;
    private readonly JsonSerializerOptions _options;

    public JsonElementSource(string path = "data/elements.json")
    {
        if (string.IsNullOrWhiteSpace(path))
            throw new ArgumentException("Path cannot be null or empty.", nameof(path));

        _path = path;
        _options = new JsonSerializerOptions
        {
            Converters = { new JsonStringEnumConverter() },
            PropertyNameCaseInsensitive = true,
            ReadCommentHandling = JsonCommentHandling.Skip,
            AllowTrailingCommas = true
        };
    }

    public IReadOnlyList<ElementDto> LoadElements()
    {
        if (!File.Exists(_path))
            throw new FileNotFoundException($"JSON file not found: {_path}", _path);

        var json = File.ReadAllText(_path);
        var elements = JsonSerializer.Deserialize<List<ElementDto>>(json, _options);

        if (elements is null)
            throw new InvalidOperationException("Failed to deserialize elements from JSON.");

        return elements;
    }
}