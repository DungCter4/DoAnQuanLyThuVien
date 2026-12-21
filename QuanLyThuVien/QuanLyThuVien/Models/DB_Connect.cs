using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;

namespace QuanLyThuVien.Models
{
    public class DB_Connect
    {
        // Thư mục chứa các file JSON
        private static readonly string dataFolder =
            @"D:\CodeDoAnTinHoc\Data\";

        #region ===== Helpers =====

        // Lấy đường dẫn file theo tên bảng
        private static string GetTablePath(string tableName)
        {
            if (!Directory.Exists(dataFolder))
                Directory.CreateDirectory(dataFolder);

            return Path.Combine(dataFolder, tableName + ".json");
        }

        // Load dữ liệu 1 bảng (List<Dictionary>)
        private static List<Dictionary<string, object>> LoadTable(string tableName)
        {
            string path = GetTablePath(tableName);

            if (!File.Exists(path))
                File.WriteAllText(path, "[]");

            string json = File.ReadAllText(path);

            return JsonConvert.DeserializeObject<List<Dictionary<string, object>>>(json)
                   ?? new List<Dictionary<string, object>>();
        }

        // Lưu dữ liệu 1 bảng
        private static void SaveTable(string tableName, List<Dictionary<string, object>> rows)
        {
            string path = GetTablePath(tableName);

            string json = JsonConvert.SerializeObject(rows, Formatting.Indented);
            File.WriteAllText(path, json);
        }

        #endregion

        #region ===== Load =====

        // Load bảng → DataTable (dùng cho DataGridView)
        public static DataTable Load(string tableName)
        {
            var rows = LoadTable(tableName);
            DataTable dt = new DataTable();

            if (rows.Count == 0)
                return dt;

            // Tạo cột
            foreach (var col in rows[0].Keys)
                dt.Columns.Add(col);

            // Đổ dữ liệu
            foreach (var row in rows)
            {
                DataRow dr = dt.NewRow();
                foreach (var kv in row)
                    dr[kv.Key] = kv.Value ?? DBNull.Value;

                dt.Rows.Add(dr);
            }

            return dt;
        }

        #endregion

        #region ===== Insert =====

        public static void Insert(string tableName, Dictionary<string, object> newRow)
        {
            var rows = LoadTable(tableName);
            rows.Add(newRow);
            SaveTable(tableName, rows);
        }

        #endregion

        #region ===== Update =====

        // Update theo 1 key
        public static void Update(
            string tableName,
            string keyColumn,
            object keyValue,
            Dictionary<string, object> updateData)
        {
            var rows = LoadTable(tableName);

            var row = rows.FirstOrDefault(r =>
                r.ContainsKey(keyColumn) &&
                r[keyColumn].ToString() == keyValue.ToString());

            if (row == null) return;

            foreach (var item in updateData)
                row[item.Key] = item.Value;

            SaveTable(tableName, rows);
        }

        // Update theo nhiều key
        public static void Update(
            string tableName,
            Dictionary<string, object> keyConditions,
            Dictionary<string, object> updateData)
        {
            var rows = LoadTable(tableName);

            var row = rows.FirstOrDefault(r =>
                keyConditions.All(k =>
                    r.ContainsKey(k.Key) &&
                    r[k.Key]?.ToString() == k.Value?.ToString()));

            if (row == null) return;

            foreach (var item in updateData)
                row[item.Key] = item.Value;

            SaveTable(tableName, rows);
        }

        #endregion

        #region ===== Delete =====

        public static void Delete(
            string tableName,
            string keyColumn,
            object keyValue)
        {
            var rows = LoadTable(tableName);

            rows.RemoveAll(r =>
                r.ContainsKey(keyColumn) &&
                r[keyColumn].ToString() == keyValue.ToString());

            SaveTable(tableName, rows);
        }

        #endregion
    }
}
