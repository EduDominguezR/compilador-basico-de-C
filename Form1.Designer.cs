// Form1.Designer.cs
using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace practica1
{
    partial class Form1
    {
        private IContainer components = null;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem archivoToolStripMenuItem;
        private ToolStripMenuItem sALirtToolStripMenuItem;
        private ToolStripMenuItem nuevoToolStripMenuItem;
        private ToolStripMenuItem guardarToolStripMenuItem;
        private ToolStripMenuItem guardarComoToolStripMenuItem;
        private ToolStripMenuItem salirToolStripMenuItem;
        private ToolStripMenuItem compilarToolStripMenuItem;
        private ToolStripMenuItem analizarToolStripMenuItem;
        private ToolStripMenuItem solucionToolStripMenuItem;
        private RichTextBox richTextBox1;
        private RichTextBox richTextBox2;

        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            archivoToolStripMenuItem = new ToolStripMenuItem();
            sALirtToolStripMenuItem = new ToolStripMenuItem();
            nuevoToolStripMenuItem = new ToolStripMenuItem();
            guardarToolStripMenuItem = new ToolStripMenuItem();
            guardarComoToolStripMenuItem = new ToolStripMenuItem();
            salirToolStripMenuItem = new ToolStripMenuItem();
            compilarToolStripMenuItem = new ToolStripMenuItem();
            analizarToolStripMenuItem = new ToolStripMenuItem();
            solucionToolStripMenuItem = new ToolStripMenuItem();
            richTextBox1 = new RichTextBox();
            richTextBox2 = new RichTextBox();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(24, 24);
            menuStrip1.Items.AddRange(new ToolStripItem[] { archivoToolStripMenuItem, compilarToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Padding = new Padding(9, 3, 0, 3);
            menuStrip1.Size = new Size(1109, 30);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // archivoToolStripMenuItem
            // 
            archivoToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { sALirtToolStripMenuItem, nuevoToolStripMenuItem, guardarToolStripMenuItem, guardarComoToolStripMenuItem, salirToolStripMenuItem });
            archivoToolStripMenuItem.Name = "archivoToolStripMenuItem";
            archivoToolStripMenuItem.Size = new Size(73, 24);
            archivoToolStripMenuItem.Text = "Archivo";
            // 
            // sALirtToolStripMenuItem
            // 
            sALirtToolStripMenuItem.Name = "sALirtToolStripMenuItem";
            sALirtToolStripMenuItem.Size = new Size(190, 26);
            sALirtToolStripMenuItem.Text = "Abrir";
            sALirtToolStripMenuItem.Click += SALirtToolStripMenuItem_Click;
            // 
            // nuevoToolStripMenuItem
            // 
            nuevoToolStripMenuItem.Name = "nuevoToolStripMenuItem";
            nuevoToolStripMenuItem.Size = new Size(190, 26);
            nuevoToolStripMenuItem.Text = "Nuevo";
            nuevoToolStripMenuItem.Click += NuevoToolStripMenuItem_Click;
            // 
            // guardarToolStripMenuItem
            // 
            guardarToolStripMenuItem.Name = "guardarToolStripMenuItem";
            guardarToolStripMenuItem.Size = new Size(190, 26);
            guardarToolStripMenuItem.Text = "Guardar";
            guardarToolStripMenuItem.Click += GuardarToolStripMenuItem_Click;
            // 
            // guardarComoToolStripMenuItem
            // 
            guardarComoToolStripMenuItem.Name = "guardarComoToolStripMenuItem";
            guardarComoToolStripMenuItem.Size = new Size(190, 26);
            guardarComoToolStripMenuItem.Text = "Guardar como:";
            guardarComoToolStripMenuItem.Click += GuardarComoToolStripMenuItem_Click;
            // 
            // salirToolStripMenuItem
            // 
            salirToolStripMenuItem.Name = "salirToolStripMenuItem";
            salirToolStripMenuItem.Size = new Size(190, 26);
            salirToolStripMenuItem.Text = "Salir";
            salirToolStripMenuItem.Click += SalirToolStripMenuItem_Click;
            // 
            // compilarToolStripMenuItem
            // 
            compilarToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { analizarToolStripMenuItem, solucionToolStripMenuItem });
            compilarToolStripMenuItem.Name = "compilarToolStripMenuItem";
            compilarToolStripMenuItem.Size = new Size(84, 24);
            compilarToolStripMenuItem.Text = "Compilar";
            // 
            // analizarToolStripMenuItem
            // 
            analizarToolStripMenuItem.Name = "analizarToolStripMenuItem";
            analizarToolStripMenuItem.Size = new Size(149, 26);
            analizarToolStripMenuItem.Text = "Analizar";
            analizarToolStripMenuItem.Click += AnalizarToolStripMenuItem_Click;
            // 
            // solucionToolStripMenuItem
            // 
            solucionToolStripMenuItem.Name = "solucionToolStripMenuItem";
            solucionToolStripMenuItem.Size = new Size(149, 26);
            solucionToolStripMenuItem.Text = "Solucion";
            solucionToolStripMenuItem.Click += SolucionToolStripMenuItem_Click;
            // 
            // richTextBox1
            // 
            richTextBox1.Font = new Font("Consolas", 11F);
            richTextBox1.Location = new Point(0, 38);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.Size = new Size(1109, 540);
            richTextBox1.TabIndex = 1;
            richTextBox1.Text = "";
            richTextBox1.WordWrap = false;
            // 
            // richTextBox2
            // 
            richTextBox2.BackColor = Color.Black;
            richTextBox2.DetectUrls = false;
            richTextBox2.Dock = DockStyle.Bottom;
            richTextBox2.Font = new Font("Consolas", 10F);
            richTextBox2.ForeColor = Color.Gainsboro;
            richTextBox2.Location = new Point(0, 610);
            richTextBox2.Name = "richTextBox2";
            richTextBox2.ReadOnly = true;
            richTextBox2.ScrollBars = RichTextBoxScrollBars.Vertical;
            richTextBox2.Size = new Size(1109, 140);
            richTextBox2.TabIndex = 2;
            richTextBox2.Text = "";
            richTextBox2.WordWrap = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1109, 750);
            Controls.Add(richTextBox2);
            Controls.Add(richTextBox1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            Text = "practica1";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }
    }
}
