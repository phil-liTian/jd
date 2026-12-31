using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.MQ.Model
{
    /// <summary>
    /// 拍照积分资料上传
    /// </summary>
    public class MQPosTicketBonus
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }
        /// <summary>
        /// pos小票图片地址
        /// </summary>
        public string PosTicketPhoto { get; set; }
        /// <summary>
        /// pos小票图片地址
        /// </summary>
        public List<string> PosTicketPhotoList { get; set; }
        /// <summary>
        ///商家ID
        /// </summary>
        public long? ShopID { get; set; }

        /// <summary>
        /// 商家名称
        /// </summary>
        public string ShopName { get; set; }
        /// <summary>
        /// 消费金额
        /// </summary>
        public double Amount { get; set; }
        /// <summary>
        /// 交易时间
        /// </summary>
        public DateTime? TradeTime { get; set; }
        /// <summary>
        /// 设备ID
        /// </summary>
        public string DeviceID { get; set; }
        /// <summary>
        /// 交易流水号
        /// </summary>
        public string SerialNo { get; set; }
       

        public string TradeTimeStr { get; set; }
        /// <summary>
        /// 附加1
        /// </summary>
        public string Additional1 { get; set; }
        /// <summary>
        /// 附加2
        /// </summary>
        public string Additional2 { get; set; }
        /// <summary>
        /// 支付方式
        /// </summary>
        public Enum.PayType PayType { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 拍照小票数据来源(0:其他，1:微信小程序，2:AIM(拍照积分一体机))
        /// </summary>
        public Enum.PosTicketDataSource DataSource { get; set; }
        /// <summary>
        /// 会员卡卡号
        /// </summary>
        public string CardNo { get; set; }
        /// <summary>
        /// 上传时间
        /// </summary>
        public DateTime CreateTime { get; set; }
        public MQPosTicketBonus()
        {
            CreateTime = DateTime.Now;
        }
    }
}
