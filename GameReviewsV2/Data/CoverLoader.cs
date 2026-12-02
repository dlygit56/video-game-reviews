using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace GameReviews.Data;

/// <summary>
/// Загружает обложку игры. Порядок поиска:
///   1) games.cover_url — ссылка http(s):// ИЛИ путь к файлу (абсолютный, либо имя файла из папки Covers);
///   2) Covers\{id игры}.jpg / .jpeg / .png / .webp рядом с программой.
/// Если ничего не найдено — возвращает null, и в карточке показывается заглушка с первой буквой названия.
/// </summary>
public static class CoverLoader
{
    private static readonly Dictionary<string, ImageSource?> Cache = new();
    private static readonly string[] Extensions = { ".jpg", ".jpeg", ".png", ".webp" };

    public static string CoversDir { get; } = Path.Combine(AppContext.BaseDirectory, "Covers");

    public static ImageSource? Load(long gameId, string? cover)
    {
        var key = gameId + "|" + cover;
        if (Cache.TryGetValue(key, out var cached))
            return cached;

        ImageSource? image = null;
        try
        {
            image = Create(gameId, cover);
        }
        catch
        {
            // битая ссылка или файл — просто показываем заглушку
        }

        Cache[key] = image;
        return image;
    }

    private static ImageSource? Create(long gameId, string? cover)
    {
        if (!string.IsNullOrWhiteSpace(cover))
        {
            cover = cover.Trim();

            if (Uri.TryCreate(cover, UriKind.Absolute, out var uri) &&
                (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps))
                return FromUri(uri);

            var path = ResolveFile(cover);
            if (path != null)
                return FromUri(new Uri(path));
        }

        foreach (var ext in Extensions)
        {
            var path = Path.Combine(CoversDir, gameId + ext);
            if (File.Exists(path))
                return FromUri(new Uri(path));
        }

        return null;
    }

    private static string? ResolveFile(string value)
    {
        if (Path.IsPathRooted(value))
            return File.Exists(value) ? value : null;

        var inCovers = Path.Combine(CoversDir, value);
        if (File.Exists(inCovers)) return inCovers;

        var nearExe = Path.Combine(AppContext.BaseDirectory, value);
        return File.Exists(nearExe) ? nearExe : null;
    }

    private static BitmapImage FromUri(Uri uri)
    {
        var bmp = new BitmapImage();
        bmp.BeginInit();
        bmp.UriSource = uri;
        bmp.CacheOption = BitmapCacheOption.OnLoad;   // файл не блокируется после загрузки
        bmp.DecodePixelWidth = 400;                   // не держим в памяти гигантские картинки
        bmp.EndInit();
        if (!bmp.IsDownloading)
            bmp.Freeze();                             // из интернета заморозить нельзя, пока идёт загрузка
        return bmp;
    }
}
