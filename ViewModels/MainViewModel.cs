using MoshaverApp.Helpers;
using MoshaverApp.Services;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Text.RegularExpressions;
using System.Windows;

namespace MoshaverApp.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        private readonly UserService _service;
        private UserViewModel? _editingUser;
        public ObservableCollection<UserViewModel> Users { get; } = new();

        public UserViewModel? SelectedUser
        {
            get => _editingUser;
            set
            {
                if (_editingUser != null)
                    _editingUser.PropertyChanged -= SelectedUser_PropertyChanged;

                _editingUser = value != null ? value.Clone() : null;

                if (_editingUser != null)
                    _editingUser.PropertyChanged += SelectedUser_PropertyChanged;

                Notify();
                SaveCommand.RaiseCanExecuteChanged();
                DeleteCommand.RaiseCanExecuteChanged();
                CancelCommand.RaiseCanExecuteChanged();
            }
        }

        private string _searchText = string.Empty;
        public string SearchText
        {
            get => _searchText;
            set { _searchText = value; Notify(); }
        }

        public RelayCommand RefreshCommand { get; }
        public RelayCommand NewCommand { get; }
        public RelayCommand SaveCommand { get; }
        public RelayCommand DeleteCommand { get; }
        public RelayCommand CancelCommand { get; }

        public MainViewModel(UserService service)
        {
            _service = service;

            RefreshCommand = new RelayCommand(async _ => await LoadAsync());
            NewCommand = new RelayCommand(_ => NewUser());
            SaveCommand = new RelayCommand(async _ => await SaveAsync(), _ => CanSave());
            DeleteCommand = new RelayCommand(async _ => await DeleteAsync(), _ => SelectedUser != null);
            CancelCommand = new RelayCommand(_ => CancelEdit());

            _ = LoadAsync();
        }

        private void SelectedUser_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            SaveCommand.RaiseCanExecuteChanged();
        }

        private void NewUser()
        {
            SelectedUser = new UserViewModel { JoinDate = DateTime.Now };
            _editingUser = SelectedUser;
        }

        private void CancelEdit()
        {
            if (_editingUser != null)
            {
                var original = Users.FirstOrDefault(u => u.Id == _editingUser.Id);
                if (original != null)
                {
                    SelectedUser = original.Clone();
                }
                else
                {
                    NewUser();
                }
                CancelCommand.RaiseCanExecuteChanged();
            }
            else
            {
                SelectedUser = null;
            }
        }

        private bool CanSave()
        {
            if (SelectedUser == null) return false;
            if (string.IsNullOrWhiteSpace(SelectedUser.FullName)) return false;
            if (!IsValidEmail(SelectedUser.Email)) return false;
            if (SelectedUser.Age <= 0) return false;
            return !SelectedUser.HasErrors;
        }

        private async Task SaveAsync()
        {
            if (SelectedUser == null) return;

            if (!CanSave())
            {
                MessageBox.Show("لطفاً همه فیلدها را به‌درستی پر کنید (نام، ایمیل معتبر، سن مثبت).", "خطا", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var model = SelectedUser.ToModel();
                if (model.Id == 0)
                    await _service.AddAsync(model);
                else
                    await _service.UpdateAsync(model);

                await LoadAsync();

                SelectedUser = new UserViewModel(model);
                _editingUser = SelectedUser.Clone();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطا در ذخیره: {ex.Message}", "خطا", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async Task DeleteAsync()
        {
            if (SelectedUser == null) return;
            var res = MessageBox.Show($"اطمینان دارید؟ '{SelectedUser.FullName}'  آیا از حذف", "تأیید حذف", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (res != MessageBoxResult.Yes) return;

            try
            {
                await _service.DeleteAsync(SelectedUser.ToModel());
                SelectedUser = null;
                await LoadAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطا در حذف: {ex.Message}", "خطا", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public async Task LoadAsync()
        {
            Users.Clear();
            var list = await _service.GetAllAsync(string.IsNullOrWhiteSpace(SearchText) ? null : SearchText.Trim());
            foreach (var u in list)
                Users.Add(new UserViewModel(u));

            if (Users.Count > 0)
            {
                _editingUser = Users[0].Clone();      
                SelectedUser = _editingUser.Clone();   
            }
            else
            {
                SelectedUser = new UserViewModel { JoinDate = DateTime.Now, Age = 18 };
            }

            Notify(nameof(Users));
            SaveCommand.RaiseCanExecuteChanged();
            DeleteCommand.RaiseCanExecuteChanged();
            CancelCommand.RaiseCanExecuteChanged();
        }

        private bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return false;
            try
            {
                return Regex.IsMatch(email,
                  @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
                  RegexOptions.IgnoreCase, TimeSpan.FromMilliseconds(250));
            }
            catch { return false; }
        }
    }
}
