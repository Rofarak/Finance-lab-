using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows.Forms;

namespace Finance
{
    public partial class Form1 : Form
    {
        private List<Transaction> transactions;
        private const string dataFile = "transactions.json";

        public Form1()
        {
            InitializeComponent();
            LoadTransactions();
            UpdateBalance();
            UpdateTransactionList();
        }

        // ===== ЗАГРУЗКА И СОХРАНЕНИЕ =====

        private void LoadTransactions()
        {
            try
            {
                if (File.Exists(dataFile))
                {
                    string json = File.ReadAllText(dataFile);
                    transactions = JsonSerializer.Deserialize<List<Transaction>>(json);
                }
                else
                {
                    // ПУСТОЙ СПИСОК БЕЗ ПРИМЕРОВ
                    transactions = new List<Transaction>();
                }
            }
            catch
            {
                transactions = new List<Transaction>();
            }
        }

        private void SaveTransactions()
        {
            try
            {
                var options = new JsonSerializerOptions { WriteIndented = true };
                string json = JsonSerializer.Serialize(transactions, options);
                File.WriteAllText(dataFile, json);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving data: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ===== ОБНОВЛЕНИЕ ИНТЕРФЕЙСА =====

        private void UpdateTransactionList()
        {
            listBoxTransactions.Items.Clear();
            foreach (var transaction in transactions)
            {
                listBoxTransactions.Items.Add(transaction);
            }
        }

        private void UpdateBalance()
        {
            decimal balance = 0;
            foreach (var transaction in transactions)
            {
                if (transaction.Type == "Income")
                    balance += transaction.Amount;
                else
                    balance -= transaction.Amount;
            }

            // БЕЗ ВАЛЮТЫ - просто число
            labelBalance.Text = $"{balance:F2}";

            // Меняем цвет в зависимости от баланса
            if (balance > 0)
                labelBalance.ForeColor = Color.Green;
            else if (balance < 0)
                labelBalance.ForeColor = Color.Red;
            else
                labelBalance.ForeColor = Color.Black;
        }

        // ===== ОБРАБОТЧИКИ СОБЫТИЙ =====

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            try
            {
                // Проверка описания
                if (string.IsNullOrWhiteSpace(textBoxDescription.Text))
                {
                    MessageBox.Show("Please enter a description!", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Проверка суммы
                if (string.IsNullOrWhiteSpace(textBoxAmount.Text))
                {
                    MessageBox.Show("Please enter an amount!", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Парсинг суммы
                if (!decimal.TryParse(textBoxAmount.Text, out decimal amount))
                {
                    MessageBox.Show("Please enter a valid number!", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Проверка что сумма > 0
                if (amount <= 0)
                {
                    MessageBox.Show("Amount must be greater than zero!", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Определяем тип операции
                string type = radioButtonIncome.Checked ? "Income" : "Expense";

                // Создаем операцию
                Transaction transaction = new Transaction(textBoxDescription.Text, amount, type);
                transactions.Add(transaction);

                // Очищаем поля ввода
                textBoxDescription.Clear();
                textBoxAmount.Clear();
                radioButtonIncome.Checked = true;

                // Обновляем интерфейс
                UpdateTransactionList();
                UpdateBalance();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            if (listBoxTransactions.SelectedItem != null)
            {
                int selectedIndex = listBoxTransactions.SelectedIndex;
                Transaction selected = transactions[selectedIndex];

                DialogResult result = MessageBox.Show(
                    $"Delete this transaction?\n{selected}",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    transactions.RemoveAt(selectedIndex);
                    UpdateTransactionList();
                    UpdateBalance();
                }
            }
            else
            {
                MessageBox.Show("Please select a transaction to delete!", "Information",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // Валидация ввода суммы (только цифры и запятая)
        private void textBoxAmount_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Разрешаем только цифры, запятую и управляющие клавиши
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != ',')
            {
                e.Handled = true;
            }

            // Разрешаем только одну запятую
            if (e.KeyChar == ',' && (sender as TextBox).Text.Contains(','))
            {
                e.Handled = true;
            }
        }

        // Обновление информации при выборе операции в списке
        private void listBoxTransactions_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBoxTransactions.SelectedItem != null)
            {
                Transaction selected = listBoxTransactions.SelectedItem as Transaction;
                // Можно показать детали операции где-нибудь
            }
        }

        // Обработчики событий (оставляем пустыми, но они нужны для дизайнера)
        private void groupBox2_Enter(object sender, EventArgs e) { }
        private void groupBox1_Enter(object sender, EventArgs e) { }
        private void groupBox3_Enter(object sender, EventArgs e) { }
        private void labelBalance_Click(object sender, EventArgs e) { }
        private void labelDescription_Click(object sender, EventArgs e) { }
        private void textBoxDescription_TextChanged(object sender, EventArgs e) { }
        private void textBoxAmount_TextChanged(object sender, EventArgs e) { }
        private void labelAmount_Click(object sender, EventArgs e) { }
        private void labelType_Click(object sender, EventArgs e) { }
        private void radioButtonIncome_CheckedChanged(object sender, EventArgs e) { }
        private void radioButtonExpense_CheckedChanged(object sender, EventArgs e) { }

        // Сохранение при закрытии формы
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            SaveTransactions();
        }

        private void buttonClear_Click(object sender, EventArgs e)
        {
            ClearJsonFile();
        }
        private void ClearJsonFile()
        {
            try
            {
                // Создаем пустой массив и сохраняем
                var emptyList = new List<Transaction>();
                var options = new JsonSerializerOptions { WriteIndented = true };
                string json = JsonSerializer.Serialize(emptyList, options);
                File.WriteAllText(dataFile, json);

                // Очищаем текущий список
                transactions.Clear();
                UpdateTransactionList();
                UpdateBalance();

                MessageBox.Show("All data cleared!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}