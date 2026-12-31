
using Mc.ClientUser.Enum;
using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.MP.Business.DataDict
{
    public static class DataDict
    {
        #region 状态字典
        /// <summary>
        /// 状态字典
        /// </summary>
        public readonly static Dictionary<Status, string> StatusDict = new Dictionary<Status, string>()
        {
            {Status.Normal, "启用"},
            {Status.Freezed,"禁用"},
            {Status.Deleted,"删除"}
        };
        /// <summary>
        /// 状态字典
        /// </summary>
        public readonly static Dictionary<Status, string> StatusDictSimple = new Dictionary<Status, string>()
        {
            {Status.Normal, "正常"},
            {Status.Freezed,"冻结"}
        };
        /// <summary>
        /// 状态字典
        /// </summary>
        public readonly static Dictionary<Status, string> StatusDictAll = new Dictionary<Status, string>()
        {
            {Status.Normal, "正常"},
            {Status.Freezed,"冻结"},
            {Status.Deleted,"删除"}
        };
        #endregion

        #region 签到状态字典
        /// <summary>
        /// 签到状态字典
        /// </summary>
        public readonly static Dictionary<CheckInActivityStatus, string> CheckInActivityStatusDict = new Dictionary<CheckInActivityStatus, string>()
        {
            {CheckInActivityStatus.Normal, "正常"},
            {CheckInActivityStatus.Expire,"过期"},
            {CheckInActivityStatus.Deleted,"删除"}
        };
        #endregion

        #region 会员匹配字段验证
        /// <summary>
        /// 会员匹配字段
        /// </summary>
        public static readonly Dictionary<int, string> MallCardGetMemberInfoFieldDic = new Dictionary<int, string>() {
           {1,"手机号"},
           {2,"身份证号"},
           {3,"手机和身份证号"}
        };
        #endregion

        #region 会员开卡字段
        public static readonly Dictionary<Mc.ClientUser.Enum.OpenMallCardField, string> MallCardFieldDict = new Dictionary<Mc.ClientUser.Enum.OpenMallCardField, string>()
        {
            {Mc.ClientUser.Enum.OpenMallCardField.UserName,"姓名"},
            {Mc.ClientUser.Enum.OpenMallCardField.Gender,"性别"},
            {Mc.ClientUser.Enum.OpenMallCardField.IDNum,"身份证"},
            {Mc.ClientUser.Enum.OpenMallCardField.Birthday,"生日"},
            {Mc.ClientUser.Enum.OpenMallCardField.Address,"地址"},
            {Mc.ClientUser.Enum.OpenMallCardField.Business,"职业"},
            {Mc.ClientUser.Enum.OpenMallCardField.XingYUNCardNO,"星云卡号"}
        };

        public readonly static Dictionary<GenderType, string> GenderTypeDicts = new Dictionary<GenderType, string>()
        {
             {GenderType.Male,"男"},
             {GenderType.Female,"女"},
             //{GenderType.Unknown,"保密"}
        };
        public readonly static Dictionary<GenderType, string> GenderTypeFullDicts = new Dictionary<GenderType, string>()
        {
             {GenderType.Male,"男"},
             {GenderType.Female,"女"},
             {GenderType.Unknown,"保密"}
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

        public readonly static Dictionary<OpenMallCardField, string> FieldsOptions = new Dictionary<OpenMallCardField, string>()
        {
             {OpenMallCardField.Gender,""},
             {OpenMallCardField.Education,""},
             {OpenMallCardField.Marital,""},
             {OpenMallCardField.HasChildren,""},
             {OpenMallCardField.Income,""},
             {OpenMallCardField.Conveyance,""},
             {OpenMallCardField.Hobby,""},
             {OpenMallCardField.IsPostal,""},
             {OpenMallCardField.FocusInfo,""},
             {OpenMallCardField.AcceptInfoType,""},
             {OpenMallCardField.ShoppingInterest,""},
             {OpenMallCardField.ActiveInterest,""},
             {OpenMallCardField.Credentials,""},
        };

        public static readonly Dictionary<MallCardFieldsType, string> MallCardFieldsTypeDict = new Dictionary<MallCardFieldsType, string>()
        {
            {MallCardFieldsType.Text,MallCardFieldsType.Text.Description()},
            //{MallCardFieldsType.Password,MallCardFieldsType.Password.Description()},
            {MallCardFieldsType.Number,MallCardFieldsType.Number.Description()},
            {MallCardFieldsType.ProCityArea,MallCardFieldsType.ProCityArea.Description()},
            {MallCardFieldsType.Checkbox,MallCardFieldsType.Checkbox.Description()},
            {MallCardFieldsType.Datepicker,MallCardFieldsType.Datepicker.Description()},
            {MallCardFieldsType.Dropdownbox,MallCardFieldsType.Dropdownbox.Description()},
            {MallCardFieldsType.Photo,MallCardFieldsType.Photo.Description()},
            {MallCardFieldsType.VehicleNumber,MallCardFieldsType.VehicleNumber.Description()},
            {MallCardFieldsType.Radiobutton,MallCardFieldsType.Radiobutton.Description()},
            {MallCardFieldsType.ManyCheckBox,MallCardFieldsType.ManyCheckBox.Description()},
            {MallCardFieldsType.Area,MallCardFieldsType.Area.Description()},
            {MallCardFieldsType.MultiLevelLinkage,MallCardFieldsType.MultiLevelLinkage.Description()},
            {MallCardFieldsType.Credentials,MallCardFieldsType.Credentials.Description()},
        };

        public static readonly Dictionary<MallCardFieldsType, string> RemarkMallCardFieldsTypeDict = new Dictionary<MallCardFieldsType, string>()
        {
            {MallCardFieldsType.Text,MallCardFieldsType.Text.Description()},
            //{MallCardFieldsType.Password,MallCardFieldsType.Password.Description()},
            {MallCardFieldsType.Number,MallCardFieldsType.Number.Description()},
            {MallCardFieldsType.ProCityArea,MallCardFieldsType.ProCityArea.Description()},
            {MallCardFieldsType.Checkbox,MallCardFieldsType.Checkbox.Description()},
            {MallCardFieldsType.Datepicker,MallCardFieldsType.Datepicker.Description()},
            {MallCardFieldsType.Dropdownbox,MallCardFieldsType.Dropdownbox.Description()},
            {MallCardFieldsType.Photo,MallCardFieldsType.Photo.Description()},
            {MallCardFieldsType.VehicleNumber,MallCardFieldsType.VehicleNumber.Description()},
            {MallCardFieldsType.Radiobutton,MallCardFieldsType.Radiobutton.Description()},
            {MallCardFieldsType.ManyCheckBox,MallCardFieldsType.ManyCheckBox.Description()},
            {MallCardFieldsType.Area,MallCardFieldsType.Area.Description()},
            {MallCardFieldsType.MultiLevelLinkage,MallCardFieldsType.MultiLevelLinkage.Description()},
            //{MallCardFieldsType.Credentials,MallCardFieldsType.Credentials.Description()},
        };

        /// <summary>
        /// 证件类型字典
        /// </summary>
        public static readonly Dictionary<CredentialsType, string> CredentialsTypeDict = new Dictionary<CredentialsType, string>()
        {
            {CredentialsType.IDCard,CredentialsType.IDCard.Description()},
            {CredentialsType.Officer,CredentialsType.Officer.Description()},
            {CredentialsType.Passport,CredentialsType.Passport.Description()},
            {CredentialsType.HangkongAndMacaoResidentPass,CredentialsType.HangkongAndMacaoResidentPass.Description()},
            {CredentialsType.TaiwanResidentPass,CredentialsType.TaiwanResidentPass.Description()},
            {CredentialsType.Other,CredentialsType.Other.Description()}
        };
        #endregion

        #region 手机验证状态字典
        /// <summary>
        /// 会员认证状态字典
        /// </summary>
        public readonly static Dictionary<AuthStatus, string> AuthStatusDict = new Dictionary<AuthStatus, string>()
        {
            {AuthStatus.Authenticated, "已验证"},
            {AuthStatus.UnAuthenticate,"待验证"},
        };
        #endregion

        #region 积分操作行为
        /// <summary>
        /// 积分操作行为
        /// </summary>
        public readonly static Dictionary<BonusAction, string> BonusActionDict = new Dictionary<BonusAction, string>()
        {
            //{ BonusAction.BonusSum,BonusAction.BonusSum.Description()},
            {BonusAction.Cost, BonusAction.Cost.Description()},
            //{BonusAction.CostScan, "小票扫码积分"},
            //{BonusAction.CostPhotograph, "小票拍照积分"},
            {BonusAction.Manual, BonusAction.Manual.Description()},
            {BonusAction.Game, BonusAction.Game.Description()},
            {BonusAction.Lottery, BonusAction.Lottery.Description()},
            {BonusAction.SignIn, BonusAction.SignIn.Description()},
            {BonusAction.SignIn_ForOther, BonusAction.SignIn_ForOther.Description()},
            {BonusAction.Activity, BonusAction.Activity.Description()},
            {BonusAction.Groupon, BonusAction.Groupon.Description()},
            {BonusAction.NewUser, BonusAction.NewUser.Description()},
            {BonusAction.MobileVeryCode, BonusAction.MobileVeryCode.Description()},
            {BonusAction.PersonInfo, BonusAction.PersonInfo.Description()},
            {BonusAction.Question, BonusAction.Question.Description()},
            {BonusAction.ReserveSeat, BonusAction.ReserveSeat.Description()},
            {BonusAction.Order, BonusAction.Order.Description()},
            {BonusAction.LineUp, BonusAction.LineUp.Description()},
            {BonusAction.Comment, BonusAction.Comment.Description()},
            {BonusAction.UseCoupon, BonusAction.UseCoupon.Description()},
            {BonusAction.UseGrouponCoupon, BonusAction.UseGrouponCoupon.Description()},
            {BonusAction.GiftReturn, BonusAction.GiftReturn.Description()},
            {BonusAction.MergeMallCard, BonusAction.MergeMallCard.Description()},
            { BonusAction.Gift_Redu,BonusAction.Gift_Redu.Description()},
            { BonusAction.Product_Redu,BonusAction.Product_Redu.Description()},
            { BonusAction.Product_Redu_Return,BonusAction.Product_Redu_Return.Description()},
            { BonusAction.Activity_Redu,BonusAction.Activity_Redu.Description()},
            { BonusAction.Game_Redu,BonusAction.Game_Redu.Description()},
            { BonusAction.ParkCoupon_Redu,BonusAction.ParkCoupon_Redu.Description()},
            { BonusAction.CashCoupon_Redu,BonusAction.CashCoupon_Redu.Description()},
            { BonusAction.MovieTicket_Redu,BonusAction.MovieTicket_Redu.Description()},
            { BonusAction.ProductReservation_Redu,BonusAction.ProductReservation_Redu.Description()},
            { BonusAction.ServiceReservation_Redu,BonusAction.ServiceReservation_Redu.Description()},
            { BonusAction.ParkFee_Redu,BonusAction.ParkFee_Redu.Description()},
            { BonusAction.Groupon_Redu,BonusAction.Groupon_Redu.Description()},
            { BonusAction.Auction_Redu,BonusAction.Auction_Redu.Description()},
            { BonusAction.Lottery_Redu,BonusAction.Lottery_Redu.Description()},
            { BonusAction.OffLine,BonusAction.OffLine.Description()},
            { BonusAction.Activity_Redu_Return,BonusAction.Activity_Redu_Return.Description()},
            {BonusAction.Cost_Return,BonusAction.Cost_Return.Description() },
            { BonusAction.BonusClear_Redu,BonusAction.BonusClear_Redu.Description()},
            { BonusAction.BonusCoupon_Redu,BonusAction.BonusCoupon_Redu.Description()},
            { BonusAction.PromotionReward,BonusAction.PromotionReward.Description()},
            { BonusAction.MemberRights,BonusAction.MemberRights.Description()},
            { BonusAction.TaskReward,BonusAction.TaskReward.Description()},
            { BonusAction.Cost_Rede,BonusAction.Cost_Rede.Description()},
            { BonusAction.ResQueue_Redu,BonusAction.ResQueue_Redu.Description()},
            { BonusAction.ResQueue_Redu_Return,BonusAction.ResQueue_Redu_Return.Description()},
            { BonusAction.MovieTicket_Redu_Return,BonusAction.MovieTicket_Redu_Return.Description()},
            { BonusAction.PromotionReward_Return,BonusAction.PromotionReward_Return.Description()},
            { BonusAction.MallcooGold,BonusAction.MallcooGold.Description()},
             { BonusAction.RightCenter,BonusAction.RightCenter.Description()},
            { BonusAction.MallcooGold_Return,BonusAction.MallcooGold_Return.Description()},
            { BonusAction.MallcooGold_Redu,BonusAction.MallcooGold_Redu.Description()},
            { BonusAction.MallcooGold_Redu_Return,BonusAction.MallcooGold_Redu_Return.Description()},
            { BonusAction.MMallcooPay_Redu,BonusAction.MMallcooPay_Redu.Description()},
            { BonusAction.MMallcooPay_Redu_Return,BonusAction.MMallcooPay_Redu_Return.Description()},
            { BonusAction.GoodsLease_Redu,BonusAction.GoodsLease_Redu.Description()},
            { BonusAction.GoodsLease_Redu_Return,BonusAction.GoodsLease_Redu_Return.Description()},
            { BonusAction.SmartVend_Redu,BonusAction.SmartVend_Redu.Description()},
            { BonusAction.SmartVend_Redu_Return,BonusAction.SmartVend_Redu_Return.Description()},
            { BonusAction.YunshanfuMultipleBonus,BonusAction.YunshanfuMultipleBonus.Description()},
            { BonusAction.YunshanfuMultipleBonus_Redu,BonusAction.YunshanfuMultipleBonus_Redu.Description()},
            { BonusAction.MemberPro_Rights_Return,BonusAction.MemberPro_Rights_Return.Description()},
            { BonusAction.SmartVend_Deduction,BonusAction.SmartVend_Deduction.Description()},
            { BonusAction.SmartVend_Deduction_Return,BonusAction.SmartVend_Deduction_Return.Description()},
            { BonusAction.AliPayPVC,BonusAction.AliPayPVC.Description()},
            { BonusAction.AliPayPVC_Return,BonusAction.AliPayPVC_Return.Description()},
            { BonusAction.Groupon_Redu_Return,BonusAction.Groupon_Redu_Return.Description()},
            { BonusAction.Others,BonusAction.Others.Description()},
            { BonusAction.Cost_Rede_Return,BonusAction.Cost_Rede_Return.Description()},
            { BonusAction.Game_Return,BonusAction.Game_Return.Description()},
            { BonusAction.Game_Redu_Return,BonusAction.Game_Redu_Return.Description()},
            { BonusAction.WxWhiteBoxJoinReward,BonusAction.WxWhiteBoxJoinReward.Description()},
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

        #region 签到管理

        ///// <summary>
        ///// 签到方式
        ///// </summary>
        //public static readonly Dictionary<CheckinType, string> CheckinTypeDict = new Dictionary<CheckinType, string>()
        //{
        //    {CheckinType.Continuous,"连续签到"},
        //    {CheckinType.Accumulative,"累计签到"}
        //};

        /// <summary>
        /// 奖励类型
        /// </summary>
        public static readonly Dictionary<RewardType, string> RewardTypeDict = new Dictionary<RewardType, string>()
        {
            {RewardType.Bonus,"积分"},
            {RewardType.CardVoucher,"券"},
        };

        #endregion

        #region 积分规则层级
        /// <summary>
        /// 积分规则层级（标准版的积分规则，区别于项目版 by liangjuntang 2015.10.13）
        /// </summary>
        public static Dictionary<MBonusRuleLevel, string> MBonusRuleLevelDict = new Dictionary<MBonusRuleLevel, string>()
        {
            {MBonusRuleLevel.Mall, "商场层"},
            {MBonusRuleLevel.Commercial, "业态层"},
            {MBonusRuleLevel.Shop, "商户层"}
        };
        #endregion

        #region 会员卡等级 相关字典
        /// <summary>
        /// 会员卡等级
        /// </summary>
        public static Dictionary<CardLevel, string> CardLevelDict = new Dictionary<CardLevel, string>()
        {
            {CardLevel.Level1,"等级1" },
            {CardLevel.Level2,"等级2" },
            {CardLevel.Level3,"等级3" },
            {CardLevel.Level4,"等级4" },
            {CardLevel.Level5,"等级5" },
            {CardLevel.Level6,"等级6" },
            {CardLevel.Level7,"等级7" },
            {CardLevel.Level8,"等级8" },
            {CardLevel.Level9,"等级9" },
            {CardLevel.Level10,"等级10" },
            {CardLevel.Level11,"等级11" },
            {CardLevel.Level12,"等级12" },
            {CardLevel.Level13,"等级13" },
            {CardLevel.Level14,"等级14" },
            {CardLevel.Level15,"等级15" },
            {CardLevel.Level16,"等级16" },
            {CardLevel.Level17,"等级17" },
            {CardLevel.Level18,"等级18" },
            {CardLevel.Level19,"等级19" },
            {CardLevel.Level20,"等级20" },
        };

        /// <summary>
        /// 会员卡升级时间条件
        /// </summary>
        public static Dictionary<UpGradeTimeCondition, string> UpGradeTimeConditionDict = new Dictionary<UpGradeTimeCondition, string>()
        {
            {UpGradeTimeCondition.AllTime,"无时间条件范围" },
            {UpGradeTimeCondition.RecentlyOneYear,"最近一年" },
        };

        /// <summary>
        /// 会员卡降级时间条件
        /// </summary>
        public static Dictionary<DeGradeTimeCondition, string> DeGradeTimeConditionDict = new Dictionary<DeGradeTimeCondition, string>()
        {
            {DeGradeTimeCondition.RecentlyOneYear,"最近一年" },
        };

        /// <summary>
        /// 会员卡升级积分条件
        /// </summary>
        public static Dictionary<UpGradeBonusCondition, string> UpGradeBonusConditionDict = new Dictionary<UpGradeBonusCondition, string>()
        {
            {UpGradeBonusCondition.BonusGreater,"获得积分大于等于" },
        };

        /// <summary>
        /// 会员卡降级积分条件
        /// </summary>
        public static Dictionary<DeGradeBonusCondition, string> DeGradeBonusConditionDict = new Dictionary<DeGradeBonusCondition, string>()
        {
            {DeGradeBonusCondition.BonusLess,"获得积分小于等于" },
        };


        #region 会员升降级条件V2

        /// <summary>
        /// 会员卡升级时间条件
        /// </summary>
        public static Dictionary<UpGradeTimeCondition, string> UpGradeTimeConditionDictV2 = new Dictionary<UpGradeTimeCondition, string>()
        {
            {UpGradeTimeCondition.AllTime,"无时间条件范围" },
            {UpGradeTimeCondition.CurrentDay,"当天" },
            {UpGradeTimeCondition.CurrentMonth,"当月" },
            {UpGradeTimeCondition.ForThreeMonth,"连续三个月" },
            {UpGradeTimeCondition.FiscalYear,"本财年" },
            {UpGradeTimeCondition.TotalYear,"办卡之日起" },
            {UpGradeTimeCondition.CurrentTotalYear,"变为当前等级之日起" },
            {UpGradeTimeCondition.RecentlyOneThirtyDays,"最近30天" },
            {UpGradeTimeCondition.RecentlyOneNinetyDays,"最近90天" },
            {UpGradeTimeCondition.RecentlyOne180Days,"最近180天" },
            {UpGradeTimeCondition.RecentlyOneYear,"最近一年" },
        };

        /// <summary>
        /// 会员卡降级时间条件
        /// </summary>
        public static Dictionary<DeGradeTimeCondition, string> DeGradeTimeConditionDictV2 = new Dictionary<DeGradeTimeCondition, string>()
        {
            {DeGradeTimeCondition.FiscalYear,"本财年" },
            {DeGradeTimeCondition.CurrentTotalYear,"变为当前等级之日起" },
        };

        /// <summary>
        /// 会员卡升级金额积分条件
        /// </summary>
        public static Dictionary<UpGradeCondition, string> UpGradeConditionDictV2 = new Dictionary<UpGradeCondition, string>()
        {
            {UpGradeCondition.BonusGreater,"获得积分值大于等于" },
            {UpGradeCondition.MoneyGreater,"消费金额大于等于" },
        };

        /// 会员卡升级金额积分条件
        /// </summary>
        public static Dictionary<UpGradeCondition, string> UpGradeConditionDict = new Dictionary<UpGradeCondition, string>()
        {
            {UpGradeCondition.BonusGreater,"获得积分值大于等于" },
            {UpGradeCondition.MoneyGreater,"消费金额大于等于" },
            {UpGradeCondition.ConsumeBonusGreater,"消费积分大于等于" },
            {UpGradeCondition.CumulativeConsumeBonus,"累计基础消费积分大于等于" },
            {UpGradeCondition.CumulativeVisitrate,"累计到访频次大于等于" },
        };

        public static Dictionary<GradeYearCondition, string> GradeYearConditionDictV2 = new Dictionary<GradeYearCondition, string>()
        {
            { GradeYearCondition.OneYear,"一年内"},
            { GradeYearCondition.TwoYear,"两年内"},
            { GradeYearCondition.ThreeYear,"三年内"},
            { GradeYearCondition.FourYear,"四年内"},
            { GradeYearCondition.FiveYear,"五年内"},
            { GradeYearCondition.ThreeMonth,"3个月内"},
            { GradeYearCondition.SixMonth,"6个月内"},
            { GradeYearCondition.NineMonth,"9个月内"},
        };

        public static Dictionary<GradeYearCondition, string> GradeYearConditionDictDe = new Dictionary<GradeYearCondition, string>()
        {
            { GradeYearCondition.OneYear,"一年内"},
            { GradeYearCondition.TwoYear,"两年内"},
            { GradeYearCondition.ThreeYear,"三年内"},
            { GradeYearCondition.FourYear,"四年内"},
            { GradeYearCondition.FiveYear,"五年内"},
            { GradeYearCondition.ThreeMonth,"3个月内"},
            { GradeYearCondition.SixMonth,"6个月内"},
            { GradeYearCondition.NineMonth,"9个月内"},
            { GradeYearCondition.CustomYear,"自定义年"},
            { GradeYearCondition.CustomMonth,"自定义月"},
            { GradeYearCondition.CustomDay,"自定义日"},
            { GradeYearCondition.CustomYearOnDate,"年后的指定日期"},
        };

        /// <summary>
        /// 会员卡降级积分条件
        /// </summary>
        public static Dictionary<DeGradeCondition, string> DeGradeConditionDictV2 = new Dictionary<DeGradeCondition, string>()
        {
            {DeGradeCondition.BonusLess,"获得积分值小于" },
            {DeGradeCondition.MoneyLess,"消费金额小于" },
            {DeGradeCondition.ConsumeTimeLess,"消费次数小于" }

        };
        /// <summary>
        /// 会员卡降级积分条件
        /// </summary>
        public static Dictionary<DeGradeCondition, string> DeGradeConditionDict = new Dictionary<DeGradeCondition, string>()
        {
            {DeGradeCondition.BonusLess,"获得积分值小于" },
            {DeGradeCondition.MoneyLess,"消费金额小于" },
            {DeGradeCondition.ConsumeTimeLess,"消费次数小于" },
            {DeGradeCondition.ConsumeBonusLess,"消费积分小于" },
            {DeGradeCondition.DayConsumeLess,"最高单日消费金额小于" },
            {DeGradeCondition.CumulativeConsumeBonus,"累计基础消费积分小于" },
            {DeGradeCondition.CumulativeVisitrate,"累计到访频次小于" },

        };
        #endregion

        #endregion

        #region 异步开卡状态
        /// <summary>
        /// 异步开卡状态
        /// </summary>
        public static Dictionary<SyncState, string> SyncStateDict = new Dictionary<SyncState, string>()
        {
            {SyncState.NotExis,"不存在" },
            {SyncState.Processing,"处理中" },
            {SyncState.Success,"成功" },
            {SyncState.Fail,"失败" },
        };

        /// <summary>
        /// 数据来源
        /// </summary>
        public static Dictionary<DataSource, string> DataSourceDict = new Dictionary<DataSource, string>()
        {
            {DataSource.Android,"安卓" },
            {DataSource.IOS,"苹果" },
            {DataSource.Web,"网站" },
            {DataSource.ShopDevice,"商家设备" },
            {DataSource.Weixin,"微信接口" },
            {DataSource.Portal,"Portal" },
            {DataSource.ManagementBackstage,"管理后台" }
        };
        #endregion

        #region 积分清零年
        public static Dictionary<BonusClearYear, string> BonusClearYearDict = new Dictionary<BonusClearYear, string>()
        {
            { BonusClearYear.CurrentYear,"本年度"},
            { BonusClearYear.LastYear,"去年"},
            { BonusClearYear.BeforeYear,"前年"}
        };
        #endregion

        #region 消费积分渠道
        /// <summary>
        /// 消费积分渠道
        /// </summary>
        public readonly static Dictionary<ConsBonusOrigin, string> OriginActionDict = new Dictionary<ConsBonusOrigin, string>()
        {
            { ConsBonusOrigin.BigPos,ConsBonusOrigin.BigPos.Description()},
            { ConsBonusOrigin.CRMRecord,ConsBonusOrigin.CRMRecord.Description()},
            { ConsBonusOrigin.PhotoBonus,ConsBonusOrigin.PhotoBonus.Description()},
            { ConsBonusOrigin.Pos,ConsBonusOrigin.Pos.Description()},
            { ConsBonusOrigin.CRM,ConsBonusOrigin.CRM.Description()},
            { ConsBonusOrigin.PosBox,ConsBonusOrigin.PosBox.Description()},
            { ConsBonusOrigin.PaPay,ConsBonusOrigin.PaPay.Description()},
            { ConsBonusOrigin.AliPay,ConsBonusOrigin.AliPay.Description()},
            { ConsBonusOrigin.MeiTuan,ConsBonusOrigin.MeiTuan.Description()},
            { ConsBonusOrigin.TMallCloudMall,ConsBonusOrigin.TMallCloudMall.Description()},
            { ConsBonusOrigin.WeiXinMall,ConsBonusOrigin.WeiXinMall.Description()},
            { ConsBonusOrigin.BonusMall,ConsBonusOrigin.BonusMall.Description()},
            { ConsBonusOrigin.PayBill,ConsBonusOrigin.PayBill.Description()},
            { ConsBonusOrigin.Yunshanfu,ConsBonusOrigin.Yunshanfu.Description()},
            { ConsBonusOrigin.AIPhotoBonus,ConsBonusOrigin.AIPhotoBonus.Description()},
            { ConsBonusOrigin.MeiTuanByMT,ConsBonusOrigin.MeiTuanByMT.Description()},
            { ConsBonusOrigin.MeiTuanByDP,ConsBonusOrigin.MeiTuanByDP.Description()},
            { ConsBonusOrigin.MTSHOP,ConsBonusOrigin.MTSHOP.Description()},
            { ConsBonusOrigin.DPSHOP,ConsBonusOrigin.DPSHOP.Description()},
            { ConsBonusOrigin.DouYinTuan,ConsBonusOrigin.DouYinTuan.Description()},
            { ConsBonusOrigin.DouYinLaiKe,ConsBonusOrigin.DouYinLaiKe.Description()}
        };

        #endregion

        #region 计算方式
        /// <summary>
        /// 计算方式（标准版的积分规则，区别于项目版 by liangjuntang 2015.10.13）
        /// </summary>
        public static Dictionary<Mc.ClientUser.Enum.MBonusComputingMode, string> MBonusComputingModeDict = new Dictionary<Mc.ClientUser.Enum.MBonusComputingMode, string>()
        {
            {Mc.ClientUser.Enum.MBonusComputingMode.Rounding, "四舍五入"},
            {Mc.ClientUser.Enum.MBonusComputingMode.CarryOn, "向上取整"},
            {Mc.ClientUser.Enum.MBonusComputingMode.LostSmallNum, "舍弃小数"},
            //{Mc.ClientUser.Enum.MBonusComputingMode.KeepSmallNum, "保留小数"}
        };
        #endregion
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
            {DataSource.AliPayNFC,"支付宝NFC" },
            {DataSource.Jd,"京东" },
            {DataSource.DouyinLaike,"抖音来客" }

        };
        #endregion

        #region Pos小票拍照积分

        /// <summary>
        /// 状态字典
        /// </summary>
        public readonly static Dictionary<PosTicketBonusStatus, string> CsTicketBonusStatusDict = new Dictionary<PosTicketBonusStatus, string>()
        {
            //{PosTicketBonusStatus.WaitApprove, "待审核"},
            {PosTicketBonusStatus.Approved,"处理成功"},
            //{PosTicketBonusStatus.Reject,"驳回"},
            {PosTicketBonusStatus.Approving,"处理中"},
            {PosTicketBonusStatus.Fail,"处理失败"},
        };
        #endregion

        #region 消费积分支付方式
        public readonly static Dictionary<ClientUser.Enum.PayType, string> ConsumePayType = new Dictionary<Enum.PayType, string>()
        {
            {Enum.PayType.Cash,Enum.PayType.Cash.Description() },
            {Enum.PayType.AliPay,Enum.PayType.AliPay.Description() },
            {Enum.PayType.WeiXin,Enum.PayType.WeiXin.Description() },
            {Enum.PayType.BankCard,Enum.PayType.BankCard.Description() },
            {Enum.PayType.PaPay,Enum.PayType.PaPay.Description() },
            {Enum.PayType.MeiTuan,Enum.PayType.MeiTuan.Description() },
            {Enum.PayType.QQPay,Enum.PayType.QQPay.Description() },
            {Enum.PayType.Unionpay,Enum.PayType.Unionpay.Description() },
            {Enum.PayType.Check,Enum.PayType.Check.Description() },
            {Enum.PayType.StoredCard,Enum.PayType.StoredCard.Description() },
            {Enum.PayType.Coupon,Enum.PayType.Coupon.Description() },
            {Enum.PayType.BaiTiao,Enum.PayType.BaiTiao.Description() },
            {Enum.PayType.Yunshanfu,Enum.PayType.Yunshanfu.Description() },
            {Enum.PayType.DCEP,Enum.PayType.DCEP.Description() },

            {Enum.PayType.Visa,Enum.PayType.Visa.Description() },
            {Enum.PayType.Master,Enum.PayType.Master.Description() },
            {Enum.PayType.Ammer,Enum.PayType.Ammer.Description() },
            {Enum.PayType.Douyin,Enum.PayType.Douyin.Description() },

            {Enum.PayType.Other,Enum.PayType.Other.Description() },
        };

        /// <summary>
        /// 支付方式字典（消费积分列表筛选条件）
        /// </summary>
        public readonly static Dictionary<ClientUser.Enum.PayType, string> ConsPayType = new Dictionary<Enum.PayType, string>()
        {
            {Enum.PayType.Cash,Enum.PayType.Cash.Description() },
            {Enum.PayType.AliPay,Enum.PayType.AliPay.Description() },
            {Enum.PayType.WeiXin,Enum.PayType.WeiXin.Description() },
            {Enum.PayType.BankCard,Enum.PayType.BankCard.Description() },
            {Enum.PayType.PaPay,Enum.PayType.PaPay.Description() },
            {Enum.PayType.MeiTuan,Enum.PayType.MeiTuan.Description() },
            {Enum.PayType.QQPay,Enum.PayType.QQPay.Description() },
            {Enum.PayType.Unionpay,Enum.PayType.Unionpay.Description() },
            {Enum.PayType.Check,Enum.PayType.Check.Description() },
            {Enum.PayType.StoredCard,Enum.PayType.StoredCard.Description() },
            {Enum.PayType.Coupon,Enum.PayType.Coupon.Description() },
            {Enum.PayType.BaiTiao,Enum.PayType.BaiTiao.Description() },
            {Enum.PayType.Yunshanfu,Enum.PayType.Yunshanfu.Description() },
            {Enum.PayType.DCEP,Enum.PayType.DCEP.Description() },

            {Enum.PayType.Visa,Enum.PayType.Visa.Description() },
            {Enum.PayType.Master,Enum.PayType.Master.Description() },
            {Enum.PayType.Ammer,Enum.PayType.Ammer.Description() },

            {Enum.PayType.Other,Enum.PayType.Other.Description() },
        };
        #endregion

        #region 消费优惠类型
        public readonly static Dictionary<ClientUser.Enum.PromotionType, string> ConsumePromotionType = new Dictionary<Enum.PromotionType, string>()
        {
            {Enum.PromotionType.Discount,Enum.PromotionType.Discount.Description() },
            {Enum.PromotionType.FullReduction,Enum.PromotionType.FullReduction.Description() },
            {Enum.PromotionType.RandomReduction,Enum.PromotionType.RandomReduction.Description() },
            {Enum.PromotionType.FreeShipping,Enum.PromotionType.FreeShipping.Description() },
            {Enum.PromotionType.PointDeduction,Enum.PromotionType.PointDeduction.Description() },
            {Enum.PromotionType.Coupon,Enum.PromotionType.Coupon.Description() },
            {Enum.PromotionType.Other,Enum.PromotionType.Other.Description() },
        };
        #endregion

        #region 猫酷AI小票审核平台-商户积分规则类型
        public readonly static Dictionary<Enum.ShopBonusRuleType, string> McShopBonusRuleTypeDict = new Dictionary<ShopBonusRuleType, string>()
        {
            {Enum.ShopBonusRuleType.NotInvoiceBonus,Enum.ShopBonusRuleType.NotInvoiceBonus.Description() },
            {Enum.ShopBonusRuleType.InvoiceBonus,Enum.ShopBonusRuleType.InvoiceBonus.Description() },
            {Enum.ShopBonusRuleType.NotInvoiceAutoBonus,Enum.ShopBonusRuleType.NotInvoiceAutoBonus.Description() },
            {Enum.ShopBonusRuleType.ComplexRule,Enum.ShopBonusRuleType.ComplexRule.Description() },
        };
        #endregion

        #region 积分审核状态 old
        //public readonly static Dictionary<Enum.BonusVerifyStatus, string> BonusVerifyStatusDict = new Dictionary<BonusVerifyStatus, string>()
        //{
        //    {Enum.BonusVerifyStatus.Normal,Enum.BonusVerifyStatus.Normal.Description() },
        //    {Enum.BonusVerifyStatus.Verified,Enum.BonusVerifyStatus.Verified.Description() },
        //    {Enum.BonusVerifyStatus.WaitVerify,Enum.BonusVerifyStatus.WaitVerify.Description() },
        //    {Enum.BonusVerifyStatus.Closed,Enum.BonusVerifyStatus.Closed.Description() },
        //    //{Enum.BonusVerifyStatus.Invalid,Enum.BonusVerifyStatus.Invalid.Description() },
        //};
        #endregion

        #region 积分审核状态
        public readonly static Dictionary<int, string> BonusVerifyStatusDict = new Dictionary<int, string>()
        {
            {(int)Enum.BonusVerifyStatus.Normal,Enum.BonusVerifyStatus.Normal.Description() },
            {(int)Enum.BonusVerifyStatus.Verified,Enum.BonusVerifyStatus.Verified.Description() },
            {(int)Enum.BonusVerifyStatus.WaitVerify,Enum.BonusVerifyStatus.WaitVerify.Description() },
            {(int)Enum.BonusVerifyStatus.Closed,Enum.BonusVerifyStatus.Closed.Description() },
            //数据状态“已作废”与积分审核状态拼在一起
            {100,"已作废"},
        };
        #endregion

        #region 异步处理状态
        public readonly static Dictionary<int, string> BonusAsyncStatusDict = new Dictionary<int, string>()
        {
            {(int)Enum.BonusAsyncStatus.None,Enum.BonusAsyncStatus.None.Description() },
            {(int)Enum.BonusAsyncStatus.Sucess,Enum.BonusAsyncStatus.Sucess.Description() },
            {(int)Enum.BonusAsyncStatus.Wait,Enum.BonusAsyncStatus.Wait.Description() },
            {(int)Enum.BonusAsyncStatus.Processing,Enum.BonusAsyncStatus.Processing.Description() },
            {(int)Enum.BonusAsyncStatus.Fail,Enum.BonusAsyncStatus.Fail.Description() }
        };
        #endregion

        #region 注销方式

        /// <summary>
        /// 状态字典
        /// </summary>
        public readonly static Dictionary<UserLoginOffWays, string> LoginOffWaysDict = new Dictionary<UserLoginOffWays, string>()
        {
             {UserLoginOffWays.Unknown, "未知"},
            {UserLoginOffWays.UserInitiative, "用户C端主动"},
            {UserLoginOffWays.InterfaceCall,"接口调用"},
            {UserLoginOffWays.Mp,"后台注销"}
        };
        #endregion
    }
}
