using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.ContractModel
{
    /// <summary>
    /// 会员基本信息
    /// </summary>
    public class MallCardCModel
    {
        /// <summary>
        /// 商场id
        /// </summary>
        public long? MallID { get; set; }

        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        /// 卡号
        /// </summary>
        public string CardNo { get; set; }

        /// <summary>
        /// 会员id
        /// </summary>
        public string CardID { get; set; }

        /// <summary>
        /// 用户UID
        /// </summary>
        public long? UID { get; set; }

        /// <summary>
        /// 用户名
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 证件号码
        /// </summary>
        public string IDCard { get; set; }

        /// <summary>
        /// 证件类型
        /// </summary>
        public int? PaperType { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 卡等级
        /// </summary>
        public string CardGrade { get; set; }

        /// <summary>
        /// 卡等级（下一级）
        /// </summary>
        public string NextCardGrade { get; set; }

        /// <summary>
        /// 性别
        /// </summary>
        public int? Gender { get; set; }

        /// <summary>
        /// 积分
        /// </summary>
        public double? Point { get; set; }

        /// <summary>
        /// 升级所需积分
        /// </summary>
        public double? UpGradePoint { get; set; }

        /// <summary>
        /// 生日
        /// </summary>
        public DateTime? Birthday { get; set; }

        /// <summary>
        /// 会员卡名称
        /// </summary>
        public string CardName { get; set; }

        /// <summary>
        /// 背景颜色
        /// </summary>
        public string BackColor { get; set; }

        /// <summary>
        /// 背景图片
        /// </summary>
        public string BackImage { get; set; }

        /// <summary>
        /// 字体颜色
        /// </summary>
        public string FontColor { get; set; }

        /// <summary>
        /// 会员卡二维码
        /// </summary>
        public string QrCode { get; set; }

        /// <summary>
        /// 用户令牌
        /// </summary>
        public string Token { get; set; }

        /// <summary>
        /// 用户猫酷号
        /// </summary>
        public long? MallcooNo { get; set; }

        /// <summary>
        /// 用户昵称
        /// </summary>
        public string NickName { get; set; }

        /// <summary>
        /// 是否是会员
        /// </summary>
        public int? IsVip { get; set; }
        
        /// <summary>
        /// 会员卡密码 （第3方传值使用）
        /// </summary>
        public string Password;

        /// <summary>
        /// 微信转发内容
        /// </summary>
        public string WechatRepostContent { get; set; }

        /// <summary>
        /// 微信转发链接
        /// </summary>
        public string WechatOpenUrl { get; set; }

        /// <summary>
        /// 是否需要去重置密码 1/0
        /// </summary>
        public int? IsResetPassword { get; set; }

        /// <summary>
        /// 会员卡支付是否需要密码
        /// </summary>
        public int? CardPayHavePassword { get; set; }

        /// <summary>
        /// 车牌集合
        /// </summary>
        public List<string> PlateNoList { get; set; }

        /// <summary>
        /// 是否达到升级条件 1/0
        /// </summary>
        public int? UpGrade { get; set; }

        /// <summary>
        /// 提示语
        /// </summary>
        public string Message { get; set; }

        /// <summary>
        /// 历史积分
        /// </summary>
        public double? HistoryPoint { get; set; }

        /// <summary>
        /// 小区名称
        /// </summary>
        public string RegionalName { get; set; }

        /// <summary>
        /// 该卡是否已绑定
        /// </summary>
        public int? CardIsBind { get; set; }
public int DataSource { get; set; }
        ///// <summary>
        ///// 绑卡所需字段
        ///// </summary>
        //public List<ApiMallCardValues> BindCardFields { get; set; }

        /// <summary>
        /// 成长值
        /// </summary>
        public string GrowPoint { get; set; }

        /// <summary>
        /// 会员卡余额
        /// </summary>
        public double? Balance { get; set; }

        /// <summary>
        /// 升级下一级条件
        /// </summary>
        public string UpGradeCondition { get; set; }

        /// <summary>
        /// 卡属性
        /// </summary>
        public string CardProperty { get; set; }

        /// <summary>
        /// 赠送积分
        /// </summary>
        public double? SendBonus { get; set; }
         
        /// <summary>
        /// 赠送礼品券或活动券
        /// </summary>
        public string SendGifts { get; set; }

        /// <summary>
        /// 赠送礼品券或活动券
        /// </summary>
        public string SendCoupons { get; set; }

        public MallCardCModel()
        { }

        public MallCardCModel(double historyPoint, string regionalName)
        {
            HistoryPoint = historyPoint;
            RegionalName = regionalName;
        }

        public MallCardCModel(string sendGifts, string sendCoupons, double point)
        {
            Point = point;
            SendGifts = sendGifts;
            SendCoupons = sendCoupons;
        }
    }

    /// <summary>
    /// 赠送礼品券或活动券
    /// </summary>
    public class CouponInfo
    {
        /// <summary>
        /// 标题
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 商户名称
        /// </summary>
        public string ShopName { get; set; }

        /// <summary>
        /// 过期时间
        /// </summary>
        public string ExpireTime { get; set; }

        /// <summary>
        /// 图片
        /// </summary>
        public string Photo { get; set; }
    }
}
