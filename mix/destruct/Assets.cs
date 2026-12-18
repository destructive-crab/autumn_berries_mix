using System.Reflection;
using System.Text;
using AsepriteDotNet.Common;
using AsepriteDotNet.IO;
using AsepriteDotNet.Processors;
using destruct.debug;
using destruct.postprocessing;
using Raylib_cs;
using Rectangle = Raylib_cs.Rectangle;

namespace destruct.assets;

public struct TextureFragment
{
    public CachedTexture Texture;
    public Rectangle Rect;
    
    public TextureFragment(CachedTexture texture, Rectangle rect)
    {
        Texture = texture;
        Rect = rect;
    }

    public static TextureFragment Full(CachedTexture texture)
    {
        return new(texture, new(0, 0, texture.Get().Width, texture.Get().Height));
    }
    
    public static TextureFragment FromZeroTo(CachedTexture texture, int w, int h)
    {
        return new(texture, new(0, 0, w, h));
    }
    
    public static TextureFragment WithRect(CachedTexture texture, int x, int y, int w, int h)
    {
        return new(texture, new(x, y, w, h));
    }
}

public abstract class CachedTexture : IDisposable
{
    public abstract Texture2D Get();

    public abstract void Dispose();
}

public sealed class RaylibCachedTexture : CachedTexture
{
    private readonly Texture2D texture;

    public RaylibCachedTexture(string assetPath)
    {
        texture = Raylib.LoadTexture(assetPath);
    }
    
    public RaylibCachedTexture(string fileExtension, byte[] memory)
    {
        texture = Raylib.LoadTextureFromImage(Raylib.LoadImageFromMemory(fileExtension, memory));
    }

    ~RaylibCachedTexture() 
        => Dispose();

    public override Texture2D Get() 
        => texture;

    public override void Dispose() 
        => Raylib.UnloadTexture(texture);
}

public sealed class CachedMusic : IDisposable
{
    public readonly Music Music;

    public CachedMusic(string assetPath)
    {
        Music = Raylib.LoadMusicStream(assetPath);
    }

    public void Dispose()
    {
        Raylib.UnloadMusicStream(Music);
    }
}

public sealed class AsepriteCachedTexture : CachedTexture
{
    private readonly Texture2D texture;
    
    public AsepriteCachedTexture(AsepriteDotNet.Texture texture)
    {
        Image image = Raylib.GenImageColor(texture.Size.Width, texture.Size.Height, Color.Blank);

        for (var i = 0; i < texture.Pixels.Length; i++)
        {
            Rgba32 pixel = texture.Pixels[i];
            Raylib.ImageDrawPixel(ref image, 
                i % texture.Size.Height, 
                i / texture.Size.Width, 
                new(pixel.R, pixel.G, pixel.B, pixel.A));
        }

        this.texture = Raylib.LoadTextureFromImage(image);
    }
    
    public override Texture2D Get() 
        => texture;

    public override void Dispose()
    {
        Raylib.UnloadTexture(texture);
    }
}

public static class Assets
{
    public sealed class CacheContainer<TAsset>
    {
        public delegate TAsset LoadFunction(string path);
        public delegate void UnloadFunction(TAsset path);
        
        private readonly Dictionary<string, TAsset> cache = new();
        private readonly HashSet<string> staticAssets = new();
        
        private LoadFunction load;
        private UnloadFunction unload;

        public CacheContainer(LoadFunction load, UnloadFunction unload)
        {
            this.load = load;
            this.unload = unload;

            if (load == null)
            {
                throw new Exception($"Provided null load function to cache container of {typeof(TAsset).Name}");
            }

            if (unload == null)
            {
                throw new Exception($"Provided null load function to cache container of {typeof(TAsset).Name}");
            }
        }

        public TAsset Load(string path)
        {
            if (string.IsNullOrEmpty(path)) throw new Exception("Null or empty path provided to asset loading");
            
            if (cache.TryGetValue(path, out var c))
                return c;
            
            TAsset asset = load.Invoke(path);
            cache.Add(path, asset);
            
            return asset;
        }

        public void AddToStatic(string path)
        {
            staticAssets.Add(path);
        }

        public void UnloadAll()
        {
            List<string> toRemove = new();
            
            foreach (string key in cache.Keys)
            {
                if (staticAssets.Contains(key)) continue;
                toRemove.Add(key);
            }
            
            foreach (string key in toRemove)
            {
                unload.Invoke(cache[key]);
                cache.Remove(key);
            }
        }

        public void Unload(string path)
        {
            if (!cache.ContainsKey(path))
            {
                LGR.PERR($"Cannot unload asset {typeof(TAsset).Name} from path {path}. No asset found in cache");
                return;
            }
            unload.Invoke(cache[path]);
            cache.Remove(path);
            if (staticAssets.Contains(path)) staticAssets.Remove(path);
        }
    }

    public static readonly CacheContainer<CachedTexture>       Textures;
    public static readonly CacheContainer<AnimationsContainer> AnimationContainers;
    public static readonly CacheContainer<Shader>              Shaders;
    public static readonly CacheContainer<Sound>               Sounds;
    public static readonly CacheContainer<Font>                Fonts;

    private const string AseFileExtensions = ".ase";

    public static Assembly Assembly;

    static Assets()
    {
        Textures            = new(LoadRaylibTexture,       UnloadRaylibTexture);
        AnimationContainers = new(LoadAnimationsContainer, UnloadAnimationsContainer);
        Shaders             = new(LoadShader,              Raylib.UnloadShader);
        Sounds              = new(LoadRaylibSound,         Raylib.UnloadSound);
        Fonts               = new(LoadRaylibFont,          Raylib.UnloadFont);
    }

    private static string LoadEmbeddedText(string path)
    {
        using var stream = Assembly.GetManifestResourceStream(ProcessAssetsPath(path));
        if (stream == null) throw new FileNotFoundException($"No asset with path {path} found in embedded resources");

        using var reader = new StreamReader(stream, Encoding.UTF8);
        return reader.ReadToEnd();
    }

    public static Stream LoadEmbeddedAssetStream(string path)
    {
        Stream? stream = Assembly.GetManifestResourceStream(ProcessAssetsPath(path));
        if (stream == null) throw new FileNotFoundException($"No asset with path {path} found in embedded resources");

        return stream;
    }
    private static byte[] LoadEmbeddedAssetBytes(string path)
    {
        using MemoryStream ms = new MemoryStream();
        LoadEmbeddedAssetStream(path).CopyTo(ms);
        
        return ms.ToArray();
    }

    public static string ProcessAssetsPath(string path) => Assembly.GetName().Name + "." + path;
    
    private static Sound LoadRaylibSound(string path)
    {
        var bytes = LoadEmbeddedAssetBytes(path);
        
        return Raylib.LoadSoundFromWave(Raylib.LoadWaveFromMemory(Path.GetExtension(path), bytes));
    }

    private static Font LoadRaylibFont(string path)
    {
        var bytes = LoadEmbeddedAssetBytes(path);
        return Raylib.LoadFontFromMemory(Path.GetExtension(path), bytes, 32, null, 0);
    }
    
    private static CachedTexture LoadRaylibTexture(string path)
    {
        string assetExtension = Path.GetExtension(path);
        
        if (assetExtension == AseFileExtensions)
        {
            return new AsepriteCachedTexture(SpriteSheetProcessor.Process(AsepriteFileLoader.FromStream(Path.GetFileNameWithoutExtension(path), LoadEmbeddedAssetStream(path)), null).TextureAtlas.Texture);
        }
        
        LGR.PM($"loading texture {path}");
        return new RaylibCachedTexture(assetExtension, LoadEmbeddedAssetBytes(path));
    }

    private static void UnloadRaylibTexture(CachedTexture t) 
        => t.Dispose();

    private static AnimationsContainer LoadAnimationsContainer(string path) 
        => new(AsepriteImporter.ImportClips(path));
    private static void UnloadAnimationsContainer(AnimationsContainer c)
        => c.Dispose();

    private static Shader LoadShader(string path)
    {
        Raylib.LoadShaderFromMemory(null, LoadEmbeddedText(path));
        return Raylib.LoadShader(null, path);
    }

    public static void LoadMusic(string path, out Music music)
    {
        music = Raylib.LoadMusicStreamFromMemory(Path.GetExtension(path), LoadEmbeddedAssetBytes(path));
        music.Looping = true;
    } 
    public static void UnloadMusic(CachedMusic music) => music.Dispose(); 

    public static void UnloadAll()
    {
        AnimationContainers.UnloadAll();
        Textures.UnloadAll();
        Shaders.UnloadAll();
        Sounds.UnloadAll();
    }
}