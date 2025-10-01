// ViewModels/VeiculoViewModel.cs
using System;
using System.ComponentModel.DataAnnotations;
using FleetApp.ValidationAttributes;

namespace FleetApp.ViewModels
{
    public enum TipoCombustivel
    {
        Gasolina, Diesel, Etanol, Flex, Elétrico, GNV
    }

    public class VeiculoViewModel
    {
        [Required(ErrorMessage = "Placa é obrigatória.")]
        [RegularExpression(@"^[A-Z]{3}[0-9][A-Z][0-9]{2}$", ErrorMessage = "Placa no padrão Mercosul (ex.: ABC1D23).")]
        [PlacaUnica]
        public string Placa { get; set; }

        [Required(ErrorMessage = "RENAVAM é obrigatório.")]
        [RegularExpression(@"^\d{11}$", ErrorMessage = "RENAVAM deve conter 11 dígitos.")]
        [RenavamValido]
        public string Renavam { get; set; }

        [Required(ErrorMessage = "Chassi é obrigatório.")]
        [RegularExpression(@"^[A-HJ-NPR-Z0-9]{17}$", ErrorMessage = "Chassi deve ter 17 caracteres (sem I, O ou Q).")]
        public string Chassi { get; set; }

        [Required(ErrorMessage = "Ano de fabricação é obrigatório.")]
        [Range(1980, 2100, ErrorMessage = "Ano de fabricação inválido.")]
        public int? AnoFabricacao { get; set; }

        [Required(ErrorMessage = "Ano do modelo é obrigatório.")]
        public int? AnoModelo { get; set; }

        [Required(ErrorMessage = "Tipo de combustível é obrigatório.")]
        public TipoCombustivel? TipoCombustivel { get; set; }

        // Required se AnoModelo > 2010
        [RequiredIf(nameof(AnoModelo), ">2010", ErrorMessage = "Valor do seguro é obrigatório para veículos com Ano Modelo > 2010.")]
        [Range(500, double.MaxValue, ErrorMessage = "Valor do seguro deve ser positivo (mínimo 500).")]
        public decimal? ValorSeguro { get; set; }

        [Required(ErrorMessage = "Nome do proprietário é obrigatório.")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Nome entre 6 e 100 caracteres.")]
        [RegularExpression(@"^[A-Za-zÀ-ÖØ-öø-ÿ ]+$", ErrorMessage = "Use apenas letras e espaços.")]
        public string NomeProprietario { get; set; }

        // Regras adicionais entre anos (validação por IValidatableObject)
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var anoAtual = DateTime.Now.Year;

            if (AnoFabricacao.HasValue && (AnoFabricacao < 1980 || AnoFabricacao > anoAtual))
                yield return new ValidationResult($"Ano de fabricação deve estar entre 1980 e {anoAtual}.", new[] { nameof(AnoFabricacao) });

            if (AnoModelo.HasValue)
            {
                if (AnoFabricacao.HasValue && AnoModelo < AnoFabricacao)
                    yield return new ValidationResult("Ano modelo não pode ser menor que o ano de fabricação.", new[] { nameof(AnoModelo) });

                if (AnoModelo > anoAtual + 1)
                    yield return new ValidationResult($"Ano modelo não pode ser maior que {anoAtual + 1}.", new[] { nameof(AnoModelo) });
            }
        }
    }
}
