using System;

namespace Croocial
{
    public enum AppCategory
    {
        All = 0,
        Basic = 1,
        Advanced = 2,
        Student = 3,
        Work = 4
    }

    public enum RoleFilter
    {
        All = 0,
        Starter = 1,
        Office = 2,
        Finance = 3,
        DevIT = 4,
        Creative = 5,
        Engineering = 6,
        Academic = 7
    }

    public sealed class AppItem
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Monogram { get; set; }
        public string AccentHex { get; set; }
        public AppCategory Category { get; set; }
        public RoleFilter Role { get; set; }
        public bool IsStarterPack { get; set; }
        public string PricingTagEn { get; set; }
        public string PricingTagVi { get; set; }
        public string OfficialUrl { get; set; }
        public string DisplayDomain { get; set; }
        public string CaptionEn { get; set; }
        public string CaptionVi { get; set; }

        public AppItem(
            string id,
            string name,
            string monogram,
            string accentHex,
            AppCategory category,
            RoleFilter role,
            bool isStarterPack,
            string pricingTagEn,
            string pricingTagVi,
            string officialUrl,
            string displayDomain,
            string captionEn,
            string captionVi)
        {
            Id = id;
            Name = name;
            Monogram = monogram;
            AccentHex = accentHex;
            Category = category;
            Role = role;
            IsStarterPack = isStarterPack;
            PricingTagEn = pricingTagEn;
            PricingTagVi = pricingTagVi;
            OfficialUrl = officialUrl;
            DisplayDomain = displayDomain;
            CaptionEn = captionEn;
            CaptionVi = captionVi;
        }
    }
}
