using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.Fulu.Request
{
    /// <summary>
    /// 直充商品下单
    /// </summary>
    public class FuluDirectOrderSubmitRequest
    {
        /// <summary>
        /// 商品编号，唯一标识一个商品
        /// </summary>
        public long productId { get; set; }

        /// <summary>
        /// 外部订单编号，用于跟踪外部系统的订单
        /// </summary>
        public string outOrderNo { get; set; }

        /// <summary>
        /// 充值账号，用于进行充值操作的账号
        /// </summary>
        public string chargeAccount { get; set; }

        /// <summary>
        /// 充值密码，用于保护充值安全的密码（非必填）
        /// </summary>
        public string chargePwd { get; set; }

        /// <summary>
        /// 购买数量，用户购买的商品数量，范围在1到5000之间
        /// </summary>
        public int buyNum { get; set; }

        /// <summary>
        /// 充值游戏名称，用于指定充值的游戏（非必填）
        /// </summary>
        public string chargeGameName { get; set; }

        /// <summary>
        /// 充值游戏区，用于指定充值的游戏区域（非必填）
        /// </summary>
        public string chargeGameRegion { get; set; }

        /// <summary>
        /// 充值游戏服，用于指定充值的游戏服务器（非必填）
        /// </summary>
        public string chargeGameSrv { get; set; }

        /// <summary>
        /// 充值类型，用于指定充值的类型（非必填）
        /// </summary>
        public string chargeType { get; set; }

        /// <summary>
        /// 联系类型，用于指定联系的方式（非必填）
        /// </summary>
        public string contactType { get; set; }

        /// <summary>
        /// 免责联系人，用于记录免责联系人信息（非必填）
        /// </summary>
        public string chargeContacts { get; set; }

        /// <summary>
        /// 充值密码，部分游戏类要传（非必填）
        /// </summary>
        public string chargePassword { get; set; }

        /// <summary>
        /// 下单真实Ip，区域商品要传（非必填）
        /// </summary>
        public string chargeIp { get; set; } = "";

        /// <summary>
        /// 联系QQ，用于记录联系人的QQ号码（非必填）
        /// </summary>
        public string contactQQ { get; set; }

        /// <summary>
        /// 联系电话，用于记录联系人的电话号码（非必填）
        /// </summary>
        public string contactTel { get; set; }

        /// <summary>
        /// 剩余数量，用于记录商品的剩余数量（非必填）
        /// </summary>
        public string remainingNumber { get; set; }

        /// <summary>
        /// 充值游戏角色，用于指定充值的游戏角色（非必填）
        /// </summary>
        public string chargeGameRole { get; set; }

        /// <summary>
        /// 外部销售价，商品的外部销售价格，使用BigDecimal转String（非必填）
        /// </summary>
        //public string customerPrice { get; set; } = "";

        /// <summary>
        /// 店铺类型，非必填字段，可忽略（如PDD、淘宝、天猫、京东、苏宁、其他）
        /// </summary>
        public string shopType { get; set; } = "";

        /// <summary>
        /// 透传字段，用于传递外部业务系统的标识（非必填）
        /// </summary>
        public string externalBizId { get; set; } = "";
    }
}
