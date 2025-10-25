using Playnite.SDK;
using System;
using System.Windows;
using System.Windows.Controls;

namespace ProfileManager
{
    public partial class ProfileManagerSettingsView : UserControl
    {
        private ProfileManagerSettings settings;

        public ProfileManagerSettingsView()
        {
            InitializeComponent();
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            if (DataContext is ProfileManagerSettings)
            {
                settings = (ProfileManagerSettings)DataContext;
                ProfileComboBox.ItemsSource = settings.Profiles;
                ProfileComboBox.DisplayMemberPath = "Name";
                if (!string.IsNullOrEmpty(settings.ActiveProfileName))
                {
                    ProfileComboBox.SelectedValue = settings.ActiveProfileName;
                }
            }
        }

        private void AddProfile_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NewProfileName.Text))
                return;

            try
            {
                string profileName = NewProfileName.Text;
                settings.AddProfile(profileName);
                NewProfileName.Text = string.Empty;
                Playnite.SDK.API.Instance.Notifications.Add("ProfileAdded", $"Profil '{profileName}' ajouté", NotificationType.Info);
            }
            catch (Exception ex)
            {
                Playnite.SDK.API.Instance.Dialogs.ShowMessage(ex.Message, "Erreur");
            }
        }

        private void RemoveProfile_Click(object sender, RoutedEventArgs e)
        {
            if (ProfileComboBox.SelectedItem is Profile profile)
            {
                if (profile.Name.Equals("Default", StringComparison.OrdinalIgnoreCase))
                {
                    Playnite.SDK.API.Instance.Dialogs.ShowMessage("Impossible de supprimer le profil par défaut.", "Erreur");
                    return;
                }
                settings.RemoveProfile(profile.Name);
                Playnite.SDK.API.Instance.Notifications.Add("ProfileRemoved", $"Profil '{profile.Name}' supprimé", NotificationType.Info);
            }
        }

        private void ActivateProfile_Click(object sender, RoutedEventArgs e)
        {
            if (ProfileComboBox.SelectedItem is Profile profile)
            {
                settings.SetActiveProfile(profile.Name);
                Playnite.SDK.API.Instance.Notifications.Add("ProfileActivated", $"Profil '{profile.Name}' activé", NotificationType.Info);
            }
        }
    }
}
