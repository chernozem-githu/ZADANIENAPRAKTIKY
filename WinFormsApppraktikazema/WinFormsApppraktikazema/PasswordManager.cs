using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace zadaniezemapraktika
{
    public class PasswordManager
    {
        private List<PasswordEntry> entries = new List<PasswordEntry>();
        private string filePath;

        public PasswordManager(string filePath)
        {
            this.filePath = filePath;
            Load();
        }

        public IReadOnlyList<PasswordEntry> Entries => entries.AsReadOnly();

        public void AddEntry(PasswordEntry entry)
        {
            entries.Add(entry);
            Save();
        }

        public void RemoveEntry(PasswordEntry entry)
        {
            entries.Remove(entry);
            Save();
        }

        public void Save()
        {
            var json = JsonSerializer.Serialize(entries);
            File.WriteAllText(filePath, json);
        }

        public void Load()
        {
            if (File.Exists(filePath))
            {
                var json = File.ReadAllText(filePath);
                entries = JsonSerializer.Deserialize<List<PasswordEntry>>(json) ?? new List<PasswordEntry>();
            }
            else
            {
                entries = new List<PasswordEntry>();
            }
        }
    }
}

