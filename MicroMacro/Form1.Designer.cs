namespace MicroMacro
{
    partial class Form1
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
            this.background = new System.Windows.Forms.Panel();
            this.progress = new System.Windows.Forms.ProgressBar();
            this.record = new System.Windows.Forms.Button();
            this.play = new System.Windows.Forms.Button();
            this.elapsed_time = new System.Windows.Forms.Label();
            this.repeats = new System.Windows.Forms.Label();
            this.macro_list = new System.Windows.Forms.ListBox();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.save = new System.Windows.Forms.Button();
            this.load = new System.Windows.Forms.Button();
            this.background.SuspendLayout();
            this.SuspendLayout();
            // 
            // background
            // 
            this.background.BackColor = System.Drawing.Color.White;
            this.background.Controls.Add(this.load);
            this.background.Controls.Add(this.save);
            this.background.Controls.Add(this.textBox1);
            this.background.Controls.Add(this.macro_list);
            this.background.Controls.Add(this.repeats);
            this.background.Controls.Add(this.elapsed_time);
            this.background.Controls.Add(this.play);
            this.background.Controls.Add(this.record);
            this.background.Controls.Add(this.progress);
            this.background.Location = new System.Drawing.Point(1, 1);
            this.background.Name = "background";
            this.background.Size = new System.Drawing.Size(506, 194);
            this.background.TabIndex = 0;
            // 
            // progress
            // 
            this.progress.Location = new System.Drawing.Point(3, 175);
            this.progress.MarqueeAnimationSpeed = 0;
            this.progress.Name = "progress";
            this.progress.Size = new System.Drawing.Size(228, 16);
            this.progress.Step = 1;
            this.progress.TabIndex = 2;
            // 
            // record
            // 
            this.record.BackColor = System.Drawing.Color.LightCoral;
            this.record.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.record.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.record.Location = new System.Drawing.Point(7, 43);
            this.record.Name = "record";
            this.record.Size = new System.Drawing.Size(100, 39);
            this.record.TabIndex = 3;
            this.record.Text = "Record";
            this.record.UseVisualStyleBackColor = false;
            this.record.Click += new System.EventHandler(this.record_Click);
            // 
            // play
            // 
            this.play.BackColor = System.Drawing.Color.PaleGreen;
            this.play.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.play.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.play.Location = new System.Drawing.Point(131, 43);
            this.play.Name = "play";
            this.play.Size = new System.Drawing.Size(100, 39);
            this.play.TabIndex = 4;
            this.play.Text = "Start";
            this.play.UseVisualStyleBackColor = false;
            this.play.Click += new System.EventHandler(this.play_Click);
            // 
            // elapsed_time
            // 
            this.elapsed_time.AutoSize = true;
            this.elapsed_time.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.elapsed_time.Location = new System.Drawing.Point(3, 152);
            this.elapsed_time.Name = "elapsed_time";
            this.elapsed_time.Size = new System.Drawing.Size(113, 20);
            this.elapsed_time.TabIndex = 5;
            this.elapsed_time.Text = "Time Elapsed: ";
            // 
            // repeats
            // 
            this.repeats.AutoSize = true;
            this.repeats.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.repeats.Location = new System.Drawing.Point(237, 175);
            this.repeats.Name = "repeats";
            this.repeats.Size = new System.Drawing.Size(65, 16);
            this.repeats.TabIndex = 6;
            this.repeats.Text = "Repeats: ";
            // 
            // macro_list
            // 
            this.macro_list.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(230)))), ((int)(((byte)(230)))));
            this.macro_list.FormattingEnabled = true;
            this.macro_list.Location = new System.Drawing.Point(375, 10);
            this.macro_list.Name = "macro_list";
            this.macro_list.Size = new System.Drawing.Size(120, 173);
            this.macro_list.TabIndex = 7;
            // 
            // textBox1
            // 
            this.textBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox1.Location = new System.Drawing.Point(7, 11);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(224, 26);
            this.textBox1.TabIndex = 8;
            this.textBox1.Text = "MacroNameHere";
            // 
            // save
            // 
            this.save.Location = new System.Drawing.Point(7, 98);
            this.save.Name = "save";
            this.save.Size = new System.Drawing.Size(100, 23);
            this.save.TabIndex = 9;
            this.save.Text = "Save";
            this.save.UseVisualStyleBackColor = true;
            // 
            // load
            // 
            this.load.Location = new System.Drawing.Point(131, 98);
            this.load.Name = "load";
            this.load.Size = new System.Drawing.Size(100, 23);
            this.load.TabIndex = 10;
            this.load.Text = "Load";
            this.load.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Gray;
            this.ClientSize = new System.Drawing.Size(508, 196);
            this.Controls.Add(this.background);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "Form1";
            this.Text = "MiniMacros";
            this.background.ResumeLayout(false);
            this.background.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel background;
        private System.Windows.Forms.ProgressBar progress;
        private System.Windows.Forms.Button record;
        private System.Windows.Forms.Button play;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.ListBox macro_list;
        private System.Windows.Forms.Label repeats;
        private System.Windows.Forms.Label elapsed_time;
        private System.Windows.Forms.Button save;
        private System.Windows.Forms.Button load;
    }
}

