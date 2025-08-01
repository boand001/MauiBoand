using Microsoft.Maui.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace MauiBoand.Services
{   

    public class MenuService
    {
        private string FILE_PATH = "ITEM.json";        
        private List<MenuItem> _menuItems;
        private int _lastId = 0;

        public MenuService()
        {
            FILE_PATH = Path.Combine(FileSystem.AppDataDirectory, "ITEM.json");
            _menuItems = LoadMenuItems();
            // 初始化最後使用的ID
            if (_menuItems.Any())
            {
                _lastId = _menuItems.Max(x => int.TryParse(x.Id, out int id) ? id : 0);
            }
        }

        private List<MenuItem> LoadMenuItems()
        {
            if (!File.Exists(FILE_PATH))
                return new List<MenuItem>();

            var json = File.ReadAllText(FILE_PATH);
            return JsonSerializer.Deserialize<List<MenuItem>>(json) ?? new List<MenuItem>();
        }

        private void SaveMenuItems()
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            var json = JsonSerializer.Serialize(_menuItems, options);
            File.WriteAllText(FILE_PATH, json);
        }

        public List<MenuItem> GetAllItems() => _menuItems;

        public MenuItem? GetItem(string id) =>
            _menuItems.FirstOrDefault(x => x.Id == id);

        public void AddItem(MenuItem item)
        {
            if (string.IsNullOrEmpty(item.Id))
            {
                _lastId++;
                item.Id = _lastId.ToString("D4"); // 格式化為4位數，例如：0001
            }
            _menuItems.Add(item);
            SaveMenuItems();
        }

        public void UpdateItem(MenuItem item)
        {
            var index = _menuItems.FindIndex(x => x.Id == item.Id);
            if (index != -1)
            {
                _menuItems[index] = item;
                SaveMenuItems();
            }
        }

        public void DeleteItem(string id)
        {
            var item = _menuItems.FirstOrDefault(x => x.Id == id);
            if (item != null)
            {
                _menuItems.Remove(item);
                SaveMenuItems();
            }
        }
    }
}
