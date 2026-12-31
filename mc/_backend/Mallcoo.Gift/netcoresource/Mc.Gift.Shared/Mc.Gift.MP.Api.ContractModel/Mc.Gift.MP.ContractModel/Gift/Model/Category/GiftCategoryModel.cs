using Mc.Gift.Enum;
using System;
using System.Collections.Generic;
using System.Text;
using Mc.Mall.Enum;
using Mc.Gift.MP.ContractModel.Util;

namespace Mc.Gift.MP.ContractModel.Gift.Model.Category
{
    public  class GiftCategoryModel: BaseGiftCategoryModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long? MallID { get; set; }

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
        /// 状态
        /// </summary>
        public Status Status { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public string StatusName { get { return DataDict.StatusDict[Status]; } }

        /// <summary>
        /// 分类描述
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        public string Updator { get; set; }

        /// <summary>
        /// 修改时间
        /// </summary>
        public DateTime UpdateTime { get; set; }
    }
}
