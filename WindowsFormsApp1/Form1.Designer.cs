namespace WindowsFormsApp1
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
            this.table = new System.Windows.Forms.DataGridView();
            this.addbtn = new System.Windows.Forms.Button();
            this.del = new System.Windows.Forms.Button();
            this.vidachapanel = new System.Windows.Forms.Panel();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.bilettxt = new System.Windows.Forms.TextBox();
            this.shifrtxt = new System.Windows.Forms.TextBox();
            this.sdacha_fact = new System.Windows.Forms.DateTimePicker();
            this.sdacha = new System.Windows.Forms.DateTimePicker();
            this.vidacha = new System.Windows.Forms.DateTimePicker();
            this.autortxt = new System.Windows.Forms.TextBox();
            this.autorbtn = new System.Windows.Forms.Button();
            this.fiobtn = new System.Windows.Forms.Button();
            this.fiotxt = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.bookpanel = new System.Windows.Forms.Panel();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.descrtxt = new System.Windows.Forms.TextBox();
            this.godizdaniya = new System.Windows.Forms.DateTimePicker();
            this.addbookbtn = new System.Windows.Forms.Button();
            this.SHtxt = new System.Windows.Forms.TextBox();
            this.Authortxt = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.BNametxt = new System.Windows.Forms.TextBox();
            this.cost = new System.Windows.Forms.NumericUpDown();
            this.countnum = new System.Windows.Forms.NumericUpDown();
            this.label14 = new System.Windows.Forms.Label();
            this.vidano = new System.Windows.Forms.NumericUpDown();
            this.label15 = new System.Windows.Forms.Label();
            this.chitpanel = new System.Windows.Forms.Panel();
            this.telnum = new System.Windows.Forms.NumericUpDown();
            this.label16 = new System.Windows.Forms.Label();
            this.label18 = new System.Windows.Forms.Label();
            this.adress = new System.Windows.Forms.TextBox();
            this.fiotext = new System.Windows.Forms.TextBox();
            this.NBilettxt = new System.Windows.Forms.TextBox();
            this.label22 = new System.Windows.Forms.Label();
            this.label23 = new System.Windows.Forms.Label();
            this.button2 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.table)).BeginInit();
            this.vidachapanel.SuspendLayout();
            this.bookpanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cost)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.countnum)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.vidano)).BeginInit();
            this.chitpanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.telnum)).BeginInit();
            this.SuspendLayout();
            // 
            // table
            // 
            this.table.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.table.Location = new System.Drawing.Point(323, 152);
            this.table.Name = "table";
            this.table.Size = new System.Drawing.Size(435, 311);
            this.table.TabIndex = 0;
            // 
            // addbtn
            // 
            this.addbtn.Location = new System.Drawing.Point(17, 207);
            this.addbtn.Name = "addbtn";
            this.addbtn.Size = new System.Drawing.Size(75, 23);
            this.addbtn.TabIndex = 1;
            this.addbtn.Text = "Добавить";
            this.addbtn.UseVisualStyleBackColor = true;
            this.addbtn.Click += new System.EventHandler(this.addbtn_Click);
            // 
            // del
            // 
            this.del.Location = new System.Drawing.Point(16, 236);
            this.del.Name = "del";
            this.del.Size = new System.Drawing.Size(75, 23);
            this.del.TabIndex = 2;
            this.del.Text = "Удалить";
            this.del.UseVisualStyleBackColor = true;
            this.del.Click += new System.EventHandler(this.button2_Click);
            // 
            // vidachapanel
            // 
            this.vidachapanel.Controls.Add(this.label5);
            this.vidachapanel.Controls.Add(this.label4);
            this.vidachapanel.Controls.Add(this.label3);
            this.vidachapanel.Controls.Add(this.label2);
            this.vidachapanel.Controls.Add(this.label1);
            this.vidachapanel.Controls.Add(this.bilettxt);
            this.vidachapanel.Controls.Add(this.shifrtxt);
            this.vidachapanel.Controls.Add(this.sdacha_fact);
            this.vidachapanel.Controls.Add(this.addbtn);
            this.vidachapanel.Controls.Add(this.sdacha);
            this.vidachapanel.Controls.Add(this.del);
            this.vidachapanel.Controls.Add(this.vidacha);
            this.vidachapanel.Location = new System.Drawing.Point(12, 113);
            this.vidachapanel.Name = "vidachapanel";
            this.vidachapanel.Size = new System.Drawing.Size(291, 340);
            this.vidachapanel.TabIndex = 3;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(14, 156);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(77, 13);
            this.label5.TabIndex = 9;
            this.label5.Text = "номер билета";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(14, 117);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(67, 13);
            this.label4.TabIndex = 8;
            this.label4.Text = "шифр книги";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(14, 78);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(105, 13);
            this.label3.TabIndex = 7;
            this.label3.Text = "фактическая сдача";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(14, 39);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(36, 13);
            this.label2.TabIndex = 6;
            this.label2.Text = "сдача";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(14, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(44, 13);
            this.label1.TabIndex = 5;
            this.label1.Text = "выдача";
            // 
            // bilettxt
            // 
            this.bilettxt.Location = new System.Drawing.Point(17, 172);
            this.bilettxt.Name = "bilettxt";
            this.bilettxt.Size = new System.Drawing.Size(100, 20);
            this.bilettxt.TabIndex = 4;
            // 
            // shifrtxt
            // 
            this.shifrtxt.Location = new System.Drawing.Point(17, 133);
            this.shifrtxt.Name = "shifrtxt";
            this.shifrtxt.Size = new System.Drawing.Size(100, 20);
            this.shifrtxt.TabIndex = 3;
            // 
            // sdacha_fact
            // 
            this.sdacha_fact.Location = new System.Drawing.Point(17, 94);
            this.sdacha_fact.Name = "sdacha_fact";
            this.sdacha_fact.Size = new System.Drawing.Size(200, 20);
            this.sdacha_fact.TabIndex = 2;
            // 
            // sdacha
            // 
            this.sdacha.Location = new System.Drawing.Point(17, 55);
            this.sdacha.Name = "sdacha";
            this.sdacha.Size = new System.Drawing.Size(200, 20);
            this.sdacha.TabIndex = 1;
            // 
            // vidacha
            // 
            this.vidacha.Location = new System.Drawing.Point(17, 16);
            this.vidacha.Name = "vidacha";
            this.vidacha.Size = new System.Drawing.Size(200, 20);
            this.vidacha.TabIndex = 0;
            // 
            // autortxt
            // 
            this.autortxt.Location = new System.Drawing.Point(389, 89);
            this.autortxt.Name = "autortxt";
            this.autortxt.Size = new System.Drawing.Size(198, 20);
            this.autortxt.TabIndex = 10;
            // 
            // autorbtn
            // 
            this.autorbtn.Location = new System.Drawing.Point(593, 86);
            this.autorbtn.Name = "autorbtn";
            this.autorbtn.Size = new System.Drawing.Size(75, 23);
            this.autorbtn.TabIndex = 11;
            this.autorbtn.Text = "Поиск";
            this.autorbtn.UseVisualStyleBackColor = true;
            this.autorbtn.Click += new System.EventHandler(this.autorbtn_Click);
            // 
            // fiobtn
            // 
            this.fiobtn.Location = new System.Drawing.Point(593, 35);
            this.fiobtn.Name = "fiobtn";
            this.fiobtn.Size = new System.Drawing.Size(75, 23);
            this.fiobtn.TabIndex = 13;
            this.fiobtn.Text = "Поиск";
            this.fiobtn.UseVisualStyleBackColor = true;
            this.fiobtn.Click += new System.EventHandler(this.fiobtn_Click);
            // 
            // fiotxt
            // 
            this.fiotxt.Location = new System.Drawing.Point(389, 38);
            this.fiotxt.Name = "fiotxt";
            this.fiotxt.Size = new System.Drawing.Size(198, 20);
            this.fiotxt.TabIndex = 12;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(386, 22);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(97, 13);
            this.label6.TabIndex = 10;
            this.label6.Text = "по ФИО читателя";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(386, 73);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(58, 13);
            this.label7.TabIndex = 11;
            this.label7.Text = "По автору";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(408, 130);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 14;
            this.button1.Text = "читатели";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(489, 130);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(75, 23);
            this.button3.TabIndex = 15;
            this.button3.Text = "выдача";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // button4
            // 
            this.button4.Location = new System.Drawing.Point(570, 130);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(75, 23);
            this.button4.TabIndex = 16;
            this.button4.Text = "книги";
            this.button4.UseVisualStyleBackColor = true;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // bookpanel
            // 
            this.bookpanel.Controls.Add(this.vidano);
            this.bookpanel.Controls.Add(this.label15);
            this.bookpanel.Controls.Add(this.countnum);
            this.bookpanel.Controls.Add(this.label14);
            this.bookpanel.Controls.Add(this.cost);
            this.bookpanel.Controls.Add(this.label13);
            this.bookpanel.Controls.Add(this.BNametxt);
            this.bookpanel.Controls.Add(this.Authortxt);
            this.bookpanel.Controls.Add(this.SHtxt);
            this.bookpanel.Controls.Add(this.label8);
            this.bookpanel.Controls.Add(this.label9);
            this.bookpanel.Controls.Add(this.label10);
            this.bookpanel.Controls.Add(this.label11);
            this.bookpanel.Controls.Add(this.label12);
            this.bookpanel.Controls.Add(this.descrtxt);
            this.bookpanel.Controls.Add(this.godizdaniya);
            this.bookpanel.Controls.Add(this.addbookbtn);
            this.bookpanel.Location = new System.Drawing.Point(15, 103);
            this.bookpanel.Name = "bookpanel";
            this.bookpanel.Size = new System.Drawing.Size(291, 371);
            this.bookpanel.TabIndex = 10;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(14, 225);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(61, 13);
            this.label8.TabIndex = 9;
            this.label8.Text = "Аннотации";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(14, 153);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(31, 13);
            this.label9.TabIndex = 8;
            this.label9.Text = "цена";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(14, 114);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(70, 13);
            this.label10.TabIndex = 7;
            this.label10.Text = "Год издания";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(14, 39);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(37, 13);
            this.label11.TabIndex = 6;
            this.label11.Text = "Автор";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(14, 0);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(67, 13);
            this.label12.TabIndex = 5;
            this.label12.Text = "шифр книги";
            // 
            // descrtxt
            // 
            this.descrtxt.Location = new System.Drawing.Point(17, 241);
            this.descrtxt.Name = "descrtxt";
            this.descrtxt.Size = new System.Drawing.Size(100, 20);
            this.descrtxt.TabIndex = 4;
            // 
            // godizdaniya
            // 
            this.godizdaniya.Location = new System.Drawing.Point(17, 130);
            this.godizdaniya.Name = "godizdaniya";
            this.godizdaniya.Size = new System.Drawing.Size(200, 20);
            this.godizdaniya.TabIndex = 2;
            // 
            // addbookbtn
            // 
            this.addbookbtn.Location = new System.Drawing.Point(17, 307);
            this.addbookbtn.Name = "addbookbtn";
            this.addbookbtn.Size = new System.Drawing.Size(75, 23);
            this.addbookbtn.TabIndex = 1;
            this.addbookbtn.Text = "Добавить";
            this.addbookbtn.UseVisualStyleBackColor = true;
            this.addbookbtn.Click += new System.EventHandler(this.addbookbtn_Click);
            // 
            // SHtxt
            // 
            this.SHtxt.Location = new System.Drawing.Point(17, 17);
            this.SHtxt.Name = "SHtxt";
            this.SHtxt.Size = new System.Drawing.Size(100, 20);
            this.SHtxt.TabIndex = 10;
            // 
            // Authortxt
            // 
            this.Authortxt.Location = new System.Drawing.Point(17, 55);
            this.Authortxt.Name = "Authortxt";
            this.Authortxt.Size = new System.Drawing.Size(100, 20);
            this.Authortxt.TabIndex = 11;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(14, 78);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(89, 13);
            this.label13.TabIndex = 13;
            this.label13.Text = "Название книги";
            // 
            // BNametxt
            // 
            this.BNametxt.Location = new System.Drawing.Point(17, 94);
            this.BNametxt.Name = "BNametxt";
            this.BNametxt.Size = new System.Drawing.Size(100, 20);
            this.BNametxt.TabIndex = 12;
            // 
            // cost
            // 
            this.cost.Location = new System.Drawing.Point(17, 169);
            this.cost.Name = "cost";
            this.cost.Size = new System.Drawing.Size(120, 20);
            this.cost.TabIndex = 17;
            // 
            // countnum
            // 
            this.countnum.Location = new System.Drawing.Point(17, 207);
            this.countnum.Name = "countnum";
            this.countnum.Size = new System.Drawing.Size(120, 20);
            this.countnum.TabIndex = 19;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(14, 191);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(66, 13);
            this.label14.TabIndex = 18;
            this.label14.Text = "Количество";
            // 
            // vidano
            // 
            this.vidano.Location = new System.Drawing.Point(17, 281);
            this.vidano.Name = "vidano";
            this.vidano.Size = new System.Drawing.Size(120, 20);
            this.vidano.TabIndex = 21;
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(14, 265);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(46, 13);
            this.label15.TabIndex = 20;
            this.label15.Text = "Выдано";
            // 
            // chitpanel
            // 
            this.chitpanel.Controls.Add(this.telnum);
            this.chitpanel.Controls.Add(this.label16);
            this.chitpanel.Controls.Add(this.label18);
            this.chitpanel.Controls.Add(this.adress);
            this.chitpanel.Controls.Add(this.fiotext);
            this.chitpanel.Controls.Add(this.NBilettxt);
            this.chitpanel.Controls.Add(this.label22);
            this.chitpanel.Controls.Add(this.label23);
            this.chitpanel.Controls.Add(this.button2);
            this.chitpanel.Location = new System.Drawing.Point(9, 134);
            this.chitpanel.Name = "chitpanel";
            this.chitpanel.Size = new System.Drawing.Size(291, 204);
            this.chitpanel.TabIndex = 22;
            // 
            // telnum
            // 
            this.telnum.Location = new System.Drawing.Point(17, 134);
            this.telnum.Name = "telnum";
            this.telnum.Size = new System.Drawing.Size(120, 20);
            this.telnum.TabIndex = 21;
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Location = new System.Drawing.Point(14, 118);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(88, 13);
            this.label16.TabIndex = 20;
            this.label16.Text = "номертелефона";
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Location = new System.Drawing.Point(14, 78);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(38, 13);
            this.label18.TabIndex = 13;
            this.label18.Text = "Адрес";
            // 
            // adress
            // 
            this.adress.Location = new System.Drawing.Point(17, 94);
            this.adress.Name = "adress";
            this.adress.Size = new System.Drawing.Size(100, 20);
            this.adress.TabIndex = 12;
            // 
            // fiotext
            // 
            this.fiotext.Location = new System.Drawing.Point(17, 55);
            this.fiotext.Name = "fiotext";
            this.fiotext.Size = new System.Drawing.Size(100, 20);
            this.fiotext.TabIndex = 11;
            // 
            // NBilettxt
            // 
            this.NBilettxt.Location = new System.Drawing.Point(17, 17);
            this.NBilettxt.Name = "NBilettxt";
            this.NBilettxt.Size = new System.Drawing.Size(100, 20);
            this.NBilettxt.TabIndex = 10;
            // 
            // label22
            // 
            this.label22.AutoSize = true;
            this.label22.Location = new System.Drawing.Point(14, 39);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(34, 13);
            this.label22.TabIndex = 6;
            this.label22.Text = "ФИО";
            // 
            // label23
            // 
            this.label23.AutoSize = true;
            this.label23.Location = new System.Drawing.Point(14, 0);
            this.label23.Name = "label23";
            this.label23.Size = new System.Drawing.Size(77, 13);
            this.label23.TabIndex = 5;
            this.label23.Text = "номер билета";
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(17, 166);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(75, 23);
            this.button2.TabIndex = 1;
            this.button2.Text = "Добавить";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click_1);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1230, 627);
            this.Controls.Add(this.chitpanel);
            this.Controls.Add(this.bookpanel);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.fiobtn);
            this.Controls.Add(this.fiotxt);
            this.Controls.Add(this.autorbtn);
            this.Controls.Add(this.autortxt);
            this.Controls.Add(this.vidachapanel);
            this.Controls.Add(this.table);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.table)).EndInit();
            this.vidachapanel.ResumeLayout(false);
            this.vidachapanel.PerformLayout();
            this.bookpanel.ResumeLayout(false);
            this.bookpanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cost)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.countnum)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.vidano)).EndInit();
            this.chitpanel.ResumeLayout(false);
            this.chitpanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.telnum)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView table;
        private System.Windows.Forms.Button addbtn;
        private System.Windows.Forms.Button del;
        private System.Windows.Forms.Panel vidachapanel;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox bilettxt;
        private System.Windows.Forms.TextBox shifrtxt;
        private System.Windows.Forms.DateTimePicker sdacha_fact;
        private System.Windows.Forms.DateTimePicker sdacha;
        private System.Windows.Forms.DateTimePicker vidacha;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox autortxt;
        private System.Windows.Forms.Button autorbtn;
        private System.Windows.Forms.Button fiobtn;
        private System.Windows.Forms.TextBox fiotxt;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Panel bookpanel;
        private System.Windows.Forms.TextBox Authortxt;
        private System.Windows.Forms.TextBox SHtxt;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox descrtxt;
        private System.Windows.Forms.DateTimePicker godizdaniya;
        private System.Windows.Forms.Button addbookbtn;
        private System.Windows.Forms.NumericUpDown vidano;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.NumericUpDown countnum;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.NumericUpDown cost;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.TextBox BNametxt;
        private System.Windows.Forms.Panel chitpanel;
        private System.Windows.Forms.NumericUpDown telnum;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.TextBox adress;
        private System.Windows.Forms.TextBox fiotext;
        private System.Windows.Forms.TextBox NBilettxt;
        private System.Windows.Forms.Label label22;
        private System.Windows.Forms.Label label23;
        private System.Windows.Forms.Button button2;
    }
}

