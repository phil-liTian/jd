using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Service.ContractModel
{
    public class CouponModel : ResponseModel
    {

    }

    public class CouponRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        ///优惠活动ID
        /// </summary>
        public long PromotionID { get; set; }

        /// <summary>
        /// 投放ID
        /// </summary>
        public string RefIDList { get; set; }

        /// <summary>
        /// 领取人Token
        /// </summary>
        public string UserToken { get; set; }

        /// <summary>
        ///优惠名称
        /// </summary>
        public string PromotionName { get; set; }
        /// <summary>
        /// 礼包ID
        /// </summary>
        public long GiftPackageID { get; set; }
        /// <summary>
        /// 参数【商户激励】
        /// </summary>
        public string TaskID { get; set; }
        /// <summary>
        /// 分享人ID
        /// </summary>
        public long ShareUserID { get; set; } = 0;

        /// <summary>
        /// 查询
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return $"mid:{MallID}|userToken:{UserToken}"; //string.Format("mid:{0}", MallID);
        }
    }

    /// <summary>
    /// 
    /// </summary>
    public class GetUserReceiveRequest  : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        ///优惠活动ID
        /// </summary>
        public long? PromotionID { get; set; }

        /// <summary>
        /// 查询领取记录【1、成功；2、失败；3、领取中】
        /// </summary>
        public int? SearchType { get; set; }

        /// <summary>
        /// 第几页
        /// </summary>
        public int PageIndex { get; set; } = 1;

        /// <summary>
        /// 每页数据
        /// </summary>
        public int PageSize { get; set; } = 10;

    }

    public class GetUserReceiveResponse
    {
        /// <summary>
        /// 查询总记录数
        /// </summary>
        public long Count { get; set; }

        /// <summary>
        /// 用户领取记录列表
        /// </summary>
        public List<GetUserReceiveModel> UserReceiveList { get; set; }
    }

    /// <summary>
    /// 领取记录实体
    /// </summary>
    public class GetUserReceiveModel
    {
        /// <summary>
        /// 优惠图片
        /// </summary>
        public string Photo { get; set; }

        /// <summary>
        /// 优惠名称
        /// </summary>
        public string PromotionName { get; set; }

        /// <summary>
        /// 券名称
        /// </summary>
        public string CVRName { get; set; }

        /// <summary>
        /// 领取了几张券【默认1张】
        /// </summary>
        public int Count { get; set; } = 1;

        /// <summary>
        /// 优惠领取时间
        /// </summary>
        public DateTime ReceiveTime { get; set; }

        /// <summary>
        /// 券发放时间
        /// </summary>
        public DateTime SendTime { get; set; }

        /// <summary>
        /// 发放状态[1、成功；2、失败]
        /// </summary>
        public int ReceiveStatus { get; set; }

        /// <summary>
        /// 失败原因
        /// </summary>
        public string ErrMess { get; set; }

    }

    

}
