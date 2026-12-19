//
// This autonomous intelligent system software is the property of Cartheur Research B.V. Copyright 2008-2025, all rights reserved.
//
namespace Cartheur.Animals.Core
{
    /// <summary>
    /// Denotes what part of the input path a node represents. 
    /// </summary>
    /// <remarks>
    /// Used when pushing values represented by wildcards onto collections for the star, thatstar, emotion, and topicstar values.
    /// </remarks>
    public enum MatchState
    {
        /// <summary>
        /// The user input state.
        /// </summary>
        UserInput,
        /// <summary>
        /// The that state.
        /// </summary>
        That,
        /// <summary>
        /// The topic state.
        /// </summary>
        Topic,
        /// <summary>
        /// The emotion state.
        /// </summary>
        Emotion
    }
}
