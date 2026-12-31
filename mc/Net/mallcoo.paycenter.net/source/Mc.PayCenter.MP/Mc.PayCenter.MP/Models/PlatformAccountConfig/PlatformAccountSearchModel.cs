using Mc.PayCenter.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.PayCenter.MP.Models.PlatformAccountConfig
{
    public class PlatformAccountSearchModel
    {
        /// <summary>
        /// 电商平台账号
        /// </summary>
        public string Account { get; set; }
        /// <summary>
        /// 电商平台账号名称
        /// </summary>
        public string AccountName { get; set; }
        /// <summary>
        /// 电商平台主体
        /// </summary>
        public string PlatformSubject { get; set; }


        public string AppId { get; set; }


        public long MallId { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public string Status { get; set; }
        /// <summary>
        /// 业务类型
        /// </summary>
        public string BusinessType { get; set; }

    }
}