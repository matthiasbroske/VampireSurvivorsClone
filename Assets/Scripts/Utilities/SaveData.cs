using UnityEngine;

namespace Vampire
{
    public static class SaveData
    {
        private const string CoinsKey = "Coins";
        private const string CharacterOwnedKeyPrefix = "CharacterOwned.";

        public static int Coins
        {
            get => Mathf.Max(0, PlayerPrefs.GetInt(CoinsKey, 0));
            set
            {
                PlayerPrefs.SetInt(CoinsKey, Mathf.Max(0, value));
                PlayerPrefs.Save();
            }
        }

        // Keyed by asset name, not the display-name field that shadows Object.name;
        // renaming a blueprint asset resets its purchased state.
        public static bool IsCharacterOwned(CharacterBlueprint blueprint)
        {
            return blueprint.ownedByDefault || PlayerPrefs.GetInt(CharacterOwnedKey(blueprint), 0) == 1;
        }

        public static void SetCharacterOwned(CharacterBlueprint blueprint)
        {
            PlayerPrefs.SetInt(CharacterOwnedKey(blueprint), 1);
            PlayerPrefs.Save();
        }

        private static string CharacterOwnedKey(CharacterBlueprint blueprint)
        {
            return CharacterOwnedKeyPrefix + ((Object)blueprint).name;
        }
    }
}
