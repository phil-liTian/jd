using Mc.ClientUser.Enum;
using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Service.Basic
{
    /// <summary>
    /// 基础数据
    /// </summary>
    public class DataDict
    {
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
        public readonly static Dictionary<int, string> IsPostalDicts = new Dictionary<int, string>()
        {
             {1,"是"},
             {0,"否"}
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

        public readonly static Dictionary<Constellation, string> ConstellationDicts = new Dictionary<Constellation, string>()
        {
             {Constellation.Ari,"白羊座（3.21-4.19）"},
             {Constellation.Tau,"金牛座（4.20-5.20）"},
             {Constellation.Gem,"双子座（5.21-6.21）"},
             {Constellation.Can,"巨蟹座（6.22-7.22）"},
             {Constellation.Leo,"狮子座（7.23-8.22）"},
             {Constellation.Vir,"处女座（8.23-9.22）"},
             {Constellation.Lib,"天秤座（9.23-10.23）"},
             {Constellation.Sco,"天蝎座（10.24-11.22）"},
             {Constellation.Sag,"射手座（11.23-12.21）"},
             {Constellation.Cap,"摩羯座（12.22-1.19）"},
             {Constellation.Aqu,"水瓶座（1.20-2.18）"},
             {Constellation.Pis,"双鱼座（2.19-3.20）"},
        };

    }
}
