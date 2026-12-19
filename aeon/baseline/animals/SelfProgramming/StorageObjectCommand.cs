//
// This autonomous intelligent system software is the property of Cartheur Research B.V. Copyright 2008-2025, all rights reserved.
//
using Cartheur.Animals.Utilities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Xml;

namespace Cartheur.Animals.SelfProgramming
{
    /// <summary>
    /// The xml command storage object.
    /// </summary>
    public class StorageObjectCommand
    {
        public StorageObjectCommand()
        {
            StorageObject.Category = new List<XmlNode>();
            StorageObject.Template = new List<XmlElement>();
        }
        static string PathForFileData = Environment.CurrentDirectory + @"\personality\default";
        XmlDocument Document;
        public string AeonType { get; set; }
        public double AeonVersion { get; set; }
        private static readonly DataSet ReadonlyDataSet = new DataSet();
        private static DataView _dataView = new DataView();
        private static string _filepath;
        static string _filename;
        /// <summary>
        /// The file to be retrieved from the database.
        /// </summary>
        /// <param name="fileName">the filename to retrieve.</param>
        /// <returns>The file as object.</returns>
        public string ParseIdealogue(string fileName)
        {
            StorageObject.XmsFileName = fileName;
            if (PathForFileData == null)
                return "There is no path listed for the candle data.";
            Document = new XmlDocument();
            try
            {
                Document.Load(PathForFileData + @"\" + fileName);
            }
            catch (Exception ex)
            {
                Logging.WriteLog(ex.Message, Logging.LogType.Error, Logging.LogCaller.Learn);
                return "No local files could be found.";
            }

            // Load from aeon file and collect file attributes.
            const string basePath = "aeon/category";
            if (XPathValue("aeon/@source") != "cartheur")
            {
                if (StorageObject.FeaureRestriction)
                    return "Not a genuine feature file.";
            }
            AeonType = XPathValue("aeon/@type");
            double aeonVersion;
            double.TryParse(XPathValue("aeon/@version"), out aeonVersion);
            AeonVersion = aeonVersion;
            // Collect the categories into a list.
            for (var i = 0; i < Document.SelectNodes("aeon/category").Count; i++)
            {
                StorageObject.Category.Add(Document.DocumentElement.ChildNodes[i]);
                //Database.Pattern = Document.DocumentElement.LastChild;
            }
            foreach (var category in StorageObject.Category)
            {
                var pattern = category.SelectNodes("aeon/category/pattern");
            }
            //int count = Document.Descendants("ID").Count();
            // Count the number of categories.
            //var totalItems = Document.SelectNodes("aeon/category").Count;

            //var hold = 0;

            //Rates.HistoricalRates.NumberOfCandles = numberOfCandles;
            //Rates.HistoricalRates.CandleFormat = XPathValue("RatesData/@CandleFormat");
            //int dailyAlignment;
            //int.TryParse(XPathValue("RatesData/@DailyAlignment"), out dailyAlignment);
            //Rates.HistoricalRates.DailyAlignment = dailyAlignment;
            //Rates.HistoricalRates.Granularity = XPathValue("RatesData/@Granularity");
            //Rates.HistoricalRates.MarketTimeData = new double[numberOfCandles];
            //Rates.HistoricalRates.OpenData = new double[numberOfCandles];
            //Rates.HistoricalRates.LowData = new double[numberOfCandles];
            //Rates.HistoricalRates.HighData = new double[numberOfCandles];
            //Rates.HistoricalRates.CloseData = new double[numberOfCandles];
            //Rates.HistoricalRates.VolumeData = new int[numberOfCandles];

            //for (var l = 0; l < numberOfCandles; l++)
            //{
            //    double.TryParse(
            //        XPathValue(basePath + "[@Index='" + l.ToString() + "']/@MarketTime"),
            //        out Rates.HistoricalRates.MarketTimeData[l]);
            //    double.TryParse(
            //        XPathValue(basePath + "[@Index='" + l.ToString() + "']/@Open"),
            //        out Rates.HistoricalRates.OpenData[l]);
            //    double.TryParse(
            //        XPathValue(basePath + "[@Index='" + l.ToString(CultureInfo.InvariantCulture) + "']/@Low"),
            //        out Rates.HistoricalRates.LowData[l]);
            //    double.TryParse(
            //        XPathValue(basePath + "[@Index='" + l.ToString(CultureInfo.InvariantCulture) + "']/@High"),
            //        out Rates.HistoricalRates.HighData[l]);
            //    double.TryParse(
            //        XPathValue(basePath + "[@Index='" + l.ToString(CultureInfo.InvariantCulture) + "']/@Close"),
            //        out Rates.HistoricalRates.CloseData[l]);
            //    int.TryParse(
            //        XPathValue(basePath + "[@Index='" + l.ToString(CultureInfo.InvariantCulture) + "']/@Volume"),
            //        out Rates.HistoricalRates.VolumeData[l]);
            //}
            //Rates.HistoricalRates.RatesLoaded = true;
            //// Release.
            //_document = null;
            //// Record performance for the operation.
            //LocalDataLoaded = true;
            ////Duration = DateTime.Now - StartedOn;
            ////TrajectoryProcessingTime = Duration.Seconds + @"." + Duration.Milliseconds;
            return "succeeded";
        }
        private string XPathValue(string xPath)
        {
            var node = Document.SelectSingleNode(xPath);
            if (node == null)
                Logging.WriteLog(@"Cannot find the specified node. (XPathValue)", Logging.LogType.Error, Logging.LogCaller.Learn);
            return node != null ? node.InnerText : "";
        }
        /// <summary>
        /// Saves the specified file at the path.
        /// </summary>
        /// <param name="filepath">The filepath.</param>
        /// <param name="fileType">Type of the file.</param>
        public static void Save(string filepath, StorageObjectType fileType)
        {
            switch (fileType)
            {
                case StorageObjectType.Category:
                    _filename = @"\Category.xml";
                    break;
                case StorageObjectType.Command:
                    _filename = @"\Command.xml";
                    break;
            }
            _filepath = filepath + _filename;
            ReadonlyDataSet.WriteXml(filepath, XmlWriteMode.WriteSchema);
        }
        /// <summary>
        /// Inserts the specified category identifier.
        /// </summary>
        /// <param name="categoryID">The category identifier.</param>
        /// <param name="categoryName">Name of the category.</param>
        /// <param name="fileType">Type of the file.</param>
        public static void Insert(string categoryID, string categoryName, StorageObjectType fileType)
        {
            DataRow dataRow = _dataView.Table.NewRow();
            dataRow[0] = categoryID;
            dataRow[1] = categoryName;
            _dataView.Table.Rows.Add(dataRow);
            Save(_filepath, fileType);
        }
        /// <summary>
        /// Updates the specified category identifier.
        /// </summary>
        /// <param name="categoryID">The category identifier.</param>
        /// <param name="categoryName">Name of the category.</param>
        /// <param name="fileType">Type of the file.</param>
        public static void Update(string categoryID, string categoryName, StorageObjectType fileType)
        {
            DataRow dataRow = Select(categoryID);
            dataRow[1] = categoryName;
            Save(_filepath, fileType);
        }
        /// <summary>
        /// Deletes the specified category identifier.
        /// </summary>
        /// <param name="categoryID">The category identifier.</param>
        /// <param name="fileType">Type of the file.</param>
        public static void Delete(string categoryID, StorageObjectType fileType)
        {
            _dataView.RowFilter = "commandID='" + categoryID + "'";
            _dataView.Sort = "commandID";
            _dataView.Delete(0);
            _dataView.RowFilter = "";
            Save(_filepath, fileType);
        }
        /// <summary>
        /// Selects the specified category identifier.
        /// </summary>
        /// <param name="categoryID">The category identifier.</param>
        /// <returns></returns>
        public static DataRow Select(string categoryID)
        {
            _dataView.RowFilter = "commandID='" + categoryID + "'";
            _dataView.Sort = "commandID";
            DataRow result = null;
            if (_dataView.Count > 0)
            {
                result = _dataView[0].Row;
            }
            _dataView.RowFilter = "";
            return result;
        }
        /// <summary>
        /// Selects all data views.
        /// </summary>
        /// <param name="filepath">The filepath.</param>
        /// <param name="fileType">Type of the file.</param>
        /// <returns></returns>
        public static DataView SelectAll(string filepath, StorageObjectType fileType)
        {
            switch (fileType)
            {
                case StorageObjectType.Category:
                    _filename = @"\Category.xml";
                    break;
                case StorageObjectType.Command:
                    _filename = @"\Command.xml";
                    break;
            }
            _filepath = filepath + _filename;
            ReadonlyDataSet.Clear();
            try
            {
                ReadonlyDataSet.ReadXml(_filepath, XmlReadMode.ReadSchema);
            }
            catch (Exception ex)
            {
                Logging.WriteLog(ex.Message, Logging.LogType.Error, Logging.LogCaller.Xms);
            }
            _dataView = ReadonlyDataSet.Tables[0].DefaultView;
            return _dataView;
        }
    }
}
