using RestaurantDemo.AppModels;
using RestaurantDemo.Classes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RestaurantDemo.AppForms
{
    public partial class CreateOrUpdateOrderForm : Form
    {
        Order _order;
        private List<int> _restaurantIds = new List<int>();
        private List<int> _userIds = new List<int>();
        private List<int> _statusIds = new List<int>();
        public CreateOrUpdateOrderForm(Order order = null)
        {
            InitializeComponent();
            _order = order;
            SetFormStyle();
        }
        private void SetFormStyle()
        {
            titleLabel.Text = _order == null ? "ДОБАВЛЕНИЕ ЗАКАЗА" : "РЕДАКТИРОВАНИЕ ЗАКАЗА";
            orderDatePicker.MaxDate = DateTime.Today;
            deliveryDatePicker.MaxDate = DateTime.Today.AddMonths(1);

            LoadComboBoxes();

            if (_order != null)
                FillOrderInfo(_order);
        }

        private void LoadComboBoxes()
        {
            // Рестораны
            restaurantComboBox.Items.Clear();
            _restaurantIds.Clear();
            var restaurants = Program.context.Restaurant.OrderBy(r => r.RestaurantName).ToList();
            foreach (var r in restaurants)
            {
                restaurantComboBox.Items.Add(r.RestaurantName);
                _restaurantIds.Add(r.IdRestaurant);
            }
            restaurantComboBox.SelectedIndex = 0;

            // Клиенты (только покупатели)
            clientComboBox.Items.Clear();
            _userIds.Clear();
            var clients = Program.context.User.Where(u => u.RoleId == 3).OrderBy(u => u.UserFIO).ToList();
            foreach (var c in clients)
            {
                clientComboBox.Items.Add(c.UserFIO);
                _userIds.Add(c.IdUser);
            }
            clientComboBox.SelectedIndex = 0;

            // Статусы
            statusComboBox.Items.Clear();
            _statusIds.Clear();
            var statuses = Program.context.Status.OrderBy(s => s.StatusName).ToList();
            foreach (var s in statuses)
            {
                statusComboBox.Items.Add(s.StatusName);
                _statusIds.Add(s.IdStatus);
            }
            statusComboBox.SelectedIndex = 0;
        }

        private void FillOrderInfo(Order o)
        {
            int restaurantIndex = _restaurantIds.IndexOf(o.RestaurantId);
            int clientIndex = _userIds.IndexOf(o.UserId);
            int statusIndex = _statusIds.IndexOf(o.StatusId);

            orderDatePicker.Value = o.DateOrder;
            deliveryDatePicker.Value = o.Zaberut ?? DateTime.Today;
            restaurantComboBox.SelectedIndex = restaurantIndex;
            clientComboBox.SelectedIndex = clientIndex;
            statusComboBox.SelectedIndex = statusIndex;
        }

        private string GenerateNextCode()
        {
            var last = Program.context.Order.OrderByDescending(o => o.Code).FirstOrDefault();
            if (last == null) return "100";
            if (int.TryParse(last.Code, out int num))
                return (num + 1).ToString();
            return Guid.NewGuid().ToString().Substring(0, 6);
        }

        private void SaveChangesLogic()
        {
            if (deliveryDatePicker.Value.Date < orderDatePicker.Value.Date)
            {
                MessageManager.ShowErrorMessage("Дата выдачи не может быть раньше даты заказа!");
                return;
            }

            if (MessageManager.ShowChoiceMessage("Сохранить изменения?", "Подтверждение") == DialogResult.No)
                return;

            if (_order == null)
            {
                _order = new Order();
                Program.context.Order.Add(_order);
            }

            try
            {
                _order.DateOrder = orderDatePicker.Value;
                _order.Zaberut = deliveryDatePicker.Value;
                _order.RestaurantId = _restaurantIds[restaurantComboBox.SelectedIndex];
                _order.UserId = _userIds[clientComboBox.SelectedIndex];
                _order.StatusId = _statusIds[statusComboBox.SelectedIndex];
                _order.Code = GenerateNextCode();

                Program.context.SaveChanges();
                MessageManager.ShowInfoMessage("Данные сохранены", "Успех");
                backButton_Click(null, null);
            }
            catch (Exception ex)
            {
                MessageManager.ShowErrorMessage($"Ошибка сохранения: {ex.Message}");
            }
        }

        private void DeleteOrderLogic()
        {
            if (_order == null) return;
            if (MessageManager.ShowChoiceMessage("Удалить заказ? Это действие необратимо.", "Подтверждение") == DialogResult.No)
                return;

            try
            {
                Program.context.Order.Remove(_order);
                Program.context.SaveChanges();
                MessageManager.ShowInfoMessage("Заказ удалён", "Успех");
                backButton_Click(null, null);
            }
            catch (Exception ex)
            {
                MessageManager.ShowErrorMessage($"Ошибка удаления: {ex.Message}");
            }
        }
        private void saveChangesButton_Click(object sender, EventArgs e)
        {
            SaveChangesLogic();
        }

        private void deleteButton_Click(object sender, EventArgs e)
        {
            DeleteOrderLogic();
        }

        private void backButton_Click(object sender, EventArgs e)
        {
            Form form = new OrderForm();
            form.Show();
            this.Hide();
        }
    }
}
