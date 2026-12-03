using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Media;

namespace GameReviews.Data;

public static class RatingFormat
{
    private static SolidColorBrush Make(string hex)
    {
        var b = new SolidColorBrush((Color)ColorConverter.ConvertFromString(hex)!);
        b.Freeze();
        return b;
    }

    // Цвета оценок (те же значения продублированы в App.xaml для подвала)
    private static readonly SolidColorBrush Fire = Make("#FF7A2F");   // 🔥 шедевр
    private static readonly SolidColorBrush Good = Make("#4ADE80");   // 👍 хорошо
    private static readonly SolidColorBrush Meh = Make("#FACC15");    // 🍺 на любителя
    private static readonly SolidColorBrush Soso = Make("#A3B1C6");   // 😐 так себе
    private static readonly SolidColorBrush Bad = Make("#F87171");    // 👎 не советую
    private static readonly SolidColorBrush None = Make("#8B93A7");   // нет оценок

    /// <summary>0 — нет оценок, 1 — худшая, 5 — лучшая.</summary>
    private static int Tier(decimal score) => score switch
    {
        <= 0m => 0,
        >= 9m => 5,
        >= 7m => 4,
        >= 5m => 3,
        >= 3m => 2,
        _ => 1
    };

    // Те же пять значков, что и на tijoe.net/game-reviews
    public static string Emoji(decimal score) => Tier(score) switch
    {
        0 => "▫️",
        5 => "🔥",
        4 => "👍",
        3 => "🍺",
        2 => "😐",
        _ => "👎"
    };

    public static string Label(decimal score) => Tier(score) switch
    {
        0 => "Нет оценок",
        5 => "Шедевр",
        4 => "Хорошо",
        3 => "На любителя",
        2 => "Так себе",
        _ => "Не советую"
    };

    public static Brush BrushFor(decimal score) => Tier(score) switch
    {
        0 => None,
        5 => Fire,
        4 => Good,
        3 => Meh,
        2 => Soso,
        _ => Bad
    };

    public static string Text(decimal score) =>
        score <= 0m ? "—" : score.ToString("0.0", CultureInfo.InvariantCulture);
}

public record Genre(short Id, string Name);

public record AppUser(long Id, string Username, string Email, string RoleCode, DateTime CreatedAt)
{
    public bool IsCritic => RoleCode == "critic";
    public bool IsAdmin => RoleCode == "admin";
    public string RoleName => RoleCode switch
    {
        "admin" => "Администратор",
        "critic" => "Критик",
        _ => "Пользователь"
    };
}

public record GameItem(
    long Id, string Title, string? Description, DateTime? ReleaseDate,
    decimal RatingAvg, int ReviewsCount, string Genres, string? CoverUrl)
{
    public string Emoji => RatingFormat.Emoji(RatingAvg);
    public string RatingText => RatingFormat.Text(RatingAvg);
    public string RatingLabel => RatingFormat.Label(RatingAvg);
    public Brush RatingBrush => RatingFormat.BrushFor(RatingAvg);

    /// <summary>Обложка (null, если не задана или не найдена — тогда показывается заглушка).</summary>
    public ImageSource? Cover => CoverLoader.Load(Id, CoverUrl);

    /// <summary>Первая буква названия — для заглушки вместо обложки.</summary>
    public string Initial
    {
        get
        {
            foreach (var ch in Title)
                if (char.IsLetterOrDigit(ch))
                    return char.ToUpperInvariant(ch).ToString();
            return "?";
        }
    }

    public string Year => ReleaseDate?.Year.ToString() ?? "";
    public string Subtitle
    {
        get
        {
            var parts = new List<string>();
            if (!string.IsNullOrEmpty(Year)) parts.Add(Year);
            if (!string.IsNullOrEmpty(Genres)) parts.Add(Genres);
            parts.Add($"рецензий: {ReviewsCount}");
            return string.Join(" · ", parts);
        }
    }
}

public record ReviewItem(
    long Id, long GameId, string GameTitle, long CriticId, string Critic,
    string? Title, string Body, short StatusId, string StatusName,
    short? Score, DateTime CreatedAt, int Views)
{
    public string Emoji => Score is null ? "▫️" : RatingFormat.Emoji(Score.Value);
    public string ScoreText => Score is null ? "—" : $"{Score}/10";
    public string ScoreLabel => Score is null ? "Нет оценки" : RatingFormat.Label(Score.Value);
    public Brush ScoreBrush => Score is null ? RatingFormat.BrushFor(0m) : RatingFormat.BrushFor(Score.Value);
    public string DisplayTitle => string.IsNullOrWhiteSpace(Title) ? $"Рецензия на {GameTitle}" : Title!;
    public string Meta => $"{Critic} · {CreatedAt.ToLocalTime():dd.MM.yyyy} · просмотров: {Views}";
    public bool IsPublished => StatusId == 2;
    public bool ShowStatus => StatusId != 2;

    public bool CanEdit => Session.Current is { } u && u.Id == CriticId;
    public bool CanModerate => Session.Current?.IsAdmin == true;
    public bool CanDelete => CanEdit || CanModerate;
    public string ToggleStatusText => IsPublished ? "Скрыть" : "Опубликовать";
}

public record CriticStat(string Username, int ReviewsCount, decimal AvgScore)
{
    public string Emoji => RatingFormat.Emoji(AvgScore);
    public string AvgText => RatingFormat.Text(AvgScore);
    public Brush RatingBrush => RatingFormat.BrushFor(AvgScore);
}

public record ViewedReview(long ReviewId, string GameTitle, string? ReviewTitle, DateTime ViewedAt)
{
    public string DisplayTitle => string.IsNullOrWhiteSpace(ReviewTitle) ? $"Рецензия на {GameTitle}" : ReviewTitle!;
    public string When => ViewedAt.ToLocalTime().ToString("dd.MM.yyyy HH:mm");
}

public record UserRow(long Id, string Username, string Email, string RoleCode, short RoleId, int ReviewsCount)
{
    public string RoleName => RoleCode switch
    {
        "admin" => "Администратор",
        "critic" => "Критик",
        _ => "Пользователь"
    };
}
