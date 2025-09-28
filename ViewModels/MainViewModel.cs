using BudgetPlanner.Helpers;
using BudgetPlanner.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Text.Json;

namespace BudgetPlanner.ViewModels
{
    class MainViewModel : INotifyPropertyChanged
    {
        private const string FilePath = "transactions.json";

        // Alle Daten (persistiert)
        public ObservableCollection<Transaction> AllTransactions { get; set; } = new ObservableCollection<Transaction>();

        // Gefilterte Sicht (an die UI binden)
        public ObservableCollection<Transaction> Transactions { get; set; } = new ObservableCollection<Transaction>();

        private Transaction _newTransaction = new Transaction { Date = DateTime.Now };
        public Transaction NewTransaction
        {
            get => _newTransaction;
            set { _newTransaction = value; OnPropertyChanged(nameof(NewTransaction)); }
        }

        private Transaction _selectedTransaction;
        public Transaction SelectedTransaction
        {
            get => _selectedTransaction;
            set
            {
                _selectedTransaction = value;
                OnPropertyChanged(nameof(SelectedTransaction));
                // Damit CanExecute für Commands (z.B. Delete) aktualisiert wird
                CommandManager.InvalidateRequerySuggested();
            }
        }

        private string _filterCategory;
        public string FilterCategory
        {
            get => _filterCategory;
            set
            {
                _filterCategory = value;
                OnPropertyChanged(nameof(FilterCategory));
                ApplyFilter();
            }
        }

        private int _selectedMonth = 0; // 0 = alle Monate
        public int SelectedMonth
        {
            get => _selectedMonth;
            set
            {
                _selectedMonth = value;
                OnPropertyChanged(nameof(SelectedMonth));
                ApplyFilter();
            }
        }

        public decimal MonthlyIncome => Transactions.Where(t => t.IsIncome).Sum(t => t.Amount);
        public decimal MonthlyExpenses => Transactions.Where(t => !t.IsIncome).Sum(t => t.Amount);

        public ICommand AddTransactionCommand { get; }
        public ICommand DeleteTransactionCommand { get; }

        public MainViewModel()
        {
            // RelayCommand erwartet Action<object>, Predicate<object>
            AddTransactionCommand = new RelayCommand(o => AddTransaction());
            DeleteTransactionCommand = new RelayCommand(o => DeleteTransaction(), o => SelectedTransaction != null);

            LoadData();
            ApplyFilter();
        }

        private void AddTransaction()
        {
            // einfache Validierung (anpassen falls nötig)
            if (NewTransaction == null) return;

            AllTransactions.Add(new Transaction
            {
                Date = NewTransaction.Date,
                Category = NewTransaction.Category,
                Amount = NewTransaction.Amount,
                Note = NewTransaction.Note,
                IsIncome = NewTransaction.IsIncome
            });

            SaveData();

            // Eingabe zurücksetzen
            NewTransaction = new Transaction { Date = DateTime.Now };
            OnPropertyChanged(nameof(NewTransaction));

            ApplyFilter();
        }

        private void DeleteTransaction()
        {
            if (SelectedTransaction == null) return;

            AllTransactions.Remove(SelectedTransaction);
            SaveData();

            SelectedTransaction = null;
            ApplyFilter();
        }

        private void ApplyFilter()
        {
            IEnumerable<Transaction> query = AllTransactions;

            // Kategorie-Filter (IndexOf für StringComparison-kompatibilität)
            if (!string.IsNullOrWhiteSpace(FilterCategory))
            {
                query = query.Where(t =>
                    !string.IsNullOrEmpty(t.Category) &&
                    t.Category.IndexOf(FilterCategory, StringComparison.OrdinalIgnoreCase) >= 0);
            }

            // Monats-Filter (SelectedMonth: 1..12). 0 = alle
            if (SelectedMonth >= 1 && SelectedMonth <= 12)
            {
                query = query.Where(t => t.Date.Month == SelectedMonth);
            }

            // Transactions (Gefilterte Sicht) aktualisieren
            Transactions.Clear();
            foreach (var t in query)
                Transactions.Add(t);

            // Summen updaten
            OnPropertyChanged(nameof(MonthlyIncome));
            OnPropertyChanged(nameof(MonthlyExpenses));
        }

        private void SaveData()
        {
            try
            {
                var json = JsonSerializer.Serialize(AllTransactions);
                File.WriteAllText(FilePath, json);
            }
            catch
            {
                // Im produktiven Code Fehler behandeln / Logging
            }
        }

        private void LoadData()
        {
            try
            {
                if (File.Exists(FilePath))
                {
                    var json = File.ReadAllText(FilePath);
                    var items = JsonSerializer.Deserialize<List<Transaction>>(json) ?? new List<Transaction>();
                    AllTransactions = new ObservableCollection<Transaction>(items);
                }
                else
                {
                    // Falls keine Datei existiert: Beispiel-Daten oder leer lassen
                    AllTransactions = new ObservableCollection<Transaction>();
                }
            }
            catch
            {
                AllTransactions = new ObservableCollection<Transaction>();
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged(string name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
