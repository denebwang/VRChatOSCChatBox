using System;
using Microsoft.Extensions.Configuration;

namespace VRChatOSCChatBox.Configs;

public static class ConfigExtensions {
    extension(IConfiguration configuration) {
        public T GetOrThrow<T>(string key) {
            var targetSection = configuration.GetSection(key);
            return targetSection.GetOrThrow<T>();
        }

        public T GetOrCreate<T>(string sectionName) where T : new() { return configuration.GetSection(sectionName).GetOrCreate<T>(); }

        public T GetOrDefault<T>(string sectionName, T defaultValue) {
            return configuration.GetSection(sectionName).GetOrDefault(defaultValue);
        }
    }

    extension(IConfigurationSection section) {
        public T GetOrThrow<T>() {
            if (!section.Exists()) throw new InvalidOperationException($"Config section {section.Path} does not exist.");
            return section.Get<T>() ?? throw new InvalidOperationException($"Failed to read data from config section {section.Path}");
        }

        public T GetOrCreate<T>() where T : new() { return section.Exists() ? section.Get<T>() ?? new T() : new T(); }

        public T GetOrDefault<T>(T defaultValue) { return section.Exists() ? section.Get<T>() ?? defaultValue : defaultValue; }
    }
}
