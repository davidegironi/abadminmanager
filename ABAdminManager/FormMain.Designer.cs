namespace AB.AdminManager
{
    partial class FormMain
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain));
            this.statusStrip_main = new System.Windows.Forms.StatusStrip();
            this.toolStripStatusLabel_userlogin = new System.Windows.Forms.ToolStripStatusLabel();
            this.menuStrip_main = new System.Windows.Forms.MenuStrip();
            this.usersgroupsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.usersToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.groupsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.lDAPUsersToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.permissionsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.permissionsToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.applicationsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.modulesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator4 = new System.Windows.Forms.ToolStripSeparator();
            this.permissionsCheckerToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.settingsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.settingsToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.applicationsToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.modulesToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.loggerToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.loggerEventsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.loggerSQLToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.concurrencyHelperToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.licenseCheckerToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.windowsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.minimizeAllToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.closeAllToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.aboutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.passUsersToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.statusStrip_main.SuspendLayout();
            this.menuStrip_main.SuspendLayout();
            this.SuspendLayout();
            // 
            // statusStrip_main
            // 
            this.statusStrip_main.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripStatusLabel_userlogin});
            this.statusStrip_main.Location = new System.Drawing.Point(0, 540);
            this.statusStrip_main.Name = "statusStrip_main";
            this.statusStrip_main.Size = new System.Drawing.Size(784, 22);
            this.statusStrip_main.TabIndex = 0;
            this.statusStrip_main.Text = "statusStrip1";
            // 
            // toolStripStatusLabel_userlogin
            // 
            this.toolStripStatusLabel_userlogin.Name = "toolStripStatusLabel_userlogin";
            this.toolStripStatusLabel_userlogin.Size = new System.Drawing.Size(56, 17);
            this.toolStripStatusLabel_userlogin.Text = "userlogin";
            // 
            // menuStrip_main
            // 
            this.menuStrip_main.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.usersgroupsToolStripMenuItem,
            this.permissionsToolStripMenuItem,
            this.settingsToolStripMenuItem,
            this.loggerToolStripMenuItem,
            this.concurrencyHelperToolStripMenuItem,
            this.licenseCheckerToolStripMenuItem,
            this.windowsToolStripMenuItem,
            this.exitToolStripMenuItem,
            this.aboutToolStripMenuItem});
            this.menuStrip_main.Location = new System.Drawing.Point(0, 0);
            this.menuStrip_main.Name = "menuStrip_main";
            this.menuStrip_main.Size = new System.Drawing.Size(784, 24);
            this.menuStrip_main.TabIndex = 1;
            this.menuStrip_main.Text = "menuStrip1";
            // 
            // usersgroupsToolStripMenuItem
            // 
            this.usersgroupsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.usersToolStripMenuItem,
            this.groupsToolStripMenuItem,
            this.toolStripSeparator1,
            this.lDAPUsersToolStripMenuItem,
            this.passUsersToolStripMenuItem});
            this.usersgroupsToolStripMenuItem.Name = "usersgroupsToolStripMenuItem";
            this.usersgroupsToolStripMenuItem.Size = new System.Drawing.Size(96, 20);
            this.usersgroupsToolStripMenuItem.Text = "Users / Groups";
            // 
            // usersToolStripMenuItem
            // 
            this.usersToolStripMenuItem.Name = "usersToolStripMenuItem";
            this.usersToolStripMenuItem.Size = new System.Drawing.Size(152, 22);
            this.usersToolStripMenuItem.Text = "Users";
            this.usersToolStripMenuItem.Click += new System.EventHandler(this.usersToolStripMenuItem_Click);
            // 
            // groupsToolStripMenuItem
            // 
            this.groupsToolStripMenuItem.Name = "groupsToolStripMenuItem";
            this.groupsToolStripMenuItem.Size = new System.Drawing.Size(152, 22);
            this.groupsToolStripMenuItem.Text = "Groups";
            this.groupsToolStripMenuItem.Click += new System.EventHandler(this.groupsToolStripMenuItem_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(149, 6);
            // 
            // lDAPUsersToolStripMenuItem
            // 
            this.lDAPUsersToolStripMenuItem.Name = "lDAPUsersToolStripMenuItem";
            this.lDAPUsersToolStripMenuItem.Size = new System.Drawing.Size(152, 22);
            this.lDAPUsersToolStripMenuItem.Text = "LDAP Users";
            this.lDAPUsersToolStripMenuItem.Click += new System.EventHandler(this.lDAPUsersToolStripMenuItem_Click);
            // 
            // permissionsToolStripMenuItem
            // 
            this.permissionsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.permissionsToolStripMenuItem1,
            this.toolStripSeparator2,
            this.applicationsToolStripMenuItem,
            this.modulesToolStripMenuItem,
            this.toolStripSeparator4,
            this.permissionsCheckerToolStripMenuItem});
            this.permissionsToolStripMenuItem.Name = "permissionsToolStripMenuItem";
            this.permissionsToolStripMenuItem.Size = new System.Drawing.Size(82, 20);
            this.permissionsToolStripMenuItem.Text = "Permissions";
            // 
            // permissionsToolStripMenuItem1
            // 
            this.permissionsToolStripMenuItem1.Name = "permissionsToolStripMenuItem1";
            this.permissionsToolStripMenuItem1.Size = new System.Drawing.Size(183, 22);
            this.permissionsToolStripMenuItem1.Text = "Permissions";
            this.permissionsToolStripMenuItem1.Click += new System.EventHandler(this.permissionsToolStripMenuItem1_Click);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(180, 6);
            // 
            // applicationsToolStripMenuItem
            // 
            this.applicationsToolStripMenuItem.Name = "applicationsToolStripMenuItem";
            this.applicationsToolStripMenuItem.Size = new System.Drawing.Size(183, 22);
            this.applicationsToolStripMenuItem.Text = "Applications";
            this.applicationsToolStripMenuItem.Click += new System.EventHandler(this.applicationsToolStripMenuItem_Click);
            // 
            // modulesToolStripMenuItem
            // 
            this.modulesToolStripMenuItem.Name = "modulesToolStripMenuItem";
            this.modulesToolStripMenuItem.Size = new System.Drawing.Size(183, 22);
            this.modulesToolStripMenuItem.Text = "Modules";
            this.modulesToolStripMenuItem.Click += new System.EventHandler(this.modulesToolStripMenuItem_Click);
            // 
            // toolStripSeparator4
            // 
            this.toolStripSeparator4.Name = "toolStripSeparator4";
            this.toolStripSeparator4.Size = new System.Drawing.Size(180, 6);
            // 
            // permissionsCheckerToolStripMenuItem
            // 
            this.permissionsCheckerToolStripMenuItem.Name = "permissionsCheckerToolStripMenuItem";
            this.permissionsCheckerToolStripMenuItem.Size = new System.Drawing.Size(183, 22);
            this.permissionsCheckerToolStripMenuItem.Text = "Permissions Checker";
            this.permissionsCheckerToolStripMenuItem.Click += new System.EventHandler(this.permissionsCheckerToolStripMenuItem_Click);
            // 
            // settingsToolStripMenuItem
            // 
            this.settingsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.settingsToolStripMenuItem1,
            this.toolStripSeparator3,
            this.applicationsToolStripMenuItem1,
            this.modulesToolStripMenuItem1});
            this.settingsToolStripMenuItem.Name = "settingsToolStripMenuItem";
            this.settingsToolStripMenuItem.Size = new System.Drawing.Size(61, 20);
            this.settingsToolStripMenuItem.Text = "Settings";
            // 
            // settingsToolStripMenuItem1
            // 
            this.settingsToolStripMenuItem1.Name = "settingsToolStripMenuItem1";
            this.settingsToolStripMenuItem1.Size = new System.Drawing.Size(140, 22);
            this.settingsToolStripMenuItem1.Text = "Settings";
            this.settingsToolStripMenuItem1.Click += new System.EventHandler(this.settingsToolStripMenuItem1_Click);
            // 
            // toolStripSeparator3
            // 
            this.toolStripSeparator3.Name = "toolStripSeparator3";
            this.toolStripSeparator3.Size = new System.Drawing.Size(137, 6);
            // 
            // applicationsToolStripMenuItem1
            // 
            this.applicationsToolStripMenuItem1.Name = "applicationsToolStripMenuItem1";
            this.applicationsToolStripMenuItem1.Size = new System.Drawing.Size(140, 22);
            this.applicationsToolStripMenuItem1.Text = "Applications";
            this.applicationsToolStripMenuItem1.Click += new System.EventHandler(this.applicationsToolStripMenuItem1_Click);
            // 
            // modulesToolStripMenuItem1
            // 
            this.modulesToolStripMenuItem1.Name = "modulesToolStripMenuItem1";
            this.modulesToolStripMenuItem1.Size = new System.Drawing.Size(140, 22);
            this.modulesToolStripMenuItem1.Text = "Modules";
            this.modulesToolStripMenuItem1.Click += new System.EventHandler(this.modulesToolStripMenuItem1_Click);
            // 
            // loggerToolStripMenuItem
            // 
            this.loggerToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.loggerEventsToolStripMenuItem,
            this.loggerSQLToolStripMenuItem});
            this.loggerToolStripMenuItem.Name = "loggerToolStripMenuItem";
            this.loggerToolStripMenuItem.Size = new System.Drawing.Size(56, 20);
            this.loggerToolStripMenuItem.Text = "Logger";
            // 
            // loggerEventsToolStripMenuItem
            // 
            this.loggerEventsToolStripMenuItem.Name = "loggerEventsToolStripMenuItem";
            this.loggerEventsToolStripMenuItem.Size = new System.Drawing.Size(148, 22);
            this.loggerEventsToolStripMenuItem.Text = "Logger Events";
            this.loggerEventsToolStripMenuItem.Click += new System.EventHandler(this.loggerEventsToolStripMenuItem_Click);
            // 
            // loggerSQLToolStripMenuItem
            // 
            this.loggerSQLToolStripMenuItem.Name = "loggerSQLToolStripMenuItem";
            this.loggerSQLToolStripMenuItem.Size = new System.Drawing.Size(148, 22);
            this.loggerSQLToolStripMenuItem.Text = "Logger SQL";
            this.loggerSQLToolStripMenuItem.Click += new System.EventHandler(this.loggerSQLToolStripMenuItem_Click);
            // 
            // concurrencyHelperToolStripMenuItem
            // 
            this.concurrencyHelperToolStripMenuItem.Name = "concurrencyHelperToolStripMenuItem";
            this.concurrencyHelperToolStripMenuItem.Size = new System.Drawing.Size(125, 20);
            this.concurrencyHelperToolStripMenuItem.Text = "Concurrency Helper";
            this.concurrencyHelperToolStripMenuItem.Click += new System.EventHandler(this.concurrencyHelperToolStripMenuItem_Click);
            // 
            // licenseCheckerToolStripMenuItem
            // 
            this.licenseCheckerToolStripMenuItem.Name = "licenseCheckerToolStripMenuItem";
            this.licenseCheckerToolStripMenuItem.Size = new System.Drawing.Size(104, 20);
            this.licenseCheckerToolStripMenuItem.Text = "License Checker";
            this.licenseCheckerToolStripMenuItem.Click += new System.EventHandler(this.licenseCheckerToolStripMenuItem_Click);
            // 
            // windowsToolStripMenuItem
            // 
            this.windowsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.minimizeAllToolStripMenuItem,
            this.closeAllToolStripMenuItem});
            this.windowsToolStripMenuItem.Name = "windowsToolStripMenuItem";
            this.windowsToolStripMenuItem.Size = new System.Drawing.Size(68, 20);
            this.windowsToolStripMenuItem.Text = "Windows";
            // 
            // minimizeAllToolStripMenuItem
            // 
            this.minimizeAllToolStripMenuItem.Name = "minimizeAllToolStripMenuItem";
            this.minimizeAllToolStripMenuItem.Size = new System.Drawing.Size(140, 22);
            this.minimizeAllToolStripMenuItem.Text = "Minimize All";
            this.minimizeAllToolStripMenuItem.Click += new System.EventHandler(this.minimizeAllToolStripMenuItem_Click);
            // 
            // closeAllToolStripMenuItem
            // 
            this.closeAllToolStripMenuItem.Name = "closeAllToolStripMenuItem";
            this.closeAllToolStripMenuItem.Size = new System.Drawing.Size(140, 22);
            this.closeAllToolStripMenuItem.Text = "Close All";
            this.closeAllToolStripMenuItem.Click += new System.EventHandler(this.closeAllToolStripMenuItem_Click);
            // 
            // exitToolStripMenuItem
            // 
            this.exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            this.exitToolStripMenuItem.Size = new System.Drawing.Size(37, 20);
            this.exitToolStripMenuItem.Text = "Exit";
            this.exitToolStripMenuItem.Click += new System.EventHandler(this.exitToolStripMenuItem_Click);
            // 
            // aboutToolStripMenuItem
            // 
            this.aboutToolStripMenuItem.Name = "aboutToolStripMenuItem";
            this.aboutToolStripMenuItem.Size = new System.Drawing.Size(52, 20);
            this.aboutToolStripMenuItem.Text = "About";
            this.aboutToolStripMenuItem.Click += new System.EventHandler(this.aboutToolStripMenuItem_Click);
            // 
            // passUsersToolStripMenuItem
            // 
            this.passUsersToolStripMenuItem.Name = "passUsersToolStripMenuItem";
            this.passUsersToolStripMenuItem.Size = new System.Drawing.Size(152, 22);
            this.passUsersToolStripMenuItem.Text = "Pass Users";
            this.passUsersToolStripMenuItem.Click += new System.EventHandler(this.passUsersToolStripMenuItem_Click);
            // 
            // FormMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(784, 562);
            this.Controls.Add(this.statusStrip_main);
            this.Controls.Add(this.menuStrip_main);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.menuStrip_main;
            this.MinimumSize = new System.Drawing.Size(800, 600);
            this.Name = "FormMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AB Admin Manager";
            this.Load += new System.EventHandler(this.FormMain_Load);
            this.statusStrip_main.ResumeLayout(false);
            this.statusStrip_main.PerformLayout();
            this.menuStrip_main.ResumeLayout(false);
            this.menuStrip_main.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.StatusStrip statusStrip_main;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel_userlogin;
        private System.Windows.Forms.MenuStrip menuStrip_main;
        private System.Windows.Forms.ToolStripMenuItem usersgroupsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem permissionsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem lDAPUsersToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem loggerToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem windowsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem minimizeAllToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem closeAllToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem aboutToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem loggerEventsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem loggerSQLToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem usersToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem groupsToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem permissionsToolStripMenuItem1;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripMenuItem applicationsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem modulesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem licenseCheckerToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem settingsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem settingsToolStripMenuItem1;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private System.Windows.Forms.ToolStripMenuItem applicationsToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem modulesToolStripMenuItem1;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator4;
        private System.Windows.Forms.ToolStripMenuItem permissionsCheckerToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem concurrencyHelperToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem passUsersToolStripMenuItem;

    }
}

