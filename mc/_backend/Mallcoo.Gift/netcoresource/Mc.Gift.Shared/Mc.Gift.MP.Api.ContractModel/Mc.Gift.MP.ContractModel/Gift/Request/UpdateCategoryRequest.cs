using Mc.Gift.Enum;
using Mc.Gift.MP.ContractModel.Base;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Gift.MP.ContractModel.Gift.Request
{
    public  class UpdateCategoryRequest:BaseIDRequest
    {
        /// <summary>
        /// 分类名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 不在礼品分类列表中展示
        /// </summary>
        public bool NoShowInList { get; set; }

        /// <summary>
        /// 分类图片
        /// </summary>
        public string Photo { get; set; }

        /// <summary>
        /// 分类排序
        /// </summary>
        public int Sort { get; set; }

        /// <summary>
        /// 礼品类别
        /// </summary>
        public GiftType GiftType { get; set; }

        /// <summary>
        /// 分类描述
        /// </summary>
        public string Desc { get; set; }
    }
}
