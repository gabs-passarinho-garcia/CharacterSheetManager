namespace CharacterSheetManager.Features.Characters.Domain.Enums;

public enum CharacterType
{
    PlayerCharacter, // PC
    NonPlayerCharacter, // NPC comum
    Enemy, // Inimigo padrão (Soldado)
    Boss, // Chefe (Elite/Campeão)
    Villain // Vilão (aquele que usa Pontos de Ultima e escala)
}