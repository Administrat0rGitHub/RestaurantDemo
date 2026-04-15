using RestaurantDemo.AppForms;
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

namespace RestaurantDemo.CustomControls
{
    public partial class MealControl : UserControl
    {
        Meal _meal;
        User _user = Program.currentUser;
        public MealControl(Meal meal)
        {
            InitializeComponent();
            _meal = meal;
            FillControlData();
            SetControlColor();
        }

        private void FillControlData()
        {
            nameLabel.Text = $"{_meal.Type?.TypeName ?? ""} \"{_meal.MealName}\"";
            articulLabel.Text = $"Артикул: {_meal.Articul}";
            descriptionLabel.Text = _meal.Discriptions;
            kitchenLabel.Text = $"Кухня: {_meal.Kitchen?.KitchenName ?? ""}";
            priceLabel.Text = $"Цена: {_meal.Price} руб.";
            discountLabel.Text = _meal.Discount > 0 ? $"Скидка {_meal.Discount}%" : "";
            stockLabel.Text = $"В наличии: {_meal.UnitOf}";
            ImageHelper.SetControlImage(mealPictureBox, _meal.Photo);

            if (_meal.Discount > 0)
            {
                double total = _meal.Price * (1 - _meal.Discount / 100.0);
                totalPriceLabel.Text = $"{total:F0} руб.";
                totalPriceLabel.Visible = true;
                priceLabel.Font = new Font(priceLabel.Font, FontStyle.Strikeout);
                priceLabel.ForeColor = Color.Gray;
            }
        }

        private void SetControlColor()
        {
            if (_meal.UnitOf == 0)
                this.BackColor = Color.LightCoral;
            else if (_meal.Discount > 15)
                this.BackColor = Color.LightGreen;
        }

        private void MealControl_Click(object sender, EventArgs e)
        {
            if (_user != null && (_user.IsAdmin || _user.IsManager))
            {
                Form form = new CreateOrUpdateMealForm(_meal);
                form.Show();
                this.ParentForm?.Hide();
            }
        }
    }
}
