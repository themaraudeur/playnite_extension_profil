using Playnite.SDK;
using Playnite.SDK.Plugins;
using System;
using System.IO;

namespace ProfileManager
{
    public class ProfileManager : GenericPlugin
    {
        private ProfilesManager profilesManager;
        private ProfileManagerSettings settings;

        public override Guid Id { get; } = Guid.Parse("84d822c6-72b6-4f78-812d-347764002917");

        public ProfileManager(IPlayniteAPI api) : base(api)
        {
            profilesManager = new ProfilesManager(Path.Combine(api.Paths.DataDirectory, "ProfileManager"));
            settings = new ProfileManagerSettings(api);
        }

        public override void OnApplicationStarted()
        {
            base.OnApplicationStarted();
            LoadActiveProfile();
            Api.Notifications.Add(
                "ProfileManagerStarted",
                "Profile Manager is ready!",
                NotificationType.Info
            );
        }

        private void LoadActiveProfile()
        {
            if (profilesManager.ActiveProfile != null)
            {
                Api.Notifications.Add(
                    "ProfileLoaded",
                    $"Profil actif: {profilesManager.ActiveProfile.Name}",
                    NotificationType.Info
                );
            }
        }

        public ProfilesManager GetProfilesManager()
        {
            return profilesManager;
        }

        public override ISettings GetSettings(bool firstRunSettings, IPlayniteAPI playniteAPI)
        {
            return settings;
        }

        public override ISettingsView GetSettingsView(bool firstRunSettings, IPlayniteAPI playniteAPI)
        {
            return new ProfileManagerSettingsView();
        }
    }
}
