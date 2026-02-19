namespace hw2._1
{
    partial class EditForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.labelAuthor2 = new System.Windows.Forms.Label();
            this.labelName2 = new System.Windows.Forms.Label();
            this.labelGenre2 = new System.Windows.Forms.Label();
            this.textBoxAuthor2 = new System.Windows.Forms.TextBox();
            this.textBoxName2 = new System.Windows.Forms.TextBox();
            this.textBoxGenre2 = new System.Windows.Forms.TextBox();
            this.groupBoxInfoDiscount2 = new System.Windows.Forms.GroupBox();
            this.radioButtonDiscount2 = new System.Windows.Forms.RadioButton();
            this.radioButtonNoDiscount2 = new System.Windows.Forms.RadioButton();
            this.buttonCancel = new System.Windows.Forms.Button();
            this.buttonSave = new System.Windows.Forms.Button();
            this.groupBoxInfoDiscount2.SuspendLayout();
            this.SuspendLayout();
            // 
            // labelAuthor2
            // 
            this.labelAuthor2.AutoSize = true;
            this.labelAuthor2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelAuthor2.Location = new System.Drawing.Point(13, 13);
            this.labelAuthor2.Name = "labelAuthor2";
            this.labelAuthor2.Size = new System.Drawing.Size(49, 18);
            this.labelAuthor2.TabIndex = 0;
            this.labelAuthor2.Text = "Автор";
            // 
            // labelName2
            // 
            this.labelName2.AutoSize = true;
            this.labelName2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelName2.Location = new System.Drawing.Point(13, 48);
            this.labelName2.Name = "labelName2";
            this.labelName2.Size = new System.Drawing.Size(75, 18);
            this.labelName2.TabIndex = 1;
            this.labelName2.Text = "Название";
            this.labelName2.Click += new System.EventHandler(this.label1_Click);
            // 
            // labelGenre2
            // 
            this.labelGenre2.AutoSize = true;
            this.labelGenre2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelGenre2.Location = new System.Drawing.Point(13, 83);
            this.labelGenre2.Name = "labelGenre2";
            this.labelGenre2.Size = new System.Drawing.Size(46, 18);
            this.labelGenre2.TabIndex = 2;
            this.labelGenre2.Text = "Жанр";
            // 
            // textBoxAuthor2
            // 
            this.textBoxAuthor2.Location = new System.Drawing.Point(117, 13);
            this.textBoxAuthor2.Name = "textBoxAuthor2";
            this.textBoxAuthor2.Size = new System.Drawing.Size(348, 22);
            this.textBoxAuthor2.TabIndex = 3;
            // 
            // textBoxName2
            // 
            this.textBoxName2.Location = new System.Drawing.Point(117, 48);
            this.textBoxName2.Name = "textBoxName2";
            this.textBoxName2.Size = new System.Drawing.Size(348, 22);
            this.textBoxName2.TabIndex = 4;
            // 
            // textBoxGenre2
            // 
            this.textBoxGenre2.Location = new System.Drawing.Point(117, 83);
            this.textBoxGenre2.Name = "textBoxGenre2";
            this.textBoxGenre2.Size = new System.Drawing.Size(348, 22);
            this.textBoxGenre2.TabIndex = 5;
            // 
            // groupBoxInfoDiscount2
            // 
            this.groupBoxInfoDiscount2.Controls.Add(this.radioButtonNoDiscount2);
            this.groupBoxInfoDiscount2.Controls.Add(this.radioButtonDiscount2);
            this.groupBoxInfoDiscount2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.groupBoxInfoDiscount2.Location = new System.Drawing.Point(16, 113);
            this.groupBoxInfoDiscount2.Name = "groupBoxInfoDiscount2";
            this.groupBoxInfoDiscount2.Size = new System.Drawing.Size(449, 80);
            this.groupBoxInfoDiscount2.TabIndex = 6;
            this.groupBoxInfoDiscount2.TabStop = false;
            this.groupBoxInfoDiscount2.Text = "Информация о скидках";
            this.groupBoxInfoDiscount2.Enter += new System.EventHandler(this.groupBox1_Enter);
            // 
            // radioButtonDiscount2
            // 
            this.radioButtonDiscount2.AutoSize = true;
            this.radioButtonDiscount2.Location = new System.Drawing.Point(7, 22);
            this.radioButtonDiscount2.Name = "radioButtonDiscount2";
            this.radioButtonDiscount2.Size = new System.Drawing.Size(186, 22);
            this.radioButtonDiscount2.TabIndex = 0;
            this.radioButtonDiscount2.TabStop = true;
            this.radioButtonDiscount2.Text = "Скидка для студентов";
            this.radioButtonDiscount2.UseVisualStyleBackColor = true;
            // 
            // radioButtonNoDiscount2
            // 
            this.radioButtonNoDiscount2.AutoSize = true;
            this.radioButtonNoDiscount2.Location = new System.Drawing.Point(7, 48);
            this.radioButtonNoDiscount2.Name = "radioButtonNoDiscount2";
            this.radioButtonNoDiscount2.Size = new System.Drawing.Size(108, 22);
            this.radioButtonNoDiscount2.TabIndex = 1;
            this.radioButtonNoDiscount2.TabStop = true;
            this.radioButtonNoDiscount2.Text = "Нет скидки";
            this.radioButtonNoDiscount2.UseVisualStyleBackColor = true;
            // 
            // buttonCancel
            // 
            this.buttonCancel.Location = new System.Drawing.Point(289, 204);
            this.buttonCancel.Name = "buttonCancel";
            this.buttonCancel.Size = new System.Drawing.Size(75, 23);
            this.buttonCancel.TabIndex = 7;
            this.buttonCancel.Text = "Отмена";
            this.buttonCancel.UseVisualStyleBackColor = true;
            // 
            // buttonSave
            // 
            this.buttonSave.Location = new System.Drawing.Point(370, 204);
            this.buttonSave.Name = "buttonSave";
            this.buttonSave.Size = new System.Drawing.Size(95, 23);
            this.buttonSave.TabIndex = 8;
            this.buttonSave.Text = "Сохранить";
            this.buttonSave.UseVisualStyleBackColor = true;
            // 
            // EditForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(477, 236);
            this.Controls.Add(this.buttonSave);
            this.Controls.Add(this.buttonCancel);
            this.Controls.Add(this.groupBoxInfoDiscount2);
            this.Controls.Add(this.textBoxGenre2);
            this.Controls.Add(this.textBoxName2);
            this.Controls.Add(this.textBoxAuthor2);
            this.Controls.Add(this.labelGenre2);
            this.Controls.Add(this.labelName2);
            this.Controls.Add(this.labelAuthor2);
            this.Name = "EditForm";
            this.Text = "Редактор";
            this.groupBoxInfoDiscount2.ResumeLayout(false);
            this.groupBoxInfoDiscount2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label labelAuthor2;
        private System.Windows.Forms.Label labelName2;
        private System.Windows.Forms.Label labelGenre2;
        private System.Windows.Forms.TextBox textBoxAuthor2;
        private System.Windows.Forms.TextBox textBoxName2;
        private System.Windows.Forms.TextBox textBoxGenre2;
        private System.Windows.Forms.GroupBox groupBoxInfoDiscount2;
        private System.Windows.Forms.RadioButton radioButtonNoDiscount2;
        private System.Windows.Forms.RadioButton radioButtonDiscount2;
        private System.Windows.Forms.Button buttonCancel;
        private System.Windows.Forms.Button buttonSave;
    }
}