namespace goldcalculator
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.gldgrm = new System.Windows.Forms.TextBox();
            this.grmcst = new System.Windows.Forms.TextBox();
            this.crrncy = new System.Windows.Forms.TextBox();
            this.cstusd = new System.Windows.Forms.TextBox();
            this.prc = new System.Windows.Forms.TextBox();
            this.cstazn = new System.Windows.Forms.TextBox();
            this.prft = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Malgun Gothic", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Beige;
            this.label1.Location = new System.Drawing.Point(91, 63);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(199, 46);
            this.label1.TabIndex = 0;
            this.label1.Text = "gold gram :";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Malgun Gothic", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Beige;
            this.label2.Location = new System.Drawing.Point(65, 109);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(225, 46);
            this.label2.TabIndex = 1;
            this.label2.Text = "1 gram cost :";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Malgun Gothic", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.Beige;
            this.label3.Location = new System.Drawing.Point(28, 155);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(262, 46);
            this.label3.TabIndex = 2;
            this.label3.Text = "total cost USD :";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Malgun Gothic", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.Beige;
            this.label4.Location = new System.Drawing.Point(120, 201);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(170, 46);
            this.label4.TabIndex = 3;
            this.label4.Text = "currency :";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Malgun Gothic", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.Beige;
            this.label5.Location = new System.Drawing.Point(28, 250);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(264, 46);
            this.label5.TabIndex = 4;
            this.label5.Text = "total cost AZN :";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Malgun Gothic", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.Beige;
            this.label6.Location = new System.Drawing.Point(177, 297);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(113, 46);
            this.label6.TabIndex = 5;
            this.label6.Text = "price :";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Malgun Gothic", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.Beige;
            this.label7.Location = new System.Drawing.Point(168, 343);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(122, 46);
            this.label7.TabIndex = 6;
            this.label7.Text = "profit :";
            // 
            // gldgrm
            // 
            this.gldgrm.Location = new System.Drawing.Point(286, 77);
            this.gldgrm.Name = "gldgrm";
            this.gldgrm.Size = new System.Drawing.Size(330, 30);
            this.gldgrm.TabIndex = 14;
            this.gldgrm.TextChanged += new System.EventHandler(this.gldgrm_TextChanged);
            // 
            // grmcst
            // 
            this.grmcst.Location = new System.Drawing.Point(286, 125);
            this.grmcst.Name = "grmcst";
            this.grmcst.Size = new System.Drawing.Size(330, 30);
            this.grmcst.TabIndex = 15;
            this.grmcst.TextChanged += new System.EventHandler(this.grmcst_TextChanged);
            // 
            // crrncy
            // 
            this.crrncy.Location = new System.Drawing.Point(286, 217);
            this.crrncy.Name = "crrncy";
            this.crrncy.Size = new System.Drawing.Size(330, 30);
            this.crrncy.TabIndex = 17;
            this.crrncy.TextChanged += new System.EventHandler(this.crrncy_TextChanged);
            // 
            // cstusd
            // 
            this.cstusd.Location = new System.Drawing.Point(286, 169);
            this.cstusd.Name = "cstusd";
            this.cstusd.Size = new System.Drawing.Size(330, 30);
            this.cstusd.TabIndex = 16;
            this.cstusd.TextChanged += new System.EventHandler(this.cstusd_TextChanged);
            // 
            // prc
            // 
            this.prc.Location = new System.Drawing.Point(286, 310);
            this.prc.Name = "prc";
            this.prc.Size = new System.Drawing.Size(330, 30);
            this.prc.TabIndex = 19;
            this.prc.TextChanged += new System.EventHandler(this.prc_TextChanged);
            // 
            // cstazn
            // 
            this.cstazn.Location = new System.Drawing.Point(286, 264);
            this.cstazn.Name = "cstazn";
            this.cstazn.Size = new System.Drawing.Size(330, 30);
            this.cstazn.TabIndex = 18;
            this.cstazn.TextChanged += new System.EventHandler(this.cstazn_TextChanged);
            // 
            // prft
            // 
            this.prft.Location = new System.Drawing.Point(286, 357);
            this.prft.Name = "prft";
            this.prft.Size = new System.Drawing.Size(330, 30);
            this.prft.TabIndex = 20;
            this.prft.TextChanged += new System.EventHandler(this.prft_TextChanged);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Segoe UI", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.Beige;
            this.label8.Location = new System.Drawing.Point(438, 9);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(335, 46);
            this.label8.TabIndex = 21;
            this.label8.Text = "GOLD CALCULATOR";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DarkSeaGreen;
            this.ClientSize = new System.Drawing.Size(1200, 703);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.prft);
            this.Controls.Add(this.prc);
            this.Controls.Add(this.cstazn);
            this.Controls.Add(this.crrncy);
            this.Controls.Add(this.cstusd);
            this.Controls.Add(this.grmcst);
            this.Controls.Add(this.gldgrm);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox gldgrm;
        private System.Windows.Forms.TextBox grmcst;
        private System.Windows.Forms.TextBox crrncy;
        private System.Windows.Forms.TextBox cstusd;
        private System.Windows.Forms.TextBox prc;
        private System.Windows.Forms.TextBox cstazn;
        private System.Windows.Forms.TextBox prft;
        private System.Windows.Forms.Label label8;
    }
}

