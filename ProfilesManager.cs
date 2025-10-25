using Playnite.SDK;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;

namespace ProfileManager
{
    public class ProfilesManager
    {
        private readonly string dataPath;
        private readonly string profilesFile;
        private readonly string profilesDataPath;

        public List<Profile> Profiles { get; private set; }
        public Profile ActiveProfile { get; private set; }

        public ProfilesManager(string extensionDataPath)
        {
            dataPath = extensionDataPath;
            profilesDataPath = Path.Combine(dataPath, "profiles_data");
            
            if (!Directory.Exists(dataPath))
                Directory.CreateDirectory(dataPath);
            if (!Directory.Exists(profilesDataPath))
                Directory.CreateDirectory(profilesDataPath);

            profilesFile = Path.Combine(dataPath, "profiles.json");
            LoadProfiles();
        }

        private void LoadProfiles()
        {
            if (!File.Exists(profilesFile))
            {
                Profiles = new List<Profile> { new Profile { Name = "Default", Created = DateTime.Now } };
                ActiveProfile = Profiles.First();
                SaveProfiles();
                return;
            }

            try
            {
                var json = File.ReadAllText(profilesFile);
                Profiles = JsonConvert.DeserializeObject<List<Profile>>(json) ?? new List<Profile>();
                ActiveProfile = Profiles.FirstOrDefault() ?? new Profile { Name = "Default", Created = DateTime.Now };
            }
            catch (Exception ex)
            {
                Profiles = new List<Profile> { new Profile { Name = "Default", Created = DateTime.Now } };
                ActiveProfile = Profiles.First();
                Playnite.SDK.API.Instance.Logger.Warn($"Erreur lors du chargement des profils : {ex.Message}");
            }
        }

        public void SaveProfiles()
        {
            try
            {
                var json = JsonConvert.SerializeObject(Profiles, Formatting.Indented);
                File.WriteAllText(profilesFile, json);
            }
            catch (Exception ex)
            {
                Playnite.SDK.API.Instance.Logger.Error($"Impossible de sauvegarder les profils : {ex.Message}");
            }
        }

        public void AddProfile(string name)
        {
            if (Profiles.Any(p => p.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
                throw new Exception("Un profil avec ce nom existe déjà.");

            var profile = new Profile { Name = name, Created = DateTime.Now };
            Profiles.Add(profile);
            SaveProfiles();
        }

        public void RemoveProfile(string name)
        {
            if (name.Equals("Default", StringComparison.OrdinalIgnoreCase))
                return;

            var profile = Profiles.FirstOrDefault(p => p.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
            if (profile != null)
            {
                Profiles.Remove(profile);
                if (ActiveProfile == profile)
                    ActiveProfile = Profiles.FirstOrDefault() ?? new Profile { Name = "Default", Created = DateTime.Now };

                SaveProfiles();
            }
        }

        public void SetDefault()
        {
            Profiles.Clear();
            Profiles.Add(new Profile { Name = "Default", Created = DateTime.Now });
            ActiveProfile = Profiles.First();
            SaveProfiles();
        }

        public void SetActiveProfile(Profile profile)
        {
            if (Profiles.Contains(profile))
            {
                ActiveProfile = profile;
                SaveProfiles();
            }
        }

        public void SetActiveProfile(string profileName)
        {
            var profile = GetProfile(profileName);
            if (profile != null)
            {
                SetActiveProfile(profile);
            }
        }

        public Profile GetProfile(string name)
        {
            return Profiles.FirstOrDefault(p => p.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
        }

        public string GetProfileDataPath(string profileName)
        {
            return Path.Combine(profilesDataPath, SanitizeName(profileName));
        }

        private string SanitizeName(string name)
        {
            var invalidChars = Path.GetInvalidFileNameChars();
            return new string(name.Where(c => !invalidChars.Contains(c)).ToArray());
        }

        public void SaveProfileData(string profileName, string dataKey, string dataValue)
        {
            try
            {
                var profilePath = GetProfileDataPath(profileName);
                if (!Directory.Exists(profilePath))
                    Directory.CreateDirectory(profilePath);

                var dataFile = Path.Combine(profilePath, $"{dataKey}.json");
                File.WriteAllText(dataFile, JsonConvert.SerializeObject(dataValue));
            }
            catch (Exception ex)
            {
                Playnite.SDK.API.Instance.Logger.Error($"Erreur lors de la sauvegarde des données du profil : {ex.Message}");
            }
        }

        public string LoadProfileData(string profileName, string dataKey)
        {
            try
            {
                var profilePath = GetProfileDataPath(profileName);
                var dataFile = Path.Combine(profilePath, $"{dataKey}.json");
                
                if (!File.Exists(dataFile))
                    return null;

                var json = File.ReadAllText(dataFile);
                return JsonConvert.DeserializeObject<string>(json);
            }
            catch (Exception ex)
            {
                Playnite.SDK.API.Instance.Logger.Error($"Erreur lors de la lecture des données du profil : {ex.Message}");
                return null;
            }
        }
    }
}
