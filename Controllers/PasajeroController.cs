using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SimulacroPrueba.Data;
using SimulacroPrueba.Models;

namespace SimulacroPrueba.Controllers;

public class PasajeroController : Controller
{
    private readonly AppDbContext _dbContext;

    public PasajeroController(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    // GET: Mostrar listado de pasajeros
    public async Task<IActionResult> Index()
    {
        try
        {
            var listaPasajeros = await _dbContext.Pasajeros.ToListAsync();
            return View(listaPasajeros);
        }
        catch (Exception ex)
        {
            TempData["Error"] = "Error al cargar la lista de pasajeros: " + ex.Message;
            return View(new List<Pasajeros>());
        }
    }
    
    // GET: Formulario para crear nuevo pasajero
    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    // POST: Guardar nuevo pasajero
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Pasajeros nuevoPasajero)
    {
        if (ModelState.IsValid)
        {
            // Verificar si el documento ya existe en la base de datos
            var documentoExistente = await _dbContext.Pasajeros
                .AnyAsync(p => p.Documento == nuevoPasajero.Documento);
            
            if (documentoExistente)
            {
                ModelState.AddModelError(nameof(nuevoPasajero.Documento), 
                    "Ya existe un pasajero registrado con este documento.");
                return View(nuevoPasajero);
            }

            try
            {
                await _dbContext.Pasajeros.AddAsync(nuevoPasajero);
                await _dbContext.SaveChangesAsync();
                TempData["Success"] = "Pasajero registrado exitosamente";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "Error al guardar: " + ex.Message);
                return View(nuevoPasajero);
            }
        }
        
        return View(nuevoPasajero);
    }
    
    // GET: Formulario para editar pasajero existente
    [HttpGet]
    public async Task<IActionResult> Edit(int? id)
    {
        if (!id.HasValue || id.Value <= 0)
            return NotFound();
        
        var pasajeroExistente = await _dbContext.Pasajeros.FindAsync(id.Value);
        
        if (pasajeroExistente == null)
            return NotFound();
            
        return View(pasajeroExistente);
    }

    // POST: Actualizar datos del pasajero
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Pasajeros pasajeroModificado)
    {
        if (id != pasajeroModificado.Id)
            return BadRequest();
        
        if (ModelState.IsValid)
        {
            // Validar que el documento no esté duplicado (excepto para el mismo pasajero)
            var documentoDuplicado = await _dbContext.Pasajeros
                .AnyAsync(p => p.Documento == pasajeroModificado.Documento && p.Id != id);
            
            if (documentoDuplicado)
            {
                ModelState.AddModelError(nameof(pasajeroModificado.Documento),
                    "Este documento ya está registrado para otro pasajero.");
                return View(pasajeroModificado);
            }
            
            try
            {
                _dbContext.Update(pasajeroModificado);
                await _dbContext.SaveChangesAsync();
                TempData["Success"] = "Pasajero actualizado correctamente";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateConcurrencyException)
            {
                var existe = await _dbContext.Pasajeros.AnyAsync(p => p.Id == id);
                if (!existe)
                    return NotFound();
                
                throw;
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "Error al actualizar: " + ex.Message);
            }
        }
        
        return View(pasajeroModificado);
    }
    
    // GET: Confirmar eliminación de pasajero
    [HttpGet]
    public async Task<IActionResult> Delete(int? id)
    {
        if (!id.HasValue || id.Value <= 0)
            return NotFound();
        
        var pasajeroAEliminar = await _dbContext.Pasajeros
            .FirstOrDefaultAsync(p => p.Id == id.Value);
        
        if (pasajeroAEliminar == null)
            return NotFound();
            
        return View(pasajeroAEliminar);
    }

    // POST: Eliminar pasajero
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        try
        {
            var pasajero = await _dbContext.Pasajeros.FindAsync(id);
            
            if (pasajero == null)
                return NotFound();
            
            _dbContext.Pasajeros.Remove(pasajero);
            await _dbContext.SaveChangesAsync();
            TempData["Success"] = "Pasajero eliminado correctamente";
            
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            TempData["Error"] = "Error al eliminar pasajero: " + ex.Message;
            return RedirectToAction(nameof(Index));
        }
    }
}