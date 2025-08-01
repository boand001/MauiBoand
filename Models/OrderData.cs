using MauiBoand.Enum;   
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

namespace MauiBoand.Models
{
    public class OrderData
    {
        public int OrderId { get; set; }
        public DateTime OrderDate { get; set; } = DateTime.Now;
        public string CustomerName { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string DeliveryAddress { get; set; } = string.Empty;
        public List<OrderItem> Items { get; set; } = new();
        public decimal TotalAmount => Items.Sum(x => x.Subtotal);
        public OrderStatus Status { get; set; } = OrderStatus.Created;
        public string Notes { get; set; } = string.Empty;

        public static async Task<int> GenerateOrderId()
        {
            List<OrderData> orders = new();
            var today = DateTime.Now.Date;
            var fileName = $"order_{DateTime.Now:yyMMdd}.json";
            var filePath = Path.Combine(FileSystem.AppDataDirectory, fileName);

            // 確保目錄存在
            //Directory.CreateDirectory(filePath);
            // 如果檔案存在，先讀取現有訂單
            if (File.Exists(filePath))
            {
                try
                {
                    var existingJson = await File.ReadAllTextAsync(filePath);
                    orders = JsonSerializer.Deserialize<List<OrderData>>(existingJson) ?? new();
                }
                catch
                {
                    // 如果檔案格式不正確，建立新的清單
                    orders = new List<OrderData>();
                }
            }
            int maxOrderId = 0;

            // 檢查當天所有訂單檔案，找出最大的 OrderId
            foreach (var iorder in orders)
            {
                if (iorder.OrderId> maxOrderId)
                {
                    maxOrderId = iorder.OrderId;
                }
            }

            // 返回最大訂單號+1，如果當天沒有訂單則返回1
            return maxOrderId + 1;
        }

        public static string GenerateFileName(int orderId)
        {
            return $"order_{DateTime.Now:yyMMdd}_{orderId:D4}.json";
        }
    }
}
