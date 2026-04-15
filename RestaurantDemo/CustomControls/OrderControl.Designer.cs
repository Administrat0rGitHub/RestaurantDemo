namespace RestaurantDemo.CustomControls
{
    partial class OrderControl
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
            this.idLabel = new System.Windows.Forms.Label();
            this.dateLabel = new System.Windows.Forms.Label();
            this.restaurantLabel = new System.Windows.Forms.Label();
            this.clientLabel = new System.Windows.Forms.Label();
            this.statusLabel = new System.Windows.Forms.Label();
            this.codeLabel = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // idLabel
            // 
            this.idLabel.AutoSize = true;
            this.idLabel.Location = new System.Drawing.Point(104, 38);
            this.idLabel.Name = "idLabel";
            this.idLabel.Size = new System.Drawing.Size(44, 16);
            this.idLabel.TabIndex = 0;
            this.idLabel.Text = "label1";
            this.idLabel.Click += new System.EventHandler(this.OrderControl_Click);
            // 
            // dateLabel
            // 
            this.dateLabel.AutoSize = true;
            this.dateLabel.Location = new System.Drawing.Point(104, 75);
            this.dateLabel.Name = "dateLabel";
            this.dateLabel.Size = new System.Drawing.Size(44, 16);
            this.dateLabel.TabIndex = 1;
            this.dateLabel.Text = "label2";
            this.dateLabel.Click += new System.EventHandler(this.OrderControl_Click);
            // 
            // restaurantLabel
            // 
            this.restaurantLabel.AutoSize = true;
            this.restaurantLabel.Location = new System.Drawing.Point(104, 108);
            this.restaurantLabel.Name = "restaurantLabel";
            this.restaurantLabel.Size = new System.Drawing.Size(44, 16);
            this.restaurantLabel.TabIndex = 2;
            this.restaurantLabel.Text = "label3";
            this.restaurantLabel.Click += new System.EventHandler(this.OrderControl_Click);
            // 
            // clientLabel
            // 
            this.clientLabel.AutoSize = true;
            this.clientLabel.Location = new System.Drawing.Point(294, 38);
            this.clientLabel.Name = "clientLabel";
            this.clientLabel.Size = new System.Drawing.Size(44, 16);
            this.clientLabel.TabIndex = 3;
            this.clientLabel.Text = "label4";
            this.clientLabel.Click += new System.EventHandler(this.OrderControl_Click);
            // 
            // statusLabel
            // 
            this.statusLabel.AutoSize = true;
            this.statusLabel.Location = new System.Drawing.Point(294, 75);
            this.statusLabel.Name = "statusLabel";
            this.statusLabel.Size = new System.Drawing.Size(44, 16);
            this.statusLabel.TabIndex = 4;
            this.statusLabel.Text = "label5";
            this.statusLabel.Click += new System.EventHandler(this.OrderControl_Click);
            // 
            // codeLabel
            // 
            this.codeLabel.AutoSize = true;
            this.codeLabel.Location = new System.Drawing.Point(294, 108);
            this.codeLabel.Name = "codeLabel";
            this.codeLabel.Size = new System.Drawing.Size(44, 16);
            this.codeLabel.TabIndex = 5;
            this.codeLabel.Text = "label6";
            this.codeLabel.Click += new System.EventHandler(this.OrderControl_Click);
            // 
            // OrderControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.codeLabel);
            this.Controls.Add(this.statusLabel);
            this.Controls.Add(this.clientLabel);
            this.Controls.Add(this.restaurantLabel);
            this.Controls.Add(this.dateLabel);
            this.Controls.Add(this.idLabel);
            this.Name = "OrderControl";
            this.Size = new System.Drawing.Size(568, 150);
            this.Click += new System.EventHandler(this.OrderControl_Click);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label idLabel;
        private System.Windows.Forms.Label dateLabel;
        private System.Windows.Forms.Label restaurantLabel;
        private System.Windows.Forms.Label clientLabel;
        private System.Windows.Forms.Label statusLabel;
        private System.Windows.Forms.Label codeLabel;
    }
}
