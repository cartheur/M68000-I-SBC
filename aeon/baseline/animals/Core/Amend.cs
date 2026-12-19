//
// This autonomous intelligent system software is the property of Cartheur Research B.V. Copyright 2008-2025, all rights reserved.
//

namespace Cartheur.Animals.Core
{
    /// <summary>
    /// Class responsible for amending the composite database and grammar repository.
    /// </summary>
    public static class Amend
    {
        /// <summary>
        /// The kind of amend operation to perform.
        /// </summary>
        public enum Operation
        {
            /// <summary>
            /// Add something to a field.
            /// </summary>
            Add,
            /// <summary>
            /// Delete the entry.
            /// </summary>
            Delete,
            /// <summary>
            /// Replace a field with a better entry.
            /// </summary>
            Replace
        }
        /// <summary>
        /// Amends the conversational database.
        /// </summary>
        /// <param name="incorrect">The incorrect entry.</param>
        /// <param name="alteration">The alteration to replace it.</param>
        /// <param name="operation">The operation to perform.</param>
        /// <returns></returns>
        public static bool AmendDatabase(string incorrect, string alteration, Operation operation)
        {
            
            return true;
        }
        /// <summary>
        /// Amends the grammar repository.
        /// </summary>
        /// <param name="incorrect">The incorrect entry.</param>
        /// <param name="alteration">The alteration to replace it.</param>
        /// <param name="operation">The operation to perform.</param>
        /// <returns></returns>
        public static bool AmendGrammar(string incorrect, string alteration, Operation operation)
        {

            return true;
        }
    }
}
