using BaseLib.Config;

namespace AlecsAA.AlecsAACode;

public class AlecsAAConfig : SimpleModConfig
{
    [ConfigSection("Card Additions")]
    public static bool ClawMachine { get; set; } = true;
    public static bool Conjure { get; set; } = true;
    public static bool Doppelganger { get; set; } = true;
    public static bool Flick { get; set; } = true;
    public static bool Freefall { get; set; } = true;
    public static bool Hammers { get; set; } = true;
    public static bool Retrograde { get; set; } = true;
    public static bool TurbulentTakeoff { get; set; } = true;
    public static bool Vitrify { get; set; } = true;
    
    [ConfigSection("Card Adjustments")]
    public static bool Claw { get; set; } = true;
    public static bool CrashLanding { get; set; } = true;
    public static bool DrumOfBattle { get; set; } = true;
    public static bool ForgottenRitual { get; set; } = true;
    public static bool Genesis { get; set; } = true;
    public static bool Loop { get; set; } = true;
    public static bool OneForAll { get; set; } = true;
    public static bool PoisonedStab { get; set; } = true;
    public static bool Slice { get; set; } = false;
    public static bool SpectrumShift { get; set; } = true;

    [ConfigSection("Relic Additions")]
    public static bool ChampionBelt { get; set; } = true;
    public static bool DeathWhistle { get; set; } = true;
    public static bool DuVuDoll { get; set; } = true;
    public static bool JestersHood { get; set; } = true;
    public static bool Matryoshka { get; set; } = true;
    public static bool SolarPanel { get; set; } = true;
    public static bool VolatileMemory { get; set; } = true;
    public static bool WristBlade { get; set; } = true;
}