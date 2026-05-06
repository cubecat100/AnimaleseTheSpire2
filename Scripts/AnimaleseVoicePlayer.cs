#nullable enable
using Godot;
using MegaCrit.Sts2.Core.Logging;
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace AnimaleseTheSpire2.Scripts;

public static class AnimaleseVoicePlayer
{
    private static readonly char[] InitialConsonants =
    [
        '\u3131', '\u3132', '\u3134', '\u3137', '\u3138', '\u3139', '\u3141', '\u3142', '\u3143', '\u3145',
        '\u3146', '\u3147', '\u3148', '\u3149', '\u314A', '\u314B', '\u314C', '\u314D', '\u314E'
    ];

    private static readonly Dictionary<char, string> KoreanSourceFileNames = new()
    {
        ['\u3131'] = "01.padata",
        ['\u3132'] = "02.padata",
        ['\u3134'] = "03.padata",
        ['\u3137'] = "04.padata",
        ['\u3138'] = "05.padata",
        ['\u3139'] = "06.padata",
        ['\u3141'] = "07.padata",
        ['\u3142'] = "08.padata",
        ['\u3143'] = "09.padata",
        ['\u3145'] = "10.padata",
        ['\u3146'] = "11.padata",
        ['\u3147'] = "12.padata",
        ['\u3148'] = "13.padata",
        ['\u3149'] = "14.padata",
        ['\u314A'] = "15.padata",
        ['\u314B'] = "16.padata",
        ['\u314C'] = "17.padata",
        ['\u314D'] = "18.padata",
        ['\u314E'] = "19.padata",
        [' '] = "20.padata",
    };

    private static readonly string[] LatinKeys =
    [
        "a", "b", "c", "d", "e", "f", "g", "h", "i", "j",
        "k", "l", "m", "n", "o", "p", "q", "r", "s", "t",
        "u", "v", "w", "x", "y", "z", "th", "sh", " ", "."
    ];

    private static readonly Regex RichTextTagRegex = new(@"\[[^\]]*\]", RegexOptions.Compiled);
    private static readonly Dictionary<char, AudioStream> KoreanStreams = new();
    private static readonly Dictionary<string, AudioStream> LatinStreams = new(StringComparer.Ordinal);
    private static bool _koreanLoadAttempted;
    private static bool _latinLoadAttempted;
    private static int _playGeneration;
    private static AudioStreamPlayer? _currentPlayer;

    public static bool TryPlay(string text, Node owner)
    {
        var cleaned = RichTextTagRegex.Replace(text, string.Empty);
        var koreanSequence = BuildKoreanSequence(cleaned);
        if (koreanSequence.Count > 0 && EnsureKoreanLoaded())
        {
            PlayNewSequence(BuildKoreanClips(koreanSequence), owner);
            return true;
        }

        var latinSequence = BuildLatinSequence(cleaned);
        if (latinSequence.Count > 0 && EnsureLatinLoaded())
        {
            PlayNewSequence(BuildLatinClips(latinSequence, cleaned.EndsWith("?", StringComparison.Ordinal)), owner);
            return true;
        }

        return false;
    }

    private static void PlayNewSequence(IReadOnlyList<PlaybackClip> clips, Node owner)
    {
        _playGeneration++;
        _currentPlayer?.Stop();
        _currentPlayer?.QueueFree();
        _currentPlayer = null;

        _ = PlaySequence(clips, owner, _playGeneration);
    }

    private static bool EnsureKoreanLoaded()
    {
        if (_koreanLoadAttempted)
        {
            return KoreanStreams.Count > 0;
        }

        _koreanLoadAttempted = true;
        var audioDirectory = Path.Combine(GetAssemblyDirectory(), "animalese", "sources");

        foreach (var (jamo, fileName) in KoreanSourceFileNames)
        {
            var path = Path.Combine(audioDirectory, fileName);
            if (File.Exists(path) == false)
            {
                Log.Warn($"[AnimaleseTheSpire2] Korean Animalese source missing: {path}");
                KoreanStreams.Clear();
                return false;
            }

            var stream = AudioStreamMP3.LoadFromFile(path);
            if (stream == null)
            {
                Log.Warn($"[AnimaleseTheSpire2] Failed to load Korean Animalese source: {path}");
                KoreanStreams.Clear();
                return false;
            }

            KoreanStreams[jamo] = stream;
        }

        Log.Warn("[AnimaleseTheSpire2] Korean Animalese sources loaded");
        return true;
    }

    private static bool EnsureLatinLoaded()
    {
        if (_latinLoadAttempted)
        {
            return LatinStreams.Count > 0;
        }

        _latinLoadAttempted = true;
        var audioDirectory = Path.Combine(GetAssemblyDirectory(), "animalese", "latin");

        for (var index = 0; index < LatinKeys.Length; index++)
        {
            var fileName = $"sound{index + 1:00}.wav";
            var path = Path.Combine(audioDirectory, fileName);
            if (File.Exists(path) == false)
            {
                Log.Warn($"[AnimaleseTheSpire2] Latin Animalese source missing: {path}");
                LatinStreams.Clear();
                return false;
            }

            var stream = AudioStreamWav.LoadFromFile(path);
            if (stream == null)
            {
                Log.Warn($"[AnimaleseTheSpire2] Failed to load Latin Animalese source: {path}");
                LatinStreams.Clear();
                return false;
            }

            LatinStreams[LatinKeys[index]] = stream;
        }

        Log.Warn("[AnimaleseTheSpire2] Latin Animalese sources loaded");
        return true;
    }

    private static List<char> BuildKoreanSequence(string text)
    {
        var sequence = new List<char>();
        var previousWasSpace = false;

        foreach (var ch in text.Normalize(NormalizationForm.FormC))
        {
            if (char.IsWhiteSpace(ch))
            {
                AddKoreanSpace(sequence, ref previousWasSpace);
                continue;
            }

            var initial = GetInitialConsonant(ch);
            if (initial == null)
            {
                continue;
            }

            sequence.Add(initial.Value);
            previousWasSpace = false;
        }

        TrimTrailingKoreanSpace(sequence);
        return sequence;
    }

    private static List<string> BuildLatinSequence(string text)
    {
        var sequence = new List<string>();
        var lower = text.ToLowerInvariant();

        for (var i = 0; i < lower.Length; i++)
        {
            var ch = lower[i];
            if (ch == 's' && i + 1 < lower.Length && lower[i + 1] == 'h')
            {
                sequence.Add("sh");
                i++;
                continue;
            }

            if (ch == 't' && i + 1 < lower.Length && lower[i + 1] == 'h')
            {
                sequence.Add("th");
                i++;
                continue;
            }

            if (ch == ',' || ch == '?' || ch == '.')
            {
                sequence.Add(".");
                continue;
            }

            if (i > 0 && ch == lower[i - 1])
            {
                continue;
            }

            if (char.IsWhiteSpace(ch))
            {
                AddLatinSpace(sequence);
                continue;
            }

            if (ch >= 'a' && ch <= 'z')
            {
                sequence.Add(ch.ToString());
            }
        }

        TrimTrailingLatinSpace(sequence);
        return sequence;
    }

    private static List<PlaybackClip> BuildKoreanClips(IReadOnlyList<char> sequence)
    {
        var clips = new List<PlaybackClip>(sequence.Count);
        foreach (var jamo in sequence)
        {
            if (KoreanStreams.TryGetValue(jamo, out var stream))
            {
                clips.Add(new PlaybackClip(stream, RandomKoreanPitchScale()));
            }
        }

        return clips;
    }

    private static List<PlaybackClip> BuildLatinClips(IReadOnlyList<string> sequence, bool isQuestion)
    {
        var clips = new List<PlaybackClip>(sequence.Count);
        for (var index = 0; index < sequence.Count; index++)
        {
            if (LatinStreams.TryGetValue(sequence[index], out var stream))
            {
                clips.Add(new PlaybackClip(stream, RandomLatinPitchScale(index, sequence.Count, isQuestion)));
            }
        }

        return clips;
    }

    private static char? GetInitialConsonant(char ch)
    {
        if (KoreanSourceFileNames.ContainsKey(ch))
        {
            return ch;
        }

        if (ch < '\uAC00' || ch > '\uD7A3')
        {
            return null;
        }

        var index = (ch - '\uAC00') / 588;
        return InitialConsonants[index];
    }

    private static void AddKoreanSpace(List<char> sequence, ref bool previousWasSpace)
    {
        if (sequence.Count == 0 || previousWasSpace)
        {
            return;
        }

        sequence.Add(' ');
        previousWasSpace = true;
    }

    private static void AddLatinSpace(List<string> sequence)
    {
        if (sequence.Count == 0 || sequence[^1] == " ")
        {
            return;
        }

        sequence.Add(" ");
    }

    private static void TrimTrailingKoreanSpace(List<char> sequence)
    {
        if (sequence.Count > 0 && sequence[^1] == ' ')
        {
            sequence.RemoveAt(sequence.Count - 1);
        }
    }

    private static void TrimTrailingLatinSpace(List<string> sequence)
    {
        if (sequence.Count > 0 && sequence[^1] == " ")
        {
            sequence.RemoveAt(sequence.Count - 1);
        }
    }

    private static async Task PlaySequence(IReadOnlyList<PlaybackClip> clips, Node owner, int generation)
    {
        var parent = GetPlaybackParent(owner);
        if (parent == null)
        {
            return;
        }

        foreach (var clip in clips)
        {
            if (generation != _playGeneration)
            {
                break;
            }

            var player = new AudioStreamPlayer
            {
                Stream = clip.Stream,
                PitchScale = clip.PitchScale,
            };

            _currentPlayer = player;
            parent.AddChild(player);
            player.Play();
            await owner.ToSignal(player, AudioStreamPlayer.SignalName.Finished);
            player.QueueFree();
        }

        if (generation == _playGeneration)
        {
            _currentPlayer = null;
        }
    }

    private static Node? GetPlaybackParent(Node owner)
    {
        if (owner.IsInsideTree())
        {
            return owner.GetTree().Root;
        }

        return Engine.GetMainLoop() is SceneTree tree ? tree.Root : null;
    }

    private static string GetAssemblyDirectory()
    {
        return Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) ?? string.Empty;
    }

    private static float RandomKoreanPitchScale()
    {
        var octaves = 2.0 * (0.96 + (Random.Shared.NextDouble() * 0.19));
        return (float)Math.Pow(2.0, octaves);
    }

    private static float RandomLatinPitchScale(int index, int count, bool isQuestion)
    {
        double octaves;
        if (isQuestion && index >= count * 0.8)
        {
            octaves = (Random.Shared.NextDouble() * 0.35) + ((index - (index * 0.8)) * 0.1) + 2.1;
        }
        else if (isQuestion)
        {
            octaves = (Random.Shared.NextDouble() * 0.35) + 2.0;
        }
        else
        {
            octaves = (Random.Shared.NextDouble() * 0.35) + 2.3;
        }

        return (float)Math.Pow(2.0, octaves);
    }

    private readonly record struct PlaybackClip(AudioStream Stream, float PitchScale);
}
