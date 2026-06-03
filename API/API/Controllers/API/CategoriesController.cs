using API.Data;
using API.Models;
using API.Models.ViewModels;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace API.Controllers.API {
   [Route("api/[controller]")]
   [ApiController]
   //   [Authorize] // só pessoas autenticadas podem aceder a este controlador
   [Authorize(AuthenticationSchemes ="Bearer")] // Autenticação por JWT
   public class CategoriesController:ControllerBase {

      private readonly ApplicationDbContext _context;

      public CategoriesController(ApplicationDbContext context) {
         _context = context;
      }

      // GET: api/Categories
      [HttpGet]
      [AllowAnonymous] // este método é público, ou seja, qualquer pessoa pode aceder a ele
      public async Task<ActionResult<IEnumerable<CategoryDTO>>> GetCategories() {

         /* _context.Categories.ToListAsync() its a LINQ command that means
          * SELECT *
          * FROM Categories 
          */

         return await _context.Categories
                              .Select(c => new CategoryDTO {
                                 Id = c.Id,
                                 Name = c.Name
                              })
                              .OrderBy(c => c.Name)
                              .ToListAsync();
      }




      // GET: api/Categories/5
      [HttpGet("{id}")]
      [AllowAnonymous]
      public async Task<ActionResult<CategorySimplerDTO>> GetCategory(int id) {

         // in LINQ
         // _context.Categories.FindAsync(id); means
         // SELECT *
         // FROM Categories
         // WHERE Id = id

         var category = await _context.Categories
                                      .Where(c=>c.Id == id)
                                      .Select(c=>new CategorySimplerDTO{
                                         Name= c.Name
                                      })
                                      .FirstOrDefaultAsync();

         // proteção para quando não há dados a mostrar
         if(category == null) {
            return NotFound();
         }

         return category;
      }



      //// PUT: api/Categories/5
      //// To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
      //[HttpPut("{id}")]
      //public async Task<IActionResult> PutCategory(int id, Category category) {
      //   if(id != category.Id) {
      //      return BadRequest();
      //   }

      //   _context.Entry(category).State = EntityState.Modified;

      //   try {
      //      await _context.SaveChangesAsync();
      //   }
      //   catch(DbUpdateConcurrencyException) {
      //      if(!CategoryExists(id)) {
      //         return NotFound();
      //      }
      //      else {
      //         throw;
      //      }
      //   }

      //   return NoContent();
      //}





      // POST: api/Categories
      // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
      [HttpPost]
      public async Task<ActionResult<CategorySimplerDTO>> PostCategory(CategorySimplerDTO nomeCategoria) {

         Category category = new() {
            Name = nomeCategoria.Name
         };

         try {
            _context.Categories.Add(category);
            await _context.SaveChangesAsync();
         }
         catch(Exception) {
            //throw;
            /* use 'throw' ONLY in development environment
             * NEVER, NEVER in 'production', 
             * because it expose too much data related with your program
             */
            return BadRequest();
         }


         return CreatedAtAction("GetCategory", new { id = category.Id }, category);
      }





      //// DELETE: api/Categories/5
      //[HttpDelete("{id}")]
      //public async Task<IActionResult> DeleteCategory(int id) {
      //   var category = await _context.Categories.FindAsync(id);
      //   if(category == null) {
      //      return NotFound();
      //   }

      //   _context.Categories.Remove(category);
      //   await _context.SaveChangesAsync();

      //   return NoContent();
      //}

      //private bool CategoryExists(int id) {
      //   return _context.Categories.Any(e => e.Id == id);
      //}


   }
}
