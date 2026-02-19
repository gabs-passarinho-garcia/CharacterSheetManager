// File: backend/src/Features/Characters/Domain/Entities/Character.cs

using CharacterSheetManager.Features.Characters.Domain.Enums;
using CharacterSheetManager.Features.Characters.Domain.ValueObjects;

namespace CharacterSheetManager.Features.Characters.Domain.Entities;

/// <summary>
/// Represents the core identity of a tabletop RPG character.
/// </summary>
public record Character(
    Guid Id,
    Guid PlayerId,
    CharacterType Type,
    string Name,
    string Lore,
    Uri? AvatarUri,
    CharacterDemographics Demographics
);