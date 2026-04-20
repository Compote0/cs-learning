using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Xml.Linq;

Console.OutputEncoding = Encoding.UTF8;

List<Album> sourceAlbums = SeedAlbums();

Console.WriteLine("conversion avec prévisualisation");
Console.WriteLine("source de données : List<Album> ");
Console.WriteLine("cible de données : CSV/JSON/XML");

Console.Write("recherche(titre/artiste/genre) | vide= tout : ");
string termeRecherche = (Console.ReadLine() ?? string.Empty).Trim().ToLowerInvariant();

Console.WriteLine();
Console.WriteLine("Tri des résultats :");
Console.WriteLine("1 - Titre asc, puis Id desc");
Console.WriteLine("2 - Année desc, puis Titre asc");
Console.WriteLine("3 - Artiste asc, puis Titre asc");
Console.Write("Choix : ");
string choixTri = Console.ReadLine() ?? "1";

var query =
    from album in sourceAlbums
    where string.IsNullOrWhiteSpace(termeRecherche)
          || album.Title.ToLowerInvariant().Contains(termeRecherche)
          || album.Artist.ToLowerInvariant().Contains(termeRecherche)
          || album.Genre.ToLowerInvariant().Contains(termeRecherche)
    select album;

IEnumerable<Album> tries = choixTri switch
{
    "2" => query.OrderByDescending(a => a.Year).ThenBy(a => a.Title),
    "3" => query.OrderBy(a => a.Artist).ThenBy(a => a.Title),
    _ => query.OrderBy(a => a.Title).ThenByDescending(a => a.Id)
};

List<Album> resultats = tries.ToList();

Console.WriteLine();
Console.WriteLine($"result : {resultats.Count}");
if (resultats.Count == 0)
{
    Console.WriteLine("Aucun album.");
    return;
}

Console.WriteLine("Prévisualisation :");
foreach (Album a in resultats)
{
    Console.WriteLine($"{a.Id,2} | {a.Title,-22} | {a.Artist,-14} | {a.Year} | {a.Genre,-10} | {a.Price,7:0.00} EUR");
}

Console.WriteLine();
Console.WriteLine("bonus choix des champs à exporter :");
Console.WriteLine("1-Id, 2-Title, 3-Artist, 4-Year, 5-Genre, 6-Price");
Console.Write("Saisie (ex: 1,2,4) - vide = tous : ");
string saisieChamps = Console.ReadLine() ?? string.Empty;
List<string> champs = ResolveFields(saisieChamps);

Console.WriteLine();
Console.WriteLine("format : 1-CSV  2-JSON  3-XML");
Console.Write("choix du format: ");
string choixFormat = Console.ReadLine() ?? "1";
string extension = choixFormat switch
{
    "2" => "json",
    "3" => "xml",
    _ => "csv"
};

string nomFichier = $"export_albums_{DateTime.Now:yyyyMMdd_HHmmss}.{extension}";
string outputPath = Path.Combine(Environment.CurrentDirectory, nomFichier);
Export(resultats, champs, extension, outputPath);

Console.WriteLine();
Console.WriteLine($"export successful: {outputPath}");

static List<Album> SeedAlbums() =>
[
    new Album(1, "Random Access Memories", "Daft Punk", 2013, "Electro", 14.99m),
    new Album(2, "Discovery", "Daft Punk", 2001, "Electro", 12.49m),
    new Album(3, "Thriller", "Michael Jackson", 1982, "Pop", 10.99m),
    new Album(4, "Back in Black", "AC/DC", 1980, "Rock", 9.99m),
    new Album(5, "Nevermind", "Nirvana", 1991, "Grunge", 11.49m),
    new Album(6, "25", "Adele", 2015, "Pop", 13.29m),
    new Album(7, "After Hours", "The Weeknd", 2020, "R&B", 15.99m),
    new Album(8, "The Dark Side of the Moon", "Pink Floyd", 1973, "Rock", 12.99m),
    new Album(9, "Future Nostalgia", "Dua Lipa", 2020, "Pop", 13.99m),
    new Album(10, "Hybrid Theory", "Linkin Park", 2000, "Nu Metal", 9.49m)
];

static List<string> ResolveFields(string input)
{
    Dictionary<string, string> map = new()
    {
        ["1"] = "Id",
        ["2"] = "Title",
        ["3"] = "Artist",
        ["4"] = "Year",
        ["5"] = "Genre",
        ["6"] = "Price"
    };

    if (string.IsNullOrWhiteSpace(input))
    {
        return map.Values.ToList();
    }

    List<string> fields = input
        .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
        .Where(map.ContainsKey)
        .Select(key => map[key])
        .Distinct()
        .ToList();

    return fields.Count > 0 ? fields : map.Values.ToList();
}

static void Export(List<Album> data, List<string> fields, string format, string path)
{
    switch (format)
    {
        case "json":
            ExportJson(data, fields, path);
            break;
        case "xml":
            ExportXml(data, fields, path);
            break;
        default:
            ExportCsv(data, fields, path);
            break;
    }
}

static void ExportCsv(List<Album> data, List<string> fields, string path)
{
    StringBuilder sb = new();
    sb.AppendLine(string.Join(";", fields));

    foreach (Album album in data)
    {
        List<string> row = fields
            .Select(field => EscapeCsv(GetValue(album, field)))
            .ToList();
        sb.AppendLine(string.Join(";", row));
    }

    File.WriteAllText(path, sb.ToString(), Encoding.UTF8);
}

static void ExportJson(List<Album> data, List<string> fields, string path)
{
    List<Dictionary<string, string>> rows = data
        .Select(album => fields.ToDictionary(field => field, field => GetValue(album, field)))
        .ToList();

    string json = JsonSerializer.Serialize(rows, new JsonSerializerOptions { WriteIndented = true });
    File.WriteAllText(path, json, Encoding.UTF8);
}

static void ExportXml(List<Album> data, List<string> fields, string path)
{
    XElement root = new("Albums",
        data.Select(album => new XElement("Album",
            fields.Select(field => new XElement(field, GetValue(album, field))))
        )
    );

    XDocument doc = new(root);
    doc.Save(path);
}

static string GetValue(Album album, string field) => field switch
{
    "Id" => album.Id.ToString(),
    "Title" => album.Title,
    "Artist" => album.Artist,
    "Year" => album.Year.ToString(),
    "Genre" => album.Genre,
    "Price" => album.Price.ToString("0.00", CultureInfo.InvariantCulture),
    _ => string.Empty
};

static string EscapeCsv(string value) => $"\"{value.Replace("\"", "\"\"")}\"";

record Album(int Id, string Title, string Artist, int Year, string Genre, decimal Price);
