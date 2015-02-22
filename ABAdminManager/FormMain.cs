#region License
// Copyright (c) 2014 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System;
using System.Configuration;
using System.IO;
using AB.UI.GHF;
using AB.Utils.Configuration;

namespace AB.AdminManager
{
    public partial class FormMain : ABUIGHFFormMain
    {
        public FormMain()
        {
            InitializeComponent();

            Initialize(Program.uighfApplication);

            if (!File.Exists(AppDomain.CurrentDomain.SetupInformation.ConfigurationFile))
                return;
        }

        private void FormMain_Load(object sender, EventArgs e)
        {
            InitializeUserLoginToolStripStatusLabel(toolStripStatusLabel_userlogin);

            bool enableUsersAndGroupsManager = false;
            try
            {
                enableUsersAndGroupsManager = Convert.ToBoolean(ConfigurationManager.AppSettings["EnableUsersAndGroupsManager"]);
            }
            catch (FormatException) { }
            usersToolStripMenuItem.Enabled = enableUsersAndGroupsManager;
            groupsToolStripMenuItem.Enabled = enableUsersAndGroupsManager;

            bool enableLDAPUsersManager = false;
            try
            {
                enableLDAPUsersManager = Convert.ToBoolean(ConfigurationManager.AppSettings["EnableLDAPUsersManager"]);
            }
            catch (FormatException) { }
            lDAPUsersToolStripMenuItem.Enabled = enableLDAPUsersManager;

            bool enablePassUsersManager = false;
            try
            {
                enablePassUsersManager = Convert.ToBoolean(ConfigurationManager.AppSettings["EnablePassUsersManager"]);
            }
            catch (FormatException) { }
            passUsersToolStripMenuItem.Enabled = enablePassUsersManager;

            bool enablePermissionsManager = false;
            try
            {
                enablePermissionsManager = Convert.ToBoolean(ConfigurationManager.AppSettings["EnablePermissionsManager"]);
            }
            catch (FormatException) { }
            permissionsToolStripMenuItem1.Enabled = enablePermissionsManager;
            applicationsToolStripMenuItem.Enabled = enablePermissionsManager;
            modulesToolStripMenuItem.Enabled = enablePermissionsManager;
            permissionsCheckerToolStripMenuItem.Enabled = enablePermissionsManager;

            bool enableLoggerManager = false;
            try
            {
                enableLoggerManager = Convert.ToBoolean(ConfigurationManager.AppSettings["EnableLoggerManager"]);
            }
            catch (FormatException) { }
            loggerEventsToolStripMenuItem.Enabled = enableLoggerManager;
            loggerSQLToolStripMenuItem.Enabled = enableLoggerManager;

            bool enableLicenseCheck = false;
            try
            {
                enableLicenseCheck = Convert.ToBoolean(ConfigurationManager.AppSettings["EnableLicenseCheck"]);
            }
            catch (FormatException) { }
            licenseCheckerToolStripMenuItem.Enabled = enableLicenseCheck;

            bool enableSettingsManager = false;
            try
            {
                enableSettingsManager = Convert.ToBoolean(ConfigurationManager.AppSettings["EnableSettingsManager"]);
            }
            catch (FormatException) { }
            settingsToolStripMenuItem1.Enabled = enableSettingsManager;
            applicationsToolStripMenuItem1.Enabled = enableSettingsManager;
            modulesToolStripMenuItem1.Enabled = enableSettingsManager;

            bool enableConcurrencyHelperManager = false;
            try
            {
                enableConcurrencyHelperManager = Convert.ToBoolean(ConfigurationManager.AppSettings["EnableConcurrencyHelperManager"]);
            }
            catch (FormatException) { }
            concurrencyHelperToolStripMenuItem.Enabled = enableConcurrencyHelperManager;
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ExitApplication(this);
        }

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DisplayAbout();
        }

        private void minimizeAllToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MinimizeAllForms(this);
        }

        private void closeAllToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CloseAllForms(this);
        }
        
        private void loggerEventsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowForm(this, typeof(AB.Logger.Manager.FormEventsView));
        }

        private void loggerSQLToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowForm(this, typeof(AB.Logger.Manager.FormSQLView));
        }

        private void usersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowForm(this, typeof(AB.UsersGroups.Manager.FormUsers));
        }

        private void groupsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowForm(this, typeof(AB.UsersGroups.Manager.FormGroups));
        }

        private void lDAPUsersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowForm(this, typeof(AB.UsersPermissionsLDAP.Manager.FormLDAPUsers));
        }

        private void passUsersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowForm(this, typeof(AB.UsersPass.Manager.FormPassUsers));
        }

        private void permissionsToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            ShowForm(this, typeof(AB.Permissions.Manager.FormPermissions));
        }

        private void applicationsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowForm(this, typeof(AB.Permissions.Manager.FormApplications));
        }

        private void modulesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowForm(this, typeof(AB.Permissions.Manager.FormModules));
        }

        private void permissionsCheckerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowForm(this, typeof(AB.Permissions.Manager.FormPermissionsCheck));
        }

        private void licenseCheckerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowForm(this, typeof(AB.License.Check.FormLicenseCheck));
        }

        private void settingsToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            ShowForm(this, typeof(AB.Settings.Manager.FormSettings));
        }

        private void applicationsToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            ShowForm(this, typeof(AB.Settings.Manager.FormApplications));
        }

        private void modulesToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            ShowForm(this, typeof(AB.Settings.Manager.FormModules));
        }

        private void concurrencyHelperToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowForm(this, typeof(AB.DataConcurrencyHelper.Manager.FormDataConcurrencyConnectionsStatus));
        }
    }
}
