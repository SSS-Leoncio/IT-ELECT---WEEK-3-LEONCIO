using System;
using System.Windows.Forms;

namespace Week3_IT_Elect_Leoncio
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();

            if (name.Length == 0)
            {
                ShowError("Enter a name before adding it to the queue.", txtName);
                return;
            }

            if (name.Length > 40)
            {
                ShowError("Use 40 characters or fewer.", txtName);
                return;
            }

            foreach (object item in lstQueue.Items)
            {
                if (string.Equals(item.ToString(), name, StringComparison.OrdinalIgnoreCase))
                {
                    ShowError("That name is already in the queue. Enter a different name.", txtName);
                    return;
                }
            }

            lstQueue.Items.Add(name);
            txtName.Clear();
            lstQueue.SelectedIndex = lstQueue.Items.Count - 1;
            lblStatus.Text = "Added " + name + " to the queue.";
            txtName.Focus();
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (lstQueue.SelectedIndex < 0)
            {
                ShowError("Select a queue item to remove.", lstQueue);
                return;
            }

            string name = lstQueue.SelectedItem.ToString();
            DialogResult answer = MessageBox.Show(
                "Remove " + name + " from the queue?",
                "Confirm removal",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);

            if (answer != DialogResult.Yes)
            {
                lblStatus.Text = "Removal canceled. No items changed.";
                lstQueue.Focus();
                return;
            }

            lstQueue.Items.RemoveAt(lstQueue.SelectedIndex);
            lblStatus.Text = "Removed " + name + " from the queue.";
            lstQueue.ClearSelected();
            lstQueue.Focus();
        }

        private void txtName_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                btnAdd.PerformClick();
            }
        }

        private void ShowError(string message, Control controlToFocus)
        {
            lblStatus.Text = "Action not completed: " + message;
            MessageBox.Show(message, "Check the entry", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            controlToFocus.Focus();
        }
    }
}
