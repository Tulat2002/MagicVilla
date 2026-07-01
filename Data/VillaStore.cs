using MagicVilla.Dtos;

namespace MagicVilla.Data;

public class VillaStore
{
    public static List<VillaDTO> villaList = new List<VillaDTO>
    {
        new VillaDTO { Id = 1, Name = "Pool View", Occupancy = 400, Sqft = 5 },
        new VillaDTO { Id = 2, Name = "Beach View", Occupancy = 600, Sqft = 7 },
    };
}