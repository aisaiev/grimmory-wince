using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;
using Grimmory.Models;

namespace Grimmory.Settings
{
    /// <summary>
    /// The last scans, newest first, kept in history.txt next to the executable
    /// </summary>
    internal sealed class ScanHistory
    {
        private const int MaxRecords = 100;

        private readonly string _path;
        private readonly List<ScanRecord> _records = new List<ScanRecord>();

        public ScanHistory()
            : this(Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().GetName().CodeBase), "history.txt"))
        {
        }

        public ScanHistory(string path)
        {
            _path = path;
            Load();
        }

        public List<ScanRecord> Records
        {
            get { return _records; }
        }

        /// <summary>
        /// Add a scan. Returns false if the file could not be written; the scan is still listed.
        /// </summary>
        public bool Add(ScanRecord record)
        {
            _records.Insert(0, record);
            if (_records.Count > MaxRecords)
                _records.RemoveRange(MaxRecords, _records.Count - MaxRecords);
            return Save();
        }

        public bool Clear()
        {
            _records.Clear();
            return Save();
        }

        private void Load()
        {
            // If the program stopped while replacing the file, only the new copy exists
            string source = File.Exists(_path) ? _path : _path + ".new";

            try
            {
                if (!File.Exists(source))
                    return;

                using (StreamReader reader = new StreamReader(source, Encoding.UTF8))
                {
                    string line;
                    while ((line = reader.ReadLine()) != null && _records.Count < MaxRecords)
                    {
                        ScanRecord record = ScanRecord.FromLine(line);
                        if (record != null)
                            _records.Add(record);
                    }
                }
            }
            catch (IOException)
            {
                // The history is a convenience: start with what could be read
            }
            catch (UnauthorizedAccessException)
            {
            }
        }

        private bool Save()
        {
            string temporary = _path + ".new";

            try
            {
                using (StreamWriter writer = new StreamWriter(temporary, false, Encoding.UTF8))
                {
                    foreach (ScanRecord record in _records)
                        writer.WriteLine(record.ToLine());
                }

                if (File.Exists(_path))
                    File.Delete(_path);
                File.Move(temporary, _path);
                return true;
            }
            catch (IOException)
            {
                return false;
            }
            catch (UnauthorizedAccessException)
            {
                return false;
            }
        }
    }
}
