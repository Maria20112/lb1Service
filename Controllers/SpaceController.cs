using lb1.Models;
using lb1.Services;
using Microsoft.AspNetCore.Mvc;

namespace lb1.Controllers;

[ApiController]
[Route("[controller]")]
public class SpaceController : ControllerBase
{
    public SpaceController()
    {
    }

    // GET all action
    [HttpGet]
    public ActionResult<List<Space>> GetAll() => SpaceService.GetAll();

    // GET by Id action
    [HttpGet("{id}")]
    public ActionResult<Space> Get(int id)
    {
        var space = SpaceService.Get(id);

        if(space == null)
            return NotFound();

        return space;
    }

    // POST action
    [HttpPost]
    public IActionResult Create(Space space)
    {            
        SpaceService.Add(space);
        return CreatedAtAction(nameof(Get), new { id = space.Id }, space);
    }

    // PUT action
    [HttpPut("{id}")]
    public IActionResult Update(int id, Space space)
    {
        if (id != space.Id)
            return BadRequest();
            
        var existingSpace = SpaceService.Get(id);
        if(existingSpace is null)
            return NotFound();
    
        SpaceService.Update(space);           
    
        return NoContent();
    }

    // DELETE action
    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var space = SpaceService.Get(id);
    
        if (space is null)
            return NotFound();
        
        SpaceService.Delete(id);
    
        return NoContent();
    }
}