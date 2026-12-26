// +---------------------------------------------------------------------------+
// |                                                                           |
// |       MadChess is developed by Erik Madsen.  Copyright 2012 - 2026.       |
// |       MadChess is free software.  It is distributed under the MIT         |
// |       license.  See LICENSE.md file for details.                          |
// |       See https://www.madchess.net/ for user and developer guides.        |
// |                                                                           |
// +---------------------------------------------------------------------------+


#pragma warning disable IDE0047
namespace ErikTheCoder.MadChess.Engine.Config;


public sealed class EvaluationConfig
{
    // ReSharper disable ConvertToConstant.Global
    // ReSharper disable FieldCanBeMadeReadOnly.Global
    // ReSharper disable RedundantDefaultMemberInitializer

    // Material
    public int MgPawnMaterial = 100;
    public int EgPawnMaterial = 192;
    public int MgKnightMaterial = 361;
    public int EgKnightMaterial = 742;
    public int MgBishopMaterial = 397;
    public int EgBishopMaterial = 767;
    public int MgRookMaterial = 478;
    public int EgRookMaterial = 1363;
    public int MgQueenMaterial = 1219;
    public int EgQueenMaterial = 2365;
    public int EgMaterialDisadvantagePawns = 139;
    public int EgMaterialDisadvantageAtLeastOnePawn = 180;

    // Passed Pawns
    public int PassedPawnPowerPer128 = 348;
    public int MgPassedPawnScalePer128 = 174;
    public int EgPassedPawnScalePer128 = 205;
    public int MgFreePassedPawnScalePer128 = 187;
    public int EgFreePassedPawnScalePer128 = 464;
    public int MgConnectedPassedPawnScalePer128 = 2;
    public int EgConnectedPassedPawnScalePer128 = 88;
    public int EgKingEscortedPassedPawn = 21;
    public int UnstoppablePassedPawn => EgQueenMaterial - (2 * EgPawnMaterial); // Incentivize engine to promote pawns.

    // King Safety
    public int MgKingSafetyPowerPer128 = 287;
    public int MgKingSafetyScalePer128 = 14;
    public int MgKingSafetyKnightAttackOuterRingPer8 = 28;
    public int MgKingSafetyKnightAttackInnerRingPer8 = 21;
    public int MgKingSafetyKnightProximityPer8 = 1;
    public int MgKingSafetyBishopAttackOuterRingPer8 = 10;
    public int MgKingSafetyBishopAttackInnerRingPer8 = 26;
    public int MgKingSafetyBishopProximityPer8 = 1;
    public int MgKingSafetyRookAttackOuterRingPer8 = 14;
    public int MgKingSafetyRookAttackInnerRingPer8 = 18;
    public int MgKingSafetyRookProximityPer8 = 5;
    public int MgKingSafetyQueenAttackOuterRingPer8 = 17;
    public int MgKingSafetyQueenAttackInnerRingPer8 = 15;
    public int MgKingSafetyQueenProximityPer8 = 13;
    public int MgKingSafetyAttackerSemiOpenFilePer8 = 11;
    public int MgKingSafetyDefenderSemiOpenFilePer8 = 21;
    public int MgKingSafetyPawnShieldPer8 = 15;
    public int MgKingSafetyDefendingPiecesPer8 = 17;

    // Pawn Location
    public int MgPawnAdvancement = -5;
    public int EgPawnAdvancement = 19;
    public int MgPawnSquareCentrality = 17;
    public int EgPawnSquareCentrality = -34;
    public int MgPawnFileCentrality = -15;
    public int EgPawnFileCentrality = 24;
    public int MgPawnCorner = -9;
    public int EgPawnCorner = 16;

    // Knight Location 
    public int MgKnightAdvancement = 0;
    public int EgKnightAdvancement = 16;
    public int MgKnightSquareCentrality = 5;
    public int EgKnightSquareCentrality = 17;
    public int MgKnightFileCentrality = 1;
    public int EgKnightFileCentrality = -4;
    public int MgKnightCorner = -3;
    public int EgKnightCorner = -24;

    // Bishop Location
    public int MgBishopAdvancement = -2;
    public int EgBishopAdvancement = 7;
    public int MgBishopSquareCentrality = 13;
    public int EgBishopSquareCentrality = 3;
    public int MgBishopFileCentrality = -9;
    public int EgBishopFileCentrality = 9;
    public int MgBishopCorner = 1;
    public int EgBishopCorner = -3;

    // Rook Location
    public int MgRookAdvancement = 7;
    public int EgRookAdvancement = 12;
    public int MgRookSquareCentrality = -22;
    public int EgRookSquareCentrality = 8;
    public int MgRookFileCentrality = 18;
    public int EgRookFileCentrality = -11;
    public int MgRookCorner = -3;
    public int EgRookCorner = -5;

    // Queen Location
    public int MgQueenAdvancement = -18;
    public int EgQueenAdvancement = 31;
    public int MgQueenSquareCentrality = -1;
    public int EgQueenSquareCentrality = 13;
    public int MgQueenFileCentrality = -2;
    public int EgQueenFileCentrality = -5;
    public int MgQueenCorner = 3;
    public int EgQueenCorner = -9;

    // King Location
    public int MgKingAdvancement = 7;
    public int EgKingAdvancement = 29;
    public int MgKingSquareCentrality = 16;
    public int EgKingSquareCentrality = 5;
    public int MgKingFileCentrality = 5;
    public int EgKingFileCentrality = 14;
    public int MgKingCorner = 5;
    public int EgKingCorner = 4;

    // Piece Mobility
    public int PieceMobilityPowerPer128 = 88;
    public int MgKnightMobilityScale = 58;
    public int EgKnightMobilityScale = 134;
    public int MgBishopMobilityScale = 63;
    public int EgBishopMobilityScale = 198;
    public int MgRookMobilityScale = 106;
    public int EgRookMobilityScale = 147;
    public int MgQueenMobilityScale = 100;
    public int EgQueenMobilityScale = 339;

    // Pawn Structure
    public int MgIsolatedPawn = 14;
    public int EgIsolatedPawn = 41;
    public int MgDoubledPawn = 21;
    public int EgDoubledPawn = 23;

    // Threats
    public int MgPawnThreatenMinor = 37;
    public int EgPawnThreatenMinor = 44;
    public int MgPawnThreatenMajor = 58;
    public int EgPawnThreatenMajor = 34;
    public int MgMinorThreatenMajor = 48;
    public int EgMinorThreatenMajor = 46;

    // Minor Pieces
    public int MgBishopPair = 23;
    public int EgBishopPair = 166;
    public int MgKnightOutpost = 33;
    public int EgKnightOutpost = 33;
    public int MgBishopOutpost = 39;
    public int EgBishopOutpost = 21;

    // Major Pieces
    // ReSharper disable InconsistentNaming
    public int MgRook7thRank = 8;
    public int EgRook7thRank = 26;
    // ReSharper restore InconsistentNaming

    // Limit Strength
    public bool LimitedStrength = false;
    public int LsPassedPawnsPer128 = 128;
    public int LsKingSafetyPer128 = 128;
    public int LsPieceLocationPer128 = 128;
    public int LsPieceMobilityPer128 = 128;
    public int LsPawnStructurePer128 = 128;
    public int LsThreatsPer128 = 128;
    public int LsMinorPiecesPer128 = 128;
    public int LsMajorPiecesPer128 = 128;
    // ReSharper restore FieldCanBeMadeReadOnly.Global
    // ReSharper restore ConvertToConstant.Global


    public void Set(EvaluationConfig copyFromConfig)
    {
        // Copy material values.
        MgPawnMaterial = copyFromConfig.MgPawnMaterial;
        EgPawnMaterial = copyFromConfig.EgPawnMaterial;
        MgKnightMaterial = copyFromConfig.MgKnightMaterial;
        EgKnightMaterial = copyFromConfig.EgKnightMaterial;
        MgBishopMaterial = copyFromConfig.MgBishopMaterial;
        EgBishopMaterial = copyFromConfig.EgBishopMaterial;
        MgRookMaterial = copyFromConfig.MgRookMaterial;
        EgRookMaterial = copyFromConfig.EgRookMaterial;
        MgQueenMaterial = copyFromConfig.MgQueenMaterial;
        EgQueenMaterial = copyFromConfig.EgQueenMaterial;
        EgMaterialDisadvantagePawns = copyFromConfig.EgMaterialDisadvantagePawns;
        EgMaterialDisadvantageAtLeastOnePawn = copyFromConfig.EgMaterialDisadvantageAtLeastOnePawn;

        // Copy passed pawn values.
        PassedPawnPowerPer128 = copyFromConfig.PassedPawnPowerPer128;
        MgPassedPawnScalePer128 = copyFromConfig.MgPassedPawnScalePer128;
        EgPassedPawnScalePer128 = copyFromConfig.EgPassedPawnScalePer128;
        MgFreePassedPawnScalePer128 = copyFromConfig.MgFreePassedPawnScalePer128;
        EgFreePassedPawnScalePer128 = copyFromConfig.EgFreePassedPawnScalePer128;
        MgConnectedPassedPawnScalePer128 = copyFromConfig.MgConnectedPassedPawnScalePer128;
        EgConnectedPassedPawnScalePer128 = copyFromConfig.EgConnectedPassedPawnScalePer128;
        EgKingEscortedPassedPawn = copyFromConfig.EgKingEscortedPassedPawn;

        // Copy king safety values.
        MgKingSafetyPowerPer128 = copyFromConfig.MgKingSafetyPowerPer128;
        MgKingSafetyScalePer128 = copyFromConfig.MgKingSafetyScalePer128;
        MgKingSafetyKnightAttackOuterRingPer8 = copyFromConfig.MgKingSafetyKnightAttackOuterRingPer8;
        MgKingSafetyKnightAttackInnerRingPer8 = copyFromConfig.MgKingSafetyKnightAttackInnerRingPer8;
        MgKingSafetyKnightProximityPer8 = copyFromConfig.MgKingSafetyKnightProximityPer8;
        MgKingSafetyBishopAttackOuterRingPer8 = copyFromConfig.MgKingSafetyBishopAttackOuterRingPer8;
        MgKingSafetyBishopAttackInnerRingPer8 = copyFromConfig.MgKingSafetyBishopAttackInnerRingPer8;
        MgKingSafetyBishopProximityPer8 = copyFromConfig.MgKingSafetyBishopProximityPer8;
        MgKingSafetyRookAttackOuterRingPer8 = copyFromConfig.MgKingSafetyRookAttackOuterRingPer8;
        MgKingSafetyRookAttackInnerRingPer8 = copyFromConfig.MgKingSafetyRookAttackInnerRingPer8;
        MgKingSafetyRookProximityPer8 = copyFromConfig.MgKingSafetyRookProximityPer8;
        MgKingSafetyQueenAttackOuterRingPer8 = copyFromConfig.MgKingSafetyQueenAttackOuterRingPer8;
        MgKingSafetyQueenAttackInnerRingPer8 = copyFromConfig.MgKingSafetyQueenAttackInnerRingPer8;
        MgKingSafetyQueenProximityPer8 = copyFromConfig.MgKingSafetyQueenProximityPer8;
        MgKingSafetyAttackerSemiOpenFilePer8 = copyFromConfig.MgKingSafetyAttackerSemiOpenFilePer8;
        MgKingSafetyDefenderSemiOpenFilePer8 = copyFromConfig.MgKingSafetyDefenderSemiOpenFilePer8;
        MgKingSafetyPawnShieldPer8 = copyFromConfig.MgKingSafetyPawnShieldPer8;
        MgKingSafetyDefendingPiecesPer8 = copyFromConfig.MgKingSafetyDefendingPiecesPer8;

        // Copy piece location values.
        MgPawnAdvancement = copyFromConfig.MgPawnAdvancement;
        EgPawnAdvancement = copyFromConfig.EgPawnAdvancement;
        MgPawnSquareCentrality = copyFromConfig.MgPawnSquareCentrality;
        EgPawnSquareCentrality = copyFromConfig.EgPawnSquareCentrality;
        MgPawnFileCentrality = copyFromConfig.MgPawnFileCentrality;
        EgPawnFileCentrality = copyFromConfig.EgPawnFileCentrality;
        MgPawnCorner = copyFromConfig.MgPawnCorner;
        EgPawnCorner = copyFromConfig.EgPawnCorner;

        MgKnightAdvancement = copyFromConfig.MgKnightAdvancement;
        EgKnightAdvancement = copyFromConfig.EgKnightAdvancement;
        MgKnightSquareCentrality = copyFromConfig.MgKnightSquareCentrality;
        EgKnightSquareCentrality = copyFromConfig.EgKnightSquareCentrality;
        MgKnightFileCentrality = copyFromConfig.MgKnightFileCentrality;
        EgKnightFileCentrality = copyFromConfig.EgKnightFileCentrality;
        MgKnightCorner = copyFromConfig.MgKnightCorner;
        EgKnightCorner = copyFromConfig.EgKnightCorner;

        MgBishopAdvancement = copyFromConfig.MgBishopAdvancement;
        EgBishopAdvancement = copyFromConfig.EgBishopAdvancement;
        MgBishopSquareCentrality = copyFromConfig.MgBishopSquareCentrality;
        EgBishopSquareCentrality = copyFromConfig.EgBishopSquareCentrality;
        MgBishopFileCentrality = copyFromConfig.MgBishopFileCentrality;
        EgBishopFileCentrality = copyFromConfig.EgBishopFileCentrality;
        MgBishopCorner = copyFromConfig.MgBishopCorner;
        EgBishopCorner = copyFromConfig.EgBishopCorner;

        MgRookAdvancement = copyFromConfig.MgRookAdvancement;
        EgRookAdvancement = copyFromConfig.EgRookAdvancement;
        MgRookSquareCentrality = copyFromConfig.MgRookSquareCentrality;
        EgRookSquareCentrality = copyFromConfig.EgRookSquareCentrality;
        MgRookFileCentrality = copyFromConfig.MgRookFileCentrality;
        EgRookFileCentrality = copyFromConfig.EgRookFileCentrality;
        MgRookCorner = copyFromConfig.MgRookCorner;
        EgRookCorner = copyFromConfig.EgRookCorner;

        MgQueenAdvancement = copyFromConfig.MgQueenAdvancement;
        EgQueenAdvancement = copyFromConfig.EgQueenAdvancement;
        MgQueenSquareCentrality = copyFromConfig.MgQueenSquareCentrality;
        EgQueenSquareCentrality = copyFromConfig.EgQueenSquareCentrality;
        MgQueenFileCentrality = copyFromConfig.MgQueenFileCentrality;
        EgQueenFileCentrality = copyFromConfig.EgQueenFileCentrality;
        MgQueenCorner = copyFromConfig.MgQueenCorner;
        EgQueenCorner = copyFromConfig.EgQueenCorner;

        MgKingAdvancement = copyFromConfig.MgKingAdvancement;
        EgKingAdvancement = copyFromConfig.EgKingAdvancement;
        MgKingSquareCentrality = copyFromConfig.MgKingSquareCentrality;
        EgKingSquareCentrality = copyFromConfig.EgKingSquareCentrality;
        MgKingFileCentrality = copyFromConfig.MgKingFileCentrality;
        EgKingFileCentrality = copyFromConfig.EgKingFileCentrality;
        MgKingCorner = copyFromConfig.MgKingCorner;
        EgKingCorner = copyFromConfig.EgKingCorner;

        // Copy piece mobility values.
        PieceMobilityPowerPer128 = copyFromConfig.PieceMobilityPowerPer128;
        MgKnightMobilityScale = copyFromConfig.MgKnightMobilityScale;
        EgKnightMobilityScale = copyFromConfig.EgKnightMobilityScale;
        MgBishopMobilityScale = copyFromConfig.MgBishopMobilityScale;
        EgBishopMobilityScale = copyFromConfig.EgBishopMobilityScale;
        MgRookMobilityScale = copyFromConfig.MgRookMobilityScale;
        EgRookMobilityScale = copyFromConfig.EgRookMobilityScale;
        MgQueenMobilityScale = copyFromConfig.MgQueenMobilityScale;
        EgQueenMobilityScale = copyFromConfig.EgQueenMobilityScale;

        // Copy pawn structure values.
        MgIsolatedPawn = copyFromConfig.MgIsolatedPawn;
        EgIsolatedPawn = copyFromConfig.EgIsolatedPawn;
        MgDoubledPawn = copyFromConfig.MgDoubledPawn;
        EgDoubledPawn = copyFromConfig.EgDoubledPawn;

        // Copy threat values.
        MgPawnThreatenMinor = copyFromConfig.MgPawnThreatenMinor;
        EgPawnThreatenMinor = copyFromConfig.EgPawnThreatenMinor;
        MgPawnThreatenMajor = copyFromConfig.MgPawnThreatenMajor;
        EgPawnThreatenMajor = copyFromConfig.EgPawnThreatenMajor;
        MgMinorThreatenMajor = copyFromConfig.MgMinorThreatenMajor;
        EgMinorThreatenMajor = copyFromConfig.EgMinorThreatenMajor;

        // Copy minor piece values.
        MgBishopPair = copyFromConfig.MgBishopPair;
        EgBishopPair = copyFromConfig.EgBishopPair;
        MgKnightOutpost = copyFromConfig.MgKnightOutpost;
        EgKnightOutpost = copyFromConfig.EgKnightOutpost;
        MgBishopOutpost = copyFromConfig.MgBishopOutpost;
        EgBishopOutpost = copyFromConfig.EgBishopOutpost;

        // Copy major piece values.
        MgRook7thRank = copyFromConfig.MgRook7thRank;
        EgRook7thRank = copyFromConfig.EgRook7thRank;

        // Copy limit strength values.
        LimitedStrength = copyFromConfig.LimitedStrength;
        LsPassedPawnsPer128 = copyFromConfig.LsPassedPawnsPer128;
        LsKingSafetyPer128 = copyFromConfig.LsKingSafetyPer128;
        LsPieceLocationPer128 = copyFromConfig.LsPieceLocationPer128;
        LsPieceMobilityPer128 = copyFromConfig.LsPieceMobilityPer128;
        LsPawnStructurePer128 = copyFromConfig.LsPawnStructurePer128;
        LsThreatsPer128 = copyFromConfig.LsThreatsPer128;
        LsMinorPiecesPer128 = copyFromConfig.LsMinorPiecesPer128;
        LsMajorPiecesPer128 = copyFromConfig.LsMajorPiecesPer128;
    }
}