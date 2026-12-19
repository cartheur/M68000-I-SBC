//
// This autonomous intelligent system software is the property of Cartheur Research B.V. Copyright 2008-2025, all rights reserved.
//
using System.Collections.Generic;
using System.Xml;

namespace Cartheur.Animals.SelfProgramming
{
    public static class StorageObject
    {
        public static bool FeaureRestriction { get; set; }
        public static string XmsFileName { get; set; }
        public static List<XmlNode> Category { get; set; }
        public static XmlNode Pattern { get; set; }
        public static List<XmlElement> Template { get; set; }
        public static XmlElement Srai { get; set; }
        public static XmlElement Learn { get; set; }
    }
}
