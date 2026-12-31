using Mc.Mall.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;

namespace Mc.ClientUser.Service.ContractModel
{
    #region 店铺小票模板批量查询
    public class ReceiptTemplateGetListRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 店铺ID集合（最多20个）
        /// </summary>
        public List<long> ShopIDList { get; set; }

        public string GetSearchKey()
        {
            return string.Format("mid:{0},shopcount:{1}", MallID.ToString(), ShopIDList == null ? "0" : ShopIDList.Count.ToString());
        }
    }

    /// <summary>
    /// 店铺小票模板信息
    /// </summary>
    public class ReceiptTemplateInfoCModel
    {
        /// <summary>
        ///自增主键
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        ///商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        ///店铺ID
        /// </summary>
        public long ShopID { get; set; }
        /// <summary>
        ///店铺名称
        /// </summary>
        public string ShopName { get; set; }
        /// <summary>
        ///商家编号（冗余自Shop.ShopCode）
        /// </summary>
        public string ShopCode { get; set; }
        /// <summary>
        ///是否商场小票（true=商场统一收银，需POS验真）
        /// </summary>
        public bool IsMallReceipt { get; set; }
        /// <summary>
        ///对内模板图片
        /// </summary>
        public string InnerTemplatePhoto { get; set; }
        /// <summary>
        ///对内说明
        /// </summary>
        public string InnerRemark { get; set; }
        /// <summary>
        ///对客模板图片
        /// </summary>
        public string CustomerTemplatePhoto { get; set; }
        /// <summary>
        ///对客说明/积分说明
        /// </summary>
        public string CustomerRemark { get; set; }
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
    }

    public class ReceiptTemplateGetListResponse : ResponseModel<List<ReceiptTemplateInfoCModel>>
    {

    }
    #endregion
}
