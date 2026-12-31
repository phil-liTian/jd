using Mc.Custom.ClientApp.Service.ContractModel.MallCard;

namespace Mc.Custom.ClientApp.Service.Util
{
    /// <summary>
    /// 
    /// </summary>
    public static class CommonExtend
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="conveyance"></param>
        /// <param name="metro"></param>
        /// <param name="bus"></param>
        /// <param name="car"></param>
        /// <param name="bike"></param>
        /// <param name="walk"></param>
        /// <param name="def"></param>
        /// <returns></returns>
        public static string McToConveyance(this Mc.ClientUser.Enum.Conveyance? conveyance, string metro = "地铁", string bus = "公交", string car = "自驾", string bike = "骑行", string walk = "步行", string def = "")
        {
            if (!conveyance.HasValue)
            {
                return def;
            }
            switch (conveyance)
            {
                case ClientUser.Enum.Conveyance.Metro:
                    return metro;
                case ClientUser.Enum.Conveyance.Bus:
                    return bus;
                case ClientUser.Enum.Conveyance.Car:
                    return car;
                case ClientUser.Enum.Conveyance.Bike:
                    return bike;
                case ClientUser.Enum.Conveyance.Walk:
                    return walk;
                default:
                    return def;
            }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="hasChildren"></param>
        /// <param name="yes"></param>
        /// <param name="no"></param>
        /// <param name="secret"></param>
        /// <param name="def"></param>
        /// <returns></returns>
        public static string McToHasChildren(this Mc.ClientUser.Enum.HasChildren? hasChildren, string yes = "是", string no = "否", string secret = "保密", string def = "")
        {
            if (!hasChildren.HasValue)
            {
                return def;
            }
            switch (hasChildren)
            {
                case ClientUser.Enum.HasChildren.Yes:
                    return yes;
                case ClientUser.Enum.HasChildren.No:
                    return no;
                case ClientUser.Enum.HasChildren.Secret:
                    return secret;
                default:
                    return def;
            }

        }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public static string ToSourceOfRegistration(this Mc.Mall.Enum.DataSource? source, string def = "", string ali = "", string Android = "", string CMB = "", string IOS = "", string JiKeKuaiYingYong = "", string MeiTuan = "", string Meiwei = "", string MiniWeixin = "")
        {
            if (!source.HasValue)
            {
                return def;
            }
            switch (source)
            {
                case Mc.Mall.Enum.DataSource.AliPay:
                    return ali;
                case Mc.Mall.Enum.DataSource.Android:
                    return ali;
                case Mc.Mall.Enum.DataSource.CMB:
                    return ali;
                case Mc.Mall.Enum.DataSource.IOS:
                    return ali;
                case Mc.Mall.Enum.DataSource.JiKeKuaiYingYong:
                    return ali;
                case Mc.Mall.Enum.DataSource.MeiTuan:
                    return ali;
                case Mc.Mall.Enum.DataSource.Meiwei:
                    return ali;
                case Mc.Mall.Enum.DataSource.MiniWeixin:
                    return ali;
                default:
                    return def;
            }
        }

        /// <summary>
        /// 证件类型转换
        /// </summary>
        /// <param name="credentials"></param>
        /// <param name="none">未配置</param>
        /// <param name="IDCard">身份证</param>
        /// <param name="Officer">军官证</param>
        /// <param name="Passport">护照</param>
        /// <param name="Hangkong">港澳通</param>
        /// <param name="Taiwan">台湾居民证</param>
        /// <param name="Other">其他</param>
        /// <returns></returns>
        public static string ToCredentialsType(this Mc.Mall.Enum.CredentialsType credentials, string none = "", string IDCard = "", string Officer = "", string Passport = "", string Hangkong = "", string Taiwan = "", string Other = "", string def = "")
        {
            switch (credentials)
            {
                case Mall.Enum.CredentialsType.Nil:
                    return none;
                case Mall.Enum.CredentialsType.IDCard:
                    return IDCard;
                case Mall.Enum.CredentialsType.Officer:
                    return Officer;
                case Mall.Enum.CredentialsType.Passport:
                    return Passport;
                case Mall.Enum.CredentialsType.HangkongAndMacaoResidentPass:
                    return Hangkong;
                case Mall.Enum.CredentialsType.TaiwanResidentPass:
                    return Taiwan;
                case Mall.Enum.CredentialsType.Other:
                    return Other;
                default:
                    return def;
            }
        }

        /// <summary>
        /// 开卡时间
        /// </summary>
        /// <param name="openMallCard"></param>
        /// <param name="format"></param>
        /// <returns></returns>
        public static string ToApplyTime(this MQOpenOrBindingMallCardModel openMallCard, string format = "yyyy-MM-dd")
        {
            if (openMallCard.ApplyTime.HasValue)
            {
                return openMallCard.ApplyTime.Value.ToString(format);
            }
            if (openMallCard.SyncTime.HasValue)
            {
                return openMallCard.SyncTime.Value.ToString(format);
            }
            return openMallCard.CreateTime.ToString(format);
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="gender"></param>
        /// <param name="Male"></param>
        /// <param name="Female"></param>
        /// <param name="Unknown"></param>
        /// <param name="defValue"></param>
        /// <returns></returns>
        public static string ToGender(this Mall.Enum.GenderType? gender, string Male = "0", string Female = "1", string Unknown = "", string defValue = "")
        {
            if (!gender.HasValue)
            {
                return defValue;
            }
            switch (gender)
            {
                case Mall.Enum.GenderType.Unknown:
                    return Unknown;
                case Mall.Enum.GenderType.Male:
                    return Male;
                case Mall.Enum.GenderType.Female:
                    return Female;
                default:
                    return defValue;
            }
        }

    }
}
