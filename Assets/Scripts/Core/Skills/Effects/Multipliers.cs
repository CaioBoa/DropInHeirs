using Autobattler2D.Core;
using System;

public enum MultiplierType
{
    Current,  
    Max  
}

[Serializable]
public struct Multipliers
{
    public StatType Stat;
    public float value;
    public MultiplierType Type;
}