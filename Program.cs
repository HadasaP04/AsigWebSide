using Dapper;
using HandlebarsDotNet;
using Microsoft.Data.SqlClient;
using System.Text.Json;
using AsigWebSide.Models;

Directory.CreateDirectory("Webside\\Pages");
Directory.CreateDirectory("Webside\\Data");

var connectionString = "Data Source=PC-HADASAPACHEC;Initial Catalog=AsigWebSide;Integrated Security=True;Trust Server Certificate=True";
using var connection = new SqlConnection(connectionString);

// == FAMILIA ===
var familia = connection.Query<Familia>("SELECT * FROM Familia").ToList();
var templateFamilia = File.ReadAllText("Templates\\Familia.html");
var htmlContenidoFamilia = Handlebars.Compile(templateFamilia)(new { Familia = familia });

File.WriteAllText("Webside\\Data\\Familia.json", JsonSerializer.Serialize(familia, new JsonSerializerOptions { WriteIndented = true }));

Console.WriteLine("✅ Contenido de Familia compilado");

// === SOBRE MI ====
var sobreMi = connection.Query<SobreMi>("SELECT * FROM SobreMi").ToList();
var socialLink = connection.Query<SocialLink>("SELECT * FROM SocialLink").ToList();
var LineaTiempo = connection.Query<LineaTiempo>("SELECT * FROM LineaTiempo").ToList();
var modelSobreMi = new
{
    SobreMi = sobreMi.Select(x => new {
        x.PersonaID,
        x.Nombre,
        x.Apellido,
        FechaNacimiento = x.FechaNacimiento.ToString("dd/MM/yyyy"),
        x.DescripcionPerfil,
        x.ImagenPrinURL,
        x.ImagenSecURL
    }).ToList(),
    SocialLink = socialLink,
    TimelineEvents = LineaTiempo,
    FamiliaPanelContent = htmlContenidoFamilia 
};

var templateSobreMi = File.ReadAllText("Templates\\SobreMi.html");
var htmlSobreMi = Handlebars.Compile(templateSobreMi)(modelSobreMi); 


File.WriteAllText("Webside\\Pages\\SobreMi.html", htmlSobreMi);
File.WriteAllText("Webside\\Data\\SobreMi.json", JsonSerializer.Serialize(modelSobreMi, new JsonSerializerOptions { WriteIndented = true }));

Console.WriteLine("✅ Página SobreMi generada");


// === PASATIEMPOS ===
var pasatiempos = connection.Query<Pasatiempo>("SELECT * FROM Pasatiempo").ToList();
var pasatiempoImagenes = connection.Query<PasatiempoImagen>("SELECT * FROM PasatiempoImagen").ToList();

foreach (var p in pasatiempos)
{
    p.Imagenes = pasatiempoImagenes.Where(i => i.PasatiempoID == p.PasatiempoID)
                                   .Select(i => i.UrlImagen).ToList();
}

var templatePasatiempos = File.ReadAllText("Templates\\Pasatiempos.html");
var htmlPasatiempos = Handlebars.Compile(templatePasatiempos)(new { Pasatiempos = pasatiempos });

File.WriteAllText("Webside\\Pages\\Pasatiempos.html", htmlPasatiempos);
File.WriteAllText("Webside\\Data\\Pasatiempos.json", JsonSerializer.Serialize(pasatiempos, new JsonSerializerOptions { WriteIndented = true }));

Console.WriteLine("✅ Página Pasatiempos generada");

// === YOUTUBERS ===
var youtubers = connection.Query<Youtuber>("SELECT * FROM Youtuber").ToList();
var templateYoutubers = File.ReadAllText("Templates\\Youtubers.html");
var htmlYoutubers = Handlebars.Compile(templateYoutubers)(new { Youtubers = youtubers });

File.WriteAllText("Webside\\Pages\\Youtubers.html", htmlYoutubers);
File.WriteAllText("Webside\\Data\\Youtubers.json", JsonSerializer.Serialize(youtubers, new JsonSerializerOptions { WriteIndented = true }));

Console.WriteLine("✅ Página Youtubers generada");

// === SERIES ANIME ===
var seriesAnime = connection.Query<SerieAnime>("SELECT * FROM SerieAnime").ToList();
var templateSeriesAnime = File.ReadAllText("Templates\\SeriesAnime.html");
var htmlSeriesAnime = Handlebars.Compile(templateSeriesAnime)(new { SeriesAnime = seriesAnime });

File.WriteAllText("Webside\\Pages\\SeriesAnime.html", htmlSeriesAnime);
File.WriteAllText("Webside\\Data\\SeriesAnime.json", JsonSerializer.Serialize(seriesAnime, new JsonSerializerOptions { WriteIndented = true }));

Console.WriteLine("✅ Página SeriesAnime generada");

// === CONTACTO ===

var templatePath = "Templates\\Contacto.html";
var outputPath = "Webside\\Pages\\Contacto.html";
var templateContacto = File.ReadAllText(templatePath);
var compileContacto = Handlebars.Compile(templateContacto);
var htmlContacto = compileContacto(new { });

File.WriteAllText(outputPath, htmlContacto);

Console.WriteLine("✅ Página Contacto generada");