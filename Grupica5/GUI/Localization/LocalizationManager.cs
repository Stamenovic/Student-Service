using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace GUI.Localization
{
    class LocalizationManager
    {
        public static void SetLanguage(string langCode) // "sr" ili "en"
        {
            var app = Application.Current;
            if (app == null) return;

            // nađi postojeći jezički dict (pretpostavljamo da je prvi u MergedDictionaries)
            var md = app.Resources.MergedDictionaries.ToList();

            // Učitaj novi dict
            var newDict = new ResourceDictionary
            {
                Source = new Uri(
                    langCode == "en"
                       ? "resources/StringResources.en.xaml"
                       : "resources/StringResources.sr.xaml",
                    UriKind.Relative)
            };

            // Zameni prvi dict novim (ili samo dodaj ako ga nema)
            if (md.Count > 0)
                app.Resources.MergedDictionaries[0] = newDict;
            else
                app.Resources.MergedDictionaries.Add(newDict);
        }

    }
}
