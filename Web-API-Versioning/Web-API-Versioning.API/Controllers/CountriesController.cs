using Microsoft.AspNetCore.Mvc;
using Web_API_Versioning.API.Models;

namespace Web_API_Versioning.API.Controllers;

[ApiController]
[Route("api")]
public sealed class CountriesController : ControllerBase
{
    private static readonly Country[] Countries =
    [
        new(1, "New Zealand", "Wellington", "Oceania", 5_223_100, "NZD"),
        new(2, "Australia", "Canberra", "Oceania", 27_122_411, "AUD"),
        new(3, "Japan", "Tokyo", "Asia", 123_900_000, "JPY"),
        new(4, "Canada", "Ottawa", "North America", 41_528_680, "CAD"),
        new(5, "France", "Paris", "Europe", 68_605_616, "EUR")
    ];

    [HttpGet("v1/countries")]
    [ProducesResponseType<IEnumerable<CountryV1Response>>(StatusCodes.Status200OK)]
    public ActionResult<IEnumerable<CountryV1Response>> GetV1()
    {
        return Ok(Countries.Select(ToV1Response));
    }

    [HttpGet("v1/countries/{id:int}")]
    [ProducesResponseType<CountryV1Response>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<CountryV1Response> GetV1ById(int id)
    {
        var country = Countries.FirstOrDefault(country => country.Id == id);
        return country is null ? NotFound() : Ok(ToV1Response(country));
    }

    [HttpGet("v2/countries")]
    [ProducesResponseType<IEnumerable<CountryV2Response>>(StatusCodes.Status200OK)]
    public ActionResult<IEnumerable<CountryV2Response>> GetV2()
    {
        return Ok(Countries.Select(ToV2Response));
    }

    [HttpGet("v2/countries/{id:int}")]
    [ProducesResponseType<CountryV2Response>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<CountryV2Response> GetV2ById(int id)
    {
        var country = Countries.FirstOrDefault(country => country.Id == id);
        return country is null ? NotFound() : Ok(ToV2Response(country));
    }

    private static CountryV1Response ToV1Response(Country country) =>
        new(country.Id, country.Name, country.Capital);

    private static CountryV2Response ToV2Response(Country country) =>
        new(country.Id, country.Name, country.Capital, country.Region, country.Population, country.Currency);
}
