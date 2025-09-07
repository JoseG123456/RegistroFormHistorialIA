using System;
using System.Data;
using System.IO;
using System.Linq;

namespace RegistroFormHistorial
{
    class HistoryService
    {
        string path;

        public HistoryService(string filePath)
        {
            path = filePath;
            EnsureFile();
        }

        void EnsureFile()
        {
            if (!File.Exists(path))
            {
                var header = "fecha,nombre,apellidos,telefono,estatura,edad,genero";
                File.WriteAllText(path, header + Environment.NewLine);
            }
        }

        public void Append(string fecha, string nombre, string apellidos,
            string telefono, string estatura, string edad, string genero)
        {
            var line = string.Join(",", new string[] {
                San(fecha), San(nombre), San(apellidos), San(telefono),
                San(estatura), San(edad), San(genero)
            });
            File.AppendAllText(path, line + Environment.NewLine);
        }

        public DataTable LoadAll()
        {
            var dt = new DataTable();
            dt.Columns.Add("fecha");
            dt.Columns.Add("nombre");
            dt.Columns.Add("apellidos");
            dt.Columns.Add("telefono");
            dt.Columns.Add("estatura");
            dt.Columns.Add("edad");
            dt.Columns.Add("genero");

            foreach (var line in File.ReadAllLines(path).Skip(1))
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                var parts = line.Split(',');
                Array.Resize(ref parts, dt.Columns.Count);
                dt.Rows.Add(parts);
            }
            return dt;
        }

        string San(string s)
        {
            if (s == null) return "";
            return s.Replace(",", " ").Replace("\r", " ").Replace("\n", " ").Trim();
        }
    }
}
