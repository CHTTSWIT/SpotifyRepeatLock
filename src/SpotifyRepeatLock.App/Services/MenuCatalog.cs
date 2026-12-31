using System.Security.Cryptography;
using System.Text;
using System.Windows.Media;

namespace SpotifyRepeatLock.Services;

public sealed record MenuSlot(string Key, string UiKey, string DefaultIcon, string Szh, string Tzh, string En);

public sealed record SpotifyIconOption(string Name, string LabelKey, string PathData);

public static class MenuCatalog
{
    public static readonly MenuSlot[] Slots =
    {
        new("controlTitle", "features.custom.row.title", "locked", "播放方式锁定", "播放方式鎖定", "Playback mode lock"),
        new("controlOne", "features.custom.row.one", "repeat-once", "单曲循环", "單曲循環", "Repeat one"),
        new("controlContext", "features.custom.row.context", "repeat", "列表重复播放", "列表重複播放", "Repeat list"),
        new("nativeTitle", "features.custom.row.title", "locked", "播放方式锁定", "播放方式鎖定", "Playback mode lock"),
        new("nativeOne", "features.custom.row.one", "repeat-once", "单曲循环", "單曲循環", "Repeat one"),
        new("nativeContext", "features.custom.row.context", "repeat", "列表重复播放", "列表重複播放", "Repeat list")
    };

    public static readonly SpotifyIconOption[] Icons =
    {
        new("repeat", "icon.repeat", "M5.5 5H10v1.5l3.5-2-3.5-2V4H5.5C3 4 1 6 1 8.5c0 .6.1 1.2.4 1.8l.9-.5C2.1 9.4 2 9 2 8.5 2 6.6 3.6 5 5.5 5zm9.1 1.7l-.9.5c.2.4.3.8.3 1.3 0 1.9-1.6 3.5-3.5 3.5H6v-1.5l-3.5 2 3.5 2V13h4.5C13 13 15 11 15 8.5c0-.6-.1-1.2-.4-1.8z"),
        new("repeat-once", "icon.repeatOnce", "M5 5v-.5V4c-2.2.3-4 2.2-4 4.5 0 .6.1 1.2.4 1.8l.9-.5C2.1 9.4 2 9 2 8.5 2 6.7 3.3 5.3 5 5zM10.5 12H6v-1.5l-3.5 2 3.5 2V13h4.5c1.9 0 3.5-1.2 4.2-2.8-.5.3-1 .5-1.5.6-.7.7-1.6 1.2-2.7 1.2zM11.5 0C9 0 7 2 7 4.5S9 9 11.5 9 16 7 16 4.5 14 0 11.5 0zm.9 7h-1.3V3.6H10v-1h.1c.2 0 .3 0 .4-.1.1 0 .3-.1.4-.2.1-.1.2-.2.2-.3.1-.1.1-.2.1-.3v-.1h1.1V7z"),
        new("locked", "icon.locked", "M13 6h-1V4.5a4 4 0 00-8 0V6H3a1 1 0 00-1 1v7a1 1 0 001 1h10a1 1 0 001-1V7a1 1 0 00-1-1zM5 4.5c0-1.654 1.346-3 3-3s3 1.346 3 3V6H5V4.5zm8 9.5H3V7h10v7z"),
        new("shuffle", "icon.shuffle", "M4.5 6.8l.7-.8C4.1 4.7 2.5 4 .9 4v1c1.3 0 2.6.6 3.5 1.6l.1.2zm7.5 4.7c-1.2 0-2.3-.5-3.2-1.3l-.6.8c1 1 2.4 1.5 3.8 1.5V14l3.5-2-3.5-2v1.5zm0-6V7l3.5-2L12 3v1.5c-1.6 0-3.2.7-4.2 2l-3.4 3.9c-.9 1-2.2 1.6-3.5 1.6v1c1.6 0 3.2-.7 4.2-2l3.4-3.9c.9-1 2.2-1.6 3.5-1.6z"),
        new("play", "icon.play", "M4.018 14L14.41 8 4.018 2z"),
        new("pause", "icon.pause", "M3 2h3v12H3zM10 2h3v12h-3z"),
        new("skip-forward", "icon.skipForward", "M11 3v4.119L3 2.5v11l8-4.619V13h2V3z"),
        new("skip-back", "icon.skipBack", "M13 2.5L5 7.119V3H3v10h2V8.881l8 4.619z"),
        new("heart", "icon.heart", "M13.764 2.727a4.057 4.057 0 00-5.488-.253.558.558 0 01-.31.112.531.531 0 01-.311-.112 4.054 4.054 0 00-5.487.253A4.05 4.05 0 00.974 5.61c0 1.089.424 2.113 1.168 2.855l4.462 5.223a1.791 1.791 0 002.726 0l4.435-5.195A4.052 4.052 0 0014.96 5.61a4.057 4.057 0 00-1.196-2.883zm-.722 5.098L8.58 13.048c-.307.36-.921.36-1.228 0L2.864 7.797a3.072 3.072 0 01-.905-2.187c0-.826.321-1.603.905-2.187a3.091 3.091 0 012.191-.913 3.05 3.05 0 011.957.709c.041.036.408.351.954.351.531 0 .906-.31.94-.34a3.075 3.075 0 014.161.192 3.1 3.1 0 01-.025 4.403z"),
        new("heart-active", "icon.heartActive", "M13.797 2.727a4.057 4.057 0 00-5.488-.253.558.558 0 01-.31.112.531.531 0 01-.311-.112 4.054 4.054 0 00-5.487.253c-.77.77-1.194 1.794-1.194 2.883s.424 2.113 1.168 2.855l4.462 5.223a1.791 1.791 0 002.726 0l4.435-5.195a4.052 4.052 0 001.195-2.883 4.057 4.057 0 00-1.196-2.883z"),
        new("queue", "icon.queue", "M15 15H1v-1.5h14V15zm0-4.5H1V9h14v1.5zm-14-7A2.5 2.5 0 013.5 1h9a2.5 2.5 0 010 5h-9A2.5 2.5 0 011 3.5zm2.5-1a1 1 0 000 2h9a1 1 0 100-2h-9z"),
        new("lyrics", "icon.lyrics", "M8.5 1A4.505 4.505 0 004 5.5c0 .731.191 1.411.502 2.022L1.99 13.163a1.307 1.307 0 00.541 1.666l.605.349a1.307 1.307 0 001.649-.283L9.009 9.95C11.248 9.692 13 7.807 13 5.5 13 3.019 10.981 1 8.5 1zM4.023 14.245a.307.307 0 01-.388.066l-.605-.349a.309.309 0 01-.128-.393l2.26-5.078A4.476 4.476 0 007.715 9.92l-3.692 4.325zM8.5 9C6.57 9 5 7.43 5 5.5S6.57 2 8.5 2 12 3.57 12 5.5 10.429 9 8.5 9z"),
        new("search", "icon.search", "M11.618 11.532A5.589 5.589 0 0013.22 7.61a5.61 5.61 0 10-5.61 5.61 5.58 5.58 0 003.246-1.04l2.912 3.409.76-.649-2.91-3.408zm-4.008.688C5.068 12.22 3 10.152 3 7.61S5.068 3 7.61 3s4.61 2.068 4.61 4.61-2.068 4.61-4.61 4.61z"),
        new("library", "icon.library", "M8.375 1.098a.75.75 0 01.75 0l5.5 3.175a.75.75 0 01.375.65V15.25a.75.75 0 01-.75.75h-5.5a.75.75 0 01-.75-.75V1.747a.75.75 0 01.375-.65zM9.5 3.046V14.5h4V5.356l-4-2.31zM1 1.75a.75.75 0 011.5 0v13.5a.75.75 0 01-1.5 0V1.75zm3.5 0a.75.75 0 011.5 0v13.5a.75.75 0 01-1.5 0V1.75z"),
        new("playlist", "icon.playlist", "M15 14.5H5V13h10v1.5zm0-5.75H5v-1.5h10v1.5zM15 3H5V1.5h10V3zM3 3H1V1.5h2V3zm0 11.5H1V13h2v1.5zm0-5.75H1v-1.5h2v1.5z"),
        new("radio", "icon.radio", "M2 0v2h12V0h1.5v2H16v1.5H0V2h.5V0zm0 5v2.5H0V5zm7 0v7a4 4 0 1 1-4-4h.5V5zm-1.5 3H7a2.5 2.5 0 1 0 .5 4.95zm8.5-3v2.5h-2V5z"),
        new("download", "icon.download", "M7.999 9.657V4h-1v5.65L5.076 7.414l-.758.651 3.183 3.701 3.193-3.7-.758-.653-1.937 2.244zM7.5 0a7.5 7.5 0 100 15 7.5 7.5 0 000-15zm0 14C3.916 14 1 11.084 1 7.5S3.916 1 7.5 1 14 3.916 14 7.5 11.084 14 7.5 14z"),
        new("downloaded", "icon.downloaded", "M7.5 0a7.5 7.5 0 100 15 7.5 7.5 0 000-15zm.001 11.767L4.318 8.065l.758-.652L6.999 9.65V3h1v6.657l1.937-2.244.757.653-3.192 3.701z"),
        new("volume", "icon.volume", "M12.945 1.379l-.652.763c1.577 1.462 2.57 3.544 2.57 5.858s-.994 4.396-2.57 5.858l.651.763a8.966 8.966 0 00.001-13.242zm-2.272 2.66l-.651.763a4.484 4.484 0 01-.001 6.397l.651.763c1.04-1 1.691-2.404 1.691-3.961s-.65-2.962-1.69-3.962zM0 5v6h2.804L8 14V2L2.804 5H0zm7-1.268v8.536L3.072 10H1V6h2.072L7 3.732z"),
        new("follow", "icon.follow", "M3.645 6.352a2.442 2.442 0 01-.586-1.587v-.194c0-1.339 1-2.454 2.277-2.536a2.409 2.409 0 011.833.655c.129.121.241.254.34.395.266-.197.55-.368.851-.51a3.345 3.345 0 00-.507-.615 3.42 3.42 0 00-2.581-.923c-1.802.117-3.213 1.669-3.213 3.534v.193c0 .82.293 1.614.825 2.236l.772.904s.07.081-.024.134L1.743 9.125A3.449 3.449 0 000 12.118V13h1v-.882c0-.877.474-1.691 1.24-2.125l1.891-1.088a1.089 1.089 0 00.286-1.649l-.772-.904zm10.614 5.774l-1.892-1.087c-.077-.044-.023-.134-.023-.134l.771-.904a3.446 3.446 0 00.825-2.236v-.294c0-.947-.396-1.862-1.088-2.511a3.419 3.419 0 00-2.581-.923c-1.801.117-3.212 1.67-3.212 3.535v.193c0 .82.293 1.614.825 2.236l.771.904s.059.087-.023.134l-1.889 1.086A3.45 3.45 0 005 15.118V16h1v-.882c0-.877.474-1.691 1.239-2.125l1.892-1.087a1.089 1.089 0 00.286-1.65l-.773-.904a2.447 2.447 0 01-.585-1.587v-.193c0-1.339 1-2.454 2.277-2.537a2.413 2.413 0 011.833.654c.498.467.771 1.1.771 1.781v.294c0 .582-.208 1.145-.586 1.587l-.771.904a1.09 1.09 0 00.285 1.651l1.894 1.088A2.448 2.448 0 0115 15.118V16h1v-.882a3.447 3.447 0 00-1.741-2.992z"),
        new("create", "icon.create", "M15.25 8a.75.75 0 0 1-.75.75H8.75v5.75a.75.75 0 0 1-1.5 0V8.75H1.5a.75.75 0 0 1 0-1.5h5.75V1.5a.75.75 0 0 1 1.5 0v5.75h5.75a.75.75 0 0 1 .75.75"),
        new("edit", "icon.edit", "M11.472.279L2.583 10.686l-.887 4.786 4.588-1.625L15.173 3.44 11.472.279zM5.698 12.995l-2.703.957.523-2.819v-.001l2.18 1.863zm-1.53-2.623l7.416-8.683 2.18 1.862-7.415 8.683-2.181-1.862z"),
        new("more", "icon.more", "M2 6.5a1.5 1.5 0 10-.001 2.999A1.5 1.5 0 002 6.5zm6 0a1.5 1.5 0 100 3 1.5 1.5 0 000-3zm6 0a1.5 1.5 0 10-.001 2.999A1.5 1.5 0 0014 6.5z"),
        new("check", "icon.check", "M15.53 2.47a.75.75 0 0 1 0 1.06L4.907 14.153.47 9.716a.75.75 0 0 1 1.06-1.06l3.377 3.376L14.47 2.47a.75.75 0 0 1 1.06 0z")
    };

    private static readonly Dictionary<string, SpotifyIconOption> IconMap = Icons.ToDictionary(i => i.Name, StringComparer.Ordinal);
    private static readonly Dictionary<string, Geometry> GeometryCache = new(StringComparer.Ordinal);

    public static string NormalizeLanguage(string? value)
    {
        var v = (value ?? "").ToUpperInvariant();
        return v == "TZH" || v == "EN" ? v : "SZH";
    }

    public static string DefaultText(string key, string? lang)
    {
        lang = NormalizeLanguage(lang);
        var slot = Slots.First(s => s.Key == key);
        return lang == "TZH" ? slot.Tzh : lang == "EN" ? slot.En : slot.Szh;
    }

    public static string DefaultIcon(string key)
    {
        return Slots.First(s => s.Key == key).DefaultIcon;
    }

    public static string SlotUiKey(string key)
    {
        return Slots.First(s => s.Key == key).UiKey;
    }

    public static bool IsValidIcon(string? name)
    {
        return !string.IsNullOrWhiteSpace(name) && IconMap.ContainsKey(name);
    }

    public static string IconLabelKey(string name)
    {
        return IconMap.TryGetValue(name, out var option) ? option.LabelKey : "icon.repeat";
    }

    public static Geometry GetIconGeometry(string? name)
    {
        if (string.IsNullOrWhiteSpace(name) || !IconMap.TryGetValue(name, out var option)) option = IconMap["repeat"];
        if (GeometryCache.TryGetValue(option.Name, out var geometry)) return geometry;
        try
        {
            geometry = Geometry.Parse(option.PathData);
            geometry.Freeze();
        }
        catch
        {
            geometry = Geometry.Empty;
        }
        GeometryCache[option.Name] = geometry;
        return geometry;
    }

    public static string GetRawText(MenuConfig config, string key)
    {
        return key switch
        {
            "controlTitle" => config.ControlTitle,
            "controlOne" => config.ControlOne,
            "controlContext" => config.ControlContext,
            "nativeTitle" => config.NativeTitle,
            "nativeOne" => config.NativeOne,
            "nativeContext" => config.NativeContext,
            _ => ""
        };
    }

    public static void SetRawText(MenuConfig config, string key, string value)
    {
        value ??= "";
        switch (key)
        {
            case "controlTitle": config.ControlTitle = value; break;
            case "controlOne": config.ControlOne = value; break;
            case "controlContext": config.ControlContext = value; break;
            case "nativeTitle": config.NativeTitle = value; break;
            case "nativeOne": config.NativeOne = value; break;
            case "nativeContext": config.NativeContext = value; break;
        }
    }

    public static string GetRawIcon(MenuConfig config, string key)
    {
        return key switch
        {
            "controlTitle" => config.ControlTitleIcon,
            "controlOne" => config.ControlOneIcon,
            "controlContext" => config.ControlContextIcon,
            "nativeTitle" => config.NativeTitleIcon,
            "nativeOne" => config.NativeOneIcon,
            "nativeContext" => config.NativeContextIcon,
            _ => ""
        };
    }

    public static void SetRawIcon(MenuConfig config, string key, string value)
    {
        value = IsValidIcon(value) ? value! : "";
        if (value == DefaultIcon(key)) value = "";
        switch (key)
        {
            case "controlTitle": config.ControlTitleIcon = value; break;
            case "controlOne": config.ControlOneIcon = value; break;
            case "controlContext": config.ControlContextIcon = value; break;
            case "nativeTitle": config.NativeTitleIcon = value; break;
            case "nativeOne": config.NativeOneIcon = value; break;
            case "nativeContext": config.NativeContextIcon = value; break;
        }
    }

    public static string GetEffectiveText(MenuConfig config, string key, string? lang)
    {
        string value = GetRawText(config, key);
        return string.IsNullOrWhiteSpace(value) ? DefaultText(key, lang) : value;
    }

    public static string GetEffectiveIcon(MenuConfig config, string key)
    {
        string value = GetRawIcon(config, key);
        return IsValidIcon(value) ? value : DefaultIcon(key);
    }

    public static bool HasAnyOverrides(MenuConfig? config)
    {
        if (config == null) return false;
        return Slots.Any(s => !string.IsNullOrWhiteSpace(GetRawText(config, s.Key)) || !string.IsNullOrWhiteSpace(GetRawIcon(config, s.Key)));
    }

    public static MenuConfig Resolve(MenuConfig? config, string? lang)
    {
        config ??= new MenuConfig();
        var resolved = new MenuConfig();
        foreach (var slot in Slots)
        {
            SetRawText(resolved, slot.Key, GetEffectiveText(config, slot.Key, lang));
            string icon = GetEffectiveIcon(config, slot.Key);
            switch (slot.Key)
            {
                case "controlTitle": resolved.ControlTitleIcon = icon; break;
                case "controlOne": resolved.ControlOneIcon = icon; break;
                case "controlContext": resolved.ControlContextIcon = icon; break;
                case "nativeTitle": resolved.NativeTitleIcon = icon; break;
                case "nativeOne": resolved.NativeOneIcon = icon; break;
                case "nativeContext": resolved.NativeContextIcon = icon; break;
            }
        }
        return resolved;
    }

    public static string PayloadJson(MenuConfig? config, string? lang)
    {
        var resolved = Resolve(config, lang);
        var payload = JsonNode.Obj()
            .Add("controlTitle", resolved.ControlTitle ?? "")
            .Add("controlTitleIcon", resolved.ControlTitleIcon ?? "")
            .Add("controlOne", resolved.ControlOne ?? "")
            .Add("controlOneIcon", resolved.ControlOneIcon ?? "")
            .Add("controlContext", resolved.ControlContext ?? "")
            .Add("controlContextIcon", resolved.ControlContextIcon ?? "")
            .Add("nativeTitle", resolved.NativeTitle ?? "")
            .Add("nativeTitleIcon", resolved.NativeTitleIcon ?? "")
            .Add("nativeOne", resolved.NativeOne ?? "")
            .Add("nativeOneIcon", resolved.NativeOneIcon ?? "")
            .Add("nativeContext", resolved.NativeContext ?? "")
            .Add("nativeContextIcon", resolved.NativeContextIcon ?? "");
        return JsonCodec.Write(payload, false);
    }

    public static string PayloadBase64(MenuConfig? config, string? lang)
    {
        return Convert.ToBase64String(Encoding.UTF8.GetBytes(PayloadJson(config, lang)));
    }

    public static string PayloadHash(MenuConfig? config, string? lang)
    {
        return HashPayload(PayloadJson(config, lang));
    }

    public static string HashPayload(string json)
    {
        using var sha = SHA256.Create();
        byte[] hash = sha.ComputeHash(Encoding.UTF8.GetBytes(json));
        return BitConverter.ToString(hash).Replace("-", "").ToLowerInvariant();
    }

    public static string ExportProfilePackage(IEnumerable<MenuProfile>? profiles, MenuConfig? current, string? language)
    {
        string lang = NormalizeLanguage(language);
        var package = JsonNode.Obj()
            .Add("Format", "SpotifyRepeatLock.Profiles")
            .Add("Version", 1)
            .Add("Language", lang)
            .Add("ExportedAt", DateTimeOffset.Now.ToString("o"))
            .Add("Current", EncodeMenuConfig(Resolve(current, lang)));
        var profileArray = JsonNode.Arr();
        foreach (var profile in profiles ?? Enumerable.Empty<MenuProfile>())
        {
            if (profile == null || string.IsNullOrWhiteSpace(profile.Name)) continue;
            profileArray.Items.Add(JsonNode.Obj().Add("Name", profile.Name.Trim()).Add("Config", EncodeMenuConfig(Resolve(profile.Config, lang))));
        }
        package.Add("Profiles", profileArray);
        return JsonCodec.Write(package, true);
    }

    private static JsonNode EncodeMenuConfig(MenuConfig config)
    {
        return JsonNode.Obj()
            .Add("ControlTitle", config.ControlTitle ?? "")
            .Add("ControlTitleIcon", config.ControlTitleIcon ?? "")
            .Add("ControlOne", config.ControlOne ?? "")
            .Add("ControlOneIcon", config.ControlOneIcon ?? "")
            .Add("ControlContext", config.ControlContext ?? "")
            .Add("ControlContextIcon", config.ControlContextIcon ?? "")
            .Add("NativeTitle", config.NativeTitle ?? "")
            .Add("NativeTitleIcon", config.NativeTitleIcon ?? "")
            .Add("NativeOne", config.NativeOne ?? "")
            .Add("NativeOneIcon", config.NativeOneIcon ?? "")
            .Add("NativeContext", config.NativeContext ?? "")
            .Add("NativeContextIcon", config.NativeContextIcon ?? "");
    }

    public static bool TryParseProfilePackage(string? json, string fallbackName, out List<MenuProfile> profiles, out MenuConfig? current)
    {
        profiles = new List<MenuProfile>();
        current = null;
        if (string.IsNullOrWhiteSpace(json)) return false;
        try
        {
            var root = JsonCodec.Parse(json);
            if (root.Kind == JsonNode.NodeKind.Array)
            {
                foreach (var element in root.Items)
                {
                    if (element.Kind == JsonNode.NodeKind.Object) AddParsedProfile(element, fallbackName, profiles);
                }
            }
            else if (root.Kind == JsonNode.NodeKind.Object)
            {
                if ((TryGetProperty(root, "Profiles", out var profilesElement) || TryGetProperty(root, "MenuProfiles", out profilesElement)) && profilesElement.Kind == JsonNode.NodeKind.Array)
                {
                    foreach (var element in profilesElement.Items)
                    {
                        if (element.Kind == JsonNode.NodeKind.Object) AddParsedProfile(element, fallbackName, profiles);
                    }
                }
                else if (HasConfigFields(root))
                {
                    current = ReadConfig(root);
                }
                else if (!TryGetProperty(root, "Current", out _) && !TryGetProperty(root, "MenuCustom", out _))
                {
                    return false;
                }
                if ((TryGetProperty(root, "Current", out var currentElement) || TryGetProperty(root, "MenuCustom", out currentElement)) && currentElement.Kind == JsonNode.NodeKind.Object)
                {
                    current = ReadConfig(currentElement);
                }
            }
            else
            {
                return false;
            }
            return profiles.Count > 0 || current != null;
        }
        catch
        {
            return false;
        }
    }

    private static void AddParsedProfile(JsonNode element, string fallbackName, List<MenuProfile> profiles)
    {
        string name = GetStringProperty(element, "Name").Trim();
        JsonNode configElement = element;
        if (TryGetProperty(element, "Config", out var nested) && nested.Kind == JsonNode.NodeKind.Object) configElement = nested;
        if (configElement.Kind != JsonNode.NodeKind.Object || !HasConfigFields(configElement)) return;
        if (string.IsNullOrEmpty(name)) name = fallbackName;
        profiles.Add(new MenuProfile { Name = name, Config = ReadConfig(configElement) });
    }

    private static bool HasConfigFields(JsonNode element)
    {
        foreach (var slot in Slots)
        {
            if (TryGetProperty(element, slot.Key, out _) || TryGetProperty(element, slot.Key + "Icon", out _)) return true;
        }
        return false;
    }

    private static MenuConfig ReadConfig(JsonNode element)
    {
        var config = new MenuConfig();
        foreach (var slot in Slots)
        {
            SetRawText(config, slot.Key, GetStringProperty(element, slot.Key));
            SetRawIcon(config, slot.Key, GetStringProperty(element, slot.Key + "Icon"));
        }
        return config;
    }

    private static string GetStringProperty(JsonNode element, string name)
    {
        return TryGetProperty(element, name, out var value) && value.Kind == JsonNode.NodeKind.String ? value.StringValue ?? "" : "";
    }

    private static bool TryGetProperty(JsonNode element, string name, out JsonNode value)
    {
        if (element.Kind == JsonNode.NodeKind.Object)
        {
            foreach (var property in element.Members)
            {
                if (string.Equals(property.Key, name, StringComparison.OrdinalIgnoreCase))
                {
                    value = property.Value;
                    return true;
                }
            }
        }
        value = null;
        return false;
    }
}

public sealed class MenuProfilePackage
{
    public string Format { get; set; } = "";
    public int Version { get; set; }
    public string Language { get; set; } = "";
    public string ExportedAt { get; set; } = "";
    public MenuConfig Current { get; set; } = new();
    public List<MenuProfile> Profiles { get; set; } = new();
}