using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Dapper;
using HandlebarsDotNet;
using SitioWeb.Models;
using SitioWeb.Utils;

public class SiteGenerator
{
    private readonly string _connectionString;

    public SiteGenerator(string connectionString)
    {
        _connectionString = connectionString;
    }

    public async Task GenerateAsync()
    {
        try
        {
            using var conn = new SqlConnection(_connectionString);

            
            var persona = conn.QueryFirst<Persona>("SELECT TOP 1 * FROM InformacionPersonal");
            var abuelos = conn.Query<Abuelos>("SELECT * FROM Abuelos WHERE IdInformacionPersonal = @id", new { id = persona.Id }).ToList();
            var pasatiempos = conn.Query<PasaTiempos>("SELECT * FROM Pasatiempos").ToList();
            var youtubers = conn.Query<Youtubers>("SELECT * FROM YoutubersFavoritos").ToList();
            var animes = conn.Query<AnimesSerie>("SELECT * FROM AnimesSeries").ToList();
            var redes = conn.Query<RedSocial>("SELECT * FROM RedesSociales").ToList();

            // --- Descargar imágenes ---
            await DownloadImagesAsync(
                abuelos.Select(a => a.FotoUrl)
                .Concat(pasatiempos.Select(p => p.ImagenUrl))
                .Concat(youtubers.Select(y => y.LogoUrl))
                .Concat(animes.Select(a => a.PortadaUrl))
            );

            // --- Helper para obtener filename de URLs ---
            Handlebars.RegisterHelper("getFilename", (output, context, args) =>
            {
                if (args.Length == 0 || args[0] == null)
                {
                    output.WriteSafeString("");
                    return;
                }

                var s = args[0]?.ToString() ?? string.Empty;
                try
                {
                    if (!string.IsNullOrWhiteSpace(s) && Uri.TryCreate(s, UriKind.Absolute, out var uri))
                        output.WriteSafeString(Path.GetFileName(uri.LocalPath));
                    else
                        output.WriteSafeString(s);
                }
                catch
                {
                    output.WriteSafeString(s);
                }
            });

            
            var pages = new List<PageDefinition>
            {
              new PageDefinition
{
    TemplatePath = "Diseño/Persona.html",
    OutputPath = "Website/Pages/persona.html",
    CssFile = "Persona.css",
    Model = new
    {
        persona.Nombre,
        persona.Apellido,
        FechaNacimiento = persona.FechaNacimiento.ToString("yyyy-MM-dd"),
        persona.Descripcion,
        persona.FotoUrl,
        Abuelos = abuelos,
        Redes = redes
    }
},

                new PageDefinition
                {
                    TemplatePath = "Diseño/Pasatiempos.html",
                    OutputPath = "Website/Pages/pasatiempos.html",
                    CssFile = "PasaTiempos.css",
                    Model = new { Pasatiempos = pasatiempos }
                },
                new PageDefinition
                {
                    TemplatePath = "Diseño/Youtubers.html",
                    OutputPath = "Website/Pages/youtubers.html",
                    CssFile = "Youtubers.css",
                    Model = new { Youtubers = youtubers }
                },
                new PageDefinition
                {
                    TemplatePath = "Diseño/Animes.html",
                    OutputPath = "Website/Pages/animes.html",
                    CssFile = "AnimesSeries.css",
                    Model = new { Animes = animes }
                },
                new PageDefinition
                {
                    TemplatePath = "Diseño/Contacto.html",
                    OutputPath = "Website/Pages/contacto.html",
                    CssFile = "Contacto.css",
                    Model = new { }
                }
            };

            foreach (var page in pages)
            {
                // Leer plantilla de la página
                var template = File.ReadAllText(page.TemplatePath);
                var compiled = Handlebars.Compile(template);
                var body = compiled(page.Model);

                // Ajustar imágenes (opcional)
                body = System.Text.RegularExpressions.Regex.Replace(
                    body,
                    "<img([^>]+)>",
                    "<img$1 width=\"300\" height=\"200\" style=\"object-fit: cover; border-radius: 10px;\">"
                );

                // Leer y compilar layout
                var layoutTemplate = File.ReadAllText("Diseño/layout.html");
                var layoutCompiled = Handlebars.Compile(layoutTemplate);

                // Generar HTML final
                var finalHtml = layoutCompiled(new
                {
                    titulo = page.Model.GetType().GetProperty("titulo")?.GetValue(page.Model),
                    body,
                    year = DateTime.Now.Year,
                    cssFile = page.CssFile
                });

                // Guardar HTML
                Directory.CreateDirectory(Path.GetDirectoryName(page.OutputPath)!);
                File.WriteAllText(page.OutputPath, finalHtml);
            }




            // --- Guardar JSON ---
            FileHelpers.SaveJson("Website/data", "persona.json", persona);
            FileHelpers.SaveJson("Website/data", "abuelos.json", abuelos);
            FileHelpers.SaveJson("Website/data", "pasatiempos.json", pasatiempos);
            FileHelpers.SaveJson("Website/data", "youtubers.json", youtubers);
            FileHelpers.SaveJson("Website/data", "animes.json", animes);
            FileHelpers.SaveJson("Website/data", "redes.json", redes);

            Logger.Info("Sitio generado correctamente.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error generando sitio: " + ex);
        }
    }

    private async Task DownloadImagesAsync(IEnumerable<string> urls)
    {
        var folder = Path.Combine("Website", "Assets", "img");
        Directory.CreateDirectory(folder);

        using var http = new HttpClient();
        foreach (var url in urls.Where(u => !string.IsNullOrEmpty(u)))
        {
            try
            {
                var uri = new Uri(url);
                var fileName = Path.GetFileName(uri.LocalPath);
                var path = Path.Combine(folder, fileName);

                if (File.Exists(path)) continue;

                var bytes = await http.GetByteArrayAsync(uri);
                await File.WriteAllBytesAsync(path, bytes);
            }
            catch (Exception ex)
            {
                Logger.Error($"No se pudo descargar {url}: {ex.Message}");
            }
        }

    }
}

