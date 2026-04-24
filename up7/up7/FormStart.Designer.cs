namespace up7
{
    partial class FormStart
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
            label1 = new Label();
            textBoxNick = new TextBox();
            label2 = new Label();
            radioButtonEasy = new RadioButton();
            radioButtonMedium = new RadioButton();
            radioButtonHard = new RadioButton();
            buttonStart = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(45, 59);
            label1.Name = "label1";
            label1.Size = new Size(141, 29);
            label1.TabIndex = 0;
            label1.Text = "Введите ник:";
            // 
            // textBoxNick
            // 
            textBoxNick.Location = new Point(45, 91);
            textBoxNick.Name = "textBoxNick";
            textBoxNick.Size = new Size(170, 37);
            textBoxNick.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(45, 140);
            label2.Name = "label2";
            label2.Size = new Size(127, 29);
            label2.TabIndex = 2;
            label2.Text = "Сложность:";
            // 
            // radioButtonEasy
            // 
            radioButtonEasy.AutoSize = true;
            radioButtonEasy.Location = new Point(45, 172);
            radioButtonEasy.Name = "radioButtonEasy";
            radioButtonEasy.Size = new Size(174, 33);
            radioButtonEasy.TabIndex = 3;
            radioButtonEasy.TabStop = true;
            radioButtonEasy.Text = "Простая (4×4)";
            radioButtonEasy.UseVisualStyleBackColor = true;
            // 
            // radioButtonMedium
            // 
            radioButtonMedium.AutoSize = true;
            radioButtonMedium.Location = new Point(45, 211);
            radioButtonMedium.Name = "radioButtonMedium";
            radioButtonMedium.Size = new Size(170, 33);
            radioButtonMedium.TabIndex = 4;
            radioButtonMedium.TabStop = true;
            radioButtonMedium.Text = "Средняя (6×6)";
            radioButtonMedium.UseVisualStyleBackColor = true;
            // 
            // radioButtonHard
            // 
            radioButtonHard.AutoSize = true;
            radioButtonHard.Location = new Point(45, 250);
            radioButtonHard.Name = "radioButtonHard";
            radioButtonHard.Size = new Size(176, 33);
            radioButtonHard.TabIndex = 5;
            radioButtonHard.TabStop = true;
            radioButtonHard.Text = "Сложная (8×8)";
            radioButtonHard.UseVisualStyleBackColor = true;
            // 
            // buttonStart
            // 
            buttonStart.Location = new Point(45, 289);
            buttonStart.Name = "buttonStart";
            buttonStart.Size = new Size(141, 50);
            buttonStart.TabIndex = 6;
            buttonStart.Text = "начать игру";
            buttonStart.UseVisualStyleBackColor = true;
            buttonStart.Click += buttonStart_Click;
            // 
            // FormStart
            // 
            AutoScaleDimensions = new SizeF(13F, 29F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(285, 417);
            Controls.Add(buttonStart);
            Controls.Add(radioButtonHard);
            Controls.Add(radioButtonMedium);
            Controls.Add(radioButtonEasy);
            Controls.Add(label2);
            Controls.Add(textBoxNick);
            Controls.Add(label1);
            Font = new Font("Comic Sans MS", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 204);
            Margin = new Padding(6);
            Name = "FormStart";
            ShowInTaskbar = false;
            Text = "FormStart";
            Load += FormStart_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox textBoxNick;
        private Label label2;
        private RadioButton radioButtonEasy;
        private RadioButton radioButtonMedium;
        private RadioButton radioButtonHard;
        private Button buttonStart;
    }
}