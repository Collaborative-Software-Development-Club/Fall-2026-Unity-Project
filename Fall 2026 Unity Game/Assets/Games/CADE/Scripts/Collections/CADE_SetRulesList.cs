using UnityEngine;

namespace CADE_SetRulesList
{
    public enum DoubleJumpRules
    {
        PitWinCondition = -8,
        LaunchBush = -7
    }

    public enum WallJumpRules
    {
        LimitedWallJumps = -8
    }

    public enum DashRules
    {
        BouncyBlue = -10, 
        TimeLimit = -9
    }

    public enum StickyRules
    {
        FallDamage = -8
    }
}
