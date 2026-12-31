using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.PayCenter.MP.Models.Api.Model
{
    /// <summary>
    /// 渠道参数结构返回值
    /// </summary>
    public class GetChannelParamsResponse
    {
        /// <summary>
        /// 参数配置Id
        /// </summary>
        public long ParamsConfigId { get; set; }
        /// <summary>
        /// 渠道描述
        /// </summary>
        public string ChannelDesc { get; set; }
        /// <summary>
        /// 渠道
        /// </summary>
        public string Channel { get; set; }

        /// <summary>
        /// 支付渠道枚举
        /// </summary>
        public int ChannelEnum { get; set; }

        public List<ParamsItem> ParamsList { get; set; }
        public int ExcuteType { get; set; }
        /// <summary>
        /// 参数使用类型
        /// </summary>
        public List<ComboBoxInfo> ParamsUseTypeList { get; set; }
        /// <summary>
        /// 参数数据类型组
        /// </summary>
        public List<ComboBoxInfo> ParamsSourceTypeList { get; set; }
        /// <summary>
        /// C端处理数据的方式
        /// </summary>
        public List<ComboBoxInfo> ClientExecuteTypeList { get; set; }

        public class ParamsItem
        {
            public string ParamsLabel { get; set; }
            public string ParamsDesc { get; set; }
            public string ParamsName { get; set; }
            public int ParamsUseType { get; set; }
            public int ParamsSourceType { get; set; }
        }

        public class ComboBoxInfo
        { 
           /// <summary>
           /// 选项值
           /// </summary>
            public int Code { get; set; }
            /// <summary>
            /// 描述
            /// </summary>
            public string Desc { get; set; }
        }
    }
}