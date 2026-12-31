using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.Config
{
    ///<summary>
    ///主要用于文件名的比较。
    ///</summary>
    public class StringNumberComparer : IComparer<String>
    {
        public int Compare(string x, string y)
        {
            if (x == null || y == null)
                throw new ArgumentException("Parameters can't be null");
            char[] arr1 = x.ToCharArray();
            char[] arr2 = y.ToCharArray();
            int i = 0, j = 0;
            while (i < arr1.Length && j < arr2.Length)
            {
                int o = 0;
                if (char.IsDigit(arr1[i]) && char.IsDigit(arr2[j]))
                {
                    string s1 = "", s2 = "";
                    while (i < arr1.Length && char.IsDigit(arr1[i]))
                    {
                        if (o > 18)
                            break;
                        s1 += arr1[i];
                        i++;
                        o++;
                    }
                    o = 0;
                    while (j < arr2.Length && char.IsDigit(arr2[j]))
                    {
                        if (o > 18)
                            break;
                        s2 += arr2[j];
                        o++;
                        j++;
                    }
                    if (long.Parse(s1) > long.Parse(s2))
                    {
                        return 1;
                    }
                    if (long.Parse(s1) < long.Parse(s2))
                    {
                        return -1;
                    }
                }
                else
                {
                    if (arr1[i] > arr2[j])
                    {
                        return 1;
                    }
                    if (arr1[i] < arr2[j])
                    {
                        return -1;
                    }
                    i++;
                    j++;
                }
            }
            if (arr1.Length == arr2.Length)
            {
                return 0;
            }
            else
            {
                return arr1.Length > arr2.Length ? 1 : -1;
            }
        }
    }
}
