using Architecture_M;
using System;

[Serializable]
public class GameSave : GameSaveBase
{
    public EconomicNCSave Economic = new();
    public RecordNCSave Record = new();
}
