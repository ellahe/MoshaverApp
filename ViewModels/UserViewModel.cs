using MoshaverApp.Models;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace MoshaverApp.ViewModels
{
    public class UserViewModel : BaseViewModel, INotifyDataErrorInfo
    {
        private readonly User _user;
        public UserViewModel() : this(new User()) { }
        public UserViewModel(User user)
        {
            _user = user;
        }

        public int Id { get => _user.Id; set { _user.Id = value; Notify(); } }
        public string FullName { get => _user.FullName; set { _user.FullName = value; Notify(); ValidateProperty(value); } }
        public string Email { get => _user.Email; set { _user.Email = value; Notify(); ValidateProperty(value); } }
        public int Age { get => _user.Age; set { _user.Age = value; Notify(); ValidateProperty(value); } }
        public DateTime JoinDate { get => _user.JoinDate; set { _user.JoinDate = value; Notify(); } }

        public User ToModel() => _user;

        #region Validation
        private readonly Dictionary<string, List<string>> _errors = new();

        public bool HasErrors => _errors.Count > 0;

        public event EventHandler<DataErrorsChangedEventArgs>? ErrorsChanged;

        public IEnumerable GetErrors(string? propertyName)
        {
            if (string.IsNullOrEmpty(propertyName)) return Array.Empty<string>();
            return _errors.ContainsKey(propertyName) ? _errors[propertyName] : Array.Empty<string>();
        }

        public IEnumerable<string> AllErrors
        {
            get
            {
                foreach (var kv in _errors)
                    foreach (var err in kv.Value)
                        yield return err;
            }
        }

        private void ValidateProperty(object? value, [System.Runtime.CompilerServices.CallerMemberName] string? propertyName = null)
        {
            if (propertyName == null) return;

            var results = new List<ValidationResult>();
            var context = new ValidationContext(_user) { MemberName = propertyName };

            var prop = _user.GetType().GetProperty(propertyName);
            var original = prop?.GetValue(_user);
            try
            {
                if (prop != null)
                    prop.SetValue(_user, value);
                bool isValid = Validator.TryValidateProperty(prop?.GetValue(_user), context, results);

                if (_errors.ContainsKey(propertyName)) _errors.Remove(propertyName);
                if (!isValid)
                {
                    _errors[propertyName] = new List<string>();
                    foreach (var r in results) _errors[propertyName].Add(r.ErrorMessage ?? "خطای اعتبارسنجی");
                }
                ErrorsChanged?.Invoke(this, new DataErrorsChangedEventArgs(propertyName));
            }
            finally
            {
                if (prop != null)
                    prop.SetValue(_user, original);
            }
        }
        #endregion

        #region Clone
        public UserViewModel Clone()
        {
            var clone = new User
            {
                Id = _user.Id,
                FullName = _user.FullName,
                Email = _user.Email,
                Age = _user.Age,
                JoinDate = _user.JoinDate
            };
            return new UserViewModel(clone);
        }
        #endregion
    }
}
