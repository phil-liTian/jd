using Mc.ClientUser.Enum;
using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.EBService.MpExportTacticCenter.Util
{
   public static class DataDict
    {
        /// <summary>
        /// 状态字典
        /// </summary>
        public readonly static Dictionary<Status, string> StatusDictSimple = new Dictionary<Status, string>()
        {
            {Status.Normal, "正常"},
            {Status.Freezed,"冻结"}
        };

        public readonly static Dictionary<GenderType, string> GenderTypeDicts = new Dictionary<GenderType, string>()
        {
             {GenderType.Male,"男"},
             {GenderType.Female,"女"},
             //{GenderType.Unknown,"保密"}
        };

        public readonly static Dictionary<Education, string> EducationDicts = new Dictionary<Education, string>()
        {
             {Education.MiddleSchool,"初中"},
             {Education.HighSchool,"高中"},
             {Education.Unergraduate,"本科"},
             {Education.JuniorCollege,"专科"},
             {Education.Postgraduate,"研究生"},
             {Education.Doctor,"博士"},
             {Education.Secret,"保密"}
        };
        public readonly static Dictionary<Marital, string> MaritalDicts = new Dictionary<Marital, string>()
        {
             {Marital.Unmarried,"未婚"},
             {Marital.Married,"已婚"},
             {Marital.Secret,"保密"}
        };
        public readonly static Dictionary<HasChildren, string> HasChildrenDicts = new Dictionary<HasChildren, string>()
        {
             {HasChildren.Yes,"有子女"},
             {HasChildren.No,"无子女"},
             {HasChildren.Secret,"保密"}
        };
        public readonly static Dictionary<Income, string> IncomeDicts = new Dictionary<Income, string>()
        {
             {Income.LessThree,"3000以下"},
             {Income.ThreeFive,"3000-5000"},
             {Income.FiveEight,"5000-8000"},
             {Income.EightFifteen,"8000-15000"},
             {Income.FifteenTwentyFive,"15000-25000"},
             {Income.HighTwentyFive,"25000以上"},
             {Income.Secret,"保密"}
        };
        public readonly static Dictionary<Conveyance, string> ConveyanceDicts = new Dictionary<Conveyance, string>()
        {
             {Conveyance.Metro,"地铁"},
             {Conveyance.Bus,"公交"},
             {Conveyance.Car,"自驾"},
             {Conveyance.Bike,"骑行"},
             {Conveyance.Walk,"步行"}
        };
        public readonly static Dictionary<Hobby, string> HobbyDicts = new Dictionary<Hobby, string>()
        {
             {Hobby.Sports,"运动健身"},
             {Hobby.DIY,"手工diy"},
             {Hobby.Movie,"看电影"},
             {Hobby.Food,"吃美食"},
             {Hobby.Cosmetics,"美容护肤"},
             {Hobby.Shopping,"逛街购物"},
             {Hobby.Photography,"摄影"},
             {Hobby.Travel,"旅行"}
        };
        public readonly static Dictionary<bool, string> IsPostalDicts = new Dictionary<bool, string>()
        {
             {true,"是"},
             {false,"否"}
        };
        public readonly static Dictionary<FocusInfo, string> FocusInfoDicts = new Dictionary<FocusInfo, string>()
        {
             {FocusInfo.Clothes,"衣服"},
             {FocusInfo.BagShoes,"箱包鞋履"},
             {FocusInfo.Cosmetics,"化妆护肤"},
             {FocusInfo.Jewelry,"珠宝首饰"},
             {FocusInfo.Digital,"数码产品"},
             {FocusInfo.Household,"家居个护"},
             {FocusInfo.Food,"美食"},
             {FocusInfo.Accessories,"配饰"},
             {FocusInfo.Maternal,"母婴"},
             {FocusInfo.Parenting,"亲子"}
        };
        public readonly static Dictionary<AcceptInfoType, string> AcceptInfoTypeDicts = new Dictionary<AcceptInfoType, string>()
        {
             {AcceptInfoType.Email,"邮件"},
             {AcceptInfoType.Post,"邮递"},
             {AcceptInfoType.Message,"短信"},
             {AcceptInfoType.Wechat,"微信"}
        };
        public readonly static Dictionary<ShoppingInterest, string> ShoppingInterestDicts = new Dictionary<ShoppingInterest, string>()
        {
             {ShoppingInterest.Clothes,"衣服"},
             {ShoppingInterest.BagShoes,"箱包鞋履"},
             {ShoppingInterest.Cosmetics,"化妆护肤"},
             {ShoppingInterest.Jewelry,"珠宝首饰"},
             {ShoppingInterest.Digital,"数码产品"},
             {ShoppingInterest.Household,"家居个护"},
             {ShoppingInterest.Food,"美食"},
             {ShoppingInterest.Accessories,"配饰"},
             {ShoppingInterest.Maternal,"母婴"},
             {ShoppingInterest.Parenting,"亲子"}
        };
        public readonly static Dictionary<ActiveInterest, string> ActiveInterestDicts = new Dictionary<ActiveInterest, string>()
        {
             {ActiveInterest.Beauty,"美容养生"},
             {ActiveInterest.KTV,"K歌"},
             {ActiveInterest.Dine,"聚餐"},
             {ActiveInterest.Movie,"看电影"}
        };

        #region 会员卡开卡来源
        public readonly static Dictionary<DataSource, string> OpenMamberCardSourceDict = new Dictionary<DataSource, string>()
        {
            {DataSource.Android,"Android" },
            { DataSource.IOS,"IOS"},
            {DataSource.Web,"网站" },
            {DataSource.Weixin,"微信" },
            {DataSource.AliPay,"支付宝" },
            {DataSource.MeiTuan,"点评"},
            {DataSource.MiniWeixin,"微信小程序"},
            {DataSource.WeixinCard,"微信会员卡"},
            {DataSource.Meiwei,"美味"},
            {DataSource.Portal,"Portal" },
            {DataSource.Taobao,"淘宝" },
            {DataSource.ShopDevice,"商家设备" },
            {DataSource.CMB,"招商银行" },
            {DataSource.JiKeKuaiYingYong,"及刻快应用" },
            {DataSource.Park_ChenWan,"车场成万定制" },
            {DataSource.PinganFU,"平安付" },
            {DataSource.ManagementBackstage,"管理后台" },
            {DataSource.Pos,"Pos" },
            {DataSource.Screen,"智慧大屏" },
            {DataSource.ScreenToMobile,"智慧大屏至移动端" },
            {DataSource.MiniAliPay,"支付宝小程序" },
            {DataSource.Yunshanfu,"云闪付" },
            {DataSource.DouDian,"抖店" },
            {DataSource.TiktokApplet,"抖音小程序" },
            {DataSource.MeiTuanByDP,"大众点评" },
            {DataSource.MeiTuanByMT,"美团" },
            {DataSource.AliPayNFC,"支付宝NFC" }
        };
        #endregion
        #region Pos小票拍照积分

        /// <summary>
        /// 状态字典
        /// </summary>
        public readonly static Dictionary<PosTicketBonusStatus, string> PosTicketBonusStatusDict = new Dictionary<PosTicketBonusStatus, string>()
        {
            {PosTicketBonusStatus.WaitApprove, "待审核"},
            {PosTicketBonusStatus.Approved,"已通过"},
            {PosTicketBonusStatus.Reject,"已驳回"},
            {PosTicketBonusStatus.Approving,"审核中"},
            {PosTicketBonusStatus.Fail,"审核失败"},
        };
        #endregion
    }
}
