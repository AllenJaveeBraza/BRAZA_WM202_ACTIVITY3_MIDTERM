namespace BRAZA_WM202_ACTIVITY3_MIDTERM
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
            this.labelBudget = new System.Windows.Forms.Label();
            this.textBoxBudget = new System.Windows.Forms.TextBox();
            this.labelCost = new System.Windows.Forms.Label();
            this.textBoxCost = new System.Windows.Forms.TextBox();
            this.labelUrgency = new System.Windows.Forms.Label();
            this.comboBoxUrgency = new System.Windows.Forms.ComboBox();
            this.labelImportance = new System.Windows.Forms.Label();
            this.numericUpDownImportance = new System.Windows.Forms.NumericUpDown();
            this.labelRisk = new System.Windows.Forms.Label();
            this.comboBoxRisk = new System.Windows.Forms.ComboBox();
            this.buttonEvaluate = new System.Windows.Forms.Button();
            this.buttonReset = new System.Windows.Forms.Button();
            this.labelResult = new System.Windows.Forms.Label();
            this.labelAffordability = new System.Windows.Forms.Label();
            this.labelPriority = new System.Windows.Forms.Label();
            this.labelRiskResult = new System.Windows.Forms.Label();
            this.labelDecision = new System.Windows.Forms.Label();
            this.labelExplanation = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownImportance)).BeginInit();
            this.SuspendLayout();
            // 
            // labelBudget
            // 
            this.labelBudget.AutoSize = true;
            this.labelBudget.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelBudget.Location = new System.Drawing.Point(30, 30);
            this.labelBudget.Name = "labelBudget";
            this.labelBudget.Size = new System.Drawing.Size(60, 16);
            this.labelBudget.TabIndex = 0;
            this.labelBudget.Text = "Budget:";
            // 
            // textBoxBudget
            // 
            this.textBoxBudget.Location = new System.Drawing.Point(176, 29);
            this.textBoxBudget.Name = "textBoxBudget";
            this.textBoxBudget.Size = new System.Drawing.Size(120, 20);
            this.textBoxBudget.TabIndex = 1;
            // 
            // labelCost
            // 
            this.labelCost.AutoSize = true;
            this.labelCost.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelCost.Location = new System.Drawing.Point(30, 65);
            this.labelCost.Name = "labelCost";
            this.labelCost.Size = new System.Drawing.Size(115, 16);
            this.labelCost.TabIndex = 2;
            this.labelCost.Text = "Estimated Cost:";
            // 
            // textBoxCost
            // 
            this.textBoxCost.Location = new System.Drawing.Point(176, 61);
            this.textBoxCost.Name = "textBoxCost";
            this.textBoxCost.Size = new System.Drawing.Size(120, 20);
            this.textBoxCost.TabIndex = 3;
            // 
            // labelUrgency
            // 
            this.labelUrgency.AutoSize = true;
            this.labelUrgency.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelUrgency.Location = new System.Drawing.Point(30, 100);
            this.labelUrgency.Name = "labelUrgency";
            this.labelUrgency.Size = new System.Drawing.Size(111, 16);
            this.labelUrgency.TabIndex = 4;
            this.labelUrgency.Text = "Urgency Level:";
            // 
            // comboBoxUrgency
            // 
            this.comboBoxUrgency.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxUrgency.FormattingEnabled = true;
            this.comboBoxUrgency.Items.AddRange(new object[] {
            "Low",
            "Medium",
            "High"});
            this.comboBoxUrgency.Location = new System.Drawing.Point(176, 99);
            this.comboBoxUrgency.Name = "comboBoxUrgency";
            this.comboBoxUrgency.Size = new System.Drawing.Size(120, 21);
            this.comboBoxUrgency.TabIndex = 5;
            // 
            // labelImportance
            // 
            this.labelImportance.AutoSize = true;
            this.labelImportance.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelImportance.Location = new System.Drawing.Point(30, 135);
            this.labelImportance.Name = "labelImportance";
            this.labelImportance.Size = new System.Drawing.Size(131, 16);
            this.labelImportance.TabIndex = 6;
            this.labelImportance.Text = "Importance (1-10):";
            // 
            // numericUpDownImportance
            // 
            this.numericUpDownImportance.Location = new System.Drawing.Point(176, 135);
            this.numericUpDownImportance.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.numericUpDownImportance.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericUpDownImportance.Name = "numericUpDownImportance";
            this.numericUpDownImportance.Size = new System.Drawing.Size(120, 20);
            this.numericUpDownImportance.TabIndex = 7;
            this.numericUpDownImportance.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // labelRisk
            // 
            this.labelRisk.AutoSize = true;
            this.labelRisk.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelRisk.Location = new System.Drawing.Point(30, 170);
            this.labelRisk.Name = "labelRisk";
            this.labelRisk.Size = new System.Drawing.Size(84, 16);
            this.labelRisk.TabIndex = 8;
            this.labelRisk.Text = "Risk Level:";
            // 
            // comboBoxRisk
            // 
            this.comboBoxRisk.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxRisk.FormattingEnabled = true;
            this.comboBoxRisk.Items.AddRange(new object[] {
            "Low",
            "Medium",
            "High"});
            this.comboBoxRisk.Location = new System.Drawing.Point(176, 169);
            this.comboBoxRisk.Name = "comboBoxRisk";
            this.comboBoxRisk.Size = new System.Drawing.Size(120, 21);
            this.comboBoxRisk.TabIndex = 9;
            // 
            // buttonEvaluate
            // 
            this.buttonEvaluate.BackColor = System.Drawing.Color.DarkSalmon;
            this.buttonEvaluate.Location = new System.Drawing.Point(30, 210);
            this.buttonEvaluate.Name = "buttonEvaluate";
            this.buttonEvaluate.Size = new System.Drawing.Size(110, 30);
            this.buttonEvaluate.TabIndex = 10;
            this.buttonEvaluate.Text = "Evaluate";
            this.buttonEvaluate.UseVisualStyleBackColor = false;
            this.buttonEvaluate.Click += new System.EventHandler(this.buttonEvaluate_Click);
            // 
            // buttonReset
            // 
            this.buttonReset.BackColor = System.Drawing.Color.DarkSalmon;
            this.buttonReset.Location = new System.Drawing.Point(160, 210);
            this.buttonReset.Name = "buttonReset";
            this.buttonReset.Size = new System.Drawing.Size(110, 30);
            this.buttonReset.TabIndex = 11;
            this.buttonReset.Text = "Reset";
            this.buttonReset.UseVisualStyleBackColor = false;
            this.buttonReset.Click += new System.EventHandler(this.buttonReset_Click);
            // 
            // labelResult
            // 
            this.labelResult.AutoSize = true;
            this.labelResult.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.labelResult.Location = new System.Drawing.Point(30, 260);
            this.labelResult.Name = "labelResult";
            this.labelResult.Size = new System.Drawing.Size(62, 17);
            this.labelResult.TabIndex = 12;
            this.labelResult.Text = "Results";
            // 
            // labelAffordability
            // 
            this.labelAffordability.AutoSize = true;
            this.labelAffordability.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelAffordability.Location = new System.Drawing.Point(30, 290);
            this.labelAffordability.Name = "labelAffordability";
            this.labelAffordability.Size = new System.Drawing.Size(86, 13);
            this.labelAffordability.TabIndex = 13;
            this.labelAffordability.Text = "Affordability: -";
            // 
            // labelPriority
            // 
            this.labelPriority.AutoSize = true;
            this.labelPriority.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelPriority.Location = new System.Drawing.Point(30, 315);
            this.labelPriority.Name = "labelPriority";
            this.labelPriority.Size = new System.Drawing.Size(95, 13);
            this.labelPriority.TabIndex = 14;
            this.labelPriority.Text = "Priority Score: -";
            // 
            // labelRiskResult
            // 
            this.labelRiskResult.AutoSize = true;
            this.labelRiskResult.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelRiskResult.Location = new System.Drawing.Point(30, 340);
            this.labelRiskResult.Name = "labelRiskResult";
            this.labelRiskResult.Size = new System.Drawing.Size(79, 13);
            this.labelRiskResult.TabIndex = 15;
            this.labelRiskResult.Text = "Risk Level: -";
            // 
            // labelDecision
            // 
            this.labelDecision.AutoSize = true;
            this.labelDecision.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelDecision.Location = new System.Drawing.Point(30, 365);
            this.labelDecision.Name = "labelDecision";
            this.labelDecision.Size = new System.Drawing.Size(68, 13);
            this.labelDecision.TabIndex = 16;
            this.labelDecision.Text = "Decision: -";
            // 
            // labelExplanation
            // 
            this.labelExplanation.AutoSize = true;
            this.labelExplanation.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelExplanation.Location = new System.Drawing.Point(30, 390);
            this.labelExplanation.Name = "labelExplanation";
            this.labelExplanation.Size = new System.Drawing.Size(85, 13);
            this.labelExplanation.TabIndex = 17;
            this.labelExplanation.Text = "Explanation: -";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DarkSeaGreen;
            this.ClientSize = new System.Drawing.Size(350, 430);
            this.Controls.Add(this.labelBudget);
            this.Controls.Add(this.textBoxBudget);
            this.Controls.Add(this.labelCost);
            this.Controls.Add(this.textBoxCost);
            this.Controls.Add(this.labelUrgency);
            this.Controls.Add(this.comboBoxUrgency);
            this.Controls.Add(this.labelImportance);
            this.Controls.Add(this.numericUpDownImportance);
            this.Controls.Add(this.labelRisk);
            this.Controls.Add(this.comboBoxRisk);
            this.Controls.Add(this.buttonEvaluate);
            this.Controls.Add(this.buttonReset);
            this.Controls.Add(this.labelResult);
            this.Controls.Add(this.labelAffordability);
            this.Controls.Add(this.labelPriority);
            this.Controls.Add(this.labelRiskResult);
            this.Controls.Add(this.labelDecision);
            this.Controls.Add(this.labelExplanation);
            this.Name = "Form1";
            this.Text = "Life Decision Support System";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownImportance)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
    }
}

