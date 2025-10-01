// InMemory/InMemoryVeiculosRepo.cs
using System;
using System.Collections.Generic;

namespace FleetApp.InMemory
{
    public sealed class InMemoryVeiculosRepo
    {
        private static readonly Lazy<InMemoryVeiculosRepo> _inst = new(() => new InMemoryVeiculosRepo());
        public static InMemoryVeiculosRepo Instance => _inst.Value;

        private readonly HashSet<string> _placas = new(StringComparer.OrdinalIgnoreCase)
        {
            // exemplos já existentes
            "ABC1D23", "BRA2E45"
        };

        private InMemoryVeiculosRepo() {}

        public bool IsPlacaUnique(string placa) => !_placas.Contains(placa);

        public void Add(string placa) => _placas.Add(placa);
    }
}