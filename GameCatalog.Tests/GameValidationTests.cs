using System.ComponentModel.DataAnnotations;
using GameCatalog.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace GameCatalog.Tests;

[TestClass]
public class GameValidationTests
{
    [TestMethod]
    public void Valid_game_passes_validation()
    {
        var results = Validate(CreateValidGame());

        Assert.AreEqual(0, results.Count);
    }

    [TestMethod]
    public void Empty_title_fails_validation()
    {
        var game = CreateValidGame();
        game.Title = string.Empty;

        var results = Validate(game);

        Assert.IsTrue(results.Any(result =>
            result.MemberNames.Contains(nameof(Game.Title))));
    }

    [TestMethod]
    public void Title_longer_than_one_hundred_characters_fails_validation()
    {
        var game = CreateValidGame();
        game.Title = new string('A', 101);

        var results = Validate(game);

        Assert.IsTrue(results.Any(result =>
            result.MemberNames.Contains(nameof(Game.Title))));
    }

    [DataTestMethod]
    [DataRow(1969)]
    [DataRow(2101)]
    public void Year_outside_supported_range_fails_validation(int year)
    {
        var game = CreateValidGame();
        game.Year = year;

        var results = Validate(game);

        Assert.IsTrue(results.Any(result =>
            result.MemberNames.Contains(nameof(Game.Year))));
    }

    [DataTestMethod]
    [DataRow(-0.1)]
    [DataRow(10.1)]
    public void Rating_outside_zero_to_ten_fails_validation(double rating)
    {
        var game = CreateValidGame();
        game.Rating = rating;

        var results = Validate(game);

        Assert.IsTrue(results.Any(result =>
            result.MemberNames.Contains(nameof(Game.Rating))));
    }

    private static Game CreateValidGame() => new()
    {
        Title = "Example Game",
        Developer = "Example Studio",
        Genre = "RPG",
        Year = 2025,
        Rating = 8.5
    };

    private static List<ValidationResult> Validate(Game game)
    {
        var results = new List<ValidationResult>();
        Validator.TryValidateObject(
            game,
            new ValidationContext(game),
            results,
            validateAllProperties: true);

        return results;
    }
}
