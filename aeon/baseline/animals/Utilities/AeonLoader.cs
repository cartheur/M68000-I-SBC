//
// This autonomous intelligent system software is the property of Cartheur Research B.V. Copyright 2008-2025, all rights reserved.
//
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using Cartheur.Animals.Core;
using Cartheur.Animals.Normalize;

namespace Cartheur.Animals.Utilities
{
    /// <summary>
    /// A class for loading *.aeon files from the file system into the program's architecture that forms an aeon brain.
    /// </summary>
    public class AeonLoader
    {
        private readonly Aeon _aeon;
        /// <summary>
        /// A dictionary object that looks after all the settings associated with this aeon.
        /// </summary>
        public SettingsDictionary GlobalSettings;
        /// <summary>
        /// A dictionary of first to third-person substitutions.
        /// </summary>
        public SettingsDictionary PersonSubstitutions;
        /// <summary>
        /// Generic substitutions that take place during the normalization process.
        /// </summary>
        public SettingsDictionary Substitutions;
        /// <summary>
        /// The default predicates to set up for a user.
        /// </summary>
        public SettingsDictionary DefaultPredicates;
        /// <summary>
        /// Initializes a new instance of the <see cref="AeonLoader"/> class.
        /// </summary>
        /// <param name="aeon">The presence whose brain is being processed.</param>
        public AeonLoader(Aeon aeon)
        {
            _aeon = aeon;
        }
        /// <summary>
        /// Instantiates the dictionary objects and collections associated with this class.
        /// </summary>
        private void Setup()
        {
            GlobalSettings = new SettingsDictionary();
            PersonSubstitutions = new SettingsDictionary();
            Substitutions = new SettingsDictionary();
            DefaultPredicates = new SettingsDictionary();
        }
        /// <summary>
        /// Loads the *.aeon from files found in the path.
        /// </summary>
        /// <param name="path">The path where the aeon code files are.</param>
        public void LoadAeon(string path)
        {
            if (Directory.Exists(path))
            {
                // Log the loading activity.
                Logging.WriteLog("Starting to process files found in the directory " + path, Logging.LogType.Information, Logging.LogCaller.AeonLoader);

                string[] fileEntries = Directory.GetFiles(path, "*.aeon");
                if (fileEntries.Length > 0)
                {
                    foreach (string filename in fileEntries)
                    {
                        LoadAeonCodeFile(filename);
                    }
                    Logging.WriteLog("Finished processing *.aeon files: " + Convert.ToString(_aeon.Size) + " categories processed", Logging.LogType.Information, Logging.LogCaller.AeonLoader);
                    Aeon.PersonalityLoaded = true;
                }
                else
                {
                    throw new FileNotFoundException("Could not find any data files in the specified directory (" + path + "). Make sure that these files end in a lowercase extension like *.aeon.");
                }
            }
            else
            {
                throw new FileNotFoundException("The directory specified as the path to the *.aeon files (" + path + ") cannot be found by the AeonLoader object. Please make sure the directory where the *.aeon files are to be found is the same as the directory specified in the settings file.");
            }
        }
        /// <summary>
        /// Given the name of a file in the aeon code path directory, attempts to load it into the program.
        /// </summary>
        /// <param name="filename">The name of the file to process.</param>
        public void LoadAeonCodeFile(string filename)
        {
            // Log the processing activities.
            Logging.WriteLog("Processing *.aeon file: " + filename, Logging.LogType.Information, Logging.LogCaller.AeonLoader);
            // Load the document.
            XmlDocument doc = new XmlDocument();
            doc.Load(filename);
            LoadAeonFromXml(doc, filename);
        }
        /// <summary>
        /// Given an xml document containing valid aeon code, attempts to load it into the brain.
        /// </summary>
        /// <param name="doc">The xml document containing the aeon-formatted code.</param>
        /// <param name="filename">Where the xml document originated.</param>
        public void LoadAeonFromXml(XmlDocument doc, string filename)
        {
            // Get a list of the nodes that are children of the <aeon> tag these nodes should only be either <topic> or <category> the <topic> nodes will contain more <category> nodes.
            if (doc.DocumentElement == null) return;
            XmlNodeList rootChildren = doc.DocumentElement.ChildNodes;
            // Process each of the child nodes.
            foreach (XmlNode currentNode in rootChildren)
            {
                switch (currentNode.Name)
                {
                    case "topic":
                        ProcessTopic(currentNode, filename);
                        break;
                    case "category":
                        ProcessCategory(currentNode, filename);
                        break;
                }
            }
        }
        /// <summary>
        /// Given a name will try to find a node named "name" in the childnodes or return null.
        /// </summary>
        /// <param name="name">The name of the node.</param>
        /// <param name="node">The node whose children need searching.</param>
        /// <returns>The node (or null).</returns>
        private static XmlNode FindNode(string name, XmlNode node)
        {
            foreach (XmlNode child in node.ChildNodes)
            {
                if (child.Name == name)
                {
                    return child;
                }
            }
            return null;
        }
        /// <summary>
        /// Given a "topic" node, processes all the categories for the topic and adds them to the brain.
        /// </summary>
        /// <param name="node">The "topic" node.</param>
        /// <param name="filename">The file from which this node is taken.</param>
        private void ProcessTopic(XmlNode node, string filename)
        {
            // Find the name of the topic or set to default "*".
            string topicName = "*";
            if (node.Attributes != null && (node.Attributes.Count == 1) & (node.Attributes[0].Name == "name"))
            {
                topicName = node.Attributes["name"].Value;
            }
            // Process all the category nodes.
            foreach (XmlNode thisNode in node.ChildNodes)
            {
                if (thisNode.Name == "category")
                {
                    ProcessCategory(thisNode, topicName, filename);
                }
            }
        }
        /// <summary>
        /// Adds a category to the program's structure using the default topic ("*").
        /// </summary>
        /// <param name="node">The xml node containing the category.</param>
        /// <param name="filename">The file from which this category was taken.</param>
        private void ProcessCategory(XmlNode node, string filename)
        {
            ProcessCategory(node, "*", filename);
        }
        /// <summary>
        /// Adds a category to the program's structure using the given topic.
        /// </summary>
        /// <param name="node">The xml node containing the category.</param>
        /// <param name="topicName">The topic to be used.</param>
        /// <param name="filename">The file from which this category was taken.</param>
        private void ProcessCategory(XmlNode node, string topicName, string filename)
        {
            // Reference and check the required nodes.
            XmlNode pattern = FindNode("pattern", node);
            XmlNode template = FindNode("template", node);

            if (Equals(null, pattern))
            {
                throw new XmlException("Missing pattern tag in a node found in " + filename);
            }
            if (Equals(null, template))
            {
                throw new XmlException("Missing template tag in the node with pattern: " + pattern.InnerText + " found in " + filename);
            }
            // Generate the path based on its category.
            string categoryTrajectory = GenerateTrajectory(node, topicName, false);
            // Add the processed aeon code to the aeon structure.
            if (categoryTrajectory.Length > 0)
            {
                try
                {
                    _aeon.ThisNode.AddCategory(categoryTrajectory, template.OuterXml, filename);
                    // Keep count of the number of categories that have been processed.
                    _aeon.Size++;
                }
                catch
                {
                    Logging.WriteLog("Failed to load a new category into the brain where the path = " + categoryTrajectory + " and template = " + template.OuterXml + " produced by a category in the file:" + filename, Logging.LogType.Error, Logging.LogCaller.AeonLoader);
                }
            }
            else
            {
                Logging.WriteLog("Attempted to load a new category with an empty pattern where the path = " + categoryTrajectory + " and template = " + template.OuterXml + " produced by a category in the file: " + filename, Logging.LogType.Warning, Logging.LogCaller.AeonLoader);
            }
        }
        /// <summary>
        /// Generates a path from a category xml node and topic name.
        /// </summary>
        /// <param name="node">The category xml node.</param>
        /// <param name="topicName">The topic.</param>
        /// <param name="isUserInput">Marks the path to be created as originating from user input - so normalize out the * and _ wildcards used by *.aeon.</param>
        /// <returns>The appropriately processed path.</returns>
        public string GenerateTrajectory(XmlNode node, string topicName, bool isUserInput)
        {
            // Get the required nodes.
            XmlNode pattern = FindNode("pattern", node);
            XmlNode that = FindNode("that", node);
            string thatText = "*";
            string patternText = Equals(null, pattern) ? string.Empty : pattern.InnerText;

            if (!Equals(null, that))
            {
                thatText = that.InnerText;
            }

            return GenerateTrajectory(patternText, thatText, topicName, isUserInput);
        }
        /// <summary>
        /// Generates a path from the passed arguments.
        /// </summary>
        /// <param name="pattern">The pattern.</param>
        /// <param name="that">The that.</param>
        /// <param name="topicName">The topic.</param>
        /// <param name="isUserInput">Marks the path to be created as originating from user input - so normalize out the * and _ wildcards used by the aeon code.</param>
        /// <returns>The appropriately processed path.</returns>
        public string GenerateTrajectory(string pattern, string that, string topicName, bool isUserInput)
        {
            // To hold the normalized path entered.
            StringBuilder normalizedTrajectory = new StringBuilder();
            string normalizedPattern;
            string normalizedThat;
            string normalizedTopic;

            if ((_aeon.TrustCodeFiles) & (!isUserInput))
            {
                normalizedPattern = pattern.Trim();
                normalizedThat = that.Trim();
                normalizedTopic = topicName.Trim();
            }
            else
            {
                normalizedPattern = Normalize(pattern, isUserInput).Trim();
                normalizedThat = Normalize(that, isUserInput).Trim();
                normalizedTopic = Normalize(topicName, isUserInput).Trim();
            }
            // Check sizes.
            if (normalizedPattern.Length > 0)
            {
                if (normalizedThat.Length == 0)
                {
                    normalizedThat = "*";
                }
                if (normalizedTopic.Length == 0)
                {
                    normalizedTopic = "*";
                }
                // This check is in place to avoid overly large "that" elements having to be processed. 
                if (normalizedThat.Length > _aeon.MaxThatSize)
                {
                    normalizedThat = "*";
                }
                // Build the path.
                normalizedTrajectory.Append(normalizedPattern);
                normalizedTrajectory.Append(" <that> ");
                normalizedTrajectory.Append(normalizedThat);
                normalizedTrajectory.Append(" <topic> ");
                normalizedTrajectory.Append(normalizedTopic);

                return normalizedTrajectory.ToString();
            }
            return string.Empty;
        }
        /// <summary>
        /// Generates a path from the passed arguments.
        /// </summary>
        /// <param name="pattern">The pattern.</param>
        /// <param name="that">The that.</param>
        /// <param name="topicName">The topic.</param>
        /// <param name="emotion">The emotion of aeon.</param>
        /// <param name="isUserInput">Marks the path to be created as originating from user input - so normalize out the * and _ wildcards used by the aeon code.</param>
        /// <returns>The appropriately processed path.</returns>
        public string GenerateTrajectory(string pattern, string that, string topicName, string emotion, bool isUserInput)
        {
            // To hold the normalized path entered.
            StringBuilder normalizedTrajectory = new StringBuilder();
            string normalizedPattern;
            string normalizedThat;
            string normalizedTopic;
            string normalizedEmotion;

            if ((_aeon.TrustCodeFiles) & (!isUserInput))
            {
                normalizedPattern = pattern.Trim();
                normalizedThat = that.Trim();
                normalizedTopic = topicName.Trim();
                normalizedEmotion = emotion.Trim();
            }
            else
            {
                normalizedPattern = Normalize(pattern, isUserInput).Trim();
                normalizedThat = Normalize(that, isUserInput).Trim();
                normalizedTopic = Normalize(topicName, isUserInput).Trim();
                normalizedEmotion = Normalize(emotion, isUserInput).Trim();
            }
            // Check sizes.
            if (normalizedPattern.Length > 0)
            {
                if (normalizedThat.Length == 0)
                {
                    normalizedThat = "*";
                }
                if (normalizedTopic.Length == 0)
                {
                    normalizedTopic = "*";
                }
                if (normalizedEmotion.Length == 0)
                {
                    normalizedEmotion = "*";
                }
                // This check is in place to avoid overly large "that" elements having to be processed. 
                if (normalizedThat.Length > _aeon.MaxThatSize)
                {
                    normalizedThat = "*";
                }
                // Build the path.
                normalizedTrajectory.Append(normalizedPattern);
                normalizedTrajectory.Append(" <that> ");
                normalizedTrajectory.Append(normalizedThat);
                normalizedTrajectory.Append(" <topic> ");
                normalizedTrajectory.Append(normalizedTopic);
                normalizedTrajectory.Append(" <emotion> ");
                normalizedTrajectory.Append(normalizedEmotion);

                return normalizedTrajectory.ToString();
            }
            return string.Empty;
        }
        /// <summary>
        /// Will match all the illegal characters that might be input by the user.
        /// </summary>
        public Regex Strippers
        {
            get
            {
                return new Regex(GlobalSettings.GrabSetting("stripperregex"), RegexOptions.IgnorePatternWhitespace);
            }
        }
        /// <summary>
        /// The splitters object.
        /// </summary>
        public List<string> Splitters = new List<string>();
        /// <summary>
        /// The email address to correspond with.
        /// </summary>
        public string AdminEmail
        {
            get
            {
                return GlobalSettings.GrabSetting("adminemail");
            }
            set
            {
                if (value.Length > 0)
                {
                    // Check that the email adress is in a valid format.
                    const string patternStrict = @"^(([^<>()[\]\\.,;:\s@\""]+"
                                                 + @"(\.[^<>()[\]\\.,;:\s@\""]+)*)|(\"".+\""))@"
                                                 + @"((\[[0-9]{1,3}\.[0-9]{1,3}\.[0-9]{1,3}"
                                                 + @"\.[0-9]{1,3}\])|(([a-zA-Z\-0-9]+\.)+"
                                                 + @"[a-zA-Z]{2,}))$";
                    Regex reStrict = new Regex(patternStrict);

                    if (reStrict.IsMatch(value))
                    {
                        // Update settings.
                        GlobalSettings.AddSetting("adminemail", value);
                    }
                    else
                    {
                        throw (new Exception("The AdminEmail is not a valid email address"));
                    }
                }
                else
                {
                    GlobalSettings.AddSetting("adminemail", "");
                }
            }
        }
        /// <summary>
        /// Loads settings and configuration info from various xml files referenced in the settings file passed in the args. Also generates some default values if such values have not been set by the settings file.
        /// </summary>
        /// <param name="configurationPath">Path to the xml configuration file.</param>
        public void LoadSettings(string configurationPath)
        {
            GlobalSettings.LoadSettings(configurationPath);

            // Checks for some critical default settings.
            if (!GlobalSettings.ContainsSettingCalled("version"))
            {
                GlobalSettings.AddSetting("version", Environment.Version.ToString());
            }
            if (!GlobalSettings.ContainsSettingCalled("name"))
            {
                GlobalSettings.AddSetting("name", "aeon");
            }
            if (!GlobalSettings.ContainsSettingCalled("botmaster"))
            {
                GlobalSettings.AddSetting("botmaster", "Unknown");
            }
            if (!GlobalSettings.ContainsSettingCalled("master"))
            {
                GlobalSettings.AddSetting("botmaster", "Unknown");
            }
            if (!GlobalSettings.ContainsSettingCalled("author"))
            {
                GlobalSettings.AddSetting("author", "malfactor");
            }
            if (!GlobalSettings.ContainsSettingCalled("location"))
            {
                GlobalSettings.AddSetting("location", "Unknown");
            }
            if (!GlobalSettings.ContainsSettingCalled("gender"))
            {
                GlobalSettings.AddSetting("gender", "-1");
            }
            if (!GlobalSettings.ContainsSettingCalled("birthday"))
            {
                GlobalSettings.AddSetting("birthday", "2015/09/09");
            }
            if (!GlobalSettings.ContainsSettingCalled("birthplace"))
            {
                GlobalSettings.AddSetting("birthplace", "somewhere");
            }
            if (!GlobalSettings.ContainsSettingCalled("website"))
            {
                GlobalSettings.AddSetting("website", "https://emotional.toys");
            }
            if (GlobalSettings.ContainsSettingCalled("adminemail"))
            {
                string emailToCheck = GlobalSettings.GrabSetting("adminemail");
                AdminEmail = emailToCheck;
            }
            else
            {
                GlobalSettings.AddSetting("adminemail", "");
            }
            if (!GlobalSettings.ContainsSettingCalled("islogging"))
            {
                GlobalSettings.AddSetting("islogging", "true");
            }
            if (!GlobalSettings.ContainsSettingCalled("willcallhome"))
            {
                GlobalSettings.AddSetting("willcallhome", "False");
            }
            if (!GlobalSettings.ContainsSettingCalled("timeout"))
            {
                GlobalSettings.AddSetting("timeout", "2000");
            }
            if (!GlobalSettings.ContainsSettingCalled("timeoutmessage"))
            {
                GlobalSettings.AddSetting("timeoutmessage", "The request has timed out.");
            }
            if (!GlobalSettings.ContainsSettingCalled("culture"))
            {
                GlobalSettings.AddSetting("culture", "en-UK");
            }
            if (!GlobalSettings.ContainsSettingCalled("splittersfile"))
            {
                GlobalSettings.AddSetting("splittersfile", "Splitters.xml");
            }
            if (!GlobalSettings.ContainsSettingCalled("personsubstitutionsfile"))
            {
                GlobalSettings.AddSetting("personsubstitutionsfile", "PersonSubstitutions.xml");
            }
            if (!GlobalSettings.ContainsSettingCalled("defaultpredicates"))
            {
                GlobalSettings.AddSetting("defaultpredicates", "DefaultPredicates.xml");
            }
            if (!GlobalSettings.ContainsSettingCalled("substitutionsfile"))
            {
                GlobalSettings.AddSetting("substitutionsfile", "Substitutions.xml");
            }
            if (!GlobalSettings.ContainsSettingCalled("configdirectory"))
            {
                GlobalSettings.AddSetting("configdirectory", "config");
            }
            if (!GlobalSettings.ContainsSettingCalled("logdirectory"))
            {
                GlobalSettings.AddSetting("logdirectory", "logs");
            }
            if (!GlobalSettings.ContainsSettingCalled("maxlogbuffersize"))
            {
                GlobalSettings.AddSetting("maxlogbuffersize", "64");
            }
            if (!GlobalSettings.ContainsSettingCalled("notacceptinguserinputmessage"))
            {
                GlobalSettings.AddSetting("notacceptinguserinputmessage", "Aeon is not accepting user input.");
            }
            if (!GlobalSettings.ContainsSettingCalled("stripperregex"))
            {
                GlobalSettings.AddSetting("stripperregex", "[^0-9a-zA-Z]");
            }
            if (!GlobalSettings.ContainsSettingCalled("password"))
            {
                GlobalSettings.AddSetting("password", "XhUkIjUnYvTqIjUj");
            }
        }
        /// <summary>
        /// Updates a settings entry.
        /// </summary>
        /// <param name="key">The key.</param>
        /// <param name="value">The value.</param>
        public void UpdateSetting(string key, string value)
        {
            GlobalSettings.UpdateSetting(key, value);
        }
        /// <summary>
        /// Adds an entry to settings.
        /// </summary>
        /// <param name="key">The key.</param>
        /// <param name="value">The value.</param>
        public void AddSetting(string key, string value)
        {
            GlobalSettings.AddSetting(key, value);
        }
        /// <summary>
        /// Loads splitters for this aeon from the supplied config file (or sets up some appropriate defaults).
        /// </summary>
        /// <param name="splittersPath">Path to the splitters configuration file.</param>
        public void LoadSplitters(string splittersPath)
        {
            FileInfo splittersFile = new FileInfo(splittersPath);
            if (splittersFile.Exists)
            {
                XmlDocument splittersXmlDoc = new XmlDocument();
                splittersXmlDoc.Load(splittersPath);
                // The XML should have an XML declaration like this:
                // <?xml version="1.0" encoding="utf-8" ?> 
                // followed by a <root> tag with children of the form:
                // <item value="value"/>
                if (splittersXmlDoc.ChildNodes.Count == 2)
                {
                    if (splittersXmlDoc.LastChild.HasChildNodes)
                    {
                        foreach (XmlNode myNode in splittersXmlDoc.LastChild.ChildNodes)
                        {
                            if (myNode.Attributes != null && (myNode.Name == "item") & (myNode.Attributes.Count == 1))
                            {
                                string value = myNode.Attributes["value"].Value;
                                Splitters.Add(value);
                            }
                        }
                    }
                }
            }
            if (Splitters.Count == 0)
            {
                // We don't have any splitters, so lets make do with the following.
                Splitters.Add(".");
                Splitters.Add("!");
                Splitters.Add("?");
                Splitters.Add(";");
            }
        }

        #region Utilities
        /// <summary>
        /// Given an input, provide a normalized output.
        /// </summary>
        /// <param name="input">The string to be normalized.</param>
        /// <param name="isUserInput">True if the string being normalized is part of the user input path - flags that we need to normalize out * and _ chars.</param>
        /// <returns>The normalized string.</returns>
        public string Normalize(string input, bool isUserInput)
        {
            StringBuilder result = new StringBuilder();
            // Objects for normalization of the input.
            ApplySubstitutions substitutor = new ApplySubstitutions(_aeon);
            StripIllegalCharacters stripper = new StripIllegalCharacters(_aeon);
            string substitutedInput = substitutor.Transform(input);
            // Split the pattern into its component words.
            string[] substitutedWords = substitutedInput.Split(" \r\n\t".ToCharArray());
            // Normalize all words unless wildcards "*" and "_".
            foreach (string word in substitutedWords)
            {
                string normalizedWord;
                if (isUserInput)
                {
                    normalizedWord = stripper.Transform(word);
                }
                else
                {
                    if ((word == "*") || (word == "_"))
                    {
                        normalizedWord = word;
                    }
                    else
                    {
                        normalizedWord = stripper.Transform(word);
                    }
                }
                result.Append(normalizedWord.Trim() + " ");
            }

            return result.ToString().Replace("  "," "); // Make sure the whitespace is neat.
        }
        /// <summary>
        /// Does the file decrypt.
        /// </summary>
        /// <param name="path">The path where the file should be stored.</param>
        public void DoFileDecrypt(string path)
        {
            try
            {
                Cryptography.Key = _aeon.DefaultPredicates.GrabSetting("password");
                if (Directory.Exists(path))
                {
                    Logging.WriteLog("Starting to process encrypted aeon files found in the directory " + path,
                        Logging.LogType.Information, Logging.LogCaller.AeonLoader);

                    string[] fileEntries = Directory.GetFiles(path, "*.aeon");
                    if (fileEntries.Length > 0)
                    {
                        foreach (string filename in fileEntries)
                        {
                            filename.DecryptFile(path + @"output.aeon", Cryptography.Key);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logging.WriteLog(ex.Message, Logging.LogType.Error, Logging.LogCaller.AeonLoader);
            }
        }
        #endregion
    }
}
