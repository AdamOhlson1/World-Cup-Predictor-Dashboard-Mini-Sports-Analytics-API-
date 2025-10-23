using System.Globalization;
using CsvHelper;
using CsvHelper.Configuration;
using CsvHelper.Configuration.Attributes;
using Microsoft.EntityFrameworkCore;
using WorldCupPredictor.API.Data;
using WorldCupPredictor.API.Models;

namespace WorldCupPredictor.API.Services
{
  public class OpenFootballService
  {
    private readonly AppDbContext _dbContext;
    private readonly IWebHostEnvironment _env;

    public OpenFootballService(AppDbContext dbContext, IWebHostEnvironment env)
    {
      _dbContext = dbContext;
      _env = env;
    }

    // Importera allt på nytt om du vill återställa databasen
    public async Task ImportTeamsAndTournaments()
    {
      var basePath = Path.Combine(_env.ContentRootPath, "Data");

      await ImportTournaments(Path.Combine(basePath, "tournaments.csv"));
      await ImportTeams(Path.Combine(basePath, "teams.csv"));
      await ImportTeamExtras(Path.Combine(basePath, "TeamInfo.csv"));   // Rank + CountryCode
      await ImportTeamTrophies(Path.Combine(basePath, "trophies.csv")); // WorldCupWins
    }

    public async Task ImportMatches()
    {
      var basePath = Path.Combine(_env.ContentRootPath, "Data");
      await ImportMatchesFromCsv(Path.Combine(basePath, "matches.csv"));
    }

    private async Task ImportTournaments(string filePath)
    {
      var config = new CsvConfiguration(CultureInfo.InvariantCulture)
      {
        HasHeaderRecord = true,
        MissingFieldFound = null,
        HeaderValidated = null,
        IgnoreBlankLines = true
      };

      using var reader = new StreamReader(filePath);
      using var csv = new CsvReader(reader, config);

      var records = csv.GetRecords<TournamentCsv>().ToList();

      foreach (var record in records)
      {
        if (!_dbContext.Tournaments.Any(t => t.Year == record.Year && t.Name == record.Name))
        {
          _dbContext.Tournaments.Add(new Tournament
          {
            Year = record.Year,
            Host = record.Host,
            Name = record.Name
          });
        }
      }

      await _dbContext.SaveChangesAsync();
    }

    private async Task ImportTeams(string filePath)
    {
      var config = new CsvConfiguration(CultureInfo.InvariantCulture)
      {
        HasHeaderRecord = true,
        MissingFieldFound = null,
        HeaderValidated = null,
        IgnoreBlankLines = true
      };

      using var reader = new StreamReader(filePath);
      using var csv = new CsvReader(reader, config);

      var records = csv.GetRecords<TeamCsv>().Select(r => r.TeamName).Distinct().ToList();

      foreach (var teamName in records)
      {
        if (!_dbContext.Teams.Any(t => t.Name == teamName))
        {
          _dbContext.Teams.Add(new Team { Name = teamName });
        }
      }

      await _dbContext.SaveChangesAsync();
    }

    private async Task ImportTeamExtras(string filePath)
    {
      var config = new CsvConfiguration(CultureInfo.InvariantCulture)
      {
        HasHeaderRecord = true,
        MissingFieldFound = null,
        HeaderValidated = null,
        IgnoreBlankLines = true
      };

      using var reader = new StreamReader(filePath);
      using var csv = new CsvReader(reader, config);

      var records = csv.GetRecords<TeamExtraCsv>().ToList();

      foreach (var record in records)
      {
        var team = await _dbContext.Teams.FirstOrDefaultAsync(t => t.Id == record.Id);
        if (team != null)
        {
          team.CountryCode = record.CountryCode;
          team.Rank = record.Rank;
        }
      }

      await _dbContext.SaveChangesAsync();
    }

    // Ny metod för att importera WorldCupWins
    private async Task ImportTeamTrophies(string filePath)
    {
      var config = new CsvConfiguration(CultureInfo.InvariantCulture)
      {
        HasHeaderRecord = true,
        MissingFieldFound = null,
        HeaderValidated = null,
        IgnoreBlankLines = true
      };

      using var reader = new StreamReader(filePath);
      using var csv = new CsvReader(reader, config);

      var records = csv.GetRecords<TeamTrophyCsv>().ToList();

      foreach (var record in records)
      {
        var team = await _dbContext.Teams.FirstOrDefaultAsync(t => t.Id == record.Id);
        if (team != null)
        {
          team.WorldCupWins = record.Wins;
        }
      }

      await _dbContext.SaveChangesAsync();
    }

    private async Task ImportMatchesFromCsv(string filePath)
    {
      if (!File.Exists(filePath))
        throw new FileNotFoundException($"CSV-filen hittades inte: {filePath}");

      var config = new CsvConfiguration(CultureInfo.InvariantCulture)
      {
        HasHeaderRecord = true,
        MissingFieldFound = null,
        HeaderValidated = null,
        IgnoreBlankLines = true
      };

      using var reader = new StreamReader(filePath);
      using var csv = new CsvReader(reader, config);

      var records = csv.GetRecords<MatchCsv>().ToList();

      foreach (var record in records)
      {
        DateTime? parsedDate = null;
        if (!string.IsNullOrWhiteSpace(record.Date))
        {
          if (DateTime.TryParse(record.Date, out var dateValue))
            parsedDate = dateValue;
        }

        var homeTeam = await _dbContext.Teams.FirstOrDefaultAsync(t => t.Name == record.HomeTeam);
        if (homeTeam == null)
        {
          homeTeam = new Team { Name = record.HomeTeam };
          _dbContext.Teams.Add(homeTeam);
          await _dbContext.SaveChangesAsync();
        }

        var awayTeam = await _dbContext.Teams.FirstOrDefaultAsync(t => t.Name == record.AwayTeam);
        if (awayTeam == null)
        {
          awayTeam = new Team { Name = record.AwayTeam };
          _dbContext.Teams.Add(awayTeam);
          await _dbContext.SaveChangesAsync();
        }

        bool exists = await _dbContext.Matches.AnyAsync(m =>
            m.TournamentYear == record.TournamentYear &&
            m.HomeTeamId == homeTeam.Id &&
            m.AwayTeamId == awayTeam.Id
        );

        if (!exists)
        {
          _dbContext.Matches.Add(new Match
          {
            TournamentYear = record.TournamentYear,
            HomeTeamId = homeTeam.Id,
            AwayTeamId = awayTeam.Id,
            HomeGoals = record.Score1 ?? 0,
            AwayGoals = record.Score2 ?? 0,
            HomeTeamName = record.HomeTeam,
            AwayTeamName = record.AwayTeam,
          });
        }
      }

      await _dbContext.SaveChangesAsync();
    }

    // CSV-modeller
    private class TournamentCsv
    {
      public int Year { get; set; }
      public string Host { get; set; } = "";
      public string Name { get; set; } = "";
    }

    private class TeamCsv
    {
      public string TeamName { get; set; } = "";
    }

    private class TeamExtraCsv
    {
      public int Id { get; set; }
      public string CountryCode { get; set; } = "";
      public int? Rank { get; set; }
    }

    private class TeamTrophyCsv
    {
      public int Id { get; set; }
      public int Wins { get; set; }
    }

    private class MatchCsv
    {
      [Name("TournamentYear")]
      public int TournamentYear { get; set; }

      [Name("Team1")]
      public string HomeTeam { get; set; } = "";

      [Name("Team2")]
      public string AwayTeam { get; set; } = "";

      [Name("Score1")]
      public int? Score1 { get; set; }

      [Name("Score2")]
      public int? Score2 { get; set; }

      [Name("Date")]
      public string? Date { get; set; }
    }
  }
}
