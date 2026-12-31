using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;
using Newtonsoft.Json;

namespace OuterApi.Models
{
    /// <summary>
    /// 参与签名且变更签名时的名称
    /// </summary>
    public class APISignAttribute : Attribute
    {
        public string Name { get; set; }
        public APISignAttribute(string name)
        {
            Name = name;
        }
    }
    /// <summary>
    /// 不参与签名的参数
    /// </summary>
    public class IgnoreAPISignAttribute : Attribute { }

    /// <summary>
    /// 请求参数验证特性
    /// </summary>
    public class ParamValidAttribute : Attribute
    {

    }
    /// <summary>
    /// 允许为空
    /// </summary>
    public class ParamAllowNullOrWhiteSpaceAttribute : ParamValidAttribute
    {

    }
}