using System.Drawing;
using System.Windows.Forms;

namespace CheckFix;

internal sealed class PaymentEntryForm : Form
{
    private readonly ComboBox checkoutCombo = new();
    private readonly NumericUpDown amountInput = new();
    private readonly ComboBox methodCombo = new();
    private readonly TextBox noteInput = new();
    private readonly Label balanceLabel = new();
    private readonly string receivedBy;

    public string CheckoutId => (checkoutCombo.SelectedItem as CheckoutOption)?.Loan.CheckoutId ?? "";
    public decimal Amount => amountInput.Value;
    public string Method => Convert.ToString(methodCombo.SelectedItem) ?? "Cash";
    public string Note => noteInput.Text.Trim();

    public PaymentEntryForm() : this("Designer") { }

    public PaymentEntryForm(string staffName)
    {
        receivedBy = staffName;
        Text = "Record late fee payment";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ClientSize = new Size(570, 350);
        BackColor = NeumorphicTheme.Canvas;
        Font = new Font("Segoe UI", 9F);

        Controls.Add(new Label { Text = "Record payment", Font = new Font("Segoe UI", 17F, FontStyle.Bold), Location = new Point(24, 20), AutoSize = true, ForeColor = NeumorphicTheme.Ink });
        AddField("Checkout", checkoutCombo, 78);
        AddField("Payment amount", amountInput, 126);
        AddField("Method", methodCombo, 174);
        AddField("Note (optional)", noteInput, 222);
        balanceLabel.Location = new Point(180, 267);
        balanceLabel.Size = new Size(340, 22);
        balanceLabel.ForeColor = NeumorphicTheme.Muted;
        Controls.Add(balanceLabel);

        checkoutCombo.DropDownStyle = ComboBoxStyle.DropDownList;
        if (DesignTime.IsActive)
        {
            balanceLabel.Text = "Select a checkout with an outstanding late fee.";
            return;
        }
        checkoutCombo.Items.AddRange(CheckFixStore.Checkouts
            .Where(loan => loan.OutstandingPenalty >= 0.01m)
            .OrderBy(loan => loan.Borrower)
            .Select(loan => new CheckoutOption(loan)).Cast<object>().ToArray());
        checkoutCombo.SelectedIndexChanged += (_, _) => UpdateBalance();

        amountInput.DecimalPlaces = 2;
        amountInput.Increment = 1m;
        amountInput.Minimum = 0.01m;
        amountInput.Maximum = 1000000m;
        amountInput.ThousandsSeparator = true;

        methodCombo.DropDownStyle = ComboBoxStyle.DropDownList;
        methodCombo.Items.AddRange(new object[] { "Cash", "Bank transfer", "Other" });
        methodCombo.SelectedIndex = 0;

        Button saveButton = new() { Text = "Record payment", Location = new Point(330, 300), Size = new Size(130, 34) };
        Button cancelButton = new() { Text = "Cancel", DialogResult = DialogResult.Cancel, Location = new Point(470, 300), Size = new Size(76, 34) };
        saveButton.Click += (_, e) =>
        {
            LoanRecord? loan = (checkoutCombo.SelectedItem as CheckoutOption)?.Loan;
            if (loan == null || Amount <= 0 || Amount > loan.OutstandingPenalty)
            {
                MessageBox.Show(this, "Choose a checkout with an outstanding late fee and enter an amount no greater than its balance.", "Payment not recorded", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DialogResult = DialogResult.OK;
            Close();
        };
        Controls.Add(saveButton);
        Controls.Add(cancelButton);
        AcceptButton = saveButton;
        CancelButton = cancelButton;

        if (checkoutCombo.Items.Count > 0) checkoutCombo.SelectedIndex = 0;
        else
        {
            checkoutCombo.Enabled = false;
            amountInput.Enabled = false;
            saveButton.Enabled = false;
            balanceLabel.Text = "There are no outstanding late fees to collect.";
        }
    }

    public string ReceivedBy => receivedBy;

    private void UpdateBalance()
    {
        if (checkoutCombo.SelectedItem is not CheckoutOption option) return;
        amountInput.Maximum = Math.Max(0.01m, option.Loan.OutstandingPenalty);
        amountInput.Value = amountInput.Maximum;
        balanceLabel.Text = "Outstanding late fee: " + option.Loan.OutstandingPenalty.ToString("C2");
    }

    private void AddField(string caption, Control input, int y)
    {
        Controls.Add(new Label { Text = caption, Location = new Point(28, y + 4), AutoSize = true, ForeColor = NeumorphicTheme.Ink });
        input.Location = new Point(180, y);
        input.Size = new Size(340, 30);
        Controls.Add(input);
    }

    private sealed class CheckoutOption(LoanRecord loan)
    {
        public LoanRecord Loan { get; } = loan;
        public override string ToString() => $"{Loan.CheckoutId}  ·  {Loan.Borrower}  ·  {Loan.Equipment}  ·  {Loan.OutstandingPenalty:C2} due";
    }
}
