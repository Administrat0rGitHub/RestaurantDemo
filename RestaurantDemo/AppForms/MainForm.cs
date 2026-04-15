using RestaurantDemo.AppModels;
using RestaurantDemo.CustomControls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using RestaurantDemo.Classes;

namespace RestaurantDemo.AppForms
{
    public partial class MainForm : Form
    {
        User _user = Program.currentUser;
        public MainForm()
        {
            InitializeComponent();
            LoadFilters();
            SetFormFunctions();
        }

        private void SetFormFunctions()
        {
            SetUserName();
            if (_user == null) return;
            AddAdminFunctional();
            RefreshMeals();
        }
        private void LoadFilters()
        {
            var kitchens = Program.context.Kitchen.OrderBy(k => k.KitchenName).ToList();
            filterComboBox.Items.Clear();
            filterComboBox.Items.Add("Все кухни");
            foreach (var k in kitchens)
                filterComboBox.Items.Add(k.KitchenName);
            filterComboBox.SelectedIndex = 0;

            // Сортировка
            sortComboBox.Items.Clear();
            sortComboBox.Items.Add("По возрастанию");
            sortComboBox.Items.Add("По убыванию");
            sortComboBox.SelectedIndex = 0;
        }

        private void SetUserName()
        {
            if (_user == null)
            {
                fioLabel.Text = null;
                return;
            }
            fioLabel.Text = _user.UserFIO;
        }

        private void AddAdminFunctional()
        {
            if (_user == null) return;

            if (_user.IsAdmin || _user.IsManager)
            {
                if (_user.IsAdmin)
                {
                    addMealButton.Visible = true;
                    orderButton.Visible = true;
                }

                findMealTextBox.Visible = true;
                filterComboBox.Visible = true;
                sortComboBox.Visible = true;
                findLabel.Visible = true;
                filterLabel.Visible = true;
                sortLabel.Visible = true;
                filterComboBox.SelectedIndex = 0;
                sortComboBox.SelectedIndex = 0;
            }
        }

        private void RefreshMeals()
        {
            flowLayoutPanel.Controls.Clear();

            IQueryable<Meal> query = Program.context.Meal;

            if (!string.IsNullOrWhiteSpace(findMealTextBox.Text))
            {
                query = query.Where(m =>
                    m.MealName.ToLower().Contains(findMealTextBox.Text.ToLower()) ||
                    m.Discriptions.ToLower().Contains(findMealTextBox.Text.ToLower()) ||
                    m.Articul.ToLower().Contains(findMealTextBox.Text.ToLower()) ||
                    m.Kitchen.KitchenName.ToLower().Contains(findMealTextBox.Text.ToLower()) ||
                    m.Type.TypeName.ToLower().Contains(findMealTextBox.Text.ToLower())
                );
            }

            if (filterComboBox.SelectedIndex > 0)
            {
                int kitchenId = filterComboBox.SelectedIndex; // предполагаем, что ComboBox хранит Id кухни
                query = query.Where(m => m.KitchenId == kitchenId);
            }

            if (sortComboBox.SelectedIndex == 0)
                query = query.OrderBy(m => m.UnitOf); // по возрастанию количества
            else if (sortComboBox.SelectedIndex == 1)
                query = query.OrderByDescending(m => m.UnitOf);

            var meals = query.ToList();
            foreach (var meal in meals)
            {
                MealControl control = new MealControl(meal);
                control.Margin = new Padding(10);
                flowLayoutPanel.Controls.Add(control);
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void splitContainer1_Panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void fioLabel_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            var kitchens = Program.context.Kitchen.OrderBy(k => k.KitchenName).ToList();
            filterComboBox.Items.Clear();
            filterComboBox.Items.Add("Все кухни");
            foreach (var k in kitchens)
                filterComboBox.Items.Add(k.KitchenName);
            filterComboBox.SelectedIndex = 0;

            RefreshMeals();
        }

        private void addMealButton_Click(object sender, EventArgs e)
        {
            Form form = new CreateOrUpdateMealForm();
            form.Show();
            this.Hide();
        }

        private void orderButton_Click(object sender, EventArgs e)
        {
            Form form = new OrderForm();
            form.Show();
            this.Hide();
        }

        private void logOutButton_Click(object sender, EventArgs e)
        {
            Form form = new AuthorizationForm();
            form.Show();
            this.Hide();
        }

        private void findMealTextBox_TextChanged(object sender, EventArgs e)
        {
            RefreshMeals();
        }

        private void filterComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            RefreshMeals();
        }

        private void sortComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            RefreshMeals();
        }
    }
}
