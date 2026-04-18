using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BRAZA_WM202_ACTIVITY3_MIDTERM
{
    public partial class Form1 : Form
    {
        // UI Controls (fields for code-behind access)
        private System.Windows.Forms.Label labelBudget;
        private System.Windows.Forms.TextBox textBoxBudget;
        private System.Windows.Forms.Label labelCost;
        private System.Windows.Forms.TextBox textBoxCost;
        private System.Windows.Forms.Label labelUrgency;
        private System.Windows.Forms.ComboBox comboBoxUrgency;
        private System.Windows.Forms.Label labelImportance;
        private System.Windows.Forms.NumericUpDown numericUpDownImportance;
        private System.Windows.Forms.Label labelRisk;
        private System.Windows.Forms.ComboBox comboBoxRisk;
        private System.Windows.Forms.Button buttonEvaluate;
        private System.Windows.Forms.Button buttonReset;
        private System.Windows.Forms.Label labelResult;
        private System.Windows.Forms.Label labelAffordability;
        private System.Windows.Forms.Label labelPriority;
        private System.Windows.Forms.Label labelRiskResult;
        private System.Windows.Forms.Label labelDecision;
        private System.Windows.Forms.Label labelExplanation;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            ResetInputsAndOutputs();
        }

        private bool IsEmpty(string input)
        {
            return string.IsNullOrWhiteSpace(input);
        }

        private bool IsNumeric(string input)
        {
            double temp;
            return double.TryParse(input, out temp);
        }

        private string CheckAffordability(double budget, double cost)
        {
            if (budget >= cost)
                return "Affordable";
            else if (budget >= cost * 0.8)
                return "Critical";
            else
                return "Not Affordable";
        }

        private int ComputePriority(int importance, string urgency)
        {
            int urgencyWeight = urgency == "High" ? 3 : urgency == "Medium" ? 2 : 1;
            return importance * urgencyWeight;
        }

        private string EvaluateRisk(string riskLevel)
        {
            switch (riskLevel)
            {
                case "Low": return "Safe";
                case "Medium": return "Moderate";
                case "High": return "High Risk";
                default: return "Unknown";
            }
        }

        private string GenerateDecision(string affordability, int priorityScore, string risk)
        {
            if (affordability == "Affordable" && priorityScore >= 20 && risk == "Safe")
                return "Proceed Immediately";
            if (affordability == "Critical" || risk == "Moderate")
                return "Proceed with Caution";
            if (priorityScore < 10 || affordability == "Not Affordable")
                return "Delay Decision";
            if (risk == "High Risk")
                return "Not Recommended";
            return "Review Inputs";
        }

        private string GenerateExplanation(string decision)
        {
            switch (decision)
            {
                case "Proceed Immediately": 
                        return "All factors are favorable.";
                case "Proceed with Caution": 
                        return "Some factors require attention.";
                case "Delay Decision": 
                        return "Consider waiting for better conditions.";
                case "Not Recommended": 
                        return "Risks or costs are too high.";
                default: 
                        return "Unable to generate explanation.";
            }
        }

        // 7. Display Function
        private void DisplayResult(string affordability, int priorityScore, string risk, string decision, string explanation)
        {
            labelAffordability.Text = $"Affordability: {affordability}";
            labelPriority.Text = $"Priority Score: {priorityScore}";
            labelRiskResult.Text = $"Risk Level: {risk}";
            labelDecision.Text = $"Decision: {decision}";
            labelExplanation.Text = $"Explanation: {explanation}";
        }

        // 8. Reset Function
        private void ResetInputsAndOutputs()
        {
            textBoxBudget.Text = "";
            textBoxCost.Text = "";
            comboBoxUrgency.SelectedIndex = -1;
            numericUpDownImportance.Value = 1;
            comboBoxRisk.SelectedIndex = -1;
            labelAffordability.Text = "Affordability: -";
            labelPriority.Text = "Priority Score: -";
            labelRiskResult.Text = "Risk Level: -";
            labelDecision.Text = "Decision: -";
            labelExplanation.Text = "Explanation: -";
        }

        private void buttonEvaluate_Click(object sender, EventArgs e)
        {
            // Input validation
            if (IsEmpty(textBoxBudget.Text) || IsEmpty(textBoxCost.Text) ||
                comboBoxUrgency.SelectedIndex == -1 || comboBoxRisk.SelectedIndex == -1)
            {
                MessageBox.Show("Please fill in all fields.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!IsNumeric(textBoxBudget.Text) || !IsNumeric(textBoxCost.Text))
            {
                MessageBox.Show("Budget and Estimated Cost must be numeric.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            double budget = double.Parse(textBoxBudget.Text);
            double cost = double.Parse(textBoxCost.Text);
            string urgency = comboBoxUrgency.SelectedItem.ToString();
            int importance = (int)numericUpDownImportance.Value;
            string riskLevel = comboBoxRisk.SelectedItem.ToString();

            string affordability = CheckAffordability(budget, cost);
            int priorityScore = ComputePriority(importance, urgency);
            string risk = EvaluateRisk(riskLevel);
            string decision = GenerateDecision(affordability, priorityScore, risk);
            string explanation = GenerateExplanation(decision);

            DisplayResult(affordability, priorityScore, risk, decision, explanation);
        }

        private void buttonReset_Click(object sender, EventArgs e)
        {
            ResetInputsAndOutputs();
        }
    }
}
