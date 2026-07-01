using MagicVilla.Data;
using MagicVilla.Dtos;
using MagicVilla.Logging;
using MagicVilla.Models;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;

namespace MagicVilla.Controllers;

[ApiController]
[Route("api/villas")]
// [ApiVersion("1.0")]
public class VillaAPIController : ControllerBase
{
    
    private readonly ApplicationDbContext _db;
    public VillaAPIController(ApplicationDbContext db)
    {
        _db = db;
    }
    
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public ActionResult<IEnumerable<VillaDTO>> GetVillas()
    {
        return Ok(_db.Villas.ToList());
    }

    [HttpGet("{id:int}", Name = "GetVilla")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<VillaDTO> GetVilla(int id)
    {
        if (id == 0)
        {
            return BadRequest();
        }
        var villa = _db.Villas.FirstOrDefault(v => v.Id == id);
        if (villa == null)
        {
            return NotFound();
        }
        return Ok(villa);
    }
    
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public ActionResult<VillaDTO> CreateVilla([FromBody] VillaDTO villaDTO)
    {
        if (_db.Villas.FirstOrDefault(u => u.Name.ToLower() == villaDTO.Name.ToLower()) != null)
        {
            ModelState.AddModelError("CustomError", "Villa name already exists!");
            return BadRequest(ModelState);
        }
        if (villaDTO == null)
        {
            return BadRequest(villaDTO);
        }

        if (villaDTO.Id > 0)
        {
            return StatusCode(StatusCodes.Status500InternalServerError);
        }

        Villa model = new()
        {
            Id = villaDTO.Id,
            Name = villaDTO.Name,
            Details = villaDTO.Details,
            Rate = villaDTO.Rate,
            Sqft = villaDTO.Sqft,
            Occupancy = villaDTO.Occupancy,
            ImageUrl = villaDTO.ImageUrl,
            Amenity = villaDTO.Amenity
        };
        _db.Villas.Add(model);
        _db.SaveChanges();
        
        return CreatedAtRoute("GetVilla", new { id = villaDTO.Id }, villaDTO);
    }

    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [HttpDelete("{id:int}", Name = "DeleteVilla")]
    public IActionResult DeleteVilla(int id)
    {
        if (id == 0)
        {
            return BadRequest();
        }
        var villa = _db.Villas.FirstOrDefault(u => u.Id == id);
        if (villa == null)
        {
            return NotFound();
        }
        _db.Villas.Remove(villa);
        _db.SaveChanges();
        return NoContent();
    }
    
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [HttpPut("{id:int}", Name = "UpdateVilla")]
    public IActionResult UpdateVilla(int id, [FromBody] VillaDTO villaDTO)
    {
        if (villaDTO == null || id != villaDTO.Id)
        {
            return BadRequest();
        }
        Villa model = new()
        {
            Id = villaDTO.Id,
            Name = villaDTO.Name,
            Details = villaDTO.Details,
            Rate = villaDTO.Rate,
            Sqft = villaDTO.Sqft,
            Occupancy = villaDTO.Occupancy,
            ImageUrl = villaDTO.ImageUrl,
            Amenity = villaDTO.Amenity
        };
        _db.Villas.Update(model);
        _db.SaveChanges();
        
        return NoContent();
    }
    
    [HttpPatch("{id:int}", Name = "UpdatePartialVilla")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult UpdatePartialVilla(int id, JsonPatchDocument<VillaDTO> patchDTO)
    {
        if (patchDTO == null || id == 0)
        {
            return BadRequest();
        }

        var villa = _db.Villas.FirstOrDefault(u => u.Id == id);
    
        if (villa == null)
        {
            return NotFound(); 
        }
    
        VillaDTO villaDTO = new()
        {
            Id = villa.Id,
            Name = villa.Name,
            Details = villa.Details,
            Rate = villa.Rate,
            Sqft = villa.Sqft,
            Occupancy = villa.Occupancy,
            ImageUrl = villa.ImageUrl,
            Amenity = villa.Amenity
        };
    
        patchDTO.ApplyTo(villaDTO, ModelState);
    
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        villa.Name = villaDTO.Name;
        villa.Details = villaDTO.Details;
        villa.Rate = villaDTO.Rate;
        villa.Sqft = villaDTO.Sqft;
        villa.Occupancy = villaDTO.Occupancy;
        villa.ImageUrl = villaDTO.ImageUrl;
        villa.Amenity = villaDTO.Amenity;

        _db.Villas.Update(villa);
        _db.SaveChanges();

        return NoContent();
    }

}
    