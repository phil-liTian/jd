using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.DataSyncModel
{
    /// <summary>
    /// 商户信息模型
    /// </summary>
    public class ShopInfoModel
    {
        /// <summary>
        /// 
        /// </summary>
        public ShopInfoModel()
        {
            ShopArea = "0";
            Floors = new List<FloorInfoModel>();
        }
        /// <summary>
        /// 
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string ProjectName { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string ProjectCode { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string ShopName { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string ShopCode { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public DateTime? OpeningTime { get; set; }
        /// <summary>
        /// 业态名称
        /// </summary>
        public string CommercialTypeName { get; set; }
        /// <summary>
        /// 业态编码
        /// </summary>
        public string CommercialCode { get; set; }
        /// <summary>
        /// 父级业态名称
        /// </summary>
        public string ParentCommercialTypeName { get; set; }
        /// <summary>
        /// 父级业态编码
        /// </summary>
        public string ParentCommercialCode { get; set; }
        /// <summary>
        /// 楼层
        /// </summary>
        public List<FloorInfoModel> Floors { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public bool IsHaveFloor { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string ShopArea { get; set; }
        /// <summary>
        /// 商户状态1启用
        /// </summary>
        public int ShopActive { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string Block { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string Address { get; set; }
        /// <summary>
        /// 简介
        /// </summary>
        public string Introduction { get; set; }
    }

    /// <summary>
    /// 
    /// </summary>
    public class FloorInfoModel
    {
        /// <summary>
        /// 楼层名称
        /// </summary>
        public string FloorName { get; set; }

        /// <summary>
        /// 单元
        /// </summary>
        public string DoorNo { get; set; }
    }
}
