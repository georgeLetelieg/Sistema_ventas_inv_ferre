namespace SistemaFerreteria.Presentacion
{
    partial class FrmPrincipal
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.MenuStrip menuPrincipal;
        private System.Windows.Forms.ToolStripMenuItem menuArchivo;
        private System.Windows.Forms.ToolStripMenuItem itemSalir;
        private System.Windows.Forms.ToolStripMenuItem menuMantenedores;
        private System.Windows.Forms.ToolStripMenuItem itemProductos;
        private System.Windows.Forms.ToolStripMenuItem menuOperaciones;
        private System.Windows.Forms.ToolStripMenuItem itemVentas;
        private System.Windows.Forms.ToolStripMenuItem itemHistorialVentas;
        private System.Windows.Forms.ToolStripMenuItem menuVentana;
        private System.Windows.Forms.ToolStripMenuItem itemCascada;
        private System.Windows.Forms.ToolStripMenuItem itemMosaicoHorizontal;
        private System.Windows.Forms.ToolStripMenuItem itemMosaicoVertical;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel lblUsuarioActivo;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.menuPrincipal = new System.Windows.Forms.MenuStrip();
            this.menuArchivo = new System.Windows.Forms.ToolStripMenuItem();
            this.itemSalir = new System.Windows.Forms.ToolStripMenuItem();
            this.menuMantenedores = new System.Windows.Forms.ToolStripMenuItem();
            this.itemProductos = new System.Windows.Forms.ToolStripMenuItem();
            this.menuOperaciones = new System.Windows.Forms.ToolStripMenuItem();
            this.itemVentas = new System.Windows.Forms.ToolStripMenuItem();
            this.itemHistorialVentas = new System.Windows.Forms.ToolStripMenuItem();
            this.menuVentana = new System.Windows.Forms.ToolStripMenuItem();
            this.itemCascada = new System.Windows.Forms.ToolStripMenuItem();
            this.itemMosaicoHorizontal = new System.Windows.Forms.ToolStripMenuItem();
            this.itemMosaicoVertical = new System.Windows.Forms.ToolStripMenuItem();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.lblUsuarioActivo = new System.Windows.Forms.ToolStripStatusLabel();
            this.menuPrincipal.SuspendLayout();
            this.statusStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuPrincipal
            // 
            this.menuPrincipal.GripMargin = new System.Windows.Forms.Padding(2, 2, 0, 2);
            this.menuPrincipal.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.menuPrincipal.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuArchivo,
            this.menuMantenedores,
            this.menuOperaciones,
            this.menuVentana});
            this.menuPrincipal.Location = new System.Drawing.Point(0, 0);
            this.menuPrincipal.Name = "menuPrincipal";
            this.menuPrincipal.Size = new System.Drawing.Size(1200, 36);
            this.menuPrincipal.TabIndex = 1;
            this.menuPrincipal.Text = "menuStrip1";
            // 
            // menuArchivo
            // 
            this.menuArchivo.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.itemSalir});
            this.menuArchivo.Name = "menuArchivo";
            this.menuArchivo.Size = new System.Drawing.Size(88, 29);
            this.menuArchivo.Text = "Archivo";
            // 
            // itemSalir
            // 
            this.itemSalir.Name = "itemSalir";
            this.itemSalir.Size = new System.Drawing.Size(147, 34);
            this.itemSalir.Text = "Salir";
            this.itemSalir.Click += new System.EventHandler(this.itemSalir_Click);
            // 
            // menuMantenedores
            // 
            this.menuMantenedores.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.itemProductos});
            this.menuMantenedores.Name = "menuMantenedores";
            this.menuMantenedores.Size = new System.Drawing.Size(142, 29);
            this.menuMantenedores.Text = "Mantenedores";
            // 
            // itemProductos
            // 
            this.itemProductos.Name = "itemProductos";
            this.itemProductos.Size = new System.Drawing.Size(195, 34);
            this.itemProductos.Text = "Productos";
            this.itemProductos.Click += new System.EventHandler(this.itemProductos_Click);
            // 
            // menuOperaciones
            // 
            this.menuOperaciones.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.itemVentas,
            this.itemHistorialVentas});
            this.menuOperaciones.Name = "menuOperaciones";
            this.menuOperaciones.Size = new System.Drawing.Size(127, 29);
            this.menuOperaciones.Text = "Operaciones";
            // 
            // itemVentas
            // 
            this.itemVentas.Name = "itemVentas";
            this.itemVentas.Size = new System.Drawing.Size(220, 34);
            this.itemVentas.Text = "Ventas";
            this.itemVentas.Click += new System.EventHandler(this.itemVentas_Click);
            // 
            // itemHistorialVentas
            // 
            this.itemHistorialVentas.Name = "itemHistorialVentas";
            this.itemHistorialVentas.Size = new System.Drawing.Size(220, 34);
            this.itemHistorialVentas.Text = "Historial de Ventas";
            this.itemHistorialVentas.Click += new System.EventHandler(this.itemHistorialVentas_Click);
            // 
            // menuVentana
            // 
            this.menuVentana.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.itemCascada,
            this.itemMosaicoHorizontal,
            this.itemMosaicoVertical});
            this.menuVentana.Name = "menuVentana";
            this.menuVentana.Size = new System.Drawing.Size(91, 29);
            this.menuVentana.Text = "Ventana";
            // 
            // itemCascada
            // 
            this.itemCascada.Name = "itemCascada";
            this.itemCascada.Size = new System.Drawing.Size(268, 34);
            this.itemCascada.Text = "Cascada";
            this.itemCascada.Click += new System.EventHandler(this.itemCascada_Click);
            // 
            // itemMosaicoHorizontal
            // 
            this.itemMosaicoHorizontal.Name = "itemMosaicoHorizontal";
            this.itemMosaicoHorizontal.Size = new System.Drawing.Size(268, 34);
            this.itemMosaicoHorizontal.Text = "Mosaico Horizontal";
            this.itemMosaicoHorizontal.Click += new System.EventHandler(this.itemMosaicoHorizontal_Click);
            // 
            // itemMosaicoVertical
            // 
            this.itemMosaicoVertical.Name = "itemMosaicoVertical";
            this.itemMosaicoVertical.Size = new System.Drawing.Size(268, 34);
            this.itemMosaicoVertical.Text = "Mosaico Vertical";
            this.itemMosaicoVertical.Click += new System.EventHandler(this.itemMosaicoVertical_Click);
            // 
            // statusStrip
            // 
            this.statusStrip.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblUsuarioActivo});
            this.statusStrip.Location = new System.Drawing.Point(0, 660);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Padding = new System.Windows.Forms.Padding(2, 0, 21, 0);
            this.statusStrip.Size = new System.Drawing.Size(1200, 32);
            this.statusStrip.TabIndex = 2;
            this.statusStrip.Text = "statusStrip1";
            // 
            // lblUsuarioActivo
            // 
            this.lblUsuarioActivo.Name = "lblUsuarioActivo";
            this.lblUsuarioActivo.Size = new System.Drawing.Size(150, 25);
            this.lblUsuarioActivo.Text = "Usuario: Ninguno";
            // 
            // FrmPrincipal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 692);
            this.Controls.Add(this.statusStrip);
            this.Controls.Add(this.menuPrincipal);
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.menuPrincipal;
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "FrmPrincipal";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Sistema de Ferretería";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.menuPrincipal.ResumeLayout(false);
            this.menuPrincipal.PerformLayout();
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}