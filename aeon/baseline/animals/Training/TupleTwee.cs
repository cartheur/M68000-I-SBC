//
// This autonomous intelligent system software is the property of Cartheur Research B.V. Copyright 2008-2025, all rights reserved.
//
using System;
using System.Collections.Generic;
//using MathNet.Numerics.Distributions;

namespace Cartheur.Animals.Training
{
    /// <summary>
    /// A three tuple.
    /// </summary>
    /// <typeparam name="T1">The type of one.</typeparam>
    /// <typeparam name="T2">The type of two.</typeparam>
    /// <typeparam name="T3">The type of three.</typeparam>
    public class TupleTwee<T1, T2, T3> : List<Tuple<T1, T2, T3>>
    {
        /// <summary>
        /// Adds the specified item.
        /// </summary>
        /// <param name="item">The item.</param>
        /// <param name="item2">The item2.</param>
        /// <param name="item3">The item3.</param>
        public void Add(T1 item, T2 item2, T3 item3)
        {
            Add(new Tuple<T1, T2, T3>(item, item2, item3));
        }
    }
}
