using RestaurantDemo.AppModels;
using RestaurantDemo.Classes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RestaurantDemo.AppForms
{
    public partial class CreateOrUpdateMealForm : Form
    {
        Meal _meal;
        private string _selectedImagePath = null;
        public CreateOrUpdateMealForm(Meal meal = null)
        {
            InitializeComponent();
            _meal = meal;
            SetFormStyle();
        }
        private void SetFormStyle()
        {
            if (titleLabel != null)
                titleLabel.Text = _meal == null ? "ДОБАВЛЕНИЕ БЛЮДА" : "РЕДАКТИРОВАНИЕ БЛЮДА";

            // Загрузка списков
            sizeComboBox.DataSource = Program.context.Size.ToList();
            sizeComboBox.DisplayMember = "SizeName";
            sizeComboBox.ValueMember = "IdSize";

            kitchenComboBox.DataSource = Program.context.Kitchen.ToList();
            kitchenComboBox.DisplayMember = "KitchenName";
            kitchenComboBox.ValueMember = "IdKitchen";

            typeComboBox.DataSource = Program.context.Type.ToList();
            typeComboBox.DisplayMember = "TypeName";
            typeComboBox.ValueMember = "IdType";

            if (_meal != null)
                FillMealInfo(_meal);
        }

        private void FillMealInfo(Meal m)
        {
            articulTextBox.Text = m.Articul;
            nameTextBox.Text = m.MealName;
            sizeComboBox.SelectedValue = m.SizeId;
            priceNumericUpDown.Value = m.Price;
            discountNumericUpDown.Value = m.Discount;
            kitchenComboBox.SelectedValue = m.KitchenId;
            typeComboBox.SelectedValue = m.TypeId;
            promoCheckBox.Checked = m.Promo == 1;
            energoNumericUpDown.Value = m.Energo;
            unitOfTextBox.Text = m.UnitOf.ToString();
            descriptionTextBox.Text = m.Discriptions;
            ImageHelper.SetControlImage(mealPictureBox, m.Photo);
        }

        private void SaveChangesLogic()
        {
            if (ValidationManager.ValidationHelper(articulTextBox.Text, nameTextBox.Text,
                unitOfTextBox.Text, descriptionTextBox.Text))
                return;

            if (MessageManager.ShowChoiceMessage("Сохранить изменения?", "Подтверждение") == DialogResult.No)
                return;

            if (_meal == null)
            {
                _meal = new Meal();
                Program.context.Meal.Add(_meal);
            }

            try
            {
                SaveMeal(_meal);
                Program.context.SaveChanges();
                MessageManager.ShowInfoMessage("Данные сохранены", "Успех");
            }
            catch (Exception ex)
            {
                MessageManager.ShowErrorMessage($"Ошибка сохранения: {ex.Message}");
            }

            backButton_Click(null, null);
        }

        private void SaveMeal(Meal m)
        {
            m.Articul = articulTextBox.Text.Trim();
            m.MealName = nameTextBox.Text.Trim();
            m.SizeId = (int)sizeComboBox.SelectedValue;
            m.Price = (int)priceNumericUpDown.Value;
            m.Discount = (int)discountNumericUpDown.Value;
            m.KitchenId = (int)kitchenComboBox.SelectedValue;
            m.TypeId = (int)typeComboBox.SelectedValue;
            m.Promo = promoCheckBox.Checked ? 1 : 0;
            m.Energo = (int)energoNumericUpDown.Value;
            m.UnitOf = int.TryParse(unitOfTextBox.Text, out int u) ? u : 0;
            m.Discriptions = descriptionTextBox.Text.Trim();

            if (!string.IsNullOrEmpty(_selectedImagePath) && File.Exists(_selectedImagePath))
            {
                string imagesFolder = Path.Combine(Application.StartupPath, "Images");
                if (!Directory.Exists(imagesFolder))
                    Directory.CreateDirectory(imagesFolder);

                if (!string.IsNullOrEmpty(m.Photo))
                {
                    string oldPath = Path.Combine(imagesFolder, m.Photo);
                    if (File.Exists(oldPath))
                        File.Delete(oldPath);
                }

                string fileName = Guid.NewGuid().ToString().Substring(0, 8) + ".jpg";
                string fullPath = Path.Combine(imagesFolder, fileName);

                using (var original = Image.FromFile(_selectedImagePath))
                {
                    var resized = ResizeImage(original, 300, 200);
                    resized.Save(fullPath, System.Drawing.Imaging.ImageFormat.Jpeg);
                }

                m.Photo = fileName;
            }
        }

        private Image ResizeImage(Image img, int maxWidth, int maxHeight)
        {
            double ratioX = (double)maxWidth / img.Width;
            double ratioY = (double)maxHeight / img.Height;
            double ratio = Math.Min(ratioX, ratioY);
            int newWidth = (int)(img.Width * ratio);
            int newHeight = (int)(img.Height * ratio);
            var resized = new Bitmap(newWidth, newHeight);
            using (var g = Graphics.FromImage(resized))
            {
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                g.DrawImage(img, 0, 0, newWidth, newHeight);
            }
            return resized;
        }

        private void DeleteMealLogic()
        {
            if (_meal == null) return;
            if (MessageManager.ShowChoiceMessage("Удалить блюдо? Это действие необратимо.", "Подтверждение") == DialogResult.No)
                return;

            try
            {
                if (!string.IsNullOrEmpty(_meal.Photo))
                {
                    string imagesFolder = Path.Combine(Application.StartupPath, "Images");
                    string filePath = Path.Combine(imagesFolder, _meal.Photo);
                    if (File.Exists(filePath))
                        File.Delete(filePath);
                }

                Program.context.Meal.Remove(_meal);
                Program.context.SaveChanges();
                MessageManager.ShowInfoMessage("Блюдо удалено", "Успех");
                backButton_Click(null, null);
            }
            catch (Exception ex)
            {
                MessageManager.ShowErrorMessage($"Ошибка удаления: {ex.Message}");
            }
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Изображения|*.jpg;*.jpeg;*.png;*.bmp";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using (var img = Image.FromFile(ofd.FileName))
                        {
                            _selectedImagePath = ofd.FileName;
                            mealPictureBox.Image = new Bitmap(img);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageManager.ShowErrorMessage($"Не удалось загрузить изображение: {ex.Message}");
                    }
                }
            }
        }

        private void deleteButton_Click(object sender, EventArgs e)
        {
            DeleteMealLogic();
        }

        private void saveChangesButton_Click(object sender, EventArgs e)
        {
            SaveChangesLogic();
        }

        private void backButton_Click(object sender, EventArgs e)
        {
            Form form = new MainForm();
            form.Show();
            this.Hide();
        }
    }
}
