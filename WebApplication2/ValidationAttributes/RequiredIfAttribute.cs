// ValidationAttributes/RequiredIfAttribute.cs
using System;
using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace FleetApp.ValidationAttributes
{
    [AttributeUsage(AttributeTargets.Property, AllowMultiple = true)]
    public sealed class RequiredIfAttribute : ValidationAttribute
    {
        public string OtherProperty { get; }
        public object ExpectedValue { get; }

        public RequiredIfAttribute(string otherProperty, object expectedValue)
        {
            OtherProperty = otherProperty;
            ExpectedValue = expectedValue;
            ErrorMessage = "Campo obrigatório pela regra de negócio.";
        }

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            var otherProp = validationContext.ObjectType.GetProperty(OtherProperty, BindingFlags.Public | BindingFlags.Instance);
            if (otherProp == null) 
                throw new ArgumentException($"Propriedade '{OtherProperty}' não encontrada.");

            var otherValue = otherProp.GetValue(validationContext.ObjectInstance, null);

            bool conditionMet = false;

            // Se ExpectedValue for um predicado numérico (ex.: AnoModelo > 2010), trate aqui:
            if (ExpectedValue is string s && s.StartsWith(">"))
            {
                if (otherValue is IComparable comp)
                {
                    var threshold = Convert.ToInt32(s.Substring(1));
                    conditionMet = comp.CompareTo(threshold) > 0;
                }
            }
            else
            {
                conditionMet = Equals(otherValue, ExpectedValue);
            }

            if (conditionMet)
            {
                var hasValue = value is string str ? !string.IsNullOrWhiteSpace(str)
                                                   : value != null;
                if (!hasValue)
                    return new ValidationResult(ErrorMessage);
            }

            return ValidationResult.Success;
        }
    }
}
