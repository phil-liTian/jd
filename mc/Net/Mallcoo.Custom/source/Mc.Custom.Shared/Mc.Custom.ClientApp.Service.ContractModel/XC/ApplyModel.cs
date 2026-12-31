using Mc.Custom.Enum.XC;
using Mc.Mall.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.XC
{

    public class ApplyRequest : RequestModel, ISearchKey
    {
        //
        // 摘要:
        //     卡号
        public string CardNO { get; set; }
        //
        // 摘要:
        //     商场ID
        public long MallID { get; set; }

        //
        // 摘要:
        //     定制报名活动ID
        public long AID { get; set; }

        //
        // 摘要:
        //     手机
        public string Mobile { get; set; }
        //
        // 摘要:
        //     用户ID
        public long UserID { get; set; }

        //
        // 摘要:
        //     游戏ID
        public string GameID { get; set; }

        public string GetSearchKey()
        {
            return $"mid:{MallID},mobile:{Mobile}";
        }

    }


    /// <summary>
    /// 报名配置返回参数
    /// </summary>
    public class ApplyConfigResponse : ResponseModel<ApplyConfigModel>
    {

    }

    public class ApplyConfigModel 
    {
        //
        // 摘要:
        //     商场ID
        public long MallID { get; set; }
        //
        // 摘要:
        //     游戏ID
        public string GameID { get; set; }
        //
        // 摘要:
        //     协议URL
        public string ProtocolURL { get; set; }

        /// <summary>
        /// 活动状态
        /// </summary>
        public ActivitieApplyStatus Status { get; set; }

        /// <summary>
        /// 开始时间
        /// </summary>
        public DateTime StartTime { get; set; }
        
        /// <summary>
        /// 结束时间
        /// </summary>
        public DateTime EndTime { get; set; }

        /// <summary>
        /// 当前时间
        /// </summary>
        public DateTime NowTime { get; set; } = DateTime.Now;

    }


    public class SaveApplyRequest : BusinessSourceModel, ISearchKey
    {
        //
        // 摘要:
        //     是否更新 user
        public bool IsUpdateUser { get; set; } = true;
        //
        // 摘要:
        //     分类ID
        public List<long> MemberTagIDs { get; set; }

        //
        // 摘要:
        //     卡号
        public string CardNO { get; set; }
        //
        // 摘要:
        //     商场ID
        public long MallID { get; set; }
        //
        // 摘要:
        //     手机
        public string Mobile { get; set; }
        //
        // 摘要:
        //     用户ID
        public long UserID { get; set; }

        /// <summary>
        /// 所参加活动ID
        /// </summary>
        public string ActivityID { get; set; }

        /// <summary>
        /// 创建人 用户名
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 性别 0-1-2
        /// </summary>
        public GenderType Gender { get; set; }


        /// <summary>
        /// 出生日期
        /// </summary>
        public string Birthday { get; set; }


        /// <summary>
        /// 关注喜好
        /// </summary>
        public string FocusInfo { get; set; }

        /// <summary>
        /// 小票图片
        /// </summary>
        public string ReceiptImage { get; set; }


        /// <summary>
        /// 小票金额
        /// </summary>
        public string ReceiptAmount { get; set; }

        //
        // 摘要:
        //     游戏ID
        public string GameID { get; set; }


        public string GetSearchKey()
        {
            return $"mid:{MallID},mobile:{Mobile}";
        }

    }

    public class ApplyMessageResponse : ResponseModel<ApplyMessageModel>
    {

    }

    public class ApplyResponse : ResponseModel<ApplyModel>
    {

    }
    public class ApplyModel
    {
        public ApplyMessageModel applyMessage { get; set; }
        public ApplyConfigModel applyConfig { get; set; }

    }

    public class ApplyMessageModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 创建人ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 所参加活动ID
        /// </summary>
        public string ActivityID { get; set; }


        public bool isApply { get; set; } = false;

        /// <summary>
        /// 会员手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 创建人 用户名
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 性别 0-1-2
        /// </summary>
        public GenderType Gender { get; set; }


        /// <summary>
        /// 出生日期
        /// </summary>
        public string Birthday { get; set; }


        /// <summary>
        /// 关注喜好
        /// </summary>
        public string FocusInfo { get; set; }


        /// <summary>
        /// 小票图片
        /// </summary>
        public string ReceiptImage { get; set; }


        /// <summary>
        /// 小票金额
        /// </summary>
        public string ReceiptAmount { get; set; }

    }


}
