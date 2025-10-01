using Microsoft.AspNetCore.Mvc;
// Controllers/VeiculosController.cs
using Microsoft.AspNetCore.Mvc;
using FleetApp.InMemory;
using FleetApp.ViewModels;

namespace FleetApp.Controllers
{
    public class VeiculosController : Controller
    {
        [HttpGet]
        public IActionResult Create() => View(new VeiculoViewModel());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(VeiculoViewModel model)
        {
            // Regras cruzadas (AnoModelo vs AnoFabricacao) já validadas no IValidatableObject
            if (!ModelState.IsValid)
                return View(model);

            // Simula persistência
            InMemoryVeiculosRepo.Instance.Add(model.Placa.Trim().ToUpperInvariant());

            TempData["ok"] = "Veículo cadastrado com sucesso!";
            return RedirectToAction(nameof(Create));
        }
    }
}
