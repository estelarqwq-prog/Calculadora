namespace Calculadora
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
            lblOperacion = new Label();
            txt_pantalla = new TextBox();
            tableLayoutPanel1 = new TableLayoutPanel();
            btnLimpiar = new Button();
            btnBorrar = new Button();
            btnDivision = new Button();
            btnMultiplicacion = new Button();
            btnSiete = new Button();
            btnOcho = new Button();
            btnNueve = new Button();
            btnResta = new Button();
            btnSuma = new Button();
            btnSeis = new Button();
            btnCinco = new Button();
            btnUno = new Button();
            btnCambiarSigno = new Button();
            btnCuatro = new Button();
            btnDos = new Button();
            btnTres = new Button();
            btnIgual = new Button();
            btnCero = new Button();
            btnDecimal = new Button();
            tableLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // lblOperacion
            // 
            lblOperacion.ForeColor = SystemColors.GrayText;
            lblOperacion.Location = new Point(0, 0);
            lblOperacion.Name = "lblOperacion";
            lblOperacion.Size = new Size(366, 20);
            lblOperacion.TabIndex = 0;
            lblOperacion.Text = "Listo Para Calcular";
            lblOperacion.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txt_pantalla
            // 
            txt_pantalla.Font = new Font("Segoe UI", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txt_pantalla.Location = new Point(2, 24);
            txt_pantalla.Margin = new Padding(3, 4, 3, 4);
            txt_pantalla.Name = "txt_pantalla";
            txt_pantalla.Size = new Size(365, 61);
            txt_pantalla.TabIndex = 1;
            txt_pantalla.Text = "0";
            txt_pantalla.TextAlign = HorizontalAlignment.Right;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 4;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.Controls.Add(btnLimpiar, 0, 0);
            tableLayoutPanel1.Controls.Add(btnBorrar, 1, 0);
            tableLayoutPanel1.Controls.Add(btnDivision, 2, 0);
            tableLayoutPanel1.Controls.Add(btnMultiplicacion, 3, 0);
            tableLayoutPanel1.Controls.Add(btnSiete, 0, 1);
            tableLayoutPanel1.Controls.Add(btnOcho, 1, 1);
            tableLayoutPanel1.Controls.Add(btnNueve, 2, 1);
            tableLayoutPanel1.Controls.Add(btnResta, 3, 1);
            tableLayoutPanel1.Controls.Add(btnSuma, 3, 2);
            tableLayoutPanel1.Controls.Add(btnSeis, 2, 2);
            tableLayoutPanel1.Controls.Add(btnCinco, 1, 2);
            tableLayoutPanel1.Controls.Add(btnUno, 0, 3);
            tableLayoutPanel1.Controls.Add(btnCambiarSigno, 0, 4);
            tableLayoutPanel1.Controls.Add(btnCuatro, 0, 2);
            tableLayoutPanel1.Controls.Add(btnDos, 1, 3);
            tableLayoutPanel1.Controls.Add(btnTres, 2, 3);
            tableLayoutPanel1.Controls.Add(btnIgual, 3, 3);
            tableLayoutPanel1.Controls.Add(btnCero, 1, 4);
            tableLayoutPanel1.Controls.Add(btnDecimal, 2, 4);
            tableLayoutPanel1.Location = new Point(2, 99);
            tableLayoutPanel1.Margin = new Padding(3, 4, 3, 4);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 5;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel1.Size = new Size(366, 467);
            tableLayoutPanel1.TabIndex = 2;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(3, 4);
            btnLimpiar.Margin = new Padding(3, 4, 3, 4);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(85, 85);
            btnLimpiar.TabIndex = 0;
            btnLimpiar.Text = "C";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnBorrar
            // 
            btnBorrar.Location = new Point(94, 4);
            btnBorrar.Margin = new Padding(3, 4, 3, 4);
            btnBorrar.Name = "btnBorrar";
            btnBorrar.Size = new Size(85, 85);
            btnBorrar.TabIndex = 0;
            btnBorrar.Text = "<-";
            btnBorrar.UseVisualStyleBackColor = true;
            btnBorrar.Click += btnBorrar_Click;
            // 
            // btnDivision
            // 
            btnDivision.Location = new Point(185, 4);
            btnDivision.Margin = new Padding(3, 4, 3, 4);
            btnDivision.Name = "btnDivision";
            btnDivision.Size = new Size(85, 85);
            btnDivision.TabIndex = 0;
            btnDivision.Tag = "/";
            btnDivision.Text = "/";
            btnDivision.UseVisualStyleBackColor = true;
            btnDivision.Click += BotonOperador_Clikc;
            // 
            // btnMultiplicacion
            // 
            btnMultiplicacion.Location = new Point(276, 4);
            btnMultiplicacion.Margin = new Padding(3, 4, 3, 4);
            btnMultiplicacion.Name = "btnMultiplicacion";
            btnMultiplicacion.Size = new Size(85, 85);
            btnMultiplicacion.TabIndex = 0;
            btnMultiplicacion.Tag = "*";
            btnMultiplicacion.Text = "X";
            btnMultiplicacion.UseVisualStyleBackColor = true;
            btnMultiplicacion.Click += BotonOperador_Clikc;
            // 
            // btnSiete
            // 
            btnSiete.Location = new Point(3, 97);
            btnSiete.Margin = new Padding(3, 4, 3, 4);
            btnSiete.Name = "btnSiete";
            btnSiete.Size = new Size(85, 85);
            btnSiete.TabIndex = 0;
            btnSiete.Text = "7";
            btnSiete.UseVisualStyleBackColor = true;
            btnSiete.Click += botonDigito_Clikc;
            // 
            // btnOcho
            // 
            btnOcho.Location = new Point(94, 97);
            btnOcho.Margin = new Padding(3, 4, 3, 4);
            btnOcho.Name = "btnOcho";
            btnOcho.Size = new Size(85, 85);
            btnOcho.TabIndex = 0;
            btnOcho.Text = "8";
            btnOcho.UseVisualStyleBackColor = true;
            btnOcho.Click += botonDigito_Clikc;
            // 
            // btnNueve
            // 
            btnNueve.Location = new Point(185, 97);
            btnNueve.Margin = new Padding(3, 4, 3, 4);
            btnNueve.Name = "btnNueve";
            btnNueve.Size = new Size(85, 85);
            btnNueve.TabIndex = 0;
            btnNueve.Text = "9";
            btnNueve.UseVisualStyleBackColor = true;
            btnNueve.Click += botonDigito_Clikc;
            // 
            // btnResta
            // 
            btnResta.Location = new Point(276, 97);
            btnResta.Margin = new Padding(3, 4, 3, 4);
            btnResta.Name = "btnResta";
            btnResta.Size = new Size(85, 85);
            btnResta.TabIndex = 0;
            btnResta.Tag = "-";
            btnResta.Text = "-";
            btnResta.UseVisualStyleBackColor = true;
            btnResta.Click += BotonOperador_Clikc;
            // 
            // btnSuma
            // 
            btnSuma.Location = new Point(276, 190);
            btnSuma.Margin = new Padding(3, 4, 3, 4);
            btnSuma.Name = "btnSuma";
            btnSuma.Size = new Size(85, 85);
            btnSuma.TabIndex = 0;
            btnSuma.Tag = "+";
            btnSuma.Text = "+";
            btnSuma.UseVisualStyleBackColor = true;
            btnSuma.Click += BotonOperador_Clikc;
            // 
            // btnSeis
            // 
            btnSeis.Location = new Point(185, 190);
            btnSeis.Margin = new Padding(3, 4, 3, 4);
            btnSeis.Name = "btnSeis";
            btnSeis.Size = new Size(85, 85);
            btnSeis.TabIndex = 0;
            btnSeis.Text = "6";
            btnSeis.UseVisualStyleBackColor = true;
            btnSeis.Click += botonDigito_Clikc;
            // 
            // btnCinco
            // 
            btnCinco.Location = new Point(94, 190);
            btnCinco.Margin = new Padding(3, 4, 3, 4);
            btnCinco.Name = "btnCinco";
            btnCinco.Size = new Size(85, 85);
            btnCinco.TabIndex = 0;
            btnCinco.Text = "5";
            btnCinco.UseVisualStyleBackColor = true;
            btnCinco.Click += botonDigito_Clikc;
            // 
            // btnUno
            // 
            btnUno.Location = new Point(3, 283);
            btnUno.Margin = new Padding(3, 4, 3, 4);
            btnUno.Name = "btnUno";
            btnUno.Size = new Size(85, 85);
            btnUno.TabIndex = 0;
            btnUno.Text = "1";
            btnUno.UseVisualStyleBackColor = true;
            btnUno.Click += botonDigito_Clikc;
            // 
            // btnCambiarSigno
            // 
            btnCambiarSigno.Location = new Point(3, 376);
            btnCambiarSigno.Margin = new Padding(3, 4, 3, 4);
            btnCambiarSigno.Name = "btnCambiarSigno";
            btnCambiarSigno.Size = new Size(85, 85);
            btnCambiarSigno.TabIndex = 0;
            btnCambiarSigno.Text = "+/-";
            btnCambiarSigno.UseVisualStyleBackColor = true;
            btnCambiarSigno.Click += btnCambiarSigno_Click;
            // 
            // btnCuatro
            // 
            btnCuatro.Location = new Point(3, 190);
            btnCuatro.Margin = new Padding(3, 4, 3, 4);
            btnCuatro.Name = "btnCuatro";
            btnCuatro.Size = new Size(85, 85);
            btnCuatro.TabIndex = 0;
            btnCuatro.Text = "4";
            btnCuatro.UseVisualStyleBackColor = true;
            btnCuatro.Click += botonDigito_Clikc;
            // 
            // btnDos
            // 
            btnDos.Location = new Point(94, 283);
            btnDos.Margin = new Padding(3, 4, 3, 4);
            btnDos.Name = "btnDos";
            btnDos.Size = new Size(85, 85);
            btnDos.TabIndex = 0;
            btnDos.Text = "2";
            btnDos.UseVisualStyleBackColor = true;
            btnDos.Click += botonDigito_Clikc;
            // 
            // btnTres
            // 
            btnTres.Location = new Point(185, 283);
            btnTres.Margin = new Padding(3, 4, 3, 4);
            btnTres.Name = "btnTres";
            btnTres.Size = new Size(85, 85);
            btnTres.TabIndex = 0;
            btnTres.Text = "3";
            btnTres.UseVisualStyleBackColor = true;
            btnTres.Click += botonDigito_Clikc;
            // 
            // btnIgual
            // 
            btnIgual.Location = new Point(276, 283);
            btnIgual.Margin = new Padding(3, 4, 3, 4);
            btnIgual.Name = "btnIgual";
            tableLayoutPanel1.SetRowSpan(btnIgual, 2);
            btnIgual.Size = new Size(85, 179);
            btnIgual.TabIndex = 0;
            btnIgual.Text = "=";
            btnIgual.UseVisualStyleBackColor = true;
            btnIgual.Click += btnIgual_Click;
            // 
            // btnCero
            // 
            btnCero.Location = new Point(94, 376);
            btnCero.Margin = new Padding(3, 4, 3, 4);
            btnCero.Name = "btnCero";
            btnCero.Size = new Size(85, 85);
            btnCero.TabIndex = 0;
            btnCero.Text = "0";
            btnCero.UseVisualStyleBackColor = true;
            btnCero.Click += botonDigito_Clikc;
            // 
            // btnDecimal
            // 
            btnDecimal.Location = new Point(185, 376);
            btnDecimal.Margin = new Padding(3, 4, 3, 4);
            btnDecimal.Name = "btnDecimal";
            btnDecimal.Size = new Size(85, 85);
            btnDecimal.TabIndex = 0;
            btnDecimal.Text = ".";
            btnDecimal.UseVisualStyleBackColor = true;
            btnDecimal.Click += botonDigito_Clikc;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(382, 615);
            Controls.Add(tableLayoutPanel1);
            Controls.Add(txt_pantalla);
            Controls.Add(lblOperacion);
            Margin = new Padding(3, 4, 3, 4);
            Name = "Form1";
            Text = "Calculadora";
            tableLayoutPanel1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblOperacion;
        private TextBox txt_pantalla;
        private TableLayoutPanel tableLayoutPanel1;
        private Button btnLimpiar;
        private Button btnBorrar;
        private Button btnDivision;
        private Button btnMultiplicacion;
        private Button btnSiete;
        private Button btnOcho;
        private Button btnNueve;
        private Button btnResta;
        private Button btnSuma;
        private Button btnSeis;
        private Button btnCinco;
        private Button btnUno;
        private Button btnCambiarSigno;
        private Button btnCuatro;
        private Button btnDos;
        private Button btnTres;
        private Button btnIgual;
        private Button btnCero;
        private Button btnDecimal;
    }
}
