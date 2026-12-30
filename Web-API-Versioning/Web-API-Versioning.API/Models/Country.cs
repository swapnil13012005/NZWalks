namespace Web_API_Versioning.API.Models;

public sealed record Country(
    int Id,
    string Name,
    string Capital,
    string Region,
    long Population,
    string Currency);

public sealed record CountryV1Response(
    int Id,
    string Name,
    string Capital);

public sealed record CountryV2Response(
    int Id,
    string Name,
    string Capital,
    string Region,
    long Population,
    string Currency);
