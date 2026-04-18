using System;
using System.Linq;
using System.Windows.Forms;

namespace MAHINAY_BSIT201WM_ASSIGNMENT1_MIDTERM
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private double ComputePercentage(double score, double total)
        {
            return (score / total) * 60 + 40;
        }

        private double ComputeGroup(GroupBox gb)
        {
            var txts = gb.Controls.OfType<TextBox>().ToList();
            double sum = 0;
            int count = 0;

            for (int i = 0; i < txts.Count; i += 2)
            {
                double score;
                double total;

                // Validate parsing
                if (!double.TryParse(txts[i].Text, out score) || !double.TryParse(txts[i + 1].Text, out total))
                {
                    throw new FormatException("Please enter valid numeric values for score and total.");
                }

                // Validate values
                if (total == 0)
                {
                    throw new DivideByZeroException("Total score cannot be zero.");
                }
                if (score > total)
                {
                    throw new ArgumentOutOfRangeException("score", "Score cannot be greater than total.");
                }
                if (score < 0 || total < 0)
                {
                    throw new ArgumentOutOfRangeException("values", "Values must not be negative.");
                }

                sum += ComputePercentage(score, total);
                count++;
            }

            if (count == 0)
            {
                // No valid entries in this group
                return 0;
            }

            return sum / count;
        }

        private void btnCompute_Click(object sender, EventArgs e)
        {
            try
            {
                double cp = ComputeGroup(gbClass);
                double lab = ComputeGroup(gbLab);
                double quiz = ComputeGroup(gbQuiz);
                double labExam = ComputeGroup(gbLabExam);
                double written = ComputeGroup(gbWritten);
                double project = 0;
                // If final project group exists, compute it. Otherwise assume 0.
                if (gbProject != null)
                {
                    project = ComputeGroup(gbProject);
                }

                double prelim =
                    (cp * 0.10) +
                    (lab * 0.10) +
                    (quiz * 0.20) +
                    (labExam * 0.20) +
                    (written * 0.40);

                double midterm = prelim;

                double finals =
                    (cp * 0.05) +
                    (lab * 0.10) +
                    (quiz * 0.20) +
                    (project * 0.25) +
                    (written * 0.40);

                double finalGrade =
                    (prelim * 0.33) +
                    (midterm * 0.33) +
                    (finals * 0.33);

                txtPrelim.Text = prelim.ToString("F2");
                txtMidterm.Text = midterm.ToString("F2");
                txtFinals.Text = finals.ToString("F2");
                txtFinalGrade.Text = finalGrade.ToString("F2");
            }
            catch (FormatException ex)
            {
                MessageBox.Show(ex.Message, "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (DivideByZeroException ex)
            {
                MessageBox.Show(ex.Message, "Invalid Total", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (ArgumentOutOfRangeException ex)
            {
                MessageBox.Show(ex.Message, "Invalid Values", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("An unexpected error occurred:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearAll(this);
        }

        private void ClearAll(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                if (c is TextBox) c.Text = "";
                else ClearAll(c);
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
