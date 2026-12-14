namespace CapaPresentacion
{
    partial class frmCajero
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
            this.panel2 = new System.Windows.Forms.Panel();
            this.label9 = new System.Windows.Forms.Label();
            this.btnMinimizar = new System.Windows.Forms.Button();
            this.btnMaximizar = new System.Windows.Forms.Button();
            this.btnCerrar = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnInsertarCajero = new System.Windows.Forms.Button();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.btnNuevo = new System.Windows.Forms.Button();
            this.btnEliminarCajero = new System.Windows.Forms.Button();
            this.btnModificarCajero = new System.Windows.Forms.Button();
            this.dgvCajero = new System.Windows.Forms.DataGridView();
            this.txtNomCajero = new System.Windows.Forms.TextBox();
            this.txtApeCajero = new System.Windows.Forms.TextBox();
            this.txtIdCajero = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.label10 = new System.Windows.Forms.Label();
            this.btnvolver = new System.Windows.Forms.Button();
            this.btnproductoscon = new System.Windows.Forms.Button();
            this.btnfacturascon = new System.Windows.Forms.Button();
            this.btnclientescon = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.panel2.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCajero)).BeginInit();
            this.panel3.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel2
            // 
            this.panel2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel2.BackgroundImage = global::CapaPresentacion.Properties.Resources.fondo002;
            this.panel2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.label1);
            this.panel2.Controls.Add(this.label9);
            this.panel2.Controls.Add(this.btnMinimizar);
            this.panel2.Controls.Add(this.btnMaximizar);
            this.panel2.Controls.Add(this.btnCerrar);
            this.panel2.Location = new System.Drawing.Point(-13, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1221, 67);
            this.panel2.TabIndex = 3;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.BackColor = System.Drawing.Color.Transparent;
            this.label9.Font = new System.Drawing.Font("Milky Nice", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.Color.White;
            this.label9.Location = new System.Drawing.Point(35, 10);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(155, 41);
            this.label9.TabIndex = 4;
            this.label9.Text = "DeliziaJF";
            // 
            // btnMinimizar
            // 
            this.btnMinimizar.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.btnMinimizar.BackColor = System.Drawing.Color.Transparent;
            this.btnMinimizar.BackgroundImage = global::CapaPresentacion.Properties.Resources.minimizar1;
            this.btnMinimizar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnMinimizar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMinimizar.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btnMinimizar.FlatAppearance.BorderSize = 0;
            this.btnMinimizar.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Red;
            this.btnMinimizar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.btnMinimizar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMinimizar.ForeColor = System.Drawing.Color.Transparent;
            this.btnMinimizar.Location = new System.Drawing.Point(947, 10);
            this.btnMinimizar.Name = "btnMinimizar";
            this.btnMinimizar.Size = new System.Drawing.Size(53, 46);
            this.btnMinimizar.TabIndex = 2;
            this.btnMinimizar.UseVisualStyleBackColor = false;
            this.btnMinimizar.Click += new System.EventHandler(this.btnMinimizar_Click);
            // 
            // btnMaximizar
            // 
            this.btnMaximizar.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.btnMaximizar.BackColor = System.Drawing.Color.Transparent;
            this.btnMaximizar.BackgroundImage = global::CapaPresentacion.Properties.Resources.maximizar1;
            this.btnMaximizar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnMaximizar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMaximizar.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btnMaximizar.FlatAppearance.BorderSize = 0;
            this.btnMaximizar.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Red;
            this.btnMaximizar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.btnMaximizar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMaximizar.ForeColor = System.Drawing.Color.Transparent;
            this.btnMaximizar.Location = new System.Drawing.Point(1049, 10);
            this.btnMaximizar.Name = "btnMaximizar";
            this.btnMaximizar.Size = new System.Drawing.Size(53, 46);
            this.btnMaximizar.TabIndex = 1;
            this.btnMaximizar.UseVisualStyleBackColor = false;
            this.btnMaximizar.Click += new System.EventHandler(this.btnMaximizar_Click);
            // 
            // btnCerrar
            // 
            this.btnCerrar.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.btnCerrar.BackColor = System.Drawing.Color.Transparent;
            this.btnCerrar.BackgroundImage = global::CapaPresentacion.Properties.Resources.cerrar_sesion;
            this.btnCerrar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnCerrar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCerrar.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btnCerrar.FlatAppearance.BorderSize = 0;
            this.btnCerrar.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Red;
            this.btnCerrar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.btnCerrar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCerrar.ForeColor = System.Drawing.Color.Transparent;
            this.btnCerrar.Location = new System.Drawing.Point(1152, 9);
            this.btnCerrar.Name = "btnCerrar";
            this.btnCerrar.Size = new System.Drawing.Size(57, 51);
            this.btnCerrar.TabIndex = 0;
            this.btnCerrar.UseVisualStyleBackColor = false;
            this.btnCerrar.Click += new System.EventHandler(this.btnCerrar_Click);
            // 
            // panel1
            // 
            this.panel1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.panel1.BackgroundImage = global::CapaPresentacion.Properties.Resources.fondo003;
            this.panel1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.panel1.Controls.Add(this.groupBox1);
            this.panel1.Controls.Add(this.btnInsertarCajero);
            this.panel1.Controls.Add(this.btnGuardar);
            this.panel1.Controls.Add(this.btnNuevo);
            this.panel1.Controls.Add(this.btnEliminarCajero);
            this.panel1.Controls.Add(this.btnModificarCajero);
            this.panel1.Controls.Add(this.dgvCajero);
            this.panel1.Location = new System.Drawing.Point(247, 84);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(950, 654);
            this.panel1.TabIndex = 5;
            // 
            // btnInsertarCajero
            // 
            this.btnInsertarCajero.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnInsertarCajero.Font = new System.Drawing.Font("Milky Nice", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnInsertarCajero.Location = new System.Drawing.Point(588, 566);
            this.btnInsertarCajero.Name = "btnInsertarCajero";
            this.btnInsertarCajero.Size = new System.Drawing.Size(175, 83);
            this.btnInsertarCajero.TabIndex = 42;
            this.btnInsertarCajero.Text = "Insertar";
            this.btnInsertarCajero.UseVisualStyleBackColor = true;
            // 
            // btnGuardar
            // 
            this.btnGuardar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGuardar.Font = new System.Drawing.Font("Milky Nice", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGuardar.Location = new System.Drawing.Point(769, 565);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(175, 83);
            this.btnGuardar.TabIndex = 41;
            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.UseVisualStyleBackColor = true;
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            // 
            // btnNuevo
            // 
            this.btnNuevo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNuevo.Font = new System.Drawing.Font("Milky Nice", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNuevo.Location = new System.Drawing.Point(13, 566);
            this.btnNuevo.Name = "btnNuevo";
            this.btnNuevo.Size = new System.Drawing.Size(191, 83);
            this.btnNuevo.TabIndex = 40;
            this.btnNuevo.Text = "Nuevo";
            this.btnNuevo.UseVisualStyleBackColor = true;
            this.btnNuevo.Click += new System.EventHandler(this.btnNuevo_Click);
            // 
            // btnEliminarCajero
            // 
            this.btnEliminarCajero.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEliminarCajero.Font = new System.Drawing.Font("Milky Nice", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEliminarCajero.Location = new System.Drawing.Point(210, 566);
            this.btnEliminarCajero.Name = "btnEliminarCajero";
            this.btnEliminarCajero.Size = new System.Drawing.Size(175, 83);
            this.btnEliminarCajero.TabIndex = 39;
            this.btnEliminarCajero.Text = "Eliminar";
            this.btnEliminarCajero.UseVisualStyleBackColor = true;
            this.btnEliminarCajero.Click += new System.EventHandler(this.btnEliminarCajero_Click);
            // 
            // btnModificarCajero
            // 
            this.btnModificarCajero.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnModificarCajero.Font = new System.Drawing.Font("Milky Nice", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnModificarCajero.Location = new System.Drawing.Point(391, 566);
            this.btnModificarCajero.Name = "btnModificarCajero";
            this.btnModificarCajero.Size = new System.Drawing.Size(191, 83);
            this.btnModificarCajero.TabIndex = 38;
            this.btnModificarCajero.Text = "Modificar";
            this.btnModificarCajero.UseVisualStyleBackColor = true;
            this.btnModificarCajero.Click += new System.EventHandler(this.btnModificarCajero_Click);
            // 
            // dgvCajero
            // 
            this.dgvCajero.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCajero.BackgroundColor = System.Drawing.SystemColors.ControlDarkDark;
            this.dgvCajero.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCajero.Location = new System.Drawing.Point(13, 243);
            this.dgvCajero.Name = "dgvCajero";
            this.dgvCajero.RowTemplate.Height = 24;
            this.dgvCajero.Size = new System.Drawing.Size(931, 316);
            this.dgvCajero.TabIndex = 34;
            // 
            // txtNomCajero
            // 
            this.txtNomCajero.Location = new System.Drawing.Point(140, 59);
            this.txtNomCajero.Name = "txtNomCajero";
            this.txtNomCajero.Size = new System.Drawing.Size(247, 32);
            this.txtNomCajero.TabIndex = 29;
            // 
            // txtApeCajero
            // 
            this.txtApeCajero.Location = new System.Drawing.Point(543, 59);
            this.txtApeCajero.Name = "txtApeCajero";
            this.txtApeCajero.Size = new System.Drawing.Size(247, 32);
            this.txtApeCajero.TabIndex = 30;
            // 
            // txtIdCajero
            // 
            this.txtIdCajero.Location = new System.Drawing.Point(140, 127);
            this.txtIdCajero.Name = "txtIdCajero";
            this.txtIdCajero.Size = new System.Drawing.Size(247, 32);
            this.txtIdCajero.TabIndex = 27;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.Font = new System.Drawing.Font("Milky Nice", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.White;
            this.label5.Location = new System.Drawing.Point(430, 59);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(90, 24);
            this.label5.TabIndex = 23;
            this.label5.Text = "Apellido";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Font = new System.Drawing.Font("Milky Nice", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(27, 59);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(87, 24);
            this.label4.TabIndex = 22;
            this.label4.Text = "Nombre";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Milky Nice", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(27, 130);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(96, 24);
            this.label2.TabIndex = 20;
            this.label2.Text = "Id Cajero";
            // 
            // panel3
            // 
            this.panel3.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.panel3.AutoSize = true;
            this.panel3.BackgroundImage = global::CapaPresentacion.Properties.Resources.fondo004;
            this.panel3.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.panel3.Controls.Add(this.label10);
            this.panel3.Controls.Add(this.btnvolver);
            this.panel3.Controls.Add(this.btnproductoscon);
            this.panel3.Controls.Add(this.btnfacturascon);
            this.panel3.Controls.Add(this.btnclientescon);
            this.panel3.Location = new System.Drawing.Point(12, 84);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(223, 654);
            this.panel3.TabIndex = 6;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.BackColor = System.Drawing.Color.Transparent;
            this.label10.Font = new System.Drawing.Font("Milky Nice", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.Color.White;
            this.label10.Location = new System.Drawing.Point(43, 43);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(134, 50);
            this.label10.TabIndex = 5;
            this.label10.Text = "MENU";
            // 
            // btnvolver
            // 
            this.btnvolver.BackColor = System.Drawing.Color.Transparent;
            this.btnvolver.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnvolver.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Red;
            this.btnvolver.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnvolver.Font = new System.Drawing.Font("Milky Nice", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnvolver.ForeColor = System.Drawing.Color.White;
            this.btnvolver.Location = new System.Drawing.Point(18, 552);
            this.btnvolver.Name = "btnvolver";
            this.btnvolver.Size = new System.Drawing.Size(175, 65);
            this.btnvolver.TabIndex = 3;
            this.btnvolver.Text = "VOLVER ";
            this.btnvolver.UseVisualStyleBackColor = false;
            this.btnvolver.Click += new System.EventHandler(this.btnvolver_Click);
            // 
            // btnproductoscon
            // 
            this.btnproductoscon.BackColor = System.Drawing.Color.Transparent;
            this.btnproductoscon.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnproductoscon.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Red;
            this.btnproductoscon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnproductoscon.Font = new System.Drawing.Font("Milky Nice", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnproductoscon.ForeColor = System.Drawing.Color.White;
            this.btnproductoscon.Location = new System.Drawing.Point(27, 341);
            this.btnproductoscon.Name = "btnproductoscon";
            this.btnproductoscon.Size = new System.Drawing.Size(175, 83);
            this.btnproductoscon.TabIndex = 2;
            this.btnproductoscon.Text = "CAJERO";
            this.btnproductoscon.UseVisualStyleBackColor = false;
            this.btnproductoscon.Click += new System.EventHandler(this.btnproductoscon_Click);
            // 
            // btnfacturascon
            // 
            this.btnfacturascon.BackColor = System.Drawing.Color.Transparent;
            this.btnfacturascon.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnfacturascon.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Red;
            this.btnfacturascon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnfacturascon.Font = new System.Drawing.Font("Milky Nice", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnfacturascon.ForeColor = System.Drawing.Color.White;
            this.btnfacturascon.Location = new System.Drawing.Point(27, 240);
            this.btnfacturascon.Name = "btnfacturascon";
            this.btnfacturascon.Size = new System.Drawing.Size(175, 83);
            this.btnfacturascon.TabIndex = 1;
            this.btnfacturascon.Text = "FACTURAS";
            this.btnfacturascon.UseVisualStyleBackColor = false;
            this.btnfacturascon.Click += new System.EventHandler(this.btnfacturascon_Click);
            // 
            // btnclientescon
            // 
            this.btnclientescon.BackColor = System.Drawing.Color.Transparent;
            this.btnclientescon.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnclientescon.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Red;
            this.btnclientescon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnclientescon.Font = new System.Drawing.Font("Milky Nice", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnclientescon.ForeColor = System.Drawing.Color.White;
            this.btnclientescon.Location = new System.Drawing.Point(27, 139);
            this.btnclientescon.Name = "btnclientescon";
            this.btnclientescon.Size = new System.Drawing.Size(175, 83);
            this.btnclientescon.TabIndex = 0;
            this.btnclientescon.Text = "CLIENTES";
            this.btnclientescon.UseVisualStyleBackColor = false;
            this.btnclientescon.Click += new System.EventHandler(this.btnclientescon_Click);
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Milky Nice", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(435, 6);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(339, 50);
            this.label1.TabIndex = 43;
            this.label1.Text = "CONFIGURACION";
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.Transparent;
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.txtNomCajero);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.txtIdCajero);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.txtApeCajero);
            this.groupBox1.Font = new System.Drawing.Font("Milky Nice", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.ForeColor = System.Drawing.Color.White;
            this.groupBox1.Location = new System.Drawing.Point(41, 27);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(843, 211);
            this.groupBox1.TabIndex = 43;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "CAJERO";
            // 
            // frmCajero
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::CapaPresentacion.Properties.Resources.fondo3;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1203, 764);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.panel2);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmCajero";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frmCajero";
            this.Load += new System.EventHandler(this.frmCajero_Load);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCajero)).EndInit();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Button btnMinimizar;
        private System.Windows.Forms.Button btnMaximizar;
        private System.Windows.Forms.Button btnCerrar;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnInsertarCajero;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnNuevo;
        private System.Windows.Forms.Button btnEliminarCajero;
        private System.Windows.Forms.Button btnModificarCajero;
        private System.Windows.Forms.DataGridView dgvCajero;
        private System.Windows.Forms.TextBox txtNomCajero;
        private System.Windows.Forms.TextBox txtApeCajero;
        private System.Windows.Forms.TextBox txtIdCajero;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Button btnvolver;
        private System.Windows.Forms.Button btnproductoscon;
        private System.Windows.Forms.Button btnfacturascon;
        private System.Windows.Forms.Button btnclientescon;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox1;
    }
}