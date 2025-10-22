using BepInEx.Configuration;
using UnityEngine;
using BepInEx;
using System.Reflection;
using System.Linq;
using GlobalSettings;
using System;
using System.Runtime.CompilerServices;
using System.Collections.Generic;

namespace MenuStyleSwitcher
{
    public class ConfigUI
    {
        private readonly BepInEx.Logging.ManualLogSource logger;
        private readonly MenuStyleSwitcher menuStyleSwitcher;

        public ConfigEntry<bool> debugMode = null!;
        public ConfigEntry<int> styleIndex = null!;

        public ConfigUI(BepInEx.Logging.ManualLogSource logger, MenuStyleSwitcher menuStyleSwitcher)
        {
            this.logger = logger;
            this.menuStyleSwitcher = menuStyleSwitcher;
        }

        public enum allMenuStyles
        {
        }

        private int GetMaxMenuStyles()
        {
            try
            {
                if (MenuStyles.Instance != null && MenuStyles.Instance.Styles != null)
                {
                    return Math.Max(0, MenuStyles.Instance.Styles.Length - 1);
                }
            }
            catch (Exception ex)
            {
                logger?.LogWarning($"Could not access MenuStyles during initialization: {ex.Message}");
            }
            
            // Return a reasonable default if MenuStyles is not available yet
            return 10; // Most games don't have more than 10 menu styles
        }

        public void InitializeConfigUI(BepInEx.Configuration.ConfigFile config)
        {
            debugMode = config.Bind("Debug", "DebugMode", false);

            // Use a reasonable default instead of accessing game systems during initialization
            // We'll use a safe range and validate at runtime
            int maxStyles = GetMaxMenuStyles();
            styleIndex = config.Bind
            (
                "General",
                "Menu Style",
                0,
                new ConfigDescription(
                    "Choose the menu style",
                    new AcceptableValueRange<int>(0, maxStyles)
                )
            );

            styleIndex.SettingChanged += (sender, args) =>
            {
                menuStyleSwitcher.setMenuStyle(styleIndex.Value);
            };
        }
    }
}
