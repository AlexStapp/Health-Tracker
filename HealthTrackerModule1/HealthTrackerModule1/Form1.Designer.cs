namespace HealthTrackerModule1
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
            this.lblStepGoal = new System.Windows.Forms.Label();
            this.lblDayPrompt = new System.Windows.Forms.Label();
            this.lblDayCount = new System.Windows.Forms.Label();
            this.lblOutput = new System.Windows.Forms.Label();
            this.txtStepGoal = new System.Windows.Forms.TextBox();
            this.txtSteps = new System.Windows.Forms.TextBox();
            this.btnAddSteps = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.lstDailySteps = new System.Windows.Forms.ListBox();
            this.btnReset = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblStepGoal
            // 
            this.lblStepGoal.AutoSize = true;
            this.lblStepGoal.Location = new System.Drawing.Point(70, 39);
            this.lblStepGoal.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblStepGoal.Name = "lblStepGoal";
            this.lblStepGoal.Size = new System.Drawing.Size(161, 16);
            this.lblStepGoal.TabIndex = 0;
            this.lblStepGoal.Text = "Enter your daily step goal:";
            // 
            // lblDayPrompt
            // 
            this.lblDayPrompt.AutoSize = true;
            this.lblDayPrompt.Location = new System.Drawing.Point(70, 94);
            this.lblDayPrompt.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblDayPrompt.Name = "lblDayPrompt";
            this.lblDayPrompt.Size = new System.Drawing.Size(115, 16);
            this.lblDayPrompt.TabIndex = 1;
            this.lblDayPrompt.Text = "Enter steps Day 1:";
            // 
            // lblDayCount
            // 
            this.lblDayCount.AutoSize = true;
            this.lblDayCount.Location = new System.Drawing.Point(70, 142);
            this.lblDayCount.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblDayCount.Name = "lblDayCount";
            this.lblDayCount.Size = new System.Drawing.Size(66, 16);
            this.lblDayCount.TabIndex = 2;
            this.lblDayCount.Text = "Day 1 of 7";
            // 
            // lblOutput
            // 
            this.lblOutput.AutoSize = true;
            this.lblOutput.Location = new System.Drawing.Point(11, 177);
            this.lblOutput.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblOutput.Name = "lblOutput";
            this.lblOutput.Size = new System.Drawing.Size(52, 16);
            this.lblOutput.TabIndex = 3;
            this.lblOutput.Text = "Results";
            // 
            // txtStepGoal
            // 
            this.txtStepGoal.Location = new System.Drawing.Point(277, 39);
            this.txtStepGoal.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtStepGoal.Name = "txtStepGoal";
            this.txtStepGoal.Size = new System.Drawing.Size(171, 22);
            this.txtStepGoal.TabIndex = 4;
            // 
            // txtSteps
            // 
            this.txtSteps.Location = new System.Drawing.Point(277, 91);
            this.txtSteps.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtSteps.Name = "txtSteps";
            this.txtSteps.Size = new System.Drawing.Size(171, 22);
            this.txtSteps.TabIndex = 5;
            // 
            // btnAddSteps
            // 
            this.btnAddSteps.Location = new System.Drawing.Point(230, 261);
            this.btnAddSteps.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnAddSteps.Name = "btnAddSteps";
            this.btnAddSteps.Size = new System.Drawing.Size(146, 40);
            this.btnAddSteps.TabIndex = 6;
            this.btnAddSteps.Text = "Add Steps";
            this.btnAddSteps.UseVisualStyleBackColor = true;
            this.btnAddSteps.Click += new System.EventHandler(this.btnAddSteps_Click);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(387, 261);
            this.button2.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(146, 40);
            this.button2.TabIndex = 7;
            this.button2.Text = "Calculate Results";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.btnCalculate_Click);
            // 
            // lstDailySteps
            // 
            this.lstDailySteps.FormattingEnabled = true;
            this.lstDailySteps.ItemHeight = 16;
            this.lstDailySteps.Location = new System.Drawing.Point(555, 39);
            this.lstDailySteps.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.lstDailySteps.Name = "lstDailySteps";
            this.lstDailySteps.Size = new System.Drawing.Size(168, 180);
            this.lstDailySteps.TabIndex = 8;
            // 
            // btnReset
            // 
            this.btnReset.Location = new System.Drawing.Point(555, 261);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(146, 40);
            this.btnReset.TabIndex = 9;
            this.btnReset.Text = "Reset";
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(734, 325);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.lstDailySteps);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.btnAddSteps);
            this.Controls.Add(this.txtSteps);
            this.Controls.Add(this.txtStepGoal);
            this.Controls.Add(this.lblOutput);
            this.Controls.Add(this.lblDayCount);
            this.Controls.Add(this.lblDayPrompt);
            this.Controls.Add(this.lblStepGoal);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblStepGoal;
        private System.Windows.Forms.Label lblDayPrompt;
        private System.Windows.Forms.Label lblDayCount;
        private System.Windows.Forms.Label lblOutput;
        private System.Windows.Forms.TextBox txtStepGoal;
        private System.Windows.Forms.TextBox txtSteps;
        private System.Windows.Forms.Button btnAddSteps;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.ListBox lstDailySteps;
        private System.Windows.Forms.Button btnReset;
    }
}

