// ValidationAttributes/RenavamValidoAttribute.cs
using System;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text.RegularExpressions;

namespace FleetApp.ValidationAttributes
{
    [AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
    public sealed class RenavamValidoAttribute : ValidationAttribute
    {
        public RenavamValidoAttribute() : base("RENAVAM inválido.") {}

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            var renavam = (value as string)?.Trim();
            if (string.IsNullOrWhiteSpace(renavam)) return ValidationResult.Success;

            // Apenas dígitos
            if (!Regex.IsMatch(renavam, @"^\d{11}$")) 
                return new ValidationResult("RENAVAM deve conter exatamente 11 dígitos.");

            // Passos:
            // 1) Pegue os 10 primeiros dígitos (sem o DV) e inverta a ordem
            var corpo = renavam.Substring(0, 10).Reverse().Select(c => c - '0').ToArray();

            // 2) Multiplique pelos pesos cíclicos 2..9
            int[] pesos = { 2,3,4,5,6,7,8,9 };
            int soma = 0;
            for (int i = 0; i < corpo.Length; i++)
                soma += corpo[i] * pesos[i % pesos.Length];

            // 3) DV calculado
            var dvCalc = 11 - (soma % 11);
            if (dvCalc >= 10) dvCalc = 0;

            var dvInformado = renavam[10] - '0';

            return dvCalc == dvInformado ? ValidationResult.Success
                : new ValidationResult(ErrorMessage);
        }
    }
}