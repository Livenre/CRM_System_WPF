using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace CRM_System_WPF
{
    public enum UserRole
    {
        Admin,
        Manager
    }

    public class SystemUser
    {
        public string? Username { get; set; }
        public UserRole Role { get; set; }
    }

    public class Client : INotifyPropertyChanged
    {
        private string _fullName = string.Empty;
        private string _phone = string.Empty;
        private string _interests = string.Empty;
        private string _comments = string.Empty;

        private DateTime _birthDate;
        private DateTime _lastContactDate;

        public string FullName
        {
            get => _fullName;
            set { _fullName = value; OnPropertyChanged(); }
        }
        public string Phone
        {
            get => _phone;
            set { _phone = value; OnPropertyChanged(); }
        }
        public DateTime BirthDate
        {
            get => _birthDate;
            set { _birthDate = value; OnPropertyChanged(); }
        }
        public string Interests
        {
            get => _interests;
            set { _interests = value; OnPropertyChanged(); }
        }
        public DateTime LastContactDate
        {
            get => _lastContactDate;
            set { _lastContactDate = value; OnPropertyChanged(); }
        }
        public string Comments
        {
            get => _comments;
            set { _comments = value; OnPropertyChanged(); }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}