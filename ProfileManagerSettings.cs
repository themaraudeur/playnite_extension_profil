using Playnite.SDK;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;

namespace ProfileManager
{
    public class ProfileManagerSettings : ObservableObject, ISettings, IEditableObject
    {
        private readonly IPlayniteAPI api;
        private ProfilesManager profilesManager;
        private string activeProfileName;

        public ObservableCollection<Profile> Profiles { get; set; }

        public string ActiveProfileName
        {
            get { return activeProfileName; }
            set
            {
                if (activeProfileName != value)
                {
                    activeProfileName = value;
                    OnPropertyChanged(nameof(ActiveProfileName));
                }
            }
        }

        public ProfileManagerSettings(IPlayniteAPI api)
        {
            this.api = api;
            Profiles = new ObservableCollection<Profile>();
            InitializeProfilesManager();
            LoadSettings();
        }

        private void InitializeProfilesManager()
        {
            if (profilesManager == null)
            {
                profilesManager = new ProfilesManager(Path.Combine(api.Paths.DataDirectory, "ProfileManager"));
            }
        }

        public void LoadSettings()
        {
            InitializeProfilesManager();
            Profiles.Clear();
            foreach (var profile in profilesManager.Profiles)
            {
                Profiles.Add(profile);
            }
            ActiveProfileName = profilesManager.ActiveProfile?.Name ?? "Default";
        }

        public void SaveSettings()
        {
            api.SavePluginSettings(this);
        }

        public ISettings Get()
        {
            return new ProfileManagerSettings(api);
        }

        public void Set(ISettings settings)
        {
            var saved = settings as ProfileManagerSettings;
            if (saved != null)
            {
                ActiveProfileName = saved.ActiveProfileName;
                SaveSettings();
            }
        }

        public void SetDefault()
        {
            InitializeProfilesManager();
            profilesManager.SetDefault();
            LoadSettings();
        }

        public void AddProfile(string name)
        {
            InitializeProfilesManager();
            profilesManager.AddProfile(name);
            LoadSettings();
        }

        public void RemoveProfile(string name)
        {
            InitializeProfilesManager();
            profilesManager.RemoveProfile(name);
            LoadSettings();
        }

        public void SetActiveProfile(string name)
        {
            InitializeProfilesManager();
            profilesManager.SetActiveProfile(name);
            ActiveProfileName = name;
            SaveSettings();
        }

        public ProfilesManager GetProfilesManager()
        {
            InitializeProfilesManager();
            return profilesManager;
        }

        public void BeginEdit() { }
        public void EndEdit() { }
        public void CancelEdit() { }

        public bool VerifySettings(out List<string> errors)
        {
            errors = new List<string>();
            return true;
        }
    }
}
