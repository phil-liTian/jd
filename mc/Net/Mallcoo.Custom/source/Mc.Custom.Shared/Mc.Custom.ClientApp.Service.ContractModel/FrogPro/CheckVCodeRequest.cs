using Mc.Coupon.API.ContractModel.DTO.V1.LifeCycle;
using Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Mc.Custom.ClientApp.Service.ContractModel.FrogPro
{
    /// <summary>
    /// 校验券
    /// </summary>
    public class CheckVCodeRequest : RequestModel, ISearchKey
    {
        //
        // 摘要:
        //     VCode
        public string VCode { get; set; }
        //
        // 摘要:
        //     商场ID
        public long MallID { get; set; }
        //
        // 摘要:
        //     商户ID
        public long ShopID { get; set; }

        //
        // 摘要:
        //     青蛙设备ID
        public string FrogID { get; set; }

        //
        // 摘要:
        //     核销来源（如果传入，则会做“券适用业务渠道检查”，请所有调用此接口的业务都加上）
        //public int? ChangeChannel { get; set; }

        public string GetSearchKey()
        {
            return $"mid:{MallID}";
        }
    }


    /// <summary>
    /// 核销券
    /// </summary>
    public class BatchVerifyRequest : RequestModel, ISearchKey
    {
        //
        // 摘要:
        //     VCode
        public string VCode { get; set; }
        //
        // 摘要:
        //     商场ID
        public long MallID { get; set; }

        //
        // 摘要:
        //     商场名称【必填】
        public string MallName { get; set; }

        //
        // 摘要:
        //     商户ID
        public long ShopID { get; set; }

        //
        // 摘要:
        //     核销商户名称【商户核销时必填】
        public string UseShopName { get; set; }

        //
        // 摘要:
        //     青蛙设备ID
        public string FrogID { get; set; }

        //
        // 摘要:
        //     核销来源（如果传入，则会做“券适用业务渠道检查”，请所有调用此接口的业务都加上）
        //public int? ChangeChannel { get; set; }

        public string GetSearchKey()
        {
            return $"mid:{MallID}";
        }
    }

    /// <summary>
    /// 核销明细列表 分页
    /// </summary>
    public class GetUseDetailListRequest : RequestModel, ISearchKey
    {
        //
        // 摘要:
        //     商场ID【必填】
        public long MallID { get; set; }
        //
        // 摘要:
        //     ShopID【商户账号必填】
        public long ShopID { get; set; }
        //
        // 摘要:
        //     券码（精确查询）
        public string VCode { get; set; }
        //
        // 摘要:
        //     每页展示条数 默认20
        public int PageSize { get; set; }
        //
        // 摘要:
        //     页码
        public int PageIndex { get; set; }

        public string GetSearchKey()
        {
            return $"mid:{MallID}";
        }

    }


    /// <summary>
    /// 核销明细列表 分页
    /// </summary>
    public class VerifyDetalListResponse : ResponseModel<List<GetUseDetailList_Out>>
    {

    }  
    public class GetUseDetailList_Out
    {
        //
        // 摘要:
        //     券规则ID
        public long CVRID { get; set; }
        //
        // 摘要:
        //     券名称
        public string Name { get; set; }
        //
        // 摘要:
        //     券副标题
        public string SubTitle { get; set; }
        //
        // 摘要:
        //     券码
        public string VCode { get; set; }
        //
        // 摘要:
        //     核销时间
        public DateTime VeriTime { get; set; }
        //
        // 摘要:
        //     用户手机号
        public string Mobile { get; set; }

        /// <summary>
        /// 1 代金券 //2 折扣券 // 3 兑换券// 4  优惠券// 5  停车券// 6  团购券// 7 入场券
        /// </summary>
        public int Type { get; set; }
        //
        // 摘要:
        //     核销人名称【如果核销渠道为开放平台，则这里存储的将是开发者名称】
        public string OperatorName { get; set; }
    }


    /// <summary>
    /// 用户信息
    /// </summary>
    public class VerifyDetailModel
    {
        //
        // 摘要:
        //     实体集合
        public List<GetListByIDOrVCode_Out> GetListByIDOrVCodeList { get; set; }

        //
        // 摘要:
        //     状态
        public QuerySingleCouponModel GetQuerySingleCoupon { get; set; }
    }





}
