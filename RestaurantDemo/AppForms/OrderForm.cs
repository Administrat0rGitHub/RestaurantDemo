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

namespace RestaurantDemo.AppForms
{
    public partial class OrderForm : Form
    {
        public OrderForm()
        {
            InitializeComponent();
            SetFormStyle();
        }
        private void SetFormStyle()
        {
            fioLabel.Text = Program.currentUser?.UserFIO ?? "";
            addOrderButton.Visible = Program.currentUser?.IsAdmin == true || Program.currentUser?.IsManager == true;
        }

        private void OrderForm_Load(object sender, EventArgs e)
        {
            RefreshOrders();
        }
        private void RefreshOrders()
        {
            flowLayoutPanel.Controls.Clear();
            var orders = Program.context.Order.OrderByDescending(o => o.DateOrder).ToList();
            foreach (var order in orders)
            {
                OrderControl control = new OrderControl(order);
                control.Margin = new Padding(10);
                flowLayoutPanel.Controls.Add(control);
            }
        }

        private void logOutButton_Click(object sender, EventArgs e)
        {
            Form form = new AuthorizationForm();
            form.Show();
            this.Hide();
        }

        private void addOrderButton_Click(object sender, EventArgs e)
        {
            Form form = new CreateOrUpdateOrderForm();
            form.Show();
            this.Hide();
        }

        private void backButton_Click(object sender, EventArgs e)
        {
            Form form = new MainForm();
            form.Show();
            this.Hide();
        }
    }
}
