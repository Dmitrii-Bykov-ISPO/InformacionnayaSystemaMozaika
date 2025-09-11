using System;
using System.Windows.Forms;

namespace Предприятие_Мозайка
{
    public partial class MenuForm : Form
    {
        private readonly Employee _currentUser;

        public MenuForm(Employee user)
        {
            InitializeComponent();
            _currentUser = user;
            this.Text = $"МЕНЮ - {user.FullName} ({user.Role})";
            CheckUserPermissions();
        }
        private void CheckUserPermissions()
        {
            if (_currentUser.Role != "admin")
            {
                button11.Enabled = false;
            }
        }
        private void button12_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            var employeeForm = new DataViewForm("Employee", _currentUser);
            employeeForm.Show();
        }
        private void button2_Click(object sender, EventArgs e)
        {
            var partnerForm = new DataViewForm("Partner", _currentUser);
            partnerForm.Show();
        }
        private void button3_Click(object sender, EventArgs e)
        {
            var partnerForm = new DataViewForm("RatingHistory", _currentUser);
            partnerForm.Show();
        }
        private void button4_Click(object sender, EventArgs e)
        {
            var ratingHistoryForm = new DataViewForm("RatingHistory", _currentUser);
            ratingHistoryForm.Show();
        }
        private void button5_Click(object sender, EventArgs e)
        {
            var applicationsForm = new DataViewForm("Applications", _currentUser);
            applicationsForm.Show();
        }
        private void button6_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таблица 'Предложения' не найдена. Используйте другую функцию.");
        }
        private void button7_Click(object sender, EventArgs e)
        {
            var moveHistoryForm = new DataViewForm("EmployeeMoveHistory", _currentUser);
            moveHistoryForm.Show();
        }
        private void button8_Click(object sender, EventArgs e)
        {
            var supplyHistoryForm = new DataViewForm("SupplyHistory", _currentUser);
            supplyHistoryForm.Show();
        }
        private void button9_Click(object sender, EventArgs e)
        {
            var materialOnStorageForm = new DataViewForm("MaterialOnStorage", _currentUser);
            materialOnStorageForm.Show();
        }
        private void button11_Click(object sender, EventArgs e)
        {
            var dealerForm = new DataViewForm("Dealer", _currentUser);
            dealerForm.Show();
        }
        private void MenuForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                this.Close();
            }
        }
        private void OpenProductsView(object sender, EventArgs e)
        {
            var productForm = new DataViewForm("Product", _currentUser);
            productForm.Show();
        }
        private void OpenMaterials(object sender, EventArgs e)
        {
            var materialForm = new MaterialsChoose(_currentUser);
            materialForm.Show();
        }
        private void OpenStorageView(object sender, EventArgs e)
        {
            var storageForm = new DataViewForm("Storage", _currentUser);
            storageForm.Show();
        }
        private void OpenWorkshopView(object sender, EventArgs e)
        {
            var workshopForm = new DataViewForm("Workshop", _currentUser);
            workshopForm.Show();
        }
        private void ShowUserInfo()
        {
            MessageBox.Show($"Пользователь: {_currentUser.FullName}\n" + $"Роль: {_currentUser.Role}\n" + $"Логин: {_currentUser.Login}", "Информация о пользователе");
        }
        private void button14_Click(object sender, EventArgs e)
        {
            ShowUserInfo();
        }
    }
}