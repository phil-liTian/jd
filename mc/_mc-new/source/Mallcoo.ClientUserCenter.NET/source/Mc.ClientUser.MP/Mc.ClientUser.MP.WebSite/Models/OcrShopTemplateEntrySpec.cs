using System;
using System.Collections.Generic;
using System.Linq;
using Mc.ClientUser.Entity.OCRTemplate;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Util;
using Mc.Mall.Enum;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Mc.ClientUser.MP.WebSite.Models
{
    public class OcrShopTemplateEntrySpec : OcrShopTemplateEntry
    {
        /// <summary>
        /// 构造函数
        /// </summary>
        public OcrShopTemplateEntrySpec()
        {
            Status = Status.Normal;
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
        }
        
        /// <summary>
        /// 创建修改方式
        /// </summary>
        public EditType EditType { get; set; }
        /// <summary>
        /// 版本号
        /// </summary>
        public string Version { get; set; }
        
        #region 基础字段
        /// <summary>
        ///记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        ///创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }
        /// <summary>
        ///记录创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        ///最后一次修改时间
        /// </summary>
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }
        #endregion
        
    }
}