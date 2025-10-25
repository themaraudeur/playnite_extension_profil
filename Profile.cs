using System;
using System.Collections.Generic;

namespace ProfileManager
{
    public class Profile
    {
        public string Name { get; set; }
        public DateTime Created { get; set; }
        public string AvatarPath { get; set; }
        public List<Guid> FavoriteGames { get; set; } = new List<Guid>();
        public Dictionary<string, string> Settings { get; set; } = new Dictionary<string, string>();
    }
}
