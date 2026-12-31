using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.SHGC
{
    /// <summary>
    /// 会员积分同步接口请求参数
    /// </summary>
    public class MemberPointsSynchRequest
    {
        /// <summary>
        /// 项目号，香溢精彩天地1013【必填】
        /// </summary>
        public string pid { get; set; }
        /// <summary>
        /// 用户手机号【必填】
        /// </summary>
        public string vip_phone { get; set; }
        /// <summary>
        /// 用户卡号【必填】
        /// </summary>
        public string vip_code { get; set; }
        /// <summary>
        /// 会员UID【必填】
        /// </summary>
        public string vip_uid { get; set; }
        /// <summary>
        /// 积分增减值【必填】
        /// </summary>
        public string change_member_points { get; set; }
        /// <summary>
        /// 事务 (0导入/1销售/2退货/3兑换扣积分/4升级扣积分/5积分消费/6积分消费退货/7积分消费退货冲正/8积分到期清零/9积分调整/10注册赠送/11推荐好友注册赠送/13消费补录/14积分消费抵现撤销）
        /// 【必填】
        /// </summary>
        public string trans_type { get; set; }
        /// <summary>
        /// 注册渠道，1线下实体，2服务号，3小程序，4口碑，5H5，6支付宝，7WiFi注册
        /// 【必填】
        /// </summary>
        public string channel_code { get; set; }
        /// <summary>
        /// 积分记录表的唯一标识id
        /// </summary>
        public long? outside_id { get; set; }
        /// <summary>
        /// 调整说明
        /// </summary>
        public string change_explain { get; set; }
        /// <summary>
        /// 操作人
        /// </summary>
        public string create_user { get; set; }
        /// <summary>
        /// 积分流水生成时间，yyyy-MM-dd HH:mm:ss
        /// </summary>
        public string occur_time { get; set; }
        /// <summary>
        /// 操作原因
        /// </summary>
        public string change_cause { get; set; }
        /// <summary>
        /// 操作编码
        /// </summary>
        public string change_cause_code { get; set; }
        /// <summary>
        /// 证件号码（证件类型），0身份证/1其他
        /// </summary>
        public string vip_id_number_type { get; set; }
        /// <summary>
        /// 证件号码（号码）
        /// </summary>
        public string vip_id_number { get; set; }
        /// <summary>
        /// 渠道限制，1 全部/ 2 线下注册店
        /// </summary>
        public string vip_channel { get; set; }
    }
}
