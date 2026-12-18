namespace AntiCrasher;

internal enum FlagReason
{
    InvalidPacketLength,
    InvalidClientPacketType,
    InvalidServerPacketType,
    UnauthorizedServerPacketFromNonHost,

    UnusedWelcomeReceivedPacket,
    UnusedPingPongPacket,
    UnusedColorChangeRequestPacket,
    UnusedRequestGameStartedCooldownPacket,
    UnusedVoiceDataPacket,
    UnusedPhysicsObjectSnapshotPacket,
    UnusedSyncObjectPacket,
    UnusedTryBuyItemPacket,
    
    UnusedWelcomePacketFromHost,
    UnusedLobbyMapUpdatePacketFromHost,
    UnusedLobbyStartPacketFromHost,
    UnusedSendToLobbyPacketFromHost,
    UnusedGameStartedCooldownPacketFromHost,
    UnusedVoiceDataPacketFromHost,


    FrozenPunchPlayerPacket,
    FrozenUseItemPacket,
    FrozenTryDropItemPacket,
    FrozenTryInteractPacket,
    FrozenPlayerDamagePacket,
    FrozenCrabDamagePacket,
    FrozenButtonPressedPacket,


    InvalidButtonPressedPacket,


    LongChatMessagePacket,


    InvalidPlayerPositionPacket,
    InvalidPlayerPositionPacketFromHost,

    InvalidPlayerRotationPacket,
    InvalidPlayerRotationPacketFromHost,

    InvalidPlayerAnimationPacket,
    InvalidPlayerAnimationPacketFromHost,


    InvalidPlayerDamagePacket,
    InvalidPlayerDamagePacketFromHost,

    InvalidPlayerDiedPacket,

    InvalidPunchPlayerPacket,
    InvalidPunchPlayerPacketFromHost,

    InvalidCrabDamagePacket,


    InvalidUseItemPacket,
    InvalidUseItemPacketFromHost
}