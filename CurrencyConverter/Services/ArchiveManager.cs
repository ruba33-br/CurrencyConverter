
using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using CurrencyConverter.Models;

namespace CurrencyConverter.Services
{
    public class ArchiveManager
    {
        private JsonDataService jsonService =
            new JsonDataService();

        private ExchangeRateArchive archive =
            new ExchangeRateArchive();

        public ExchangeRateArchive LoadAllFiles()
        {
            string dataFolder =
                Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    "Data");

            List<string> filePaths = new List<string>();

            for (int day = 1; day <= 5; day++)
            {
                string fileName =
                    "rates-2026-12-" + day.ToString("00") + ".json";

                string filePath =
                    Path.Combine(dataFolder, fileName);

                filePaths.Add(filePath);
            }

            jsonService.LoadFilesIntoArchive(
                filePaths,
                archive);

            return archive;
        }

        public ExchangeRateArchive GetArchive()
        {
            return archive;
        }
    }
}
