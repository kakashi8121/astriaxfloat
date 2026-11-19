using AstriaXFloat.Core.Models;

namespace AstriaXFloat.Core.Services;

public static class PluginCatalogService
{
    private static readonly List<PluginItem> _allPlugins = new()
    {
        // 1 - 6 (Photo 1)
        new PluginItem
        {
            Id = "notifications",
            Name = "Notifications",
            Author = "Luke",
            Version = "v1.4.0",
            Description = "Windows notifications pop out of the island instead of the screen corner.",
            Category = PluginCategory.System,
            IconGlyph = "🔔",
            Rating = 4.7,
            RatingCount = 3,
            Downloads = 480,
            TechStack = "Python · System",
            IsNew = true
        },
        new PluginItem
        {
            Id = "device_battery",
            Name = "Device Battery",
            Author = "Gegucha",
            Version = "v2.0.0",
            Description = "Battery levels for Bluetooth earbuds and headsets, BLE devices and system power.",
            Category = PluginCategory.System,
            IconGlyph = "🔋",
            Rating = 5.0,
            RatingCount = 2,
            Downloads = 365,
            TechStack = "Python · System",
            IsNew = true
        },
        new PluginItem
        {
            Id = "drop_to_convert",
            Name = "Drop-to-Convert",
            Author = "Jeevaprasant",
            Version = "v2.2.0",
            Description = "Convert images, Office files, PDFs, audio, video, and archives instantly.",
            Category = PluginCategory.Productivity,
            IconGlyph = "🔄",
            Rating = 5.0,
            RatingCount = 1,
            Downloads = 342,
            TechStack = "Batch · Productivity",
            IsNew = true
        },
        new PluginItem
        {
            Id = "weather",
            Name = "Weather",
            Author = "Luke",
            Version = "v1.0.1",
            Description = "Weather with 3D icons, an interactive chart, air quality, sun and moon.",
            Category = PluginCategory.Productivity,
            IconGlyph = "🌤",
            Rating = 5.0,
            RatingCount = 2,
            Downloads = 236,
            TechStack = "Python · Productivity",
            IsNew = true
        },
        new PluginItem
        {
            Id = "digital_clock",
            Name = "Digital Clock",
            Author = "Aditya Makesh",
            Version = "v1.1.0",
            Description = "Digital clock with seconds and a 12/24-hour display option.",
            Category = PluginCategory.System,
            IconGlyph = "🕒",
            Rating = 5.0,
            RatingCount = 2,
            Downloads = 214,
            TechStack = "Python · System",
            IsNew = true
        },
        new PluginItem
        {
            Id = "ambient_soundboard",
            Name = "Ambient Soundboard",
            Author = "estapusta",
            Version = "v1.2.0",
            Description = "Lo-Fi ambient sound generator for focus, relaxation, and deep sleep.",
            Category = PluginCategory.Media,
            IconGlyph = "🎧",
            Rating = 5.0,
            RatingCount = 1,
            Downloads = 205,
            TechStack = "Python · Media",
            IsNew = true
        },

        // 7 - 15 (Photo 2)
        new PluginItem
        {
            Id = "game_library",
            Name = "Game Library",
            Author = "Viktor Kastensand",
            Version = "v1.2.0",
            Description = "Your Steam and Epic games and custom launchers, with art and status.",
            Category = PluginCategory.Fun,
            IconGlyph = "🎮",
            Rating = 0,
            RatingCount = 0,
            Downloads = 200,
            TechStack = "Python · Fun",
            IsNew = true
        },
        new PluginItem
        {
            Id = "screen_recorder",
            Name = "Screen Recorder",
            Author = "Gegucha",
            Version = "v2.0.0",
            Description = "Record a region, a window or the whole screen to MP4 with system audio.",
            Category = PluginCategory.System,
            IconGlyph = "🎥",
            Rating = 5.0,
            RatingCount = 1,
            Downloads = 116,
            TechStack = "Python · System",
            IsNew = true
        },
        new PluginItem
        {
            Id = "grab",
            Name = "Grab",
            Author = "Luke",
            Version = "v1.1.0",
            Description = "Download video and audio from YouTube and other sites with yt-dlp.",
            Category = PluginCategory.Media,
            IconGlyph = "📥",
            Rating = 0,
            RatingCount = 0,
            Downloads = 180,
            TechStack = "Python · Media",
            IsNew = true
        },
        new PluginItem
        {
            Id = "ai_chat",
            Name = "AI Chat",
            Author = "Gegucha",
            Version = "v1.1.0",
            Description = "Chat with Claude, OpenAI-compatible endpoints, or local Ollama models.",
            Category = PluginCategory.Productivity,
            IconGlyph = "💬",
            Rating = 0,
            RatingCount = 0,
            Downloads = 154,
            TechStack = "Python · Productivity",
            IsNew = true
        },
        new PluginItem
        {
            Id = "gamer_stats",
            Name = "Gamer Stats",
            Author = "Gegucha",
            Version = "v2.0.0",
            Description = "GPU temperature, load, power, clock, fan and VRAM monitoring.",
            Category = PluginCategory.Fun,
            IconGlyph = "🕹",
            Rating = 0,
            RatingCount = 0,
            Downloads = 140,
            TechStack = "Python · Fun",
            IsNew = true
        },
        new PluginItem
        {
            Id = "audio_switch",
            Name = "Audio Switch",
            Author = "Gegucha",
            Version = "v2.0.0",
            Description = "Output device switcher with a volume dial and device profiles.",
            Category = PluginCategory.Media,
            IconGlyph = "🔊",
            Rating = 0,
            RatingCount = 0,
            Downloads = 115,
            TechStack = "Python · Media",
            IsNew = true
        },
        new PluginItem
        {
            Id = "ai_actions",
            Name = "AI Actions",
            Author = "Gegucha",
            Version = "v1.1.0",
            Description = "Rewrite, fix grammar, shorten, translate, summarize clipboard text.",
            Category = PluginCategory.Productivity,
            IconGlyph = "✨",
            Rating = 0,
            RatingCount = 0,
            Downloads = 92,
            TechStack = "Python · Productivity",
            IsNew = true
        },
        new PluginItem
        {
            Id = "background_remover",
            Name = "Background Remover",
            Author = "Gegucha",
            Version = "v1.1.0",
            Description = "Remove image backgrounds offline with U2-Netp neural model.",
            Category = PluginCategory.Productivity,
            IconGlyph = "🖼",
            Rating = 0,
            RatingCount = 0,
            Downloads = 87,
            TechStack = "Python · Productivity",
            IsNew = true
        },
        new PluginItem
        {
            Id = "call_mute",
            Name = "Call Mute",
            Author = "Gegucha",
            Version = "v2.0.0",
            Description = "Shows whether your microphones are muted or live and active apps.",
            Category = PluginCategory.Media,
            IconGlyph = "🎙",
            Rating = 0,
            RatingCount = 0,
            Downloads = 84,
            TechStack = "Python · Media",
            IsNew = true
        },

        // 16 - 24 (Photo 3)
        new PluginItem
        {
            Id = "live_scores",
            Name = "Live Scores",
            Author = "Gegucha",
            Version = "v2.0.0",
            Description = "Follow football clubs and national teams with real-time match events.",
            Category = PluginCategory.Fun,
            IconGlyph = "⚽",
            Rating = 0,
            RatingCount = 0,
            Downloads = 61,
            TechStack = "Python · Fun",
            IsNew = true
        },
        new PluginItem
        {
            Id = "display_mode",
            Name = "Display Mode",
            Author = "Aditya Makesh",
            Version = "v1.0.0",
            Description = "Switch between PC screen only, Duplicate, Extend and Second screen.",
            Category = PluginCategory.System,
            IconGlyph = "🖥",
            Rating = 5.0,
            RatingCount = 1,
            Downloads = 39,
            TechStack = "Python · System",
            IsNew = true
        },
        new PluginItem
        {
            Id = "game_2048",
            Name = "2048",
            Author = "estapusta",
            Version = "v1.2.0",
            Description = "Classic 2048 number puzzle game crafted for your floating notch.",
            Category = PluginCategory.Fun,
            IconGlyph = "🔢",
            Rating = 0,
            RatingCount = 0,
            Downloads = 32,
            TechStack = "Python · Fun",
            IsNew = true
        },
        new PluginItem
        {
            Id = "countdown",
            Name = "Countdown · Gün Sayacı",
            Author = "OKAN DURMAZ",
            Version = "v1.0.0",
            Description = "Days left until your important dates, with yearly repeat alerts.",
            Category = PluginCategory.Other,
            IconGlyph = "⏱",
            Rating = 0,
            RatingCount = 0,
            Downloads = 40,
            TechStack = "Node.js · Other",
            IsNew = true
        },
        new PluginItem
        {
            Id = "tetris",
            Name = "Tetris · Bloklar",
            Author = "OKAN DURMAZ",
            Version = "v1.2.0",
            Description = "Falling-block puzzle with levels, lines, and classic sound effects.",
            Category = PluginCategory.Fun,
            IconGlyph = "🧱",
            Rating = 0,
            RatingCount = 0,
            Downloads = 37,
            TechStack = "Node.js · Fun",
            IsNew = true
        },
        new PluginItem
        {
            Id = "bookshelf",
            Name = "Bookshelf",
            Author = "Gegucha",
            Version = "v1.1.0",
            Description = "Your personal library: shelves for reading, read, to read and wishlist.",
            Category = PluginCategory.Fun,
            IconGlyph = "📚",
            Rating = 0,
            RatingCount = 0,
            Downloads = 32,
            TechStack = "Python · Fun",
            IsNew = true
        },
        new PluginItem
        {
            Id = "unit_converter",
            Name = "Unit Converter · Birim Çevirici",
            Author = "OKAN DURMAZ",
            Version = "v1.0.0",
            Description = "Convert length, mass, temperature, area, volume and speed units.",
            Category = PluginCategory.Other,
            IconGlyph = "📐",
            Rating = 0,
            RatingCount = 0,
            Downloads = 26,
            TechStack = "Node.js · Other",
            IsNew = true
        },
        new PluginItem
        {
            Id = "dice",
            Name = "Dice · Zar",
            Author = "OKAN DURMAZ",
            Version = "v1.0.0",
            Description = "Roll dice (d4-d20) and flip a coin, with roll history and total.",
            Category = PluginCategory.Fun,
            IconGlyph = "🎲",
            Rating = 5.0,
            RatingCount = 1,
            Downloads = 15,
            TechStack = "Node.js · Fun",
            IsNew = true
        },
        new PluginItem
        {
            Id = "xox",
            Name = "XOX · Tic-Tac-Toe",
            Author = "OKAN DURMAZ",
            Version = "v1.0.0",
            Description = "Tic-tac-toe against the computer (win/block AI), big board and sessions.",
            Category = PluginCategory.Fun,
            IconGlyph = "❌",
            Rating = 0,
            RatingCount = 0,
            Downloads = 22,
            TechStack = "Node.js · Fun",
            IsNew = true
        },

        // 25 - 33 (Photo 4)
        new PluginItem
        {
            Id = "puzzle_15",
            Name = "15 Puzzle · Bulmaca",
            Author = "OKAN DURMAZ",
            Version = "v1.0.0",
            Description = "15-puzzle sliding game: big board, click or arrow keys, timer and moves.",
            Category = PluginCategory.Fun,
            IconGlyph = "🧩",
            Rating = 0,
            RatingCount = 0,
            Downloads = 22,
            TechStack = "Node.js · Fun",
            IsNew = true
        },
        new PluginItem
        {
            Id = "password_generator",
            Name = "Password Generator · Parola",
            Author = "OKAN DURMAZ",
            Version = "v1.0.0",
            Description = "Generate cryptographically secure passwords with a strength meter.",
            Category = PluginCategory.Productivity,
            IconGlyph = "🔑",
            Rating = 0,
            RatingCount = 0,
            Downloads = 22,
            TechStack = "Node.js · Productivity",
            IsNew = true
        },
        new PluginItem
        {
            Id = "snake",
            Name = "Snake · Yılan",
            Author = "OKAN DURMAZ",
            Version = "v1.2.0",
            Description = "Classic arcade snake game with high scores and adaptive speed-up.",
            Category = PluginCategory.Fun,
            IconGlyph = "🐍",
            Rating = 0,
            RatingCount = 0,
            Downloads = 21,
            TechStack = "Node.js · Fun",
            IsNew = true
        },
        new PluginItem
        {
            Id = "memory",
            Name = "Memory · Hafıza",
            Author = "OKAN DURMAZ",
            Version = "v1.0.0",
            Description = "4x4 icon matching game with moves counter, timer and best score.",
            Category = PluginCategory.Fun,
            IconGlyph = "🧠",
            Rating = 0,
            RatingCount = 0,
            Downloads = 18,
            TechStack = "Node.js · Fun",
            IsNew = true
        },
        new PluginItem
        {
            Id = "github_stars",
            Name = "GitHub Stars",
            Author = "Gegucha",
            Version = "v1.0.0",
            Description = "Total star count across your GitHub repositories with change pulse.",
            Category = PluginCategory.Developer,
            IconGlyph = "⭐",
            Rating = 0,
            RatingCount = 0,
            Downloads = 12,
            TechStack = "Python · Developer",
            IsNew = true
        },
        new PluginItem
        {
            Id = "print_3d",
            Name = "3D Print",
            Author = "Aditya Makesh",
            Version = "v1.5.0",
            Description = "Progress, time left, pause/resume and camera preview for 3D printers.",
            Category = PluginCategory.Productivity,
            IconGlyph = "📦",
            Rating = 0,
            RatingCount = 0,
            Downloads = 12,
            TechStack = "Python · Productivity",
            IsNew = true
        },
        new PluginItem
        {
            Id = "image_convert",
            Name = "Image convert",
            Author = "Archie",
            Version = "v0.1.1",
            Description = "Drop images directly into the island to convert to JPG/PNG/WEBP.",
            Category = PluginCategory.Productivity,
            IconGlyph = "🌄",
            Rating = 0,
            RatingCount = 0,
            Downloads = 0,
            TechStack = "Python · Productivity",
            IsNew = true
        },
        new PluginItem
        {
            Id = "crypto",
            Name = "Crypto",
            Author = "Archie",
            Version = "v0.1.1",
            Description = "Crypto asset prices with 24h delta and mini sparklines via CoinGecko.",
            Category = PluginCategory.Productivity,
            IconGlyph = "₿",
            Rating = 0,
            RatingCount = 0,
            Downloads = 0,
            TechStack = "Python · Productivity",
            IsNew = true
        },
        new PluginItem
        {
            Id = "eye_break",
            Name = "Eye break",
            Author = "Archie",
            Version = "v0.1.1",
            Description = "20-20-20 reminder: every 20 min, look 20 feet away for 20 seconds.",
            Category = PluginCategory.Other,
            IconGlyph = "👁",
            Rating = 0,
            RatingCount = 0,
            Downloads = 0,
            TechStack = "Python · Other",
            IsNew = true
        },

        // 34 - 42 (Photo 5)
        new PluginItem
        {
            Id = "football",
            Name = "Football",
            Author = "Archie",
            Version = "v0.3.1",
            Description = "Live scores and today's league fixtures via public ESPN scoreboards.",
            Category = PluginCategory.Fun,
            IconGlyph = "⚽",
            Rating = 0,
            RatingCount = 0,
            Downloads = 0,
            TechStack = "Python · Fun",
            IsNew = true
        },
        new PluginItem
        {
            Id = "ping_monitor",
            Name = "Ping monitor",
            Author = "Archie",
            Version = "v0.1.2",
            Description = "Latency to target hosts with latency sparkline and offline pill alert.",
            Category = PluginCategory.System,
            IconGlyph = "📶",
            Rating = 0,
            RatingCount = 0,
            Downloads = 0,
            TechStack = "Python · System",
            IsNew = true
        },
        new PluginItem
        {
            Id = "translate",
            Name = "Translate",
            Author = "Archie",
            Version = "v0.1.2",
            Description = "Translate clipboard text instantly with Ctrl+Alt+Y hotkey support.",
            Category = PluginCategory.System,
            IconGlyph = "🌐",
            Rating = 0,
            RatingCount = 0,
            Downloads = 0,
            TechStack = "Python · System",
            IsNew = true
        },
        new PluginItem
        {
            Id = "world_clocks",
            Name = "World clocks",
            Author = "Archie",
            Version = "v0.1.1",
            Description = "Real-time clocks in London, New York, Tokyo, and Sydney.",
            Category = PluginCategory.System,
            IconGlyph = "🌍",
            Rating = 0,
            RatingCount = 0,
            Downloads = 0,
            TechStack = "Python · System",
            IsNew = true
        },
        new PluginItem
        {
            Id = "desktops",
            Name = "Desktops",
            Author = "Aditya Makesh",
            Version = "v1.0.0",
            Description = "Indicates active Windows virtual desktop and allows rapid switching.",
            Category = PluginCategory.System,
            IconGlyph = "🗔",
            Rating = 0,
            RatingCount = 0,
            Downloads = 0,
            TechStack = "Python · System",
            IsNew = true
        },
        new PluginItem
        {
            Id = "activity",
            Name = "Activity",
            Author = "Usman Sajid",
            Version = "v1.6.1",
            Description = "Prompts what you worked on every 15 minutes and logs structured notes.",
            Category = PluginCategory.Productivity,
            IconGlyph = "📝",
            Rating = 0,
            RatingCount = 0,
            Downloads = 0,
            TechStack = "Python · Productivity",
            IsNew = true
        },
        new PluginItem
        {
            Id = "shelf",
            Name = "Shelf",
            Author = "Usman Sajid",
            Version = "v1.0.0",
            Description = "Store and organize frequent text snippets, code blocks, and prompts.",
            Category = PluginCategory.System,
            IconGlyph = "📋",
            Rating = 0,
            RatingCount = 0,
            Downloads = 0,
            TechStack = "Python · System",
            IsNew = true
        },
        new PluginItem
        {
            Id = "water",
            Name = "Water",
            Author = "Usman Sajid",
            Version = "v1.6.0",
            Description = "Gentle hydration reminder every 15-30 minutes to drink water.",
            Category = PluginCategory.Productivity,
            IconGlyph = "💧",
            Rating = 0,
            RatingCount = 0,
            Downloads = 0,
            TechStack = "Python · Productivity",
            IsNew = true
        },
        new PluginItem
        {
            Id = "prayer",
            Name = "Prayer",
            Author = "Mohannad",
            Version = "v1.0.0",
            Description = "Next prayer countdown on the tile, full daily times, and Hijri date.",
            Category = PluginCategory.Other,
            IconGlyph = "🌙",
            Rating = 0,
            RatingCount = 0,
            Downloads = 0,
            TechStack = "Python · Other",
            IsNew = true
        },

        // 43 - 45 (Photo 6)
        new PluginItem
        {
            Id = "todo",
            Name = "To-do",
            Author = "Fenn team",
            Version = "v1.0.0",
            Description = "Tasks saved in plugin data folder; click items to complete them.",
            Category = PluginCategory.Productivity,
            IconGlyph = "☑",
            Rating = 4.0,
            RatingCount = 1,
            Downloads = 0,
            TechStack = "Python · Productivity",
            IsNew = true
        },
        new PluginItem
        {
            Id = "analog_clock",
            Name = "Analog clock",
            Author = "Fenn team",
            Version = "v1.0.0",
            Description = "Canvas drawing with live updates. Click clock face to switch styles.",
            Category = PluginCategory.Fun,
            IconGlyph = "⏰",
            Rating = 0,
            RatingCount = 0,
            Downloads = 0,
            TechStack = "Node.js · Fun",
            IsNew = true
        },
        new PluginItem
        {
            Id = "disk_space",
            Name = "Disk space",
            Author = "Fenn team",
            Version = "v1.0.0",
            Description = "Free space on every drive. Click a drive to explore in File Explorer.",
            Category = PluginCategory.System,
            IconGlyph = "💾",
            Rating = 0,
            RatingCount = 0,
            Downloads = 0,
            TechStack = "PowerShell · System",
            IsNew = true
        }
    };

    public static IReadOnlyList<PluginItem> GetAllPlugins() => _allPlugins;

    public static List<PluginItem> GetPluginsWithSettings(Dictionary<string, bool>? states)
    {
        states ??= new Dictionary<string, bool>();
        var result = new List<PluginItem>(_allPlugins.Count);
        foreach (var p in _allPlugins)
        {
            bool isEnabled = !states.TryGetValue(p.Id, out bool val) || val;
            result.Add(new PluginItem
            {
                Id = p.Id,
                Name = p.Name,
                Author = p.Author,
                Version = p.Version,
                Description = p.Description,
                Category = p.Category,
                IconGlyph = p.IconGlyph,
                Rating = p.Rating,
                RatingCount = p.RatingCount,
                Downloads = p.Downloads,
                TechStack = p.TechStack,
                IsNew = p.IsNew,
                IsEnabled = isEnabled
            });
        }
        return result;
    }
}
