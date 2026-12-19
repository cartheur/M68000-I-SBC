//
// This autonomous intelligent system software is the property of Cartheur Research B.V. Copyright 2008-2025, all rights reserved.
//
using System.Text;
using Cartheur.Animals.Utilities;
using System.Collections.Generic;
using System;

namespace Cartheur.Animals.Core
{
    /// <summary>
    /// Encapsulates information about the result of a request to the mind.
    /// </summary>
    public class Result
    {
        /// <summary>
        /// The user's aeon that is providing the answer.
        /// </summary>
        public Aeon ThisAeon;
        /// <summary>
        /// The user for whom this is a result.
        /// </summary>
        public User ThisUser;
        /// <summary>
        /// The request from the user which contains user input.
        /// </summary>
        public Request UserRequest;
        /// <summary>
        /// The normalized sentence(s) (paths) fed into the brain.
        /// </summary>
        public List<string> NormalizedTrajectories = new List<string>();
        /// <summary>
        /// Gets or sets the equation trajectory.
        /// </summary>
        /// <value>
        /// The equation trajectory.
        /// </value>
        public string EquationTrajectory { get; set; }
        /// <summary>
        /// The amount of time the request took to process.
        /// </summary>
        public TimeSpan Duration;
        /// <summary>
        /// The last message time.
        /// </summary>
        public DateTime LastMessageTime;
        /// <summary>
        /// The result from the presence including logging and checking.
        /// </summary>
        public string Output
        {
            get
            {
                if (OutputSentences.Count > 0)
                {
                    return RawOutput;
                }
                if (UserRequest.HasTimedOut)
                {
                    return ThisAeon.TimeOutMessage;
                }
                StringBuilder trajectories = new StringBuilder();
                foreach (string pattern in NormalizedTrajectories)
                {
                    trajectories.Append(pattern + "\r\n");
                }
                LastMessageTime = DateTime.Now;
                ThisAeon.ErrorState = true;
                Logging.WriteLog("Program error. Output is completely empty, which indicates there is no path for the query. You said: \"" + UserRequest.RawInput + "\". The path is: " + trajectories, Logging.LogType.Warning, Logging.LogCaller.Result);

                return string.Empty;
            }
        }
        /// <summary>
        /// Returns the raw sentences. This method is depreciated.
        /// </summary>
        public string RawOutput
        {
            get
            {
                StringBuilder result = new StringBuilder();
                foreach (string sentence in OutputSentences)
                {
                    string sentenceForOutput = sentence.Trim();
                    if (!CheckEndsAsSentence(sentenceForOutput))
                    {
                        sentenceForOutput += ".";
                    }
                    result.Append(sentenceForOutput + " ");
                    LastMessageTime = DateTime.Now;
                }
                return result.ToString();
            }
        }
        /// <summary>
        /// The SubQuery objects processed by the brain which contain the templates that are to be converted into the collection of Sentences.
        /// </summary>
        public List<SubQuery> SubQueries = new List<SubQuery>();
        /// <summary>
        /// The individual sentences produced by the brain that form the complete response.
        /// </summary>
        public List<string> OutputSentences = new List<string>();
        /// <summary>
        /// The individual sentences that constitute the raw input from the user.
        /// </summary>
        public List<string> InputSentences = new List<string>();
        /// <summary>
        /// Initializes a new instance of the <see cref="Result"/> class.
        /// </summary>
        /// <param name="thisUser">The user for whom this is a result.</param>
        /// <param name="aeon">The brain providing the result.</param>
        /// <param name="userRequest">The request that originated this result.</param>
        /// <param name="trajectoryEquation">The characteristic equation for the trajectory.</param>
        public Result(User thisUser, Aeon aeon, Request userRequest, string trajectoryEquation)
        {
            ThisUser = thisUser;
            ThisAeon = aeon;
            UserRequest = userRequest;
            UserRequest.UserResult = this;
            EquationTrajectory = trajectoryEquation;
        }
        /// <summary>
        /// Returns the raw output from the brain.
        /// </summary>
        /// <returns>The raw output from the brain.</returns>
        public override string ToString()
        {
            return Output;
        }
        /// <summary>
        /// Checks that the provided sentence ends with a sentence splitter.
        /// </summary>
        /// <param name="sentence">The sentence to check.</param>
        /// <returns>True if ends with an appropriate sentence splitter.</returns>
        private bool CheckEndsAsSentence(string sentence)
        {
            foreach (string splitter in ThisAeon.Splitters)
            {
                if (sentence.Trim().EndsWith(splitter))
                {
                    return true;
                }
            }
            return false;
        }
    }
}
