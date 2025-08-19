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
            this.prerecord_timer = new System.Windows.Forms.Label();
            this.load = new System.Windows.Forms.Button();
            this.save = new System.Windows.Forms.Button();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.macro_list = new System.Windows.Forms.ListBox();
            this.repeats = new System.Windows.Forms.Label();
            this.elapsed_time = new System.Windows.Forms.Label();
            this.play = new System.Windows.Forms.Button();
            this.record = new System.Windows.Forms.Button();
            this.progress = new System.Windows.Forms.ProgressBar();
            this.background.SuspendLayout();
            this.SuspendLayout();
            // 
            // background
            // 
            this.background.BackColor = System.Drawing.Color.White;
            this.background.Controls.Add(this.prerecord_timer);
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
            this.background.Margin = new System.Windows.Forms.Padding(2);
            this.background.Name = "background";
            this.background.Size = new System.Drawing.Size(395, 148);
            this.background.TabIndex = 0;
            // 
            // prerecord_timer
            // 
            this.prerecord_timer.AutoSize = true;
            this.prerecord_timer.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.prerecord_timer.Location = new System.Drawing.Point(6, 102);
            this.prerecord_timer.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.prerecord_timer.Name = "prerecord_timer";
            this.prerecord_timer.Size = new System.Drawing.Size(0, 15);
            this.prerecord_timer.TabIndex = 11;
            // 
            // load
            // 
            this.load.Location = new System.Drawing.Point(119, 75);
            this.load.Margin = new System.Windows.Forms.Padding(2);
            this.load.Name = "load";
            this.load.Size = new System.Drawing.Size(103, 24);
            this.load.TabIndex = 10;
            this.load.Text = "Load";
            this.load.UseVisualStyleBackColor = true;
            // 
            // save
            // 
            this.save.Location = new System.Drawing.Point(5, 75);
            this.save.Margin = new System.Windows.Forms.Padding(2);
            this.save.Name = "save";
            this.save.Size = new System.Drawing.Size(100, 24);
            this.save.TabIndex = 9;
            this.save.Text = "Save";
            this.save.UseVisualStyleBackColor = true;
            // 
            // textBox1
            // 
            this.textBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox1.Location = new System.Drawing.Point(5, 5);
            this.textBox1.Margin = new System.Windows.Forms.Padding(2);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(217, 26);
            this.textBox1.TabIndex = 8;
            this.textBox1.Text = "MacroNameHere";
            // 
            // macro_list
            // 
            this.macro_list.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(230)))), ((int)(((byte)(230)))));
            this.macro_list.FormattingEnabled = true;
            this.macro_list.Location = new System.Drawing.Point(290, 15);
            this.macro_list.Margin = new System.Windows.Forms.Padding(2);
            this.macro_list.Name = "macro_list";
            this.macro_list.Size = new System.Drawing.Size(91, 121);
            this.macro_list.TabIndex = 7;
            // 
            // repeats
            // 
            this.repeats.AutoSize = true;
            this.repeats.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.repeats.Location = new System.Drawing.Point(177, 130);
            this.repeats.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.repeats.Name = "repeats";
            this.repeats.Size = new System.Drawing.Size(65, 16);
            this.repeats.TabIndex = 6;
            this.repeats.Text = "Repeats: ";
            // 
            // elapsed_time
            // 
            this.elapsed_time.AutoSize = true;
            this.elapsed_time.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.elapsed_time.Location = new System.Drawing.Point(2, 116);
            this.elapsed_time.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.elapsed_time.Name = "elapsed_time";
            this.elapsed_time.Size = new System.Drawing.Size(113, 20);
            this.elapsed_time.TabIndex = 5;
            this.elapsed_time.Text = "Time Elapsed: ";
            // 
            // play
            // 
            this.play.BackColor = System.Drawing.Color.PaleGreen;
            this.play.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.play.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.play.Location = new System.Drawing.Point(119, 33);
            this.play.Margin = new System.Windows.Forms.Padding(2);
            this.play.Name = "play";
            this.play.Size = new System.Drawing.Size(103, 30);
            this.play.TabIndex = 4;
            this.play.Text = "Start";
            this.play.UseVisualStyleBackColor = false;
            this.play.Click += new System.EventHandler(this.play_Click);
            // 
            // record
            // 
            this.record.BackColor = System.Drawing.Color.LightCoral;
            this.record.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.record.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.record.Location = new System.Drawing.Point(5, 33);
            this.record.Margin = new System.Windows.Forms.Padding(2);
            this.record.Name = "record";
            this.record.Size = new System.Drawing.Size(100, 30);
            this.record.TabIndex = 3;
            this.record.Text = "Record";
            this.record.UseVisualStyleBackColor = false;
            this.record.Click += new System.EventHandler(this.record_Click);
            // 
            // progress
            // 
            this.progress.Location = new System.Drawing.Point(2, 134);
            this.progress.Margin = new System.Windows.Forms.Padding(2);
            this.progress.MarqueeAnimationSpeed = 0;
            this.progress.Name = "progress";
            this.progress.Size = new System.Drawing.Size(171, 12);
            this.progress.Step = 1;
            this.progress.TabIndex = 2;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Gray;
            this.ClientSize = new System.Drawing.Size(397, 150);
            this.Controls.Add(this.background);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "Form1";
            this.Text = "MicroMacros";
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
        private System.Windows.Forms.Label prerecord_timer;
    }
}

