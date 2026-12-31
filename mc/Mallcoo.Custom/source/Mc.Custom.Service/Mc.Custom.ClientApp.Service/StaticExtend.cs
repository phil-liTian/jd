using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service
{
    public static class StaticExtend
    {
        public static  string EducationStr(this Mc.ClientUser.Service.ContractModel.UserCModel userCModel)
        {
            string result = string.Empty;
            switch (userCModel.Education)
            {
                case ClientUser.Enum.Education.Doctor:
                    result = "博士";
                    break;
                case ClientUser.Enum.Education.HighSchool:
                    result = "高中";
                    break;
                case ClientUser.Enum.Education.JuniorCollege:
                    result = "专科";
                    break;
                case ClientUser.Enum.Education.MiddleSchool:
                    result = "初中";
                    break;
                case ClientUser.Enum.Education.Postgraduate:
                    result = "研究生";
                    break;
                case ClientUser.Enum.Education.Secret:
                    result = "保密";
                    break;
                case ClientUser.Enum.Education.Unergraduate:
                    result = "本科";
                    break;
            }
            return result;
        }
        public static string IncomeStr(this Mc.ClientUser.Service.ContractModel.UserCModel userCModel)
        {
            string result = string.Empty;
            switch (userCModel.Income)
            {
                case ClientUser.Enum.Income.EightFifteen:
                    result = "8000-15000";
                    break;
                case ClientUser.Enum.Income.FifteenTwentyFive:
                    result = "15000-25000";
                    break;
                case ClientUser.Enum.Income.FiveEight:
                    result = "5000-80000";
                    break;
                case ClientUser.Enum.Income.HighTwentyFive:
                    result = "25000以上";
                    break;
                case ClientUser.Enum.Income.LessThree:
                    result = "3000一下";
                    break;
                case ClientUser.Enum.Income.Secret:
                    result = "保密";
                    break;
                case ClientUser.Enum.Income.ThreeFive:
                    result = "3000-5000";
                    break;
            }
            return result;

        }

        /// <summary>
        /// 省市区域{"ProvinceID":1,"CityID":2,"DistrictsID":3,"Province":"省","City":"市","Districts":"区"}
        /// </summary>
        /// <param name="userCModel"></param>
        /// <returns></returns>
        public static Dictionary<string, string> AddressDetail(this Mc.ClientUser.Service.ContractModel.UserCModel userCModel)
        {
            string json = userCModel.ProvincialAreas + "";
            if (!string.IsNullOrEmpty(json))
            {
               return Newtonsoft.Json.JsonConvert.DeserializeObject<Dictionary<string,string>>(json);
            }
            return null;
        }

        public static string GenderStr(this Mc.ClientUser.Service.ContractModel.UserCModel userCModel)
        {
            string result = string.Empty;
            switch (userCModel.Gender_New)
            {
                case Mall.Enum.GenderType.Female:
                    result = "2";
                    break;
                case Mall.Enum.GenderType.Male:
                    result = "1";
                    break;
                case Mall.Enum.GenderType.Unknown:
                    result = "3";
                    break;
            }
            return result;
        }


        public static string StatusStr(this Mc.ClientUser.Service.ContractModel.MallCardCModel mallCardCModel,int status=0)
        {
            string result = string.Empty;

            switch (status)
            {
                case 0:
                    switch (mallCardCModel.Status)
                    {
                        case Mall.Enum.Status.Deleted:
                            result = "3";
                            break;
                        case Mall.Enum.Status.Freezed:
                            result = "2";
                            break;
                        case Mall.Enum.Status.Normal:
                            result = "1";
                            break;
                    }
                    break;
                case 1:
                    switch (mallCardCModel.Status)
                    {
                        case Mall.Enum.Status.Deleted:
                            result = "已删除";
                            break;
                        case Mall.Enum.Status.Freezed:
                            result = "已冻结";
                            break;
                        case Mall.Enum.Status.Normal:
                            result = "正常";
                            break;
                    }
                    break;
            }
            return result;
        }

        public static string BonusActionStr(this ContractModel.SubMQConsumeBonus subMQConsumeBonus)
        {
            string result = "";
            switch (subMQConsumeBonus.BonusAction)
            {
                case ClientUser.Enum.BonusAction.Cost:
                    result = "1";
                    break;
                case ClientUser.Enum.BonusAction.Cost_Return:
                    result = "2";
                    break;
                default:
                    result = "0";
                    break;
            }
            return result;
        }
        public static string BonusActionStr(this ContractModel.MallCard.MQBonusChangeModel subMQConsumeBonus)
        {
            string result = "";
            ClientUser.Enum.BonusAction bonusAction = (ClientUser.Enum.BonusAction)subMQConsumeBonus.BonusAction;
            switch (bonusAction)
            {
                case ClientUser.Enum.BonusAction.BonusClear_Redu:
                    result = "8";
                    break;
                case ClientUser.Enum.BonusAction.Manual:
                    result = "9";
                    break;
                case ClientUser.Enum.BonusAction.NewUser:
                    result = "10";
                    break;
                case ClientUser.Enum.BonusAction.Cost:
                    result = "15";
                    break;
                case ClientUser.Enum.BonusAction.CostScan:
                    result = "16";
                    break;
                case ClientUser.Enum.BonusAction.CostPhotograph:
                    result = "17";
                    break;
                case ClientUser.Enum.BonusAction.Game:
                    result = "18";
                    break;
                case ClientUser.Enum.BonusAction.Lottery:
                    result = "19";
                    break;
                case ClientUser.Enum.BonusAction.SignIn:
                    result = "20";
                    break;
                case ClientUser.Enum.BonusAction.Activity:
                    result = "21";
                    break;
                case ClientUser.Enum.BonusAction.Groupon:
                    result = "22";
                    break;
                case ClientUser.Enum.BonusAction.MobileVeryCode:
                    result = "24";
                    break;
                case ClientUser.Enum.BonusAction.PersonInfo:
                    result = "25";
                    break;
                case ClientUser.Enum.BonusAction.Question:
                    result = "26";
                    break;
                case ClientUser.Enum.BonusAction.Cost_Rede:
                    result = "29";
                    break;
                case ClientUser.Enum.BonusAction.Comment:
                    result = "31";
                    break;
                case ClientUser.Enum.BonusAction.UseCoupon:
                    result = "32";
                    break;
                case ClientUser.Enum.BonusAction.UseGrouponCoupon:
                    result = "33";
                    break;
                case ClientUser.Enum.BonusAction.GiftReturn:
                    result = "35";
                    break;
                case ClientUser.Enum.BonusAction.FullGift:
                    result = "36";
                    break;
                case ClientUser.Enum.BonusAction.PromotionReward:
                    result = "37";
                    break;
                case ClientUser.Enum.BonusAction.MemberRights:
                    result = "38";
                    break;
                case ClientUser.Enum.BonusAction.TaskReward:
                    result = "39";
                    break;
                case ClientUser.Enum.BonusAction.SignIn_ForOther:
                    result = "40";
                    break;
                case ClientUser.Enum.BonusAction.MergeMallCard:
                    result = "41";
                    break;
                case ClientUser.Enum.BonusAction.BookParking:
                    result = "42";
                    break;
                case ClientUser.Enum.BonusAction.BookParkingExtend:
                    result = "43";
                    break;
                case ClientUser.Enum.BonusAction.Cost_Return:
                    result = "44";
                    break;
                case ClientUser.Enum.BonusAction.FullGift_Return:
                    result = "45";
                    break;
                case ClientUser.Enum.BonusAction.BookParking_Return:
                    result = "46";
                    break;
                case ClientUser.Enum.BonusAction.BookParkingExtend_Return:
                    result = "47";
                    break;
                case ClientUser.Enum.BonusAction.PromotionReward_Return:
                    result = "48";
                    break;
                case ClientUser.Enum.BonusAction.OffLine:
                    result = "49";
                    break;
                case ClientUser.Enum.BonusAction.Gift_Redu:
                    result = "50";
                    break;
                case ClientUser.Enum.BonusAction.Product_Redu:
                    result = "51";
                    break;
                case ClientUser.Enum.BonusAction.Activity_Redu:
                    result = "52";
                    break;
                case ClientUser.Enum.BonusAction.Game_Redu:
                    result = "53";
                    break;
                case ClientUser.Enum.BonusAction.ParkCoupon_Redu:
                    result = "54";
                    break;
                case ClientUser.Enum.BonusAction.CashCoupon_Redu:
                    result = "55";
                    break;
                case ClientUser.Enum.BonusAction.MovieTicket_Redu:
                    result = "56";
                    break;
                case ClientUser.Enum.BonusAction.ProductReservation_Redu:
                    result = "57";
                    break;
                case ClientUser.Enum.BonusAction.ServiceReservation_Redu:
                    result = "58";
                    break;
                case ClientUser.Enum.BonusAction.ParkFee_Redu:
                    result = "59";
                    break;
                case ClientUser.Enum.BonusAction.Groupon_Redu:
                    result = "60";
                    break;
                case ClientUser.Enum.BonusAction.Auction_Redu:
                    result = "61";
                    break;
                case ClientUser.Enum.BonusAction.Lottery_Redu:
                    result = "62";
                    break;
                case ClientUser.Enum.BonusAction.FullGift_Redu:
                    result = "64";
                    break;
                case ClientUser.Enum.BonusAction.ResBookingSeat_Redu:
                    result = "65";
                    break;
                case ClientUser.Enum.BonusAction.ResQueue_Redu:
                    result = "66";
                    break;
                case ClientUser.Enum.BonusAction.BonusCoupon_Redu:
                    result = "67";
                    break;
                case ClientUser.Enum.BonusAction.Tmall_Redu:
                    result = "68";
                    break;
                case ClientUser.Enum.BonusAction.Activity_Redu_Return:
                    result = "69";
                    break;
                case ClientUser.Enum.BonusAction.Product_Redu_Return:
                    result = "70";
                    break;
                case ClientUser.Enum.BonusAction.FullGift_Redu_Return:
                    result = "71";
                    break;
                case ClientUser.Enum.BonusAction.ResBookingSeat_Redu_Return:
                    result = "72";
                    break;
                case ClientUser.Enum.BonusAction.ResQueue_Redu_Return:
                    result = "73";
                    break;
                case ClientUser.Enum.BonusAction.ParkFee_Redu_Return:
                    result = "74";
                    break;
                case ClientUser.Enum.BonusAction.ParkFeeMianmi_Redu_Return:
                    result = "75";
                    break;
                case ClientUser.Enum.BonusAction.Tmall_Redu_Return:
                    result = "76";
                    break;
                case ClientUser.Enum.BonusAction.MovieTicket_Redu_Return:
                    result = "77";
                    break;
                case ClientUser.Enum.BonusAction.Groupon_Redu_Return:
                    result = "78";
                    break;
                case ClientUser.Enum.BonusAction.Others:
                    result = "79";
                    break;
            }
            return result;
        }
        public static string DataSourceStr(this Mc.ClientUser.Service.ContractModel.MallCardCModel mallCardCModel)
        {
            string result = "";
            switch (mallCardCModel.DataSource)
            {
                case Mall.Enum.DataSource.Weixin:
                    result = "2";
                    break;
                case Mall.Enum.DataSource.MiniWeixin:
                    result = "3";
                    break;
                case Mall.Enum.DataSource.Web:
                    result = "5";
                    break;
                case  Mall.Enum.DataSource.AliPay:
                    result = "6";
                    break;
                case Mall.Enum.DataSource.Portal:
                    result = "7";
                    break;
                case Mall.Enum.DataSource.Android:
                case Mall.Enum.DataSource.CMB:
                case Mall.Enum.DataSource.IOS:
                case Mall.Enum.DataSource.JiKeKuaiYingYong:
                case Mall.Enum.DataSource.MeiTuan:
                case Mall.Enum.DataSource.Meiwei:
                case Mall.Enum.DataSource.Park_ChenWan:
                case Mall.Enum.DataSource.PinganFU:
                case Mall.Enum.DataSource.ShopDevice:
                case Mall.Enum.DataSource.Taobao:
                case Mall.Enum.DataSource.WeixinCard:
                    result = "9";
                    break;
            }
            return result;
        }
    }
}
