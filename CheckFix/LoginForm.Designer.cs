namespace CheckFix;

partial class LoginForm
{
    private System.ComponentModel.IContainer components = null;
    private Panel brandPanel = null!;
    private Label brandLabel = null!;
    private Label brandSubtitle = null!;
    private Panel loginCard = null!;
    private Label welcomeLabel = null!;
    private Label instructionLabel = null!;
    private Label usernameLabel = null!;
    private TextBox usernameTextBox = null!;
    private Label passwordLabel = null!;
    private TextBox passwordTextBox = null!;
<<<<<<< HEAD
=======
    private Label roleLabel = null!;
    private ComboBox roleComboBox = null!;
>>>>>>> a1123f4e5745edb4f61c8e0d5bdecad1fbaf9721
    private Button signInButton = null!;
    private Button exitButton = null!;
    private Label demoHintLabel = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        brandPanel = new Panel();
        brandLabel = new Label();
        brandSubtitle = new Label();
        loginCard = new NeumorphicPanel();
        welcomeLabel = new Label();
        instructionLabel = new Label();
        usernameLabel = new Label();
        usernameTextBox = new TextBox();
        passwordLabel = new Label();
        passwordTextBox = new TextBox();
<<<<<<< HEAD
=======
        roleLabel = new Label();
        roleComboBox = new ComboBox();
>>>>>>> a1123f4e5745edb4f61c8e0d5bdecad1fbaf9721
        signInButton = new NeumorphicButton();
        exitButton = new NeumorphicButton();
        demoHintLabel = new Label();
        brandPanel.SuspendLayout();
        loginCard.SuspendLayout();
        SuspendLayout();
        //
        // brandPanel
        //
        brandPanel.BackColor = Color.FromArgb(224, 232, 243);
        brandPanel.Controls.Add(brandLabel);
        brandPanel.Controls.Add(brandSubtitle);
        brandPanel.Dock = DockStyle.Left;
        brandPanel.Location = new Point(0, 0);
        brandPanel.Name = "brandPanel";
        brandPanel.Size = new Size(310, 560);
        brandPanel.TabIndex = 0;
        //
        // brandLabel
        //
        brandLabel.Font = new Font("Segoe UI", 31F, FontStyle.Bold);
        brandLabel.ForeColor = Color.FromArgb(42, 57, 78);
        brandLabel.Location = new Point(36, 207);
        brandLabel.Name = "brandLabel";
        brandLabel.Size = new Size(240, 58);
        brandLabel.TabIndex = 0;
        brandLabel.Text = "CheckFix";
        brandLabel.TextAlign = ContentAlignment.MiddleCenter;
        //
        // brandSubtitle
        //
        brandSubtitle.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        brandSubtitle.ForeColor = Color.FromArgb(105, 120, 142);
        brandSubtitle.Location = new Point(28, 267);
        brandSubtitle.Name = "brandSubtitle";
        brandSubtitle.Size = new Size(255, 60);
        brandSubtitle.TabIndex = 1;
        brandSubtitle.Text = "PC parts inventory\r\nand repair workspace";
        brandSubtitle.TextAlign = ContentAlignment.TopCenter;
        //
        // loginCard
        //
        loginCard.BackColor = Color.FromArgb(235, 240, 247);
        loginCard.Controls.Add(welcomeLabel);
        loginCard.Controls.Add(instructionLabel);
        loginCard.Controls.Add(usernameLabel);
        loginCard.Controls.Add(usernameTextBox);
        loginCard.Controls.Add(passwordLabel);
        loginCard.Controls.Add(passwordTextBox);
<<<<<<< HEAD
=======
        loginCard.Controls.Add(roleLabel);
        loginCard.Controls.Add(roleComboBox);
>>>>>>> a1123f4e5745edb4f61c8e0d5bdecad1fbaf9721
        loginCard.Controls.Add(signInButton);
        loginCard.Controls.Add(exitButton);
        loginCard.Controls.Add(demoHintLabel);
        loginCard.Location = new Point(360, 45);
        loginCard.Name = "loginCard";
        loginCard.Size = new Size(470, 465);
        loginCard.TabIndex = 1;
        //
        // welcomeLabel
        //
        welcomeLabel.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
        welcomeLabel.ForeColor = Color.FromArgb(42, 57, 78);
        welcomeLabel.Location = new Point(35, 28);
        welcomeLabel.Name = "welcomeLabel";
        welcomeLabel.Size = new Size(400, 45);
        welcomeLabel.TabIndex = 0;
        welcomeLabel.Text = "Welcome back";
        //
        // instructionLabel
        //
        instructionLabel.Location = new Point(39, 76);
        instructionLabel.Name = "instructionLabel";
        instructionLabel.Size = new Size(390, 26);
        instructionLabel.TabIndex = 1;
        instructionLabel.Text = "Sign in to manage parts, repairs, and team activity.";
        //
        // usernameLabel
        //
        usernameLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        usernameLabel.Location = new Point(40, 124);
        usernameLabel.Name = "usernameLabel";
        usernameLabel.Size = new Size(350, 22);
        usernameLabel.TabIndex = 2;
        usernameLabel.Text = "USERNAME";
        //
        // usernameTextBox
        //
        usernameTextBox.Font = new Font("Segoe UI", 11F);
        usernameTextBox.Location = new Point(40, 149);
        usernameTextBox.Name = "usernameTextBox";
        usernameTextBox.PlaceholderText = "Enter your username";
        usernameTextBox.Size = new Size(390, 32);
        usernameTextBox.TabIndex = 3;
        //
        // passwordLabel
        //
        passwordLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        passwordLabel.Location = new Point(40, 194);
        passwordLabel.Name = "passwordLabel";
        passwordLabel.Size = new Size(350, 22);
        passwordLabel.TabIndex = 4;
        passwordLabel.Text = "PASSWORD";
        //
        // passwordTextBox
        //
        passwordTextBox.Font = new Font("Segoe UI", 11F);
        passwordTextBox.Location = new Point(40, 219);
        passwordTextBox.Name = "passwordTextBox";
        passwordTextBox.PasswordChar = '●';
        passwordTextBox.PlaceholderText = "Enter your password";
        passwordTextBox.Size = new Size(390, 32);
        passwordTextBox.TabIndex = 5;
        //
<<<<<<< HEAD
=======
        // roleLabel
        //
        roleLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        roleLabel.Location = new Point(40, 264);
        roleLabel.Name = "roleLabel";
        roleLabel.Size = new Size(350, 22);
        roleLabel.TabIndex = 6;
        roleLabel.Text = "ACCOUNT TYPE";
        //
        // roleComboBox
        //
        roleComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        roleComboBox.Font = new Font("Segoe UI", 10F);
        roleComboBox.Items.AddRange(new object[] { "Admin / Shop Manager", "Cashier / Sales Staff", "Technician" });
        roleComboBox.Location = new Point(40, 289);
        roleComboBox.Name = "roleComboBox";
        roleComboBox.Size = new Size(390, 31);
        roleComboBox.TabIndex = 7;
        //
>>>>>>> a1123f4e5745edb4f61c8e0d5bdecad1fbaf9721
        // signInButton
        //
        signInButton.BackColor = Color.FromArgb(235, 240, 247);
        signInButton.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
<<<<<<< HEAD
        signInButton.Location = new Point(40, 285);
        signInButton.Name = "signInButton";
        signInButton.Size = new Size(240, 46);
        signInButton.TabIndex = 6;
=======
        signInButton.Location = new Point(40, 344);
        signInButton.Name = "signInButton";
        signInButton.Size = new Size(240, 46);
        signInButton.TabIndex = 8;
>>>>>>> a1123f4e5745edb4f61c8e0d5bdecad1fbaf9721
        signInButton.Text = "Sign in";
        signInButton.UseVisualStyleBackColor = false;
        signInButton.Click += signInButton_Click;
        //
        // exitButton
        //
        exitButton.BackColor = Color.FromArgb(235, 240, 247);
<<<<<<< HEAD
        exitButton.Location = new Point(300, 285);
        exitButton.Name = "exitButton";
        exitButton.Size = new Size(130, 46);
        exitButton.TabIndex = 7;
=======
        exitButton.Location = new Point(300, 344);
        exitButton.Name = "exitButton";
        exitButton.Size = new Size(130, 46);
        exitButton.TabIndex = 9;
>>>>>>> a1123f4e5745edb4f61c8e0d5bdecad1fbaf9721
        exitButton.Text = "Exit";
        exitButton.UseVisualStyleBackColor = false;
        exitButton.Click += exitButton_Click;
        //
        // demoHintLabel
        //
<<<<<<< HEAD
        demoHintLabel.Location = new Point(40, 350);
        demoHintLabel.Name = "demoHintLabel";
        demoHintLabel.Size = new Size(390, 42);
        demoHintLabel.TabIndex = 10;
        demoHintLabel.Text = "Your name and access role come from your staff account.";
=======
        demoHintLabel.Location = new Point(40, 405);
        demoHintLabel.Name = "demoHintLabel";
        demoHintLabel.Size = new Size(390, 42);
        demoHintLabel.TabIndex = 10;
        demoHintLabel.Text = "Demo: manager, staff, tech\r\nPassword: checkfix123";
>>>>>>> a1123f4e5745edb4f61c8e0d5bdecad1fbaf9721
        demoHintLabel.TextAlign = ContentAlignment.MiddleCenter;
        //
        // LoginForm
        //
        AcceptButton = signInButton;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(232, 237, 245);
        CancelButton = exitButton;
        ClientSize = new Size(880, 560);
        Controls.Add(loginCard);
        Controls.Add(brandPanel);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "LoginForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Sign in | CheckFix";
        brandPanel.ResumeLayout(false);
        loginCard.ResumeLayout(false);
        loginCard.PerformLayout();
        ResumeLayout(false);
    }
}
