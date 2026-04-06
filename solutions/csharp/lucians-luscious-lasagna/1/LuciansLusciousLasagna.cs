class Lasagna
{
    private int _cookTime = 40;
    private int _layerTime = 2;

    // TODO: define the 'ExpectedMinutesInOven()' method
    public int ExpectedMinutesInOven()
    {
        return _cookTime;
    }

    // TODO: define the 'RemainingMinutesInOven()' method
    public int RemainingMinutesInOven(int pastTime)
    {
        return _cookTime - pastTime;
    }

    // TODO: define the 'PreparationTimeInMinutes()' method
    public int PreparationTimeInMinutes(int lasagnaLayers)
    {
        return _layerTime * lasagnaLayers;
    }

    // TODO: define the 'ElapsedTimeInMinutes()' method
    public int ElapsedTimeInMinutes(int numLayers, int pastTime)
    {
        return _layerTime * numLayers + pastTime;
    }
}
