//
// This autonomous intelligent system software is the property of Cartheur Research B.V. Copyright 2008-2025, all rights reserved.
//
using System;
using System.Collections.Generic;
//using MathNet.Numerics.Distributions;

namespace Cartheur.Animals.Training
{
    /// <summary>
    /// A two tuple.
    /// </summary>
    /// <typeparam name="T1">The type of one.</typeparam>
    /// <typeparam name="T2">The type of two.</typeparam>
    public class TupleTwo<T1, T2> : List<Tuple<T1, T2>>
    {
        /// <summary>
        /// Adds the specified item.
        /// </summary>
        /// <param name="item">The item.</param>
        /// <param name="item2">The item2.</param>
        public void Add(T1 item, T2 item2)
        {
            Add(new Tuple<T1, T2>(item, item2));
        }
    }
}
