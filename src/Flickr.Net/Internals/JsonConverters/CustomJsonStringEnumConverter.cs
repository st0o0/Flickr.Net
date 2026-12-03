using System.Collections.Frozen;
using System.Reflection;
using System.Runtime.Serialization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Flickr.Net.Internals.JsonConverters;
/// <summary>Enum converter that respects <see cref="System.Runtime.Serialization.EnumMemberAttribute"/> values.</summary>
public class CustomJsonStringEnumConverter(JsonNamingPolicy? namingPolicy = null, bool allowIntegerValues = true) : JsonConverterFactory
{
    private readonly JsonNamingPolicy? _namingPolicy = namingPolicy;
    private readonly bool _allowIntegerValues = allowIntegerValues;
    private readonly JsonStringEnumConverter _baseConverter = new(namingPolicy, allowIntegerValues);
    /// <summary>Gets the singleton instance.</summary>
    public static CustomJsonStringEnumConverter Instance { get; } = new();
    public override bool CanConvert(Type typeToConvert)
        => _baseConverter.CanConvert(typeToConvert);
    public override JsonConverter CreateConverter(Type typeToConvert, JsonSerializerOptions options)
    {
        var dictionary = typeToConvert
                    .GetFields(BindingFlags.Public | BindingFlags.Static)
                    .Select(x => (attr: x.GetCustomAttribute<EnumMemberAttribute>(), field: x))
                    .Where(x => x.attr != null && !string.IsNullOrEmpty(x.attr!.Value))
                    .Select(x => (x.field.Name, Value: x.attr!.Value!))
                    .ToDictionary(p => p.Name, p => p.Value);

        if (dictionary.Count > 0)
        {
            return new JsonStringEnumConverter(new DictionaryLookupNamingPolicy(dictionary.ToFrozenDictionary(), _namingPolicy), _allowIntegerValues).CreateConverter(typeToConvert, options);
        }

        return _baseConverter.CreateConverter(typeToConvert, options);
    }
}
internal class JsonNamingPolicyDecorator(JsonNamingPolicy? underlyingNamingPolicy) : JsonNamingPolicy
{
    private readonly JsonNamingPolicy? _underlyingNamingPolicy = underlyingNamingPolicy;
    public override string ConvertName(string name) => _underlyingNamingPolicy == null ? name : _underlyingNamingPolicy.ConvertName(name);
}

internal class DictionaryLookupNamingPolicy(FrozenDictionary<string, string> dictionary, JsonNamingPolicy? underlyingNamingPolicy) : JsonNamingPolicyDecorator(underlyingNamingPolicy)
{
    private readonly FrozenDictionary<string, string> _dictionary = dictionary ?? throw new ArgumentNullException();

    public override string ConvertName(string name) => _dictionary.TryGetValue(name, out var value) ? value : base.ConvertName(name);
}
