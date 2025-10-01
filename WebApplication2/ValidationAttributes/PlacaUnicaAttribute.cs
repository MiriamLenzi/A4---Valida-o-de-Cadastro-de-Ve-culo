// ValidationAttributes/PlacaUnicaAttribute.cs
using System;
using System.ComponentModel.DataAnnotations;

namespace FleetApp.ValidationAttributes
{
    [AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
    public sealed class PlacaUnicaAttribute : ValidationAttribute
    {
        public PlacaUnicaAttribute() : base("Já existe um veículo cadastrado com esta placa.") {}

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            var placa = (value as string)?.Trim().ToUpperInvariant();
            if (string.IsNullOrWhiteSpace(placa)) return ValidationResult.Success;

            // Simulação de banco em memória
            var repo = InMemory.InMemoryVeiculosRepo.Instance;
            var isUnique = repo.IsPlacaUnique(placa);

            return isUnique ? ValidationResult.Success
                : new ValidationResult(ErrorMessage);
        }
    }
}