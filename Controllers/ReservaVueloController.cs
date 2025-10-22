using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SimulacroPrueba.Data;
using SimulacroPrueba.Models;

namespace SimulacroPrueba.Controllers;

public class ReservaVueloController : Controller
{
    private readonly AppDbContext _dbContext;

    public ReservaVueloController(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    // GET: Listar todas las reservas
    public async Task<IActionResult> Index()
    {
        try
        {
            var todasReservas = await _dbContext.ReservasVuelos
                .Include(r => r.DatosPasajero)
                .Include(r => r.DatosVuelo)
                .OrderByDescending(r => r.FechaReserva)
                .ToListAsync();
            
            return View(todasReservas);
        }
        catch (Exception ex)
        {
            TempData["Error"] = "Error al cargar reservas: " + ex.Message;
            return View(new List<ReservasVuelos>());
        }
    }

    // GET: Formulario de nueva reserva
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await CargarListasDesplegables();
        return View();
    }

    // POST: Crear nueva reserva
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ReservasVuelos nuevaReserva)
    {
        if (ModelState.IsValid)
        {
            // Validar que el vuelo existe
            var vueloSeleccionado = await _dbContext.GestionVuelos
                .FindAsync(nuevaReserva.VueloId);

            if (vueloSeleccionado == null)
            {
                ModelState.AddModelError(nameof(nuevaReserva.VueloId), "El vuelo seleccionado no existe.");
                await CargarListasDesplegables();
                return View(nuevaReserva);
            }

            // Validar disponibilidad de sillas
            if (vueloSeleccionado.SillasDisponible <= 0)
            {
                ModelState.AddModelError(string.Empty, "No hay sillas disponibles en este vuelo.");
                await CargarListasDesplegables();
                return View(nuevaReserva);
            }

            // Validar que el asiento no esté ocupado
            var asientoOcupado = await _dbContext.ReservasVuelos
                .AnyAsync(r => r.VueloId == nuevaReserva.VueloId && 
                              r.NumeroAsiento == nuevaReserva.NumeroAsiento);

            if (asientoOcupado)
            {
                ModelState.AddModelError(nameof(nuevaReserva.NumeroAsiento),
                    "Este asiento ya está reservado para este vuelo.");
                await CargarListasDesplegables();
                return View(nuevaReserva);
            }

            try
            {
                nuevaReserva.FechaReserva = DateTime.Now;
                await _dbContext.ReservasVuelos.AddAsync(nuevaReserva);
                
                // Actualizar sillas disponibles
                vueloSeleccionado.SillasDisponible--;
                _dbContext.Update(vueloSeleccionado);
                
                await _dbContext.SaveChangesAsync();
                TempData["Success"] = "Reserva creada exitosamente";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "Error al crear reserva: " + ex.Message);
            }
        }

        await CargarListasDesplegables();
        return View(nuevaReserva);
    }

    // GET: Formulario de edición
    [HttpGet]
    public async Task<IActionResult> Edit(int? id)
    {
        if (!id.HasValue || id.Value <= 0)
            return NotFound();

        var reservaExistente = await _dbContext.ReservasVuelos
            .Include(r => r.DatosPasajero)
            .Include(r => r.DatosVuelo)
            .FirstOrDefaultAsync(r => r.Id == id.Value);

        if (reservaExistente == null)
            return NotFound();

        await CargarListasDesplegables();
        return View(reservaExistente);
    }

    // POST: Actualizar reserva
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ReservasVuelos reservaModificada)
    {
        if (id != reservaModificada.Id)
            return BadRequest();

        if (ModelState.IsValid)
        {
            // Validar asiento único en el vuelo (excepto esta reserva)
            var asientoDuplicado = await _dbContext.ReservasVuelos
                .AnyAsync(r => r.VueloId == reservaModificada.VueloId && 
                              r.NumeroAsiento == reservaModificada.NumeroAsiento && 
                              r.Id != id);

            if (asientoDuplicado)
            {
                ModelState.AddModelError(nameof(reservaModificada.NumeroAsiento),
                    "Este asiento ya está ocupado en este vuelo.");
                await CargarListasDesplegables();
                return View(reservaModificada);
            }

            try
            {
                _dbContext.Update(reservaModificada);
                await _dbContext.SaveChangesAsync();
                TempData["Success"] = "Reserva actualizada correctamente";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateConcurrencyException)
            {
                var existeReserva = await _dbContext.ReservasVuelos.AnyAsync(r => r.Id == id);
                if (!existeReserva)
                    return NotFound();
                
                throw;
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "Error al actualizar: " + ex.Message);
            }
        }

        await CargarListasDesplegables();
        return View(reservaModificada);
    }

    // GET: Confirmación de eliminación
    [HttpGet]
    public async Task<IActionResult> Delete(int? id)
    {
        if (!id.HasValue || id.Value <= 0)
            return NotFound();

        var reserva = await _dbContext.ReservasVuelos
            .Include(r => r.DatosPasajero)
            .Include(r => r.DatosVuelo)
            .FirstOrDefaultAsync(r => r.Id == id.Value);

        if (reserva == null)
            return NotFound();

        return View(reserva);
    }

    // POST: Eliminar reserva
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        try
        {
            var reserva = await _dbContext.ReservasVuelos
                .Include(r => r.DatosVuelo)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (reserva == null)
                return NotFound();

            // Liberar el asiento en el vuelo
            if (reserva.DatosVuelo != null)
            {
                reserva.DatosVuelo.SillasDisponible++;
                _dbContext.Update(reserva.DatosVuelo);
            }

            _dbContext.ReservasVuelos.Remove(reserva);
            await _dbContext.SaveChangesAsync();
            TempData["Success"] = "Reserva cancelada correctamente";

            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            TempData["Error"] = "Error al cancelar reserva: " + ex.Message;
            return RedirectToAction(nameof(Index));
        }
    }

    // Método auxiliar para cargar listas desplegables
    private async Task CargarListasDesplegables()
    {
        ViewBag.ListaPasajeros = new SelectList(
            await _dbContext.Pasajeros.ToListAsync(),
            "Id",
            "NombreCompleto"
        );

        var vuelosDisponibles = await _dbContext.GestionVuelos
            .Where(v => v.Salida > DateTime.Now && v.SillasDisponible > 0)
            .Select(v => new
            {
                v.Id,
                Info = $"{v.Codigo} - {v.Origen} a {v.Destino} ({v.Salida:dd/MM/yyyy HH:mm})"
            })
            .ToListAsync();

        ViewBag.ListaVuelos = new SelectList(vuelosDisponibles, "Id", "Info");
    }
}