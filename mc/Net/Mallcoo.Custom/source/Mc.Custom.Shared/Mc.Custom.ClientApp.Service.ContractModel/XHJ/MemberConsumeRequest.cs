using Mc.ClientUser.Enum;
using Mc.ClientUser.Service.ContractModel;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.XHJ
{
    /// <summary>
    /// 定制会员权益
    /// </summary>
    public class MemberConsumeRequest : PageRequestModel,ISearchKey
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 店铺ID
        /// </summary>
        public long? ShopID { get; set; }

        /// <summary>
        /// 商户名称
        /// </summary>
        public string ShopName { get; set; }

        /// <summary>
        /// 消费时间-开始时间
        /// </summary>
        public DateTime? StartTime { get; set; }

        /// <summary>
        /// 消费时间-结束时间
        /// </summary>
        public DateTime? EndTime { get; set; }

        /// <summary>
        /// 3:客服台积分   4:拍照积分
        /// </summary>
        public int? ConsumeOrigin { get; set; }

        /// <summary>
        /// 关键字
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return $"MallID:{MallID},Mobile:{Mobile},ShopID:{ShopID}";
        }
    }

    /// <summary>
    /// 会员消费model
    /// </summary>
    public class MemberConsumeModel
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 用户名
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 卡ID
        /// </summary>
        public string CardNo { get; set; }

        /// <summary>
        /// 会员卡级别ID
        /// </summary>
        public long? CardTypeID { get; set; }

        /// <summary>
        /// 会员卡级别名称
        /// </summary>
        public string CardTypeName { get; set; }

        /// <summary>
        /// 3:客服台积分   4:拍照积分
        /// </summary>
        public int ConsumeOrigin { get; set; } = 3;

        /// <summary>
        /// pos机编号
        /// </summary>
        public string PosID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long? ShopID { get; set; }

        /// <summary>
        /// 商户名称
        /// </summary>
        public string ShopName { get; set; }

        /// <summary>
        /// 商户Code
        /// </summary>
        public string ShopCode { get; set; }

        /// <summary>
        /// 金额
        /// </summary>
        public double TradeAmount { get; set; }

        /// <summary>
        /// 交易流水号
        /// </summary>
        public string TradeSerialNo { get; set; }

        /// <summary>
        /// 积分时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 交易时间
        /// </summary>
        public DateTime? TradeTime { get; set; }

        /// <summary>
        /// 小票图片
        /// </summary>
        public List<PhotoDtoModel> Photos { get; set; }

        /// <summary>
        /// 开卡时间
        /// </summary>
        public DateTime OpenCardTime { get; set; }

        /// <summary>
        /// 生日
        /// </summary>
        public DateTime? Birthday { get; set; }

        /// <summary>
        /// 性别
        /// </summary>
        public int Gender { get; set; }

        /// <summary>
        /// 交易单号
        /// </summary>
        public string TradeID { get; set; }
    }

    public class PhotoDtoModel
    {
        /// <summary>
        /// 文件名称
        /// </summary>
        public string FileName { get; set; }

        /// <summary>
        /// 文件url
        /// </summary>
        public string Url { get; set; }
    }

}
