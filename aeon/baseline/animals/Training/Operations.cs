//
// This autonomous intelligent system software is the property of Cartheur Research B.V. Copyright 2008-2025, all rights reserved.
//
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Cartheur.Animals.Core;
using Cartheur.Animals.Utilities;
//using MathNet.Numerics.Distributions;

namespace Cartheur.Animals.Training
{
    /// <summary>
    /// The class containing the data operations.
    /// </summary>
    public class Operations
    {
        /// <summary>
        /// Gets or sets this aeon the operations apply to.
        /// </summary>
        protected Aeon ThisAeon { get; set; }
        protected LoaderPaths Configuration;
        /// <summary>
        /// Gets or sets the freqeuncy word dictionary.
        /// </summary>
        protected Dictionary<string, int> FreqeuncyWordDictionary { get; set; }
        /// <summary>
        /// Gets or sets the relationship list.
        /// </summary>
        protected List<string> RelationshipList { get; set; }
        /// <summary>
        /// Gets or sets the item means sentence.
        /// </summary>
        public TupleTwo<int, string> ItemMeansSentence { get; set; }
        /// <summary>
        /// Gets or sets the sentence weight single.
        /// </summary>
        public List<double> SentenceWeightSingle { get; set; }
        /// <summary>
        /// Gets or sets the sentence weight duo.
        /// </summary>
        public TupleTwo<double, int> SentenceWeightDuo { get; set; }
        /// <summary>
        /// Gets or sets the sentence weight triple.
        /// </summary>
        public TupleTwee<double, int, int> SentenceWeightTriple { get; set; }
        /// <summary>
        /// Gets or sets the sentence weight four.
        /// </summary>
        public TupleQuad<double, int, int, TupleTwo<int, string>> SentenceWeightFour { get; set; }
        /// <summary>
        /// Compiles the training set.
        /// </summary>
        /// <param name="file">The file.</param>
        public static void CompileTrainingSet(StringBuilder file)
        {
            
        }
        /// <summary>
        /// Stores the training set.
        /// </summary>
        /// <param name="thisAeon">The this aeon.</param>
        /// <returns></returns>
        public static bool StoreTrainingSet(Aeon thisAeon)
        {
            // Write to file for training set.
            var fileOutput = new StringBuilder();

            try
            {
                var streamWriter = new StreamWriter(Environment.CurrentDirectory + thisAeon.GlobalSettings.GrabSetting("learningdataset"), true);
                streamWriter.WriteLine(fileOutput);
                streamWriter.Close();
            }
            catch (Exception ex)
            {
                Logging.WriteLog(ex.Message, Logging.LogType.Error, Logging.LogCaller.Me);
                return false;
            }
            return true;
        }
        /// <summary>
        /// Creates the training data.
        /// </summary>
        public void CreateTrainingData(string characteristicEquation)
        {
            Configuration = new LoaderPaths("Debug");
            ThisAeon = new Aeon(characteristicEquation);
            ThisAeon.LoadSettings(Configuration.PathToSettings);
            FreqeuncyWordDictionary = new Dictionary<string, int>();
            ItemMeansSentence = new TupleTwo<int, string>();
            SentenceWeightSingle = new List<double>();
            SentenceWeightDuo = new TupleTwo<double, int>();
            SentenceWeightTriple = new TupleTwee<double, int, int>();
            SentenceWeightFour = new TupleQuad<double, int, int, TupleTwo<int, string>>();
            // Step 1: Create a dictionary object from the seed *.csv file.
            using (var seedReader = new StreamReader(Environment.CurrentDirectory + ThisAeon.GlobalSettings.GrabSetting("learningdatasetseed")))
            {
                while (!seedReader.EndOfStream)
                {
                    var line = seedReader.ReadLine();
                    var values = line.Split(',');
                    if (!FreqeuncyWordDictionary.ContainsKey(values[0]))
                    {
                        FreqeuncyWordDictionary.Add(values[0], Convert.ToInt32(values[1]));
                    }
                }
            }
            // Step 2: Read the relationship-type file into a list.
            var relationshipFile = File.ReadAllLines(Environment.CurrentDirectory + ThisAeon.GlobalSettings.GrabSetting("relationshipfile"));
            RelationshipList = new List<string>(relationshipFile).Distinct().ToList();
            // Step 3: Assigned a value to each sentence from the relationship list from a lookup in the dictionary.
            // a. Split the sentences and lookup each word from the dictionary.
            // b. Compute the mean value of each sentence value.
            // c. Store the value along with the word count of each sentence into a tuple.
            foreach (var sentence in RelationshipList)
            {
                var words = sentence.Split(' ');
                var itemMean = new List<int>();
                foreach (var s in words)
                {
                    if (FreqeuncyWordDictionary.ContainsKey(s))
                    {
                        var itemValue = FreqeuncyWordDictionary[s];
                        ItemMeansSentence.Add(itemValue, sentence);
                        itemMean.Add(itemValue);
                    }
                }
                var meanValueZipf = itemMean.Count > 0 ? itemMean.Average() : 0.0;
                SentenceWeightSingle.Add(meanValueZipf);
                SentenceWeightDuo.Add(meanValueZipf, words.Count());
                SentenceWeightTriple.Add(meanValueZipf, words.Count(), sentence.Length);
                SentenceWeightFour.Add(meanValueZipf, words.Count(), sentence.Length, ItemMeansSentence);
            }
            // Step 4: Congratulations, you now have the compiled training list with a tuple containing the index to prevent entropy and aid in training the algorithm as I think one needs the answer to be able to determine if it is functioning correctly. Not exactly sure of the object format as it is a little heavy now. Later.
            // Or how about persisting the dataobjects for use in the training data, which by the way would be the better option?!
        }
    }
}
