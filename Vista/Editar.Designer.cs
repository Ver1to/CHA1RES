namespace Vista
{
    partial class Editar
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
            btnGuardar = new Button();
            txtFecha = new DateTimePicker();
            txtPrecio = new TextBox();
            txtDescripcion = new TextBox();
            txtNombre = new TextBox();
            label1 = new Label();
            lblId = new Label();
            label2 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            SuspendLayout();
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(281, 290);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(94, 29);
            btnGuardar.TabIndex = 18;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // txtFecha
            // 
            txtFecha.Location = new Point(233, 222);
            txtFecha.Name = "txtFecha";
            txtFecha.Size = new Size(250, 27);
            txtFecha.TabIndex = 17;
            // 
            // txtPrecio
            // 
            txtPrecio.Location = new Point(233, 179);
            txtPrecio.Name = "txtPrecio";
            txtPrecio.Size = new Size(250, 27);
            txtPrecio.TabIndex = 16;
            // 
            // txtDescripcion
            // 
            txtDescripcion.Location = new Point(234, 130);
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.Size = new Size(249, 27);
            txtDescripcion.TabIndex = 15;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(233, 81);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(250, 27);
            txtNombre.TabIndex = 14;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(178, 45);
            label1.Name = "label1";
            label1.Size = new Size(25, 20);
            label1.TabIndex = 0;
            label1.Text = "Id:";
            // 
            // lblId
            // 
            lblId.AutoSize = true;
            lblId.Location = new Point(233, 45);
            lblId.Name = "lblId";
            lblId.Size = new Size(22, 20);
            lblId.TabIndex = 1;
            lblId.Text = "Id";
            lblId.Click += lblId_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(148, 227);
            label2.Name = "label2";
            label2.Size = new Size(47, 20);
            label2.TabIndex = 13;
            label2.Text = "Fecha";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(148, 182);
            label7.Name = "label7";
            label7.Size = new Size(50, 20);
            label7.TabIndex = 12;
            label7.Text = "Precio";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(148, 132);
            label8.Name = "label8";
            label8.Size = new Size(87, 20);
            label8.TabIndex = 11;
            label8.Text = "Descripción";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(148, 84);
            label9.Name = "label9";
            label9.Size = new Size(64, 20);
            label9.TabIndex = 10;
            label9.Text = "Nombre";
            // 
            // Editar
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(859, 488);
            Controls.Add(btnGuardar);
            Controls.Add(txtFecha);
            Controls.Add(txtPrecio);
            Controls.Add(txtDescripcion);
            Controls.Add(txtNombre);
            Controls.Add(label2);
            Controls.Add(label7);
            Controls.Add(label8);
            Controls.Add(label9);
            Controls.Add(lblId);
            Controls.Add(label1);
            Name = "Editar";
            Text = "Editar";
            Load += Editar_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label lblId;
        private Button btnGuardar;
        private DateTimePicker txtFecha;
        private TextBox txtPrecio;
        private TextBox txtDescripcion;
        private TextBox txtNombre;
        private Label label2;
        private Label label7;
        private Label label8;
        private Label label9;
    }
}