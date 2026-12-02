
public enum Zone
{
    End,
    Maison,
    Residence,
    Depotoire,
    Usine,
    Sewers,
    GrotteCache,
    Foundry
}
public static class ZoneManager
{
    private static Zone zoneCourante;

    public static bool MaZoneTrigger(Zone zone)
    {
        if (zoneCourante != zone)
        {
            zoneCourante = zone;
            return true;
        }
        return false;
    }
}
