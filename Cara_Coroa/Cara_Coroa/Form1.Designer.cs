namespace Cara_Coroa
{
    partial class Form1
    {
        /// <summary>
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.radioCara = new System.Windows.Forms.RadioButton();
            this.radioCoroa = new System.Windows.Forms.RadioButton();
            this.button1 = new System.Windows.Forms.Button();
            this.pctCara = new System.Windows.Forms.PictureBox();
            this.pctCoroa = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.pctCara)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pctCoroa)).BeginInit();
            this.SuspendLayout();
            // 
            // radioCara
            // 
            this.radioCara.AutoSize = true;
            this.radioCara.Location = new System.Drawing.Point(270, 66);
            this.radioCara.Name = "radioCara";
            this.radioCara.Size = new System.Drawing.Size(47, 17);
            this.radioCara.TabIndex = 0;
            this.radioCara.TabStop = true;
            this.radioCara.Text = "Cara";
            this.radioCara.UseVisualStyleBackColor = true;
            // 
            // radioCoroa
            // 
            this.radioCoroa.AutoSize = true;
            this.radioCoroa.Location = new System.Drawing.Point(351, 66);
            this.radioCoroa.Name = "radioCoroa";
            this.radioCoroa.Size = new System.Drawing.Size(53, 17);
            this.radioCoroa.TabIndex = 1;
            this.radioCoroa.TabStop = true;
            this.radioCoroa.Text = "Coroa";
            this.radioCoroa.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(296, 293);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 3;
            this.button1.Text = "Sortear";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // pctCara
            // 
            this.pctCara.Image = global::Cara_Coroa.Properties.Resources.Cara;
            this.pctCara.Location = new System.Drawing.Point(270, 112);
            this.pctCara.Name = "pctCara";
            this.pctCara.Size = new System.Drawing.Size(134, 138);
            this.pctCara.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pctCara.TabIndex = 4;
            this.pctCara.TabStop = false;
            // 
            // pctCoroa
            // 
            this.pctCoroa.Image = global::Cara_Coroa.Properties.Resources.Coroa;
            this.pctCoroa.Location = new System.Drawing.Point(270, 112);
            this.pctCoroa.Name = "pctCoroa";
            this.pctCoroa.Size = new System.Drawing.Size(134, 138);
            this.pctCoroa.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pctCoroa.TabIndex = 2;
            this.pctCoroa.TabStop = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F);
            this.label1.Location = new System.Drawing.Point(248, 25);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(187, 24);
            this.label1.TabIndex = 5;
            this.label1.Text = "Escolha uma Opção:";
            // 
            // timer1
            // 
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.pctCara);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.pctCoroa);
            this.Controls.Add(this.radioCoroa);
            this.Controls.Add(this.radioCara);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.pctCara)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pctCoroa)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.RadioButton radioCara;
        private System.Windows.Forms.RadioButton radioCoroa;
        private System.Windows.Forms.PictureBox pctCoroa;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.PictureBox pctCara;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Timer timer1;
    }
}

