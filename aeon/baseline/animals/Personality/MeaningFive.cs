//
// This autonomous intelligent system software is the property of Cartheur Research B.V. Copyright 2008-2025, all rights reserved.
//
using System.Collections.Generic;
using Cartheur.Animals.Core;

namespace Cartheur.Animals.Personality
{
    /// <summary>
    /// Advanced learning and behaviour class.
    /// </summary>
    public class MeaningFive
    {
        /// <summary>
        /// Gets or sets the thats.
        /// </summary>
        /// <remarks>Any learning should go through the 'learn' tag. Have removed AeonLearning.cs but kept the constructor logic here.</remarks>
        public List<string> Thats { get; set; }
        /// <summary>
        /// Initializes a new instance of the <see cref="MeaningFive"/> class.
        /// </summary>
        /// <param name="theMood">The mood.</param>
        public MeaningFive(Result theMood)
        {
            // What is below is very interesting to create higher areas from the <learn> tag processing including file-writing and the inclusion of Boagaphish, in terms of the numeric pattern of mood represented in the weights embedded in the eight emotional "centers".
            Thats = new List<string>();
            // Create a position index of all that has been said in the session. Can we hook the mood alterations here too?
            for (int n = 0; n <= theMood.ThisUser.AeonReplies.Count; n++)
            {
                // What's next?
                Thats.Add(theMood.ThisUser.GetThat(n));
            }
            // Send to Boagaphish for processing. NO! It is not numeric!
            // X-|
            //
        }
    }
}
