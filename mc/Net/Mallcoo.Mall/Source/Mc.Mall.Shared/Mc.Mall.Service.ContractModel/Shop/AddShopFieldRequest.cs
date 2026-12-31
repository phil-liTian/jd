using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Service.ContractModel
{
    /// <summary>
    /// 修改商户信息【商户名称、商户自定义编号、营业面积】 入参
    /// </summary>
    public class AddShopFieldRequest : RequestModel, Raven.Rpc.IContractModel.ISearchKey
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }


        /// <summary>
        /// 商户名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 商家编号
        /// </summary>
        public string ShopCode { get; set; }

        /// <summary>
        /// 面积
        /// </summary>
        public double? Area { get; set; }

        /// <summary>
        /// 补充名称(门店名称)(别名)
        /// </summary>
        public string SecondaryName { get; set; }

        /// <summary>
        /// 快速查询号
        /// </summary>
        public string SearchNum { get; set; }

        /// <summary>
        ///拼音
        /// </summary>
        public string PinYin { get; set; }

        /// <summary>
        /// 业态ID 一级
        /// </summary>
        public int? CommercialTypeID { get; set; }

        /// <summary>
        /// 业态名称 一级
        /// </summary>
        public string CommercialTypeName { get; set; }
        /// <summary>
        /// 业态ID 二级
        /// </summary>
        public int? SubCommercialTypeID { get; set; }

        /// <summary>
        /// 业态名称 二级
        /// </summary>
        public string SubCommercialTypeName { get; set; }

        /// <summary>
        /// 商户类型
        /// </summary>
        public ShopType? ShopType { get; set; }

        /// <summary>
        /// 商户模式
        /// </summary>
        public ShopMode? ShopMode { get; set; }

        /// <summary>
        ///商户楼层列表
        /// </summary>
        public List<ShopFloor> ShopFloorList { get; set; }

        /// <summary>
        /// 简介
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 商户地址
        /// </summary>
        public string Address { get; set; }

        /// <summary>
        ///商户电话列表
        /// </summary>
        public List<TelPhone> TelphoneList { get; set; }

        /// <summary>
        /// Logo
        /// </summary>
        public string Logo { get; set; }
        /// <summary>
        ///商户、品牌宣传图片(头图)
        /// </summary>
        public string Photo { get; set; }

        /// <summary>
        /// 商户状态
        /// </summary>
        public Status? Status { get; set; }

        /// <summary>
        /// 营业时间
        /// </summary>
        public string BusinessHours { get; set; }

        /// <summary>
        /// 街区ID
        /// </summary>
        public int? BlockID { get; set; }

        /// <summary>
        /// 营业状态
        /// </summary>
        public OperatingStatus? OpStatus { get; set; }

        /// <summary>
        /// 主数据系统商家id
        /// </summary>
        public string MainID { get; set; }

        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }

        public string GetSearchKey()
        {
            return string.Format("mallId:{0},shopCode:{1}", MallID, ShopCode);
        }
    }

    /// <summary>
    /// UpdateShopFieldResponse
    /// </summary>
    public class AddShopFieldResponse : ResponseModel<ShopFieldReturnAdd>
    {

    }

    /// <summary>
    /// ShopFieldReturn
    /// </summary>
    public class ShopFieldReturnAdd
    {
        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 商家编号
        /// </summary>
        public string ShopCode { get; set; }
    }


}
