using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Windows.Input;
using System.Reflection;
using di.proyecto.clase._2026.ViewModel.Comandos;

namespace di.proyecto.clase._2026.ViewModel.Base
{
    public abstract class ValidatableViewModel
        : BaseViewModel, INotifyDataErrorInfo
    {
        private readonly Dictionary<string, List<string>> _errors = new();

        public event EventHandler<DataErrorsChangedEventArgs>? ErrorsChanged;

        /// <summary>
        /// Indica si existe algún error de validación.
        /// </summary>
        public bool HasErrors => _errors.Count > 0;

        protected ICommand CreateCommand(
            Action execute,
            Func<bool>? canExecute = null,
            bool allowWithErrors = false)
        {
            return new RelayCommand(
                execute,
                () => (allowWithErrors || !HasErrors)
                    && (canExecute?.Invoke() ?? true));
        }

        protected ICommand CreateAsyncCommand(
            Func<Task> execute,
            Func<bool>? canExecute = null,
            bool allowWithErrors = false)
        {
            return new AsyncRelayCommand(
                execute,
                () => (allowWithErrors || !HasErrors)
                    && (canExecute?.Invoke() ?? true));
        }

        /// <summary>
        /// Devuelve los errores de una propiedad o todos los errores.
        /// </summary>
        public System.Collections.IEnumerable GetErrors(
            string? propertyName)
        {
            if (string.IsNullOrWhiteSpace(propertyName))
            {
                return _errors.Values.SelectMany(errors => errors);
            }

            return _errors.TryGetValue(propertyName, out List<string>? errors)
                ? errors
                : Array.Empty<string>();
        }

        /// <summary>
        /// Valida automáticamente la propiedad modificada.
        /// </summary>
        protected override void OnPropertyChanged(
            string? propertyName = null)
        {
            base.OnPropertyChanged(propertyName);

            if (!string.IsNullOrWhiteSpace(propertyName)
                && propertyName != nameof(HasErrors))
            {
                ValidateProperty(propertyName);
            }
        }

        /// <summary>
        /// Valida todas las propiedades públicas del ViewModel.
        /// </summary>
        public void ValidateAll()
        {
            IEnumerable<string> propertyNames = GetType()
                .GetProperties(BindingFlags.Instance | BindingFlags.Public)
                .Where(property => property.CanRead
                && property.Name != nameof(HasErrors))
                .Select(property => property.Name);

            foreach (string propertyName in propertyNames)
            {
                ValidateProperty(propertyName);
            }
        }

        /// <summary>
        /// Permite añadir validaciones personalizadas en las clases derivadas.
        /// Lo realiza de forma asíncrona para permitir validaciones que requieran acceso a datos externos.
        /// </summary>
        protected virtual Task<IEnumerable<string>>
            GetCustomErrorsAsync(
                string propertyName,
                object? value)
            {
                return Task.FromResult(
                    Enumerable.Empty<string>());
        }
        /// <summary>
        /// Valida una propiedad específica.
        /// </summary>
        /// <param name="propertyName">Nombre de la propiedad a validar.</param>
        private void ValidateProperty(string propertyName)
        {
            List<ValidationResult> validationResults = new();
            PropertyInfo? property = GetType().GetProperty(propertyName);

            if (property is null)
            {
                return;
            }

            object? value = property.GetValue(this);

            ValidationContext validationContext = new(this)
            {
                MemberName = propertyName
            };

            Validator.TryValidateProperty(
                value,
                validationContext,
                validationResults);

            List<string> validationErrors = validationResults
                .Select(result => result.ErrorMessage)
                .Where(message => !string.IsNullOrWhiteSpace(message))
                .Cast<string>()
                .ToList();

            validationErrors.AddRange(
                GetCustomErrorsAsync(propertyName, value)
                    .Result
                    .Where(error => !string.IsNullOrWhiteSpace(error)));

            bool hadErrors = _errors.TryGetValue(
                propertyName,
                out List<string>? previousErrors);

            bool errorsChanged = !hadErrors
                || previousErrors is null
                || !previousErrors.SequenceEqual(validationErrors);

            if (!errorsChanged)
            {
                return;
            }

            if (validationErrors.Count == 0)
            {
                _errors.Remove(propertyName);
            }
            else
            {
                _errors[propertyName] = validationErrors;
            }

            ErrorsChanged?.Invoke(
                this,
                new DataErrorsChangedEventArgs(propertyName));

            base.OnPropertyChanged(nameof(HasErrors));
        }
    }
}
