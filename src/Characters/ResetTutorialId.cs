namespace Firefall.Characters;

/// <summary>
/// Native Character::Commands::ResetTutorialId, metadata ID 220.
/// The first native stack argument is stored as a DWORD at +0x28; its tutorial ID meaning is inferred.
/// Its range and wire format are unknown. The native diagnostic checks the inherited
/// target's low byte, not this field, and does not reject construction.
/// </summary>
public readonly record struct ResetTutorialId(ulong Target, uint TutorialId)
{
    public const ushort MessageId = 220;
    public const int TargetOffset = 0x18;
    public const int TutorialIdOffset = 0x28;
    [Obsolete("Not a recovered tutorial ID bound; the native diagnostic checks the target's low byte.")]
    public const uint MinimumTutorialId = 1;
    [Obsolete("Not a recovered tutorial ID bound; the native diagnostic checks the target's low byte.")]
    public const uint MaximumTutorialId = 14;
}
