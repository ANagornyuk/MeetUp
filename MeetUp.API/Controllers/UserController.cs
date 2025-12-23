using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MeetUp.Models;
using Newtonsoft.Json;

namespace MeetUp.Controllers;

[Route("api/[controller]")]
[ApiController]
public class UserController : ControllerBase
{
    private readonly UserContext _context;

    public UserController(UserContext context)
    {
        _context = context;
    }
    
    [HttpPost]
    public async Task<ActionResult<User>> PostUser(User user)
    {
        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        return CreatedAtAction("PostUser", new { id = user.Id }, user);
        // return CreatedAtAction(nameof(GetTodoItem), new { id = todoItem.Id }, todoItem);
    }
    
    // [HttpGet]
    // public string GetUser()
    // {
    //     return "Bla";
    // }

    // GET: api/Users
    [HttpGet]
    public async Task<ActionResult<string>> GetUsers()
    {
        List<User> users = await _context.Users.ToListAsync();
        string json = JsonConvert.SerializeObject(users);
        return json;
    }
    
    // GET: api/products
    // [HttpGet]
    // public ActionResult<IEnumerable<User>> GetUsers()
    // {
    //     return Ok(_context.Users.ToString());
    // }
    
    // // GET: api/TodoItems/5
    // // <snippet_GetByID>
    // [HttpGet("{id}")]
    // public async Task<ActionResult<TodoItemDTO>> GetTodoItem(long id)
    // {
    //     var todoItem = await _context.TodoItems.FindAsync(id);
    //
    //     if (todoItem == null)
    //     {
    //         return NotFound();
    //     }
    //
    //     return ItemToDTO(todoItem);
    // }
    // // </snippet_GetByID>
    //
    // // PUT: api/TodoItems/5
    // // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    // // <snippet_Update>
    // [HttpPut("{id}")]
    // public async Task<IActionResult> PutTodoItem(long id, TodoItemDTO todoDTO)
    // {
    //     if (id != todoDTO.Id)
    //     {
    //         return BadRequest();
    //     }
    //
    //     var todoItem = await _context.TodoItems.FindAsync(id);
    //     if (todoItem == null)
    //     {
    //         return NotFound();
    //     }
    //
    //     todoItem.Name = todoDTO.Name;
    //     todoItem.IsComplete = todoDTO.IsComplete;
    //
    //     try
    //     {
    //         await _context.SaveChangesAsync();
    //     }
    //     catch (DbUpdateConcurrencyException) when (!TodoItemExists(id))
    //     {
    //         return NotFound();
    //     }
    //
    //     return NoContent();
    // }
    // </snippet_Update>

    // POST: api/TodoItems
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    // <snippet_Create>
    // [HttpPost]
    // public async Task<ActionResult<TodoItemDTO>> PostTodoItem(TodoItemDTO todoDTO)
    // {
    //     var todoItem = new TodoItem
    //     {
    //         IsComplete = todoDTO.IsComplete,
    //         Name = todoDTO.Name
    //     };
    //
    //     _context.TodoItems.Add(todoItem);
    //     await _context.SaveChangesAsync();
    //
    //     return CreatedAtAction(
    //         nameof(GetTodoItem),
    //         new { id = todoItem.Id },
    //         ItemToDTO(todoItem));
    // }
    // </snippet_Create>
    //
    // // DELETE: api/TodoItems/5
    // [HttpDelete("{id}")]
    // public async Task<IActionResult> DeleteTodoItem(long id)
    // {
    //     var todoItem = await _context.TodoItems.FindAsync(id);
    //     if (todoItem == null)
    //     {
    //         return NotFound();
    //     }
    //
    //     _context.TodoItems.Remove(todoItem);
    //     await _context.SaveChangesAsync();
    //
    //     return NoContent();
    // }

    // private bool TodoItemExists(long id)
    // {
    //     return _context.TodoItems.Any(e => e.Id == id);
    // }
    //
    // private static TodoItemDTO ItemToDTO(TodoItem todoItem) =>
    //     new TodoItemDTO
    //     {
    //         Id = todoItem.Id,
    //         Name = todoItem.Name,
    //         IsComplete = todoItem.IsComplete
    //     };
}