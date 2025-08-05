using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssignmentC_Advanced_03
{
    internal class KeyComparerGeneric : IEqualityComparer<string>, IComparer<string>
    {
        public int Compare(string? x, string? y)
        {
            if (x is null && y is null)
                return 0;
            if (x is null)
                return -1;
            if (y is null)
                return 1;

            return x.ToLower().CompareTo(y.ToLower());
        }

        public bool Equals(string? x, string? y)
        {
            return x.ToLower().Equals(y.ToLower());
        }

        public int GetHashCode([DisallowNull] string obj)
        {
            return obj.ToLower().GetHashCode();
        }
    }
}
