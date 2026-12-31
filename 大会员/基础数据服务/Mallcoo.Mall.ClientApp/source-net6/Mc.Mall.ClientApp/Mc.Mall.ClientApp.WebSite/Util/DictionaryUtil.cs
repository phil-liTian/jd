using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Web;

namespace Mc.Mall.ClientApp.WebSite.Util
{
    public static class DictionaryUtil
    {
        internal static IDictionary<string, string> GetDictionary(this object source)

        {
            if (source == null) { return new Dictionary<string, string>(); }
            PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(source);
            Dictionary<string, string> dictionary = new Dictionary<string, string>();
            for (int i = 0; i < properties.Count; i++)
            {
                dictionary.Add(properties[i].Name, properties[i].GetValue(source).ToString());
            }

            return dictionary;
        }
    }
}