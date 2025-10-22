using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SimulacroPrueba.Data;
using SimulacroPrueba.Models;

namespace SimulacroPrueba.Controllers;

public class GestionVueloController : Controller
{
    private readonly AppDbContext _dbContext;

    public GestionVueloController(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    // GET: Listar todos los vuelos registrados
    public async Task<IActionResult> Index()
    {
        try
        {
            var listaVuelos = await _dbContext.GestionVuelos
                .OrderByDescending(v => v.Salida)
                .ToListAsync();
            return View(listaVuelos);
        }
        catch (Exception ex)
        {
            TempData["Error"] = "Error al obtener los vuelos: " + ex.Message;
            return View(new List<GestionVuelos>());
        }
    } 
    
    // GET: Formulario de creación de vuelo
    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    // POST: Registrar nuevo vuelo
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(GestionVuelos nuevoVuelo)
    {
        if (ModelState.IsValid)
        {
            // Validar que el código del vuelo sea único
            var codigoYaExiste = await _dbContext.GestionVuelos
                .AnyAsync(v => v.Codigo == nuevoVuelo.Codigo);
            
            if (codigoYaExiste)
            {
                ModelState.AddModelError(nameof(nuevoVuelo.Codigo),
                    "El código de vuelo ya existe. Por favor, use uno diferente.");
                return View(nuevoVuelo);
            }

            // Validar que la fecha de llegada sea posterior a la salida
            if (nuevoVuelo.Llegada <= nuevoVuelo.Salida)
            {
                ModelState.AddModelError(nameof(nuevoVuelo.Llegada),
                    "La hora de llegada debe ser posterior a la hora de salida.");
                return View(nuevoVuelo);
            }

            try
            {
                await _dbContext.GestionVuelos.AddAsync(nuevoVuelo);
                await _dbContext.SaveChangesAsync();
                TempData["Success"] = "Vuelo registrado exitosamente";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "Error al registrar vuelo: " + ex.Message);
            }
        }

        return View(nuevoVuelo);
    }
    
    // GET: Formulario de edición
    [HttpGet]
    public async Task<IActionResult> Edit(int? id)
    {
        if (!id.HasValue || id.Value <= 0)
            return NotFound();

        var vueloExistente = await _dbContext.GestionVuelos.FindAsync(id.Value);
        
        if (vueloExistente == null)
            return NotFound();
            
        return View(vueloExistente);
    }

    // POST: Actualizar vuelo existente
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, GestionVuelos vueloModificado)
    {
        if (id != vueloModificado.Id)
            return BadRequest();

        if (ModelState.IsValid)
        {
            // Validar código único (excepto para el mismo vuelo)
            var codigoDuplicado = await _dbContext.GestionVuelos
                .AnyAsync(v => v.Codigo == vueloModificado.Codigo && v.Id != id);

            if (codigoDuplicado)
            {
                ModelState.AddModelError(nameof(vueloModificado.Codigo),
                    "Este código ya está asignado a otro vuelo.");
                return View(vueloModificado);
            }

            // Validar fechas
            if (vueloModificado.Llegada <= vueloModificado.Salida)
            {
                ModelState.AddModelError(nameof(vueloModificado.Llegada),
                    "La fecha de llegada debe ser posterior a la de salida.");
                return View(vueloModificado);
            }

            try
            {
                _dbContext.Update(vueloModificado);
                await _dbContext.SaveChangesAsync();
                TempData["Success"] = "Vuelo actualizado correctamente";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateConcurrencyException)
            {
                var existeVuelo = await _dbContext.GestionVuelos.AnyAsync(v => v.Id == id);
                if (!existeVuelo)
                    return NotFound();
                
                throw;
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "Error al actualizar: " + ex.Message);
            }
        }
        
        return View(vueloModificado);
    }
    
    // GET: Confirmación de eliminación
    [HttpGet]
    public async Task<IActionResult> Delete(int? id)
    {
        if (!id.HasValue || id.Value <= 0)
            return NotFound();

        var vueloAEliminar = await _dbContext.GestionVuelos
            .Include(v => v.ReservasDelVuelo)
            .FirstOrDefaultAsync(v => v.Id == id.Value);
        
        if (vueloAEliminar == null)
            return NotFound();
            
        return View(vueloAEliminar);
    }

    // POST: Eliminar vuelo
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        try
        {
            var vuelo = await _dbContext.GestionVuelos
                .Include(v => v.ReservasDelVuelo)
                .FirstOrDefaultAsync(v => v.Id == id);
            
            if (vuelo == null)
                return NotFound();

            // Validar si tiene reservas asociadas
            if (vuelo.ReservasDelVuelo.Any())
            {
                TempData["Error"] = "No se puede eliminar el vuelo porque tiene reservas asociadas.";
                return RedirectToAction(nameof(Index));
            }
            
            _dbContext.GestionVuelos.Remove(vuelo);
            await _dbContext.SaveChangesAsync();
            TempData["Success"] = "Vuelo eliminado correctamente";
            
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            TempData["Error"] = "Error al eliminar vuelo: " + ex.Message;
            return RedirectToAction(nameof(Index));
        }
    }
}