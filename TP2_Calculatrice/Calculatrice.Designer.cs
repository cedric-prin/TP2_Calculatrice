namespace TP2_Calculatrice
{
    partial class Calculatrice
    {
        /// <summary>
        /// Variable nécessaire au concepteur.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Nettoyage des ressources utilisées.
        /// </summary>
        /// <param name="disposing">true si les ressources managées doivent être supprimées ; sinon, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Code généré par le Concepteur Windows Form

        /// <summary>
        /// Méthode requise pour la prise en charge du concepteur - ne modifiez pas
        /// le contenu de cette méthode avec l'éditeur de code.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Calculatrice));
            this.btn_addition = new System.Windows.Forms.Button();
            this.btn_effacer = new System.Windows.Forms.Button();
            this.btn_multiplication = new System.Windows.Forms.Button();
            this.btn_arreter = new System.Windows.Forms.Button();
            this.txt_nb1 = new System.Windows.Forms.TextBox();
            this.txt_nb2 = new System.Windows.Forms.TextBox();
            this.txt_nb3 = new System.Windows.Forms.TextBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.pictureBox_addition = new System.Windows.Forms.PictureBox();
            this.btn_division = new System.Windows.Forms.Button();
            this.btn_soustraction = new System.Windows.Forms.Button();
            this.pictureBox_multiplication = new System.Windows.Forms.PictureBox();
            this.pictureBox_division = new System.Windows.Forms.PictureBox();
            this.pictureBox_soustraction = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_addition)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_multiplication)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_division)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_soustraction)).BeginInit();
            this.SuspendLayout();
            // 
            // btn_addition
            // 
            this.btn_addition.Image = ((System.Drawing.Image)(resources.GetObject("btn_addition.Image")));
            this.btn_addition.Location = new System.Drawing.Point(543, 91);
            this.btn_addition.Name = "btn_addition";
            this.btn_addition.Size = new System.Drawing.Size(92, 89);
            this.btn_addition.TabIndex = 0;
            this.btn_addition.UseVisualStyleBackColor = true;
            this.btn_addition.Click += new System.EventHandler(this.btn_addition_Click);
            // 
            // btn_effacer
            // 
            this.btn_effacer.Image = ((System.Drawing.Image)(resources.GetObject("btn_effacer.Image")));
            this.btn_effacer.Location = new System.Drawing.Point(660, 91);
            this.btn_effacer.Name = "btn_effacer";
            this.btn_effacer.Size = new System.Drawing.Size(92, 89);
            this.btn_effacer.TabIndex = 1;
            this.btn_effacer.UseVisualStyleBackColor = true;
            this.btn_effacer.Click += new System.EventHandler(this.btn_effacer_Click);
            // 
            // btn_multiplication
            // 
            this.btn_multiplication.Image = ((System.Drawing.Image)(resources.GetObject("btn_multiplication.Image")));
            this.btn_multiplication.Location = new System.Drawing.Point(543, 218);
            this.btn_multiplication.Name = "btn_multiplication";
            this.btn_multiplication.Size = new System.Drawing.Size(92, 89);
            this.btn_multiplication.TabIndex = 2;
            this.btn_multiplication.UseVisualStyleBackColor = true;
            this.btn_multiplication.Click += new System.EventHandler(this.btn_multiplication_Click);
            // 
            // btn_arreter
            // 
            this.btn_arreter.Image = ((System.Drawing.Image)(resources.GetObject("btn_arreter.Image")));
            this.btn_arreter.Location = new System.Drawing.Point(660, 219);
            this.btn_arreter.Name = "btn_arreter";
            this.btn_arreter.Size = new System.Drawing.Size(92, 88);
            this.btn_arreter.TabIndex = 3;
            this.btn_arreter.UseVisualStyleBackColor = true;
            this.btn_arreter.Click += new System.EventHandler(this.btn_arreter_Click);
            // 
            // txt_nb1
            // 
            this.txt_nb1.Location = new System.Drawing.Point(311, 148);
            this.txt_nb1.Name = "txt_nb1";
            this.txt_nb1.Size = new System.Drawing.Size(167, 20);
            this.txt_nb1.TabIndex = 4;
            this.txt_nb1.TextChanged += new System.EventHandler(this.txt_nb1_TextChanged);
            // 
            // txt_nb2
            // 
            this.txt_nb2.Location = new System.Drawing.Point(311, 192);
            this.txt_nb2.Name = "txt_nb2";
            this.txt_nb2.Size = new System.Drawing.Size(167, 20);
            this.txt_nb2.TabIndex = 5;
            this.txt_nb2.TextChanged += new System.EventHandler(this.txt_nb2_TextChanged);
            // 
            // txt_nb3
            // 
            this.txt_nb3.Location = new System.Drawing.Point(329, 254);
            this.txt_nb3.Name = "txt_nb3";
            this.txt_nb3.Size = new System.Drawing.Size(167, 20);
            this.txt_nb3.TabIndex = 6;
            this.txt_nb3.TextChanged += new System.EventHandler(this.txt_nb3_TextChanged);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(85, 219);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(127, 117);
            this.pictureBox1.TabIndex = 9;
            this.pictureBox1.TabStop = false;
            // 
            // pictureBox_addition
            // 
            this.pictureBox_addition.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox_addition.Image")));
            this.pictureBox_addition.Location = new System.Drawing.Point(105, 112);
            this.pictureBox_addition.Name = "pictureBox_addition";
            this.pictureBox_addition.Size = new System.Drawing.Size(90, 81);
            this.pictureBox_addition.TabIndex = 10;
            this.pictureBox_addition.TabStop = false;
            this.pictureBox_addition.Click += new System.EventHandler(this.pictureBox_addition_Click);
            // 
            // btn_division
            // 
            this.btn_division.Image = ((System.Drawing.Image)(resources.GetObject("btn_division.Image")));
            this.btn_division.Location = new System.Drawing.Point(543, 341);
            this.btn_division.Name = "btn_division";
            this.btn_division.Size = new System.Drawing.Size(92, 88);
            this.btn_division.TabIndex = 11;
            this.btn_division.UseVisualStyleBackColor = true;
            this.btn_division.Click += new System.EventHandler(this.btn_division_Click);
            // 
            // btn_soustraction
            // 
            this.btn_soustraction.Image = ((System.Drawing.Image)(resources.GetObject("btn_soustraction.Image")));
            this.btn_soustraction.Location = new System.Drawing.Point(660, 341);
            this.btn_soustraction.Name = "btn_soustraction";
            this.btn_soustraction.Size = new System.Drawing.Size(92, 88);
            this.btn_soustraction.TabIndex = 12;
            this.btn_soustraction.UseVisualStyleBackColor = true;
            this.btn_soustraction.Click += new System.EventHandler(this.btn_soustraction_Click);
            // 
            // pictureBox_multiplication
            // 
            this.pictureBox_multiplication.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox_multiplication.Image")));
            this.pictureBox_multiplication.Location = new System.Drawing.Point(114, 118);
            this.pictureBox_multiplication.Name = "pictureBox_multiplication";
            this.pictureBox_multiplication.Size = new System.Drawing.Size(72, 68);
            this.pictureBox_multiplication.TabIndex = 13;
            this.pictureBox_multiplication.TabStop = false;
            this.pictureBox_multiplication.Click += new System.EventHandler(this.pictureBox_multiplication_Click);
            // 
            // pictureBox_division
            // 
            this.pictureBox_division.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox_division.Image")));
            this.pictureBox_division.Location = new System.Drawing.Point(112, 114);
            this.pictureBox_division.Name = "pictureBox_division";
            this.pictureBox_division.Size = new System.Drawing.Size(77, 77);
            this.pictureBox_division.TabIndex = 14;
            this.pictureBox_division.TabStop = false;
            this.pictureBox_division.Click += new System.EventHandler(this.pictureBox_division_Click);
            // 
            // pictureBox_soustraction
            // 
            this.pictureBox_soustraction.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox_soustraction.Image")));
            this.pictureBox_soustraction.Location = new System.Drawing.Point(110, 117);
            this.pictureBox_soustraction.Name = "pictureBox_soustraction";
            this.pictureBox_soustraction.Size = new System.Drawing.Size(79, 71);
            this.pictureBox_soustraction.TabIndex = 15;
            this.pictureBox_soustraction.TabStop = false;
            this.pictureBox_soustraction.Click += new System.EventHandler(this.pictureBox_soustraction_Click);
            // 
            // Calculatrice
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.pictureBox_soustraction);
            this.Controls.Add(this.pictureBox_division);
            this.Controls.Add(this.pictureBox_multiplication);
            this.Controls.Add(this.btn_soustraction);
            this.Controls.Add(this.btn_division);
            this.Controls.Add(this.pictureBox_addition);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.txt_nb3);
            this.Controls.Add(this.txt_nb2);
            this.Controls.Add(this.txt_nb1);
            this.Controls.Add(this.btn_arreter);
            this.Controls.Add(this.btn_multiplication);
            this.Controls.Add(this.btn_effacer);
            this.Controls.Add(this.btn_addition);
            this.Name = "Calculatrice";
            this.Text = "Calculatrice";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_addition)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_multiplication)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_division)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_soustraction)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btn_addition;
        private System.Windows.Forms.Button btn_effacer;
        private System.Windows.Forms.Button btn_multiplication;
        private System.Windows.Forms.Button btn_arreter;
        private System.Windows.Forms.TextBox txt_nb1;
        private System.Windows.Forms.TextBox txt_nb2;
        private System.Windows.Forms.TextBox txt_nb3;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox pictureBox_addition;
        private System.Windows.Forms.Button btn_division;
        private System.Windows.Forms.Button btn_soustraction;
        private System.Windows.Forms.PictureBox pictureBox_multiplication;
        private System.Windows.Forms.PictureBox pictureBox_division;
        private System.Windows.Forms.PictureBox pictureBox_soustraction;
    }
}

