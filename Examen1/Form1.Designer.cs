namespace Examen1
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtSueldoMensual = new TextBox();
            btnCalcular = new Button();
            label1 = new Label();
            label2 = new Label();
            SuspendLayout();
            // 
            // txtSueldoMensual
            // 
            txtSueldoMensual.Location = new Point(283, 108);
            txtSueldoMensual.Name = "txtSueldoMensual";
            txtSueldoMensual.Size = new Size(200, 39);
            txtSueldoMensual.TabIndex = 0;
            // 
            // btnCalcular
            // 
            btnCalcular.Location = new Point(549, 102);
            btnCalcular.Name = "btnCalcular";
            btnCalcular.Size = new Size(136, 50);
            btnCalcular.TabIndex = 1;
            btnCalcular.Text = "Calcular";
            btnCalcular.UseVisualStyleBackColor = true;
            btnCalcular.Click += btnCalcular_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(58, 108);
            label1.Name = "label1";
            label1.Size = new Size(191, 32);
            label1.TabIndex = 2;
            label1.Text = "Sueldo Mensual:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Black", 19.875F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label2.Location = new Point(67, 9);
            label2.Name = "label2";
            label2.Size = new Size(838, 71);
            label2.TabIndex = 3;
            label2.Text = "Calcula tu ISR y el Sueldo Neto ";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1050, 206);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnCalcular);
            Controls.Add(txtSueldoMensual);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtSueldoMensual;
        private Button btnCalcular;
        private Label label1;
        private Label label2;
    }
}
