namespace CharacterSheetManager.Features.Characters.Domain.ValueObjects;

public record CharacterDemographics(
    string? Gender,
    int? Age,
    double? HeightInMeters
);