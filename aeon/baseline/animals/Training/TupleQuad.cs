//
// This autonomous intelligent system software is the property of Cartheur Research B.V. Copyright 2008-2025, all rights reserved.
//
using System;
using System.Collections.Generic;
//using MathNet.Numerics.Distributions;

namespace Cartheur.Animals.Training
{
    /// <summary>
    /// 
    /// </summary>
    /// <typeparam name="T1">The type of one.</typeparam>
    /// <typeparam name="T2">The type of two.</typeparam>
    /// <typeparam name="T3">The type of three.</typeparam>
    /// <typeparam name="T4">The type of four.</typeparam>
    public class TupleQuad<T1, T2, T3, T4> : List<Tuple<T1, T2, T3, T4>>
    {
        /// <summary>
        /// Adds the specified item.
        /// </summary>
        /// <param name="item">The item.</param>
        /// <param name="item2">The item2.</param>
        /// <param name="item3">The item3.</param>
        /// <param name="item4">The item4.</param>
        public void Add(T1 item, T2 item2, T3 item3, T4 item4)
        {
            Add(new Tuple<T1, T2, T3, T4>(item, item2, item3, item4));
        }
    }
}
