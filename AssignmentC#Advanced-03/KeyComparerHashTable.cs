using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssignmentC_Advanced_03
{
    internal class KeyComparerHashTable : IEqualityComparer
    {
        public new bool Equals(object? x, object? y)
        {
            if (x is string sx && y is string sy)
                return sx.ToLower().Equals(sy.ToLower());
            return false;
        }

        public int GetHashCode(object obj)
        {
            if (obj is string s)
                return s.ToLower().GetHashCode();
            return obj.GetHashCode();
        }
    }
}
