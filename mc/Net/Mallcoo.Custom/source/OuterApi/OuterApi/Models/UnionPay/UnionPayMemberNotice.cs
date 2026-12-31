using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace OuterApi.Models.UnionPay
{
    public abstract class UnionPayMemberNotice
    {

    }
    public class GetSortJSONStringModel
    {
        public string GetSortJSONString()
        {
            var signSortSet = new SortedSet<string>(StringComparer.Ordinal);
            foreach (var property in GetType().GetProperties())
            {
                //signDic.Add(property.Name, property.GetValue(request) + "");
                signSortSet.Add($"\"{property.Name}\":\"{property.GetValue(this)}\"");
            }
            return string.Join(",", signSortSet);
        }
    }
    public class GetElementDicModel
    {
        public SortedDictionary<string, string> GetElementDic()
        {
            var elements = new SortedDictionary<string, string>(StringComparer.Ordinal);
            foreach (var property in GetType().GetProperties())
            {
                //signDic.Add(property.Name, property.GetValue(request) + "");
                elements.Add(property.Name, (property.GetValue(this) ?? "null") + "");
            }
            return elements;
        }
    }
    public class MsgHead : GetElementDicModel
    {
    }
    public class MsgBody : GetElementDicModel
    {
    }
    public class MsgMac
    {
        /// <summary>
        /// 签名
        /// </summary>
        public string Signature { get; set; }
    }
}