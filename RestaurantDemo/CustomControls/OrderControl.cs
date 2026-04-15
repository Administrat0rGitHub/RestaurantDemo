using RestaurantDemo.AppForms;
using RestaurantDemo.AppModels;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RestaurantDemo.CustomControls
{
    public partial class OrderControl : UserControl
    {
        Order _order;
        public OrderControl(Order order)
        {
            InitializeComponent();
            _order = order;
            FillData();
        }   
        private void FillData()
        {
            idLabel.Text = $"Заказ №{_order.IdOrder}";
            dateLabel.Text = $"Дата: {_order.DateOrder.ToShortDateString()}";
            restaurantLabel.Text = $"Ресторан: {_order.Restaurant?.RestaurantName ?? ""}";
            clientLabel.Text = $"Клиент: {_order.User?.UserFIO ?? ""}";
            statusLabel.Text = $"Статус: {_order.Status?.StatusName ?? ""}";
            codeLabel.Text = $"Код получения: {_order.Code}";
        }

        private void OrderControl_Click(object sender, EventArgs e)
        {
            if (Program.currentUser?.IsAdmin == true || Program.currentUser?.IsManager == true)
            {
                Form form = new CreateOrUpdateOrderForm(_order);
                form.Show();
                this.ParentForm?.Hide();
            }
        }
    }
}
