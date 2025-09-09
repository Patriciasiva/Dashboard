namespace Dashboard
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
            labelkpi1Desc = new Label();
            labelkpi2Desc = new Label();
            labelkpi3Desc = new Label();
            labelkpi4Desc = new Label();
            labelkpi1 = new Label();
            labelkpi2 = new Label();
            labelkpi3 = new Label();
            labelkpi4 = new Label();
            cartesianChart2 = new LiveCharts.WinForms.CartesianChart();
            pieChart2 = new LiveCharts.WinForms.PieChart();
            SuspendLayout();
            // 
            // labelkpi1Desc
            // 
            labelkpi1Desc.AutoSize = true;
            labelkpi1Desc.Location = new Point(12, 23);
            labelkpi1Desc.Name = "labelkpi1Desc";
            labelkpi1Desc.Size = new Size(107, 15);
            labelkpi1Desc.TabIndex = 0;
            labelkpi1Desc.Text = "Receita Total (Mês)";
            // 
            // labelkpi2Desc
            // 
            labelkpi2Desc.AutoSize = true;
            labelkpi2Desc.Location = new Point(144, 23);
            labelkpi2Desc.Name = "labelkpi2Desc";
            labelkpi2Desc.Size = new Size(90, 15);
            labelkpi2Desc.TabIndex = 1;
            labelkpi2Desc.Text = "Total De Vendas";
            // 
            // labelkpi3Desc
            // 
            labelkpi3Desc.AutoSize = true;
            labelkpi3Desc.Location = new Point(268, 23);
            labelkpi3Desc.Name = "labelkpi3Desc";
            labelkpi3Desc.Size = new Size(76, 15);
            labelkpi3Desc.TabIndex = 2;
            labelkpi3Desc.Text = "Ticket Médio";
            // 
            // labelkpi4Desc
            // 
            labelkpi4Desc.AutoSize = true;
            labelkpi4Desc.Location = new Point(368, 23);
            labelkpi4Desc.Name = "labelkpi4Desc";
            labelkpi4Desc.Size = new Size(108, 15);
            labelkpi4Desc.TabIndex = 3;
            labelkpi4Desc.Text = "Crescimento Anual";
            // 
            // labelkpi1
            // 
            labelkpi1.AutoSize = true;
            labelkpi1.Location = new Point(35, 66);
            labelkpi1.Name = "labelkpi1";
            labelkpi1.Size = new Size(38, 15);
            labelkpi1.TabIndex = 4;
            labelkpi1.Text = "label5";
            // 
            // labelkpi2
            // 
            labelkpi2.AutoSize = true;
            labelkpi2.Location = new Point(160, 66);
            labelkpi2.Name = "labelkpi2";
            labelkpi2.Size = new Size(38, 15);
            labelkpi2.TabIndex = 5;
            labelkpi2.Text = "label6";
            // 
            // labelkpi3
            // 
            labelkpi3.AutoSize = true;
            labelkpi3.Location = new Point(268, 66);
            labelkpi3.Name = "labelkpi3";
            labelkpi3.Size = new Size(38, 15);
            labelkpi3.TabIndex = 6;
            labelkpi3.Text = "label7";
            // 
            // labelkpi4
            // 
            labelkpi4.AutoSize = true;
            labelkpi4.Location = new Point(394, 66);
            labelkpi4.Name = "labelkpi4";
            labelkpi4.Size = new Size(38, 15);
            labelkpi4.TabIndex = 7;
            labelkpi4.Text = "label8";
            // 
            // cartesianChart2
            // 
            cartesianChart2.BackColor = Color.FromArgb(255, 192, 255);
            cartesianChart2.Location = new Point(12, 103);
            cartesianChart2.Name = "cartesianChart2";
            cartesianChart2.Size = new Size(527, 287);
            cartesianChart2.TabIndex = 8;
            cartesianChart2.Text = "cartesianChart2";
            // 
            // pieChart2
            // 
            pieChart2.BackColor = Color.Gainsboro;
            pieChart2.Location = new Point(545, 313);
            pieChart2.Name = "pieChart2";
            pieChart2.Size = new Size(258, 206);
            pieChart2.TabIndex = 9;
            pieChart2.Text = "pieChart2";
            pieChart2.ChildChanged += pieChart2_ChildChanged;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(815, 531);
            Controls.Add(pieChart2);
            Controls.Add(cartesianChart2);
            Controls.Add(labelkpi4);
            Controls.Add(labelkpi3);
            Controls.Add(labelkpi2);
            Controls.Add(labelkpi1);
            Controls.Add(labelkpi4Desc);
            Controls.Add(labelkpi3Desc);
            Controls.Add(labelkpi2Desc);
            Controls.Add(labelkpi1Desc);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelkpi1Desc;
        private Label labelkpi2Desc;
        private Label labelkpi3Desc;
        private Label labelkpi4Desc;
        private Label labelkpi1;
        private Label labelkpi2;
        private Label labelkpi3;
        private Label labelkpi4;
        private LiveCharts.WinForms.CartesianChart cartesianChart2;
        private LiveCharts.WinForms.PieChart pieChart2;
    }
}
