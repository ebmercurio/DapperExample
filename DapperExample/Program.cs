using Dapper;
using DapperExample;
using Microsoft.Data.Sqlite;
using PokeApiNet;
using System.Text.Json;


var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<PokeApiClient>();
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend",
        policy =>
        {
            policy.WithOrigins("http://localhost:5173").AllowAnyHeader().AllowAnyMethod();
        });
});
var app = builder.Build();
app.UseCors("AllowFrontend");

app.MapPost("/addPokemon/{name}", async (string name, PokeApiClient client) => {
    try
    {
        var ct = new CancellationToken();
        var pokemon = await client.GetResourceAsync<Pokemon>(name, ct);
        
        //var typesJson = JsonSerializer.Serialize(pokemon.Types.)
        var sql = "INSERT INTO Pokemon (Name, Height) VALUES (@Name, @Height)";
        var createPokemonTbl = "CREATE TABLE IF NOT EXISTS Pokemon ( Name TEXT PRIMARY KEY, Height INTEGER )";

        var connectionString = "Data Source=myPokemon.db";

        using var connection = new SqliteConnection(connectionString);
        await connection.OpenAsync(ct);

        await connection.ExecuteAsync(createPokemonTbl);
        await connection.ExecuteAsync(sql, new { Name = pokemon.Name, Height = pokemon.Height });

        return Results.Created($"/{name}", pokemon);
    } catch (Exception ex)
    {
        Console.WriteLine(ex.Message);
        return Results.Empty;
    }
});

app.MapGet("/myPokedex", async () =>
{
    var sql = "SELECT * FROM Pokemon";

    var connectionString = "Data Source=myPokemon.db";
    using var connection = new SqliteConnection(connectionString);
    await connection.OpenAsync();

    var pokemon = await connection.QueryAsync<PokemonModel>(sql);
    if (pokemon == null)
    {
        return Results.NotFound();
    }
    return Results.Ok(pokemon);
});

app.Run();
