using System.Diagnostics;
using System.Text.Json;
using System.Threading;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;

string inputFolder = Path.Combine(Environment.CurrentDirectory, "images-input");
string outputSequential = Path.Combine(Environment.CurrentDirectory, "images-output-sequentiel");
string outputParallel = Path.Combine(Environment.CurrentDirectory, "images-output-parallel");
string urlsJsonPath = Path.Combine(Environment.CurrentDirectory, "urls.json");

int[] targetHeights = { 1080, 720, 480 };

Console.WriteLine("--optimisation des images--");

// lire urls.json puis telecharger les images dans images-input
if (File.Exists(urlsJsonPath))
{
    List<string> urls = ReadUrlsFromJson(urlsJsonPath);
    if (urls.Count > 0)
    {
        Console.WriteLine($"urls trouvees dans urls.json : {urls.Count}");
        await DlImagesFromUrl(urls, inputFolder);
    }
    else
    {
        Console.WriteLine("urls.json est vide ou invalide.");
    }
}
else
{
    Console.WriteLine("urls.json introuvable, on utilise les images deja presentes.");
}

// recharger les images locales depuis images-input
List<string> imagePaths = GetInputImages(inputFolder);
if (imagePaths.Count == 0)
{
    Console.WriteLine("aucune image trouvee dans le dossier.");
    return;
}

Console.WriteLine($"images trouvées : {imagePaths.Count}");

// methode sequentielle + mesurer le tempos
long seqMs = Measure("-----version sequentielle", () =>
{
    ProcessSequential(imagePaths, targetHeights, outputSequential);
});

// methode parallele + mesurer le temps
long parMs = Measure("-----version parallel-----", () =>
{
    ProcessParallel(imagePaths, targetHeights, outputParallel);
});

// comparaison des deux versions
Console.WriteLine();
Console.WriteLine("comparaison des deux versions");
Console.WriteLine($"sequentiel: {seqMs} ms");
Console.WriteLine($"parallel: {parMs} ms");
if (parMs > 0)
{
    double speedup = (double)seqMs / parMs;
    Console.WriteLine($"speedup sequentiel vs parallel x{speedup:0.00}");
}



static List<string> GetInputImages(string inputFolder)
{
    if (!Directory.Exists(inputFolder))
    {
        Directory.CreateDirectory(inputFolder);
        Console.WriteLine($"dossier input des images: {inputFolder}");
        return new List<string>();
    } 

    List<string> imagePaths = new List<string>();
    string[] files = Directory.GetFiles(inputFolder);

    foreach (string file in files)
    {
        string extension = Path.GetExtension(file).ToLowerInvariant();
        if (extension == ".jpg" || extension == ".jpeg" || extension == ".png")
        {
            imagePaths.Add(file);
        }
    }

    return imagePaths;
}


// sans optimisation (methode sequentielle) 
static void ProcessSequential(List<string> imagePaths, int[] targetHeights, string outputSequential)
{
    if (!Directory.Exists(outputSequential))
    {
        Directory.CreateDirectory(outputSequential);
    }
    else
    {
        string[] oldFiles = Directory.GetFiles(outputSequential);
        foreach (string oldFile in oldFiles)
        {
            File.Delete(oldFile);
        }
    }

    for (int i = 0; i < imagePaths.Count; i++)
    {
        string imagePath = imagePaths[i];
        foreach (int targetHeight in targetHeights)
        {
            ResizeAndSave(imagePath, targetHeight, outputSequential);
        }
        Console.WriteLine($"[SEQ] image {i + 1}/{imagePaths.Count} :" +imagePath);
    }
}

// avec optimisation (methode async/await et/ou Parallel.ForEach) 
static void ProcessParallel(List<string> imagePaths, int[] targetHeights, string outputFolder)
{
    if (!Directory.Exists(outputFolder))
    {
        Directory.CreateDirectory(outputFolder);
    }
    else
    {
        string[] oldFiles = Directory.GetFiles(outputFolder);
        foreach (string oldFile in oldFiles)
        {
            File.Delete(oldFile);
        }
    }

    int processedCount = 0;
    Parallel.ForEach(imagePaths, imagePath =>
    {
        foreach (int targetHeight in targetHeights)
        {
            ResizeAndSave(imagePath, targetHeight, outputFolder);
        }

        int index = Interlocked.Increment(ref processedCount);
        Console.WriteLine($"[PAR] image {index}/{imagePaths.Count} :" +imagePath);
    });
}


// using imagesharp from https://sixlabors.com/products/imagesharp/
// https://docs.sixlabors.com/articles/imagesharp/?tabs=tabid-2
// for each image, resize and save a version in 1080p, 720p, 480p (targetHeight)
static void ResizeAndSave(string imagePath, int targetHeight, string outputFolder)
{

    using (Image image = Image.Load(imagePath))
    {
        double scale = (double)targetHeight / image.Height;
        int targetWidth = (int)(image.Width * scale);
        image.Mutate(x => x.Resize(targetWidth, targetHeight));
        string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(imagePath);
        string extension = Path.GetExtension(imagePath).ToLowerInvariant();
        string outputName = $"{fileNameWithoutExtension}_{targetHeight}{extension}";
        string outputPath = Path.Combine(outputFolder, outputName);

        image.Save(outputPath);
    }
}

static long Measure(string label, Action action)
{
    Stopwatch sw = Stopwatch.StartNew();
    action();
    sw.Stop();
    Console.WriteLine($"{label} : {sw.ElapsedMilliseconds} ms");
    return sw.ElapsedMilliseconds;
}


static async Task DlImagesFromUrl(List<string> urls, string inputFolder)
{
    Directory.CreateDirectory(inputFolder);

    using HttpClient http = new HttpClient();

    for (int i = 0; i < urls.Count; i++)
    {
        string url = urls[i];

        try
        {
            byte[] data = await http.GetByteArrayAsync(url);
            string outputPath = Path.Combine(inputFolder, $"download_{i + 1}.jpg");
            await File.WriteAllBytesAsync(outputPath, data);
            Console.WriteLine($"downloaded {i + 1}/{urls.Count}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"erreur download ({url}) : {ex.Message}");
        }
    }
}

static List<string> ReadUrlsFromJson(string jsonFilePath)
{
    try
    {
        string json = File.ReadAllText(jsonFilePath);
        List<string>? urls = JsonSerializer.Deserialize<List<string>>(json);
        if (urls == null)
        {
            return new List<string>();
        }

        return urls
            .Where(url => !string.IsNullOrWhiteSpace(url))
            .Select(url => url.Trim())
            .Distinct()
            .ToList();
    }
    catch (Exception ex)
    {
        Console.WriteLine($"erreur lecture json : {ex.Message}");
        return new List<string>();
    }
}