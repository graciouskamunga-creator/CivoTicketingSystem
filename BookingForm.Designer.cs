namespace CivoTicketingSystem
{
    partial class BookingForm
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
            this.label1 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.textseat = new System.Windows.Forms.TextBox();
            this.MatchID = new System.Windows.Forms.TextBox();
            this.textticket = new System.Windows.Forms.TextBox();
            this.textprice = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.textemail = new System.Windows.Forms.TextBox();
            this.BOOKBTN = new System.Windows.Forms.Button();
            this.CANCELBTN = new System.Windows.Forms.Button();
            this.textTicketID = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(329, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(83, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "BOOKING";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.Controls.Add(this.label1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(745, 44);
            this.panel1.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(71, 95);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(79, 18);
            this.label2.TabIndex = 4;
            this.label2.Text = "MATCH ID";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // textseat
            // 
            this.textseat.Location = new System.Drawing.Point(177, 150);
            this.textseat.Multiline = true;
            this.textseat.Name = "textseat";
            this.textseat.ReadOnly = true;
            this.textseat.Size = new System.Drawing.Size(457, 37);
            this.textseat.TabIndex = 5;
            // 
            // MatchID
            // 
            this.MatchID.Location = new System.Drawing.Point(177, 96);
            this.MatchID.Multiline = true;
            this.MatchID.Name = "MatchID";
            this.MatchID.ReadOnly = true;
            this.MatchID.Size = new System.Drawing.Size(457, 37);
            this.MatchID.TabIndex = 6;
            // 
            // textticket
            // 
            this.textticket.Location = new System.Drawing.Point(177, 203);
            this.textticket.Multiline = true;
            this.textticket.Name = "textticket";
            this.textticket.ReadOnly = true;
            this.textticket.Size = new System.Drawing.Size(457, 37);
            this.textticket.TabIndex = 7;
            // 
            // textprice
            // 
            this.textprice.Location = new System.Drawing.Point(177, 261);
            this.textprice.Multiline = true;
            this.textprice.Name = "textprice";
            this.textprice.ReadOnly = true;
            this.textprice.Size = new System.Drawing.Size(457, 37);
            this.textprice.TabIndex = 8;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(34, 150);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(116, 18);
            this.label3.TabIndex = 9;
            this.label3.Text = "SEAT NUMBER";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(71, 261);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(53, 18);
            this.label4.TabIndex = 10;
            this.label4.Text = "PRICE";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(48, 202);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(102, 18);
            this.label5.TabIndex = 11;
            this.label5.Text = "TICKET TYPE";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(73, 385);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(51, 18);
            this.label6.TabIndex = 12;
            this.label6.Text = "EMAIL";
            // 
            // textemail
            // 
            this.textemail.Location = new System.Drawing.Point(177, 366);
            this.textemail.Multiline = true;
            this.textemail.Name = "textemail";
            this.textemail.Size = new System.Drawing.Size(457, 37);
            this.textemail.TabIndex = 13;
            // 
            // BOOKBTN
            // 
            this.BOOKBTN.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(133)))), ((int)(((byte)(19)))), ((int)(((byte)(33)))));
            this.BOOKBTN.FlatAppearance.BorderSize = 0;
            this.BOOKBTN.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(10)))), ((int)(((byte)(56)))));
            this.BOOKBTN.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(10)))), ((int)(((byte)(56)))));
            this.BOOKBTN.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BOOKBTN.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BOOKBTN.ForeColor = System.Drawing.Color.White;
            this.BOOKBTN.Location = new System.Drawing.Point(177, 427);
            this.BOOKBTN.Name = "BOOKBTN";
            this.BOOKBTN.Size = new System.Drawing.Size(175, 39);
            this.BOOKBTN.TabIndex = 55;
            this.BOOKBTN.Text = "BOOK TICKET";
            this.BOOKBTN.UseVisualStyleBackColor = false;
            this.BOOKBTN.Click += new System.EventHandler(this.BOOKBTN_Click);
            // 
            // CANCELBTN
            // 
            this.CANCELBTN.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(133)))), ((int)(((byte)(19)))), ((int)(((byte)(33)))));
            this.CANCELBTN.FlatAppearance.BorderSize = 0;
            this.CANCELBTN.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(10)))), ((int)(((byte)(56)))));
            this.CANCELBTN.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(10)))), ((int)(((byte)(56)))));
            this.CANCELBTN.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.CANCELBTN.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CANCELBTN.ForeColor = System.Drawing.Color.White;
            this.CANCELBTN.Location = new System.Drawing.Point(459, 427);
            this.CANCELBTN.Name = "CANCELBTN";
            this.CANCELBTN.Size = new System.Drawing.Size(175, 39);
            this.CANCELBTN.TabIndex = 56;
            this.CANCELBTN.Text = "CANCEL";
            this.CANCELBTN.UseVisualStyleBackColor = false;
            this.CANCELBTN.Click += new System.EventHandler(this.CANCELBTN_Click);
            // 
            // textTicketID
            // 
            this.textTicketID.Location = new System.Drawing.Point(177, 314);
            this.textTicketID.Multiline = true;
            this.textTicketID.Name = "textTicketID";
            this.textTicketID.ReadOnly = true;
            this.textTicketID.Size = new System.Drawing.Size(457, 37);
            this.textTicketID.TabIndex = 57;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(71, 333);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(74, 18);
            this.label7.TabIndex = 58;
            this.label7.Text = "TICKETID";
            // 
            // BookingForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(745, 478);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.textTicketID);
            this.Controls.Add(this.CANCELBTN);
            this.Controls.Add(this.BOOKBTN);
            this.Controls.Add(this.textemail);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.textprice);
            this.Controls.Add(this.textticket);
            this.Controls.Add(this.MatchID);
            this.Controls.Add(this.textseat);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "BookingForm";
            this.Text = "BookingForm";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox textemail;
        private System.Windows.Forms.Button BOOKBTN;
        private System.Windows.Forms.Button CANCELBTN;
        public System.Windows.Forms.TextBox MatchID;
        public System.Windows.Forms.TextBox textseat;
        public System.Windows.Forms.TextBox textticket;
        public System.Windows.Forms.TextBox textprice;
        public System.Windows.Forms.TextBox textTicketID;
        private System.Windows.Forms.Label label7;
    }
}