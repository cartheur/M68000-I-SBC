//
// This autonomous intelligent system software is the property of Cartheur Research B.V. Copyright 2008-2025, all rights reserved.
//
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Xml.Linq;
using Cartheur.Animals.Utilities;

namespace Cartheur.Animals.Core
{
    /// <summary>
    /// The class containing the extensions for the application.
    /// </summary>
    public static class Extensions
    {
        /// <summary>
        /// Determines if the specified value has occurred previously.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="lastValue">The previous value.</param>
        /// <returns></returns>
        public static bool HasAppearedBefore(this string value, string lastValue)
        {
            return value.Contains(lastValue);
        }
        /// <summary>
        /// Determines if the specified value has occurred previously.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="lastValue">The previous value.</param>
        /// <returns></returns>
        public static bool HasAppearedBefore(this int value, int lastValue)
        {
            return value.Equals(lastValue);
        }
        /// <summary>
        /// Determines whether the specified value is between a minimum-maximum range (inclusive).
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="minimum">The minimum.</param>
        /// <param name="maximum">The maximum.</param>
        /// <returns>If the value is between a minimum and maximum threshold.</returns>
        public static bool IsBetween(this int value, int minimum, int maximum)
        {
            return value >= minimum && value <= maximum;
        }
        /// <summary>
        /// Returns the properties of the given object as XElements. Properties with null values are still returned, but as empty elements. Underscores in property names are replaces with hyphens.
        /// </summary>
        public static IEnumerable<XElement> AsXElements(this object source)
        {
            foreach (PropertyInfo prop in source.GetType().GetProperties())
            {
                object value = prop.GetValue(source, null);
                yield return new XElement(prop.Name.Replace("_", "-"), value);
            }
        }
        /// <summary>
        /// Returns the properties of the given object as XElements.Properties with null values are returned as empty attributes. Underscores in property names are replaces with hyphens.
        /// </summary>
        public static IEnumerable<XAttribute> AsXAttributes(this object source)
        {
            foreach (PropertyInfo prop in source.GetType().GetProperties())
            {
                object value = prop.GetValue(source, null);
                yield return new XAttribute(prop.Name.Replace("_", "-"), value ?? "");
            }
        }
        /// <summary>
        /// Encrypts the file.
        /// </summary>
        /// <param name="inputFile">The input file.</param>
        /// <param name="outputFile">The output file.</param>
        /// <param name="password">The password for encryption.</param>
        /// <returns>True if encryption is successful.</returns>
        public static bool EncryptFile(this string inputFile, string outputFile, string password)
        {
            try
            {
                Cryptography.EncryptFile(inputFile, outputFile, Base64Tool.Encode(password));
                return true;
            }
            catch (Exception ex)
            {
                Logging.WriteLog(ex.Message, Logging.LogType.Information, Logging.LogCaller.Cryptography);
                return false;
            }
            

        }
        /// <summary>
        /// Decrypts the file.
        /// </summary>
        /// <param name="inputFile">The input file.</param>
        /// <param name="outputFile">The output file.</param>
        /// <param name="password">The password for decryption.</param>
        /// <returns>True if decryption is successful.</returns>
        public static bool DecryptFile(this string inputFile, string outputFile, string password)
        {
            try
            {
                Cryptography.DecryptFile(inputFile, outputFile, Base64Tool.Decode(password));
                return true;
            }
            catch (Exception ex)
            {
                Logging.WriteLog(ex.Message, Logging.LogType.Information, Logging.LogCaller.Cryptography);
                return false;
            }
        }

    }
}
