using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Gift.MP.ContractModel.Gift.Model.Config
{
    public class ShareContentModel
    {
        /// <summary>
        /// 转发图片
        /// </summary>
        public string Photo { get; set; } = "";

        /// <summary>
        /// 转发标题
        /// </summary>
        public string Title { get; set; } = "";

        /// <summary>
        /// 转发内容
        /// </summary>
        public string Content { get; set; } = "";
    }
}
