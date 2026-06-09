namespace SistemaBiblioteca
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.grpAutor = new System.Windows.Forms.Label();
            this.txtAutor = new System.Windows.Forms.TextBox();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblAutor = new System.Windows.Forms.Label();
            this.btnGuardarAutor = new System.Windows.Forms.Button();
            this.btnGuardarLibro = new System.Windows.Forms.Button();
            this.lblLibro = new System.Windows.Forms.Label();
            this.txtTitulo = new System.Windows.Forms.TextBox();
            this.grpLibro = new System.Windows.Forms.Label();
            this.btnGuardarInventario = new System.Windows.Forms.Button();
            this.lblIdLibro = new System.Windows.Forms.Label();
            this.txtIdLibro = new System.Windows.Forms.TextBox();
            this.grpInventario = new System.Windows.Forms.Label();
            this.lblCantidad = new System.Windows.Forms.Label();
            this.txtCantidad = new System.Windows.Forms.TextBox();
            this.lblIdAutor = new System.Windows.Forms.Label();
            this.txtIdAutor = new System.Windows.Forms.TextBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.btnMostrar = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.txtEliminar = new System.Windows.Forms.TextBox();
            this.grpEliminar = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // grpAutor
            // 
            this.grpAutor.AutoSize = true;
            this.grpAutor.Location = new System.Drawing.Point(31, 83);
            this.grpAutor.Name = "grpAutor";
            this.grpAutor.Size = new System.Drawing.Size(65, 20);
            this.grpAutor.TabIndex = 0;
            this.grpAutor.Text = "AUTOR";
            this.grpAutor.Click += new System.EventHandler(this.label1_Click);
            // 
            // txtAutor
            // 
            this.txtAutor.Location = new System.Drawing.Point(175, 128);
            this.txtAutor.Name = "txtAutor";
            this.txtAutor.Size = new System.Drawing.Size(319, 26);
            this.txtAutor.TabIndex = 1;
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Location = new System.Drawing.Point(154, 26);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(290, 20);
            this.lblTitulo.TabIndex = 2;
            this.lblTitulo.Text = "SISTEMA DE GESTIÓN DE LIBRERÍA";
            this.lblTitulo.Click += new System.EventHandler(this.label2_Click);
            // 
            // lblAutor
            // 
            this.lblAutor.AutoSize = true;
            this.lblAutor.Location = new System.Drawing.Point(31, 128);
            this.lblAutor.Name = "lblAutor";
            this.lblAutor.Size = new System.Drawing.Size(112, 20);
            this.lblAutor.TabIndex = 3;
            this.lblAutor.Text = "Nombre Autor:";
            this.lblAutor.Click += new System.EventHandler(this.label3_Click);
            // 
            // btnGuardarAutor
            // 
            this.btnGuardarAutor.Location = new System.Drawing.Point(261, 177);
            this.btnGuardarAutor.Name = "btnGuardarAutor";
            this.btnGuardarAutor.Size = new System.Drawing.Size(135, 39);
            this.btnGuardarAutor.TabIndex = 4;
            this.btnGuardarAutor.Text = "Guardar Autor";
            this.btnGuardarAutor.UseVisualStyleBackColor = true;
            this.btnGuardarAutor.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnGuardarLibro
            // 
            this.btnGuardarLibro.Location = new System.Drawing.Point(261, 385);
            this.btnGuardarLibro.Name = "btnGuardarLibro";
            this.btnGuardarLibro.Size = new System.Drawing.Size(135, 39);
            this.btnGuardarLibro.TabIndex = 8;
            this.btnGuardarLibro.Text = "Guardar Libro";
            this.btnGuardarLibro.UseVisualStyleBackColor = true;
            // 
            // lblLibro
            // 
            this.lblLibro.AutoSize = true;
            this.lblLibro.Location = new System.Drawing.Point(31, 289);
            this.lblLibro.Name = "lblLibro";
            this.lblLibro.Size = new System.Drawing.Size(47, 20);
            this.lblLibro.TabIndex = 7;
            this.lblLibro.Text = "Título";
            this.lblLibro.Click += new System.EventHandler(this.label4_Click);
            // 
            // txtTitulo
            // 
            this.txtTitulo.Location = new System.Drawing.Point(175, 289);
            this.txtTitulo.Name = "txtTitulo";
            this.txtTitulo.Size = new System.Drawing.Size(322, 26);
            this.txtTitulo.TabIndex = 6;
            // 
            // grpLibro
            // 
            this.grpLibro.AutoSize = true;
            this.grpLibro.Location = new System.Drawing.Point(31, 244);
            this.grpLibro.Name = "grpLibro";
            this.grpLibro.Size = new System.Drawing.Size(58, 20);
            this.grpLibro.TabIndex = 5;
            this.grpLibro.Text = "LIBRO";
            // 
            // btnGuardarInventario
            // 
            this.btnGuardarInventario.Location = new System.Drawing.Point(261, 593);
            this.btnGuardarInventario.Name = "btnGuardarInventario";
            this.btnGuardarInventario.Size = new System.Drawing.Size(161, 39);
            this.btnGuardarInventario.TabIndex = 12;
            this.btnGuardarInventario.Text = "Guardar Inventario";
            this.btnGuardarInventario.UseVisualStyleBackColor = true;
            // 
            // lblIdLibro
            // 
            this.lblIdLibro.AutoSize = true;
            this.lblIdLibro.Location = new System.Drawing.Point(31, 487);
            this.lblIdLibro.Name = "lblIdLibro";
            this.lblIdLibro.Size = new System.Drawing.Size(66, 20);
            this.lblIdLibro.TabIndex = 11;
            this.lblIdLibro.Text = "Id Libro:";
            // 
            // txtIdLibro
            // 
            this.txtIdLibro.Location = new System.Drawing.Point(175, 487);
            this.txtIdLibro.Name = "txtIdLibro";
            this.txtIdLibro.Size = new System.Drawing.Size(319, 26);
            this.txtIdLibro.TabIndex = 10;
            // 
            // grpInventario
            // 
            this.grpInventario.AutoSize = true;
            this.grpInventario.Location = new System.Drawing.Point(31, 442);
            this.grpInventario.Name = "grpInventario";
            this.grpInventario.Size = new System.Drawing.Size(107, 20);
            this.grpInventario.TabIndex = 9;
            this.grpInventario.Text = "INVENTARIO";
            // 
            // lblCantidad
            // 
            this.lblCantidad.AutoSize = true;
            this.lblCantidad.Location = new System.Drawing.Point(31, 538);
            this.lblCantidad.Name = "lblCantidad";
            this.lblCantidad.Size = new System.Drawing.Size(77, 20);
            this.lblCantidad.TabIndex = 14;
            this.lblCantidad.Text = "Cantidad:";
            this.lblCantidad.Click += new System.EventHandler(this.label8_Click);
            // 
            // txtCantidad
            // 
            this.txtCantidad.Location = new System.Drawing.Point(175, 538);
            this.txtCantidad.Name = "txtCantidad";
            this.txtCantidad.Size = new System.Drawing.Size(319, 26);
            this.txtCantidad.TabIndex = 13;
            // 
            // lblIdAutor
            // 
            this.lblIdAutor.AutoSize = true;
            this.lblIdAutor.Location = new System.Drawing.Point(31, 342);
            this.lblIdAutor.Name = "lblIdAutor";
            this.lblIdAutor.Size = new System.Drawing.Size(70, 20);
            this.lblIdAutor.TabIndex = 22;
            this.lblIdAutor.Text = "Id Autor:";
            // 
            // txtIdAutor
            // 
            this.txtIdAutor.Location = new System.Drawing.Point(175, 336);
            this.txtIdAutor.Name = "txtIdAutor";
            this.txtIdAutor.Size = new System.Drawing.Size(319, 26);
            this.txtIdAutor.TabIndex = 21;
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(110, 738);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 62;
            this.dataGridView1.RowTemplate.Height = 28;
            this.dataGridView1.Size = new System.Drawing.Size(459, 137);
            this.dataGridView1.TabIndex = 24;
            // 
            // btnMostrar
            // 
            this.btnMostrar.Location = new System.Drawing.Point(261, 662);
            this.btnMostrar.Name = "btnMostrar";
            this.btnMostrar.Size = new System.Drawing.Size(161, 45);
            this.btnMostrar.TabIndex = 29;
            this.btnMostrar.Text = "Mostrar inventario";
            this.btnMostrar.UseVisualStyleBackColor = true;
            this.btnMostrar.Click += new System.EventHandler(this.btnMostrar_Click);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(264, 1049);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(161, 39);
            this.button1.TabIndex = 33;
            this.button1.Text = "Eliminar Libro";
            this.button1.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(34, 985);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(66, 20);
            this.label2.TabIndex = 32;
            this.label2.Text = "Id Libro:";
            // 
            // txtEliminar
            // 
            this.txtEliminar.Location = new System.Drawing.Point(178, 979);
            this.txtEliminar.Name = "txtEliminar";
            this.txtEliminar.Size = new System.Drawing.Size(319, 26);
            this.txtEliminar.TabIndex = 31;
            // 
            // grpEliminar
            // 
            this.grpEliminar.AutoSize = true;
            this.grpEliminar.Location = new System.Drawing.Point(34, 940);
            this.grpEliminar.Name = "grpEliminar";
            this.grpEliminar.Size = new System.Drawing.Size(86, 20);
            this.grpEliminar.TabIndex = 30;
            this.grpEliminar.Text = "ELIMINAR";
            this.grpEliminar.Click += new System.EventHandler(this.label3_Click_1);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 1505);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtEliminar);
            this.Controls.Add(this.grpEliminar);
            this.Controls.Add(this.btnMostrar);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.lblIdAutor);
            this.Controls.Add(this.txtIdAutor);
            this.Controls.Add(this.lblCantidad);
            this.Controls.Add(this.txtCantidad);
            this.Controls.Add(this.btnGuardarInventario);
            this.Controls.Add(this.lblIdLibro);
            this.Controls.Add(this.txtIdLibro);
            this.Controls.Add(this.grpInventario);
            this.Controls.Add(this.btnGuardarLibro);
            this.Controls.Add(this.lblLibro);
            this.Controls.Add(this.txtTitulo);
            this.Controls.Add(this.grpLibro);
            this.Controls.Add(this.btnGuardarAutor);
            this.Controls.Add(this.lblAutor);
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.txtAutor);
            this.Controls.Add(this.grpAutor);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label grpAutor;
        private System.Windows.Forms.TextBox txtAutor;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblAutor;
        private System.Windows.Forms.Button btnGuardarAutor;
        private System.Windows.Forms.Button btnGuardarLibro;
        private System.Windows.Forms.Label lblLibro;
        private System.Windows.Forms.TextBox txtTitulo;
        private System.Windows.Forms.Label grpLibro;
        private System.Windows.Forms.Button btnGuardarInventario;
        private System.Windows.Forms.Label lblIdLibro;
        private System.Windows.Forms.TextBox txtIdLibro;
        private System.Windows.Forms.Label grpInventario;
        private System.Windows.Forms.Label lblCantidad;
        private System.Windows.Forms.TextBox txtCantidad;
        private System.Windows.Forms.Label lblIdAutor;
        private System.Windows.Forms.TextBox txtIdAutor;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button btnMostrar;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtEliminar;
        private System.Windows.Forms.Label grpEliminar;
    }
}

