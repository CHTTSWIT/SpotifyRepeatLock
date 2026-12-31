using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace SpotifyRepeatLock.Services;

internal sealed class JsonNode
{
    public enum NodeKind
    {
        Null,
        Bool,
        Number,
        String,
        Array,
        Object
    }

    public NodeKind Kind;
    public bool BoolValue;
    public double NumberValue;
    public string StringValue = "";
    public List<JsonNode> Items = new();
    public List<KeyValuePair<string, JsonNode>> Members = new();

    public static JsonNode Null() => new() { Kind = NodeKind.Null };
    public static JsonNode Bool(bool value) => new() { Kind = NodeKind.Bool, BoolValue = value };
    public static JsonNode Str(string value) => new() { Kind = NodeKind.String, StringValue = value ?? "" };
    public static JsonNode Num(double value) => new() { Kind = NodeKind.Number, NumberValue = value };
    public static JsonNode Arr() => new() { Kind = NodeKind.Array };
    public static JsonNode Obj() => new() { Kind = NodeKind.Object };

    public JsonNode Add(string name, JsonNode value)
    {
        Members.Add(new KeyValuePair<string, JsonNode>(name, value));
        return this;
    }

    public JsonNode Add(string name, string value) => Add(name, Str(value));
    public JsonNode Add(string name, bool value) => Add(name, Bool(value));
    public JsonNode Add(string name, double value) => Add(name, Num(value));

    public bool TryGet(string name, out JsonNode value) => TryGet(name, StringComparison.Ordinal, out value);

    public bool TryGet(string name, StringComparison comparison, out JsonNode value)
    {
        if (Kind == NodeKind.Object)
        {
            foreach (var pair in Members)
            {
                if (string.Equals(pair.Key, name, comparison))
                {
                    value = pair.Value;
                    return true;
                }
            }
        }
        value = null;
        return false;
    }
}

internal static class JsonCodec
{
    public static JsonNode Parse(string text)
    {
        if (text == null) throw new FormatException("JSON text is null.");
        int index = 0;
        var node = ParseValue(text, ref index);
        SkipWhitespace(text, ref index);
        if (index != text.Length) throw new FormatException("Unexpected trailing JSON content.");
        return node;
    }

    private static void SkipWhitespace(string text, ref int index)
    {
        while (index < text.Length)
        {
            char c = text[index];
            if (c == ' ' || c == '\t' || c == '\r' || c == '\n') index++;
            else break;
        }
    }

    private static JsonNode ParseValue(string text, ref int index)
    {
        SkipWhitespace(text, ref index);
        if (index >= text.Length) throw new FormatException("Unexpected end of JSON.");
        char c = text[index];
        if (c == '{') return ParseObject(text, ref index);
        if (c == '[') return ParseArray(text, ref index);
        if (c == '"') return JsonNode.Str(ParseString(text, ref index));
        if (LooksLike(text, index, "true"))
        {
            index += 4;
            return JsonNode.Bool(true);
        }
        if (LooksLike(text, index, "false"))
        {
            index += 5;
            return JsonNode.Bool(false);
        }
        if (LooksLike(text, index, "null"))
        {
            index += 4;
            return JsonNode.Null();
        }
        return ParseNumber(text, ref index);
    }

    private static bool LooksLike(string text, int index, string token)
    {
        if (index + token.Length > text.Length) return false;
        return string.CompareOrdinal(text, index, token, 0, token.Length) == 0;
    }

    private static JsonNode ParseObject(string text, ref int index)
    {
        var node = JsonNode.Obj();
        index++;
        SkipWhitespace(text, ref index);
        if (index < text.Length && text[index] == '}')
        {
            index++;
            return node;
        }
        while (true)
        {
            SkipWhitespace(text, ref index);
            if (index >= text.Length || text[index] != '"') throw new FormatException("Expected property name.");
            string name = ParseString(text, ref index);
            SkipWhitespace(text, ref index);
            if (index >= text.Length || text[index] != ':') throw new FormatException("Expected ':' after property name.");
            index++;
            var value = ParseValue(text, ref index);
            node.Members.Add(new KeyValuePair<string, JsonNode>(name, value));
            SkipWhitespace(text, ref index);
            if (index >= text.Length) throw new FormatException("Unterminated JSON object.");
            if (text[index] == ',')
            {
                index++;
                continue;
            }
            if (text[index] == '}')
            {
                index++;
                return node;
            }
            throw new FormatException("Invalid JSON object separator.");
        }
    }

    private static JsonNode ParseArray(string text, ref int index)
    {
        var node = JsonNode.Arr();
        index++;
        SkipWhitespace(text, ref index);
        if (index < text.Length && text[index] == ']')
        {
            index++;
            return node;
        }
        while (true)
        {
            node.Items.Add(ParseValue(text, ref index));
            SkipWhitespace(text, ref index);
            if (index >= text.Length) throw new FormatException("Unterminated JSON array.");
            if (text[index] == ',')
            {
                index++;
                continue;
            }
            if (text[index] == ']')
            {
                index++;
                return node;
            }
            throw new FormatException("Invalid JSON array separator.");
        }
    }

    private static string ParseString(string text, ref int index)
    {
        var sb = new StringBuilder();
        index++;
        while (index < text.Length)
        {
            char c = text[index++];
            if (c == '"') return sb.ToString();
            if (c == '\\')
            {
                if (index >= text.Length) throw new FormatException("Unterminated escape sequence.");
                char esc = text[index++];
                switch (esc)
                {
                    case '"': sb.Append('"'); break;
                    case '\\': sb.Append('\\'); break;
                    case '/': sb.Append('/'); break;
                    case 'b': sb.Append('\b'); break;
                    case 'f': sb.Append('\f'); break;
                    case 'n': sb.Append('\n'); break;
                    case 'r': sb.Append('\r'); break;
                    case 't': sb.Append('\t'); break;
                    case 'u':
                        if (index + 4 > text.Length) throw new FormatException("Invalid unicode escape.");
                        string hex = text.Substring(index, 4);
                        if (!ushort.TryParse(hex, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out ushort code)) throw new FormatException("Invalid unicode escape.");
                        sb.Append((char)code);
                        index += 4;
                        break;
                    default:
                        throw new FormatException("Invalid escape character.");
                }
            }
            else if (c < 0x20)
            {
                throw new FormatException("Unescaped control character in string.");
            }
            else
            {
                sb.Append(c);
            }
        }
        throw new FormatException("Unterminated JSON string.");
    }

    private static JsonNode ParseNumber(string text, ref int index)
    {
        int start = index;
        while (index < text.Length)
        {
            char c = text[index];
            if ((c >= '0' && c <= '9') || c == '-' || c == '+' || c == '.' || c == 'e' || c == 'E') index++;
            else break;
        }
        if (index == start) throw new FormatException("Invalid JSON value.");
        string token = text.Substring(start, index - start);
        if (!double.TryParse(token, NumberStyles.Float, CultureInfo.InvariantCulture, out double value)) throw new FormatException("Invalid JSON number.");
        return JsonNode.Num(value);
    }

    public static string Write(JsonNode node, bool indented)
    {
        var sb = new StringBuilder();
        WriteValue(sb, node, indented, 0);
        return sb.ToString();
    }

    private static void WriteNewLine(StringBuilder sb, bool indented, int depth)
    {
        if (!indented) return;
        sb.Append("\r\n");
        sb.Append(' ', depth * 2);
    }

    private static void WriteValue(StringBuilder sb, JsonNode node, bool indented, int depth)
    {
        switch (node.Kind)
        {
            case JsonNode.NodeKind.Null:
                sb.Append("null");
                break;
            case JsonNode.NodeKind.Bool:
                sb.Append(node.BoolValue ? "true" : "false");
                break;
            case JsonNode.NodeKind.Number:
                if (double.IsNaN(node.NumberValue) || double.IsInfinity(node.NumberValue)) sb.Append("null");
                else sb.Append(node.NumberValue.ToString("R", CultureInfo.InvariantCulture));
                break;
            case JsonNode.NodeKind.String:
                WriteEscapedString(sb, node.StringValue);
                break;
            case JsonNode.NodeKind.Array:
                if (node.Items.Count == 0)
                {
                    sb.Append("[]");
                    break;
                }
                sb.Append('[');
                for (int i = 0; i < node.Items.Count; i++)
                {
                    if (i > 0) sb.Append(',');
                    WriteNewLine(sb, indented, depth + 1);
                    WriteValue(sb, node.Items[i], indented, depth + 1);
                }
                WriteNewLine(sb, indented, depth);
                sb.Append(']');
                break;
            case JsonNode.NodeKind.Object:
                if (node.Members.Count == 0)
                {
                    sb.Append("{}");
                    break;
                }
                sb.Append('{');
                for (int i = 0; i < node.Members.Count; i++)
                {
                    if (i > 0) sb.Append(',');
                    WriteNewLine(sb, indented, depth + 1);
                    WriteEscapedString(sb, node.Members[i].Key);
                    sb.Append(indented ? ": " : ":");
                    WriteValue(sb, node.Members[i].Value, indented, depth + 1);
                }
                WriteNewLine(sb, indented, depth);
                sb.Append('}');
                break;
        }
    }

    private static void WriteEscapedString(StringBuilder sb, string value)
    {
        sb.Append('"');
        foreach (char c in value ?? "")
        {
            switch (c)
            {
                case '"': sb.Append("\\\""); break;
                case '\\': sb.Append("\\\\"); break;
                case '\b': sb.Append("\\b"); break;
                case '\f': sb.Append("\\f"); break;
                case '\n': sb.Append("\\n"); break;
                case '\r': sb.Append("\\r"); break;
                case '\t': sb.Append("\\t"); break;
                default:
                    if (c < 0x20) sb.Append("\\u").Append(((int)c).ToString("x4", CultureInfo.InvariantCulture));
                    else sb.Append(c);
                    break;
            }
        }
        sb.Append('"');
    }
}
