namespace RestaurantDemo.CustomControls
{
    partial class MealControl
    {
        /// <summary> 
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором компонентов

        /// <summary> 
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.nameLabel = new System.Windows.Forms.Label();
            this.articulLabel = new System.Windows.Forms.Label();
            this.descriptionLabel = new System.Windows.Forms.Label();
            this.kitchenLabel = new System.Windows.Forms.Label();
            this.priceLabel = new System.Windows.Forms.Label();
            this.totalPriceLabel = new System.Windows.Forms.Label();
            this.discountLabel = new System.Windows.Forms.Label();
            this.stockLabel = new System.Windows.Forms.Label();
            this.mealPictureBox = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.mealPictureBox)).BeginInit();
            this.SuspendLayout();
            // 
            // nameLabel
            // 
            this.nameLabel.AutoSize = true;
            this.nameLabel.Location = new System.Drawing.Point(157, 37);
            this.nameLabel.Name = "nameLabel";
            this.nameLabel.Size = new System.Drawing.Size(44, 16);
            this.nameLabel.TabIndex = 1;
            this.nameLabel.Text = "label1";
            this.nameLabel.Click += new System.EventHandler(this.MealControl_Click);
            // 
            // articulLabel
            // 
            this.articulLabel.AutoSize = true;
            this.articulLabel.Location = new System.Drawing.Point(157, 73);
            this.articulLabel.Name = "articulLabel";
            this.articulLabel.Size = new System.Drawing.Size(44, 16);
            this.articulLabel.TabIndex = 2;
            this.articulLabel.Text = "label2";
            this.articulLabel.Click += new System.EventHandler(this.MealControl_Click);
            // 
            // descriptionLabel
            // 
            this.descriptionLabel.AutoSize = true;
            this.descriptionLabel.Location = new System.Drawing.Point(157, 107);
            this.descriptionLabel.Name = "descriptionLabel";
            this.descriptionLabel.Size = new System.Drawing.Size(44, 16);
            this.descriptionLabel.TabIndex = 3;
            this.descriptionLabel.Text = "label3";
            this.descriptionLabel.Click += new System.EventHandler(this.MealControl_Click);
            // 
            // kitchenLabel
            // 
            this.kitchenLabel.AutoSize = true;
            this.kitchenLabel.Location = new System.Drawing.Point(313, 37);
            this.kitchenLabel.Name = "kitchenLabel";
            this.kitchenLabel.Size = new System.Drawing.Size(44, 16);
            this.kitchenLabel.TabIndex = 4;
            this.kitchenLabel.Text = "label4";
            this.kitchenLabel.Click += new System.EventHandler(this.MealControl_Click);
            // 
            // priceLabel
            // 
            this.priceLabel.AutoSize = true;
            this.priceLabel.Location = new System.Drawing.Point(313, 75);
            this.priceLabel.Name = "priceLabel";
            this.priceLabel.Size = new System.Drawing.Size(44, 16);
            this.priceLabel.TabIndex = 5;
            this.priceLabel.Text = "label5";
            this.priceLabel.Click += new System.EventHandler(this.MealControl_Click);
            // 
            // totalPriceLabel
            // 
            this.totalPriceLabel.AutoSize = true;
            this.totalPriceLabel.Location = new System.Drawing.Point(313, 116);
            this.totalPriceLabel.Name = "totalPriceLabel";
            this.totalPriceLabel.Size = new System.Drawing.Size(44, 16);
            this.totalPriceLabel.TabIndex = 6;
            this.totalPriceLabel.Text = "label6";
            this.totalPriceLabel.Click += new System.EventHandler(this.MealControl_Click);
            // 
            // discountLabel
            // 
            this.discountLabel.AutoSize = true;
            this.discountLabel.Location = new System.Drawing.Point(397, 37);
            this.discountLabel.Name = "discountLabel";
            this.discountLabel.Size = new System.Drawing.Size(44, 16);
            this.discountLabel.TabIndex = 7;
            this.discountLabel.Text = "label7";
            this.discountLabel.Click += new System.EventHandler(this.MealControl_Click);
            // 
            // stockLabel
            // 
            this.stockLabel.AutoSize = true;
            this.stockLabel.Location = new System.Drawing.Point(397, 73);
            this.stockLabel.Name = "stockLabel";
            this.stockLabel.Size = new System.Drawing.Size(44, 16);
            this.stockLabel.TabIndex = 8;
            this.stockLabel.Text = "label8";
            this.stockLabel.Click += new System.EventHandler(this.MealControl_Click);
            // 
            // mealPictureBox
            // 
            this.mealPictureBox.Location = new System.Drawing.Point(12, 37);
            this.mealPictureBox.Name = "mealPictureBox";
            this.mealPictureBox.Size = new System.Drawing.Size(100, 72);
            this.mealPictureBox.TabIndex = 0;
            this.mealPictureBox.TabStop = false;
            this.mealPictureBox.Click += new System.EventHandler(this.MealControl_Click);
            // 
            // MealControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.stockLabel);
            this.Controls.Add(this.discountLabel);
            this.Controls.Add(this.totalPriceLabel);
            this.Controls.Add(this.priceLabel);
            this.Controls.Add(this.kitchenLabel);
            this.Controls.Add(this.descriptionLabel);
            this.Controls.Add(this.articulLabel);
            this.Controls.Add(this.nameLabel);
            this.Controls.Add(this.mealPictureBox);
            this.Name = "MealControl";
            this.Size = new System.Drawing.Size(591, 150);
            this.Click += new System.EventHandler(this.MealControl_Click);
            ((System.ComponentModel.ISupportInitialize)(this.mealPictureBox)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox mealPictureBox;
        private System.Windows.Forms.Label nameLabel;
        private System.Windows.Forms.Label articulLabel;
        private System.Windows.Forms.Label descriptionLabel;
        private System.Windows.Forms.Label kitchenLabel;
        private System.Windows.Forms.Label priceLabel;
        private System.Windows.Forms.Label totalPriceLabel;
        private System.Windows.Forms.Label discountLabel;
        private System.Windows.Forms.Label stockLabel;
    }
}
