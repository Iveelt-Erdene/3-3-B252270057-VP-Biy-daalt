namespace WinFormsApp2
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pnlGame = new Panel();
            pnlMenu = new Panel();
            lblMenuTitle = new Label();
            flpLevels = new FlowLayoutPanel();
            pnlResult = new Panel();
            btnNext = new Button();
            btnHome = new Button();
            lblResult = new Label();
            pnlMenu.SuspendLayout();
            pnlResult.SuspendLayout();
            SuspendLayout();
            // 
            // pnlGame
            // 
            pnlGame.BackColor = Color.DimGray;
            pnlGame.Dock = DockStyle.Fill;
            pnlGame.Location = new Point(0, 0);
            pnlGame.Name = "pnlGame";
            pnlGame.Size = new Size(884, 561);
            pnlGame.TabIndex = 0;
            // 
            // pnlMenu
            // 
            pnlMenu.BackgroundImage = BiyDaalt.Properties.Resources._5933a7b13bba3b10a3c049627a3c529c;
            pnlMenu.BackgroundImageLayout = ImageLayout.Stretch;
            pnlMenu.Controls.Add(lblMenuTitle);
            pnlMenu.Controls.Add(flpLevels);
            pnlMenu.Dock = DockStyle.Fill;
            pnlMenu.Location = new Point(0, 0);
            pnlMenu.Name = "pnlMenu";
            pnlMenu.Size = new Size(884, 561);
            pnlMenu.TabIndex = 0;
            // 
            // lblMenuTitle
            // 
            lblMenuTitle.AutoSize = true;
            lblMenuTitle.BackColor = Color.Transparent;
            lblMenuTitle.Font = new Font("Showcard Gothic", 27.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblMenuTitle.ForeColor = Color.DarkRed;
            lblMenuTitle.Location = new Point(306, 70);
            lblMenuTitle.Name = "lblMenuTitle";
            lblMenuTitle.Size = new Size(289, 46);
            lblMenuTitle.TabIndex = 0;
            lblMenuTitle.Text = "Choose level:";
            lblMenuTitle.Click += lblMenuTitle_Click;
            // 
            // flpLevels
            // 
            flpLevels.AutoScroll = true;
            flpLevels.BackColor = Color.Transparent;
            flpLevels.Location = new Point(150, 140);
            flpLevels.Name = "flpLevels";
            flpLevels.Size = new Size(600, 270);
            flpLevels.TabIndex = 0;
            // 
            // pnlResult
            // 
            pnlResult.BackColor = Color.DimGray;
            pnlResult.BackgroundImage = BiyDaalt.Properties.Resources._9eb3b8943534bb525bfa2dbc09abea54;
            pnlResult.BackgroundImageLayout = ImageLayout.Stretch;
            pnlResult.Controls.Add(btnNext);
            pnlResult.Controls.Add(btnHome);
            pnlResult.Controls.Add(lblResult);
            pnlResult.Dock = DockStyle.Fill;
            pnlResult.Location = new Point(0, 0);
            pnlResult.Name = "pnlResult";
            pnlResult.Size = new Size(884, 561);
            pnlResult.TabIndex = 1;
            // 
            // btnNext
            // 
            btnNext.AutoSize = true;
            btnNext.BackColor = Color.SaddleBrown;
            btnNext.Font = new Font("Showcard Gothic", 27.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnNext.ForeColor = Color.White;
            btnNext.Location = new Point(428, 276);
            btnNext.Name = "btnNext";
            btnNext.Size = new Size(295, 56);
            btnNext.TabIndex = 2;
            btnNext.Text = "Next level";
            btnNext.UseVisualStyleBackColor = false;
            // 
            // btnHome
            // 
            btnHome.AutoSize = true;
            btnHome.BackColor = Color.SaddleBrown;
            btnHome.Font = new Font("Showcard Gothic", 27.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnHome.Location = new Point(181, 276);
            btnHome.Name = "btnHome";
            btnHome.Size = new Size(241, 56);
            btnHome.TabIndex = 1;
            btnHome.Text = "Back home";
            btnHome.UseVisualStyleBackColor = false;
            // 
            // lblResult
            // 
            lblResult.AutoSize = true;
            lblResult.BackColor = Color.Transparent;
            lblResult.Font = new Font("Segoe UI", 27.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblResult.ForeColor = Color.White;
            lblResult.Location = new Point(164, 166);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(0, 50);
            lblResult.TabIndex = 0;
            lblResult.Click += lblResult_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(884, 561);
            Controls.Add(pnlMenu);
            Controls.Add(pnlGame);
            Controls.Add(pnlResult);
            KeyPreview = true;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Машин байрлуулах тоглоом";
            Load += Form1_Load;
            pnlMenu.ResumeLayout(false);
            pnlMenu.PerformLayout();
            pnlResult.ResumeLayout(false);
            pnlResult.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlGame;
        private Panel pnlMenu;
        private FlowLayoutPanel flpLevels;
        private Label lblMenuTitle;
        private Panel pnlResult;
        private Button btnNext;
        private Button btnHome;
        private Label lblResult;
    }
}
