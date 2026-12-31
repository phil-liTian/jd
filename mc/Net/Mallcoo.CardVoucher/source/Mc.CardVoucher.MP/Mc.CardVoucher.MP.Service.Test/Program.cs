using Mc.CardVoucher.ContractModel.DTO.OpenAPI;
using Mc.CardVoucher.Entity;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Management;
using System.Net.Http;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;

namespace Mc.CardVoucher.MP.Service.Test
{
    class Program
    {
        //private static BasicinfoService basicinfoService = new BasicinfoService();
        //private static ThirdPartyVCodeService tpvcService = new ThirdPartyVCodeService();
        //private static PutInChannelService picService = new PutInChannelService();
        ///// <summary>
        ///// 核销统计服务
        ///// </summary>
        //private static VerifyStatisticsService vsService = new VerifyStatisticsService();
        ///// <summary>
        ///// 卡券信息服务
        ///// </summary>
        //private static CardVoucherInfoService cviService = new CardVoucherInfoService();
        //private static CMSService cmsService = new CMSService();

        /// <summary> 
        /// 取得本周星期几是哪一天
        /// </summary> 
        /// <param name="someDate">该周中任意一天</param> 
        /// <param name="day">星期几(1-7)</param> 
        /// <returns>返回礼拜日日期，后面的具体时、分、秒和传入值相等</returns> 
        public static DateTime GetSundayDate(DateTime someDate, int day)
        {
            int i = someDate.DayOfWeek - DayOfWeek.Sunday;
            if (i != 0) i = day - i;// 因为枚举原因，Sunday排在最前，相减间隔要被7减。 
            TimeSpan ts = new TimeSpan(i, 0, 0, 0);
            return someDate.Add(ts);
        }

        private static string GenerateStringID()
        {
            long i = 1;
            foreach (byte b in Guid.NewGuid().ToByteArray())
            {
                i *= ((int)b + 1);
            }
            return string.Format("{0:x}", i - DateTime.Now.Ticks);
        }



        static void Main(string[] args)
        {
            var picmid = Mc.Web.Util.EncryptHelper.DES3Decrypt("+F+Jylm8Ia2YvVIqU8ru0gv5cz9aNvqNRsDdncXeTQk=");
            string q1 = "2017-4-10";

            var number1 = DateTime.Now.Date - Convert.ToDateTime(q1).Date;

            if (Convert.ToDateTime("2017-03-01 00:00:00") > DateTime.Now)
            {
                ;
            }

            var lkjl = Mc.Web.Util.EncryptHelper.DesDecrypt("nutBHdzbHMBvmwJQGCf2+w==", "84b468c362f72299");

            var str01 = "/user/oauth/v1/gettoken/byticket/";
            if (Regex.IsMatch(str01, @"[/v]\d[/]"))
            {
                ;
            }

            var aaaaa = DateTime.Now.AddMinutes(-1) - DateTime.Now;
            var sdfsf = DateTime.Now.Date.AddDays(7);


            //GetMultiCouponParam param = new GetMultiCouponParam();
            //param.UserList.Add(new GetCoupon_UserInfo() { BussinessID = "abc", TraceID = Guid.NewGuid().ToString("N"), OpenID = 1, PICMID = Guid.NewGuid().ToString("N"), NickName = "测试用户01" });
            //param.UserList.Add(new GetCoupon_UserInfo() { BussinessID = "abc", TraceID = Guid.NewGuid().ToString("N"), OpenID = 2, PICMID = Guid.NewGuid().ToString("N"), NickName = "测试用户02" });
            //var jsonparam = Newtonsoft.Json.JsonConvert.SerializeObject(param);



            List<long> list1 = new List<long>() { 1, 2, 3, 4, 5, 6, 7, 8, 9 };

            var alist1 = list1.Where(p => p == 99).ToList();

            var alist = list1.Where(p => p == 99).ToList()[0];

            List<long> list2 = new List<long>() { 1, 3, 5, 7, 9 };

            var list3 = list1.Except(list2).ToList();

            bool? isa = null;



            if (isa.HasValue || true)
            {
                ;
            }

            var a = DateTime.Now.TimeOfDay;
            var b = TimeSpan.Parse("00:15:00");
            if (a >= b)
            {
                ;
            }



            var url = string.Format("{0}mp/GetWxConfig", "http://home.api10-t.mallcoo.cn/");
            var handler = new HttpClientHandler() { AutomaticDecompression = System.Net.DecompressionMethods.GZip };
            string appid = string.Empty;
            string noncestr = string.Empty;
            string timestamp = string.Empty;
            string signature = string.Empty;
            using (var http = new HttpClient(handler))
            {
                var content = new FormUrlEncodedContent(new Dictionary<string, string>()
                {
                    {"MallID", "10008"},
                    {"SigUrl", "http://home.m-t.mallcoo.cn"}
                });

                //await异步等待回应
                var response = http.PostAsync(new Uri(url), content).Result;
                var result = response.Content.ReadAsStringAsync().Result;
                int m = JObject.Parse(result).Value<int>("m");
                if (m == 1)
                {
                    object d = JObject.Parse(result).Value<object>("d");
                    appid = JObject.Parse(d.ToString()).Value<string>(nameof(appid));
                    noncestr = JObject.Parse(d.ToString()).Value<string>(nameof(noncestr));
                    timestamp = JObject.Parse(d.ToString()).Value<string>(nameof(timestamp));
                    signature = JObject.Parse(d.ToString()).Value<string>(nameof(signature));
                }
            }


            var guid = System.Guid.NewGuid().ToString("N");

            #region 大POS盒子数据加解密及向量生成测试

            //私钥
            string privateKey = Mc.Util.GUDIHelper.GetBy32();
            Console.WriteLine("私钥：" + privateKey);
            //公钥
            string publicKey = Mc.Util.GUDIHelper.GetBy6();
            Console.WriteLine("公钥：" + publicKey);
            Console.WriteLine("");
            Console.WriteLine("");
            string posID = "2657595862531542";

            //待加密数据
            string DecryptString = "{a:10010,b:35624,c:99999,d:2016-07-21 14:02:05,e:7532659841256}";
            string DecryptString2 = "?a=10010&b=35624&c=2657595862531542&d=8652&e=2016-08-01 16:33:58&f=7532659841256";

            string Key1 = Mc.Web.Util.EncryptHelper.MD5EncryptTo16(privateKey) + Mc.Web.Util.EncryptHelper.MD5EncryptTo16(posID);

            //生成向量
            RijndaelManaged rijndaelCipher = new RijndaelManaged();
            rijndaelCipher.Key = Convert.FromBase64String(privateKey);
            rijndaelCipher.GenerateIV();
            var iv = rijndaelCipher.IV;
            string ivstr1 = "byte[] iv = { ";

            foreach (var item in iv)
            {
                ivstr1 += item.ToString() + ", ";
            }
            ivstr1 = ivstr1.Substring(0, ivstr1.Length - 2) + " }";
            Console.WriteLine("AES向量（16+16）：" + ivstr1);
            //加密后数据
            var dataEncrypt1 = Mc.Web.Util.EncryptHelper.AESEncrypt(DecryptString, Key1, iv);
            //编码后数据
            var dataEncode1 = System.Web.HttpUtility.UrlEncode(dataEncrypt1);
            //解密后数据
            var data1 = Mc.Web.Util.EncryptHelper.AESDecrypt(dataEncrypt1, Key1, iv);

            Console.WriteLine("加密Key（16+16）：" + Key1);
            Console.WriteLine("待加密数据（16+16）：" + DecryptString);
            Console.WriteLine("AES加密后数据（16+16）：" + dataEncrypt1);
            Console.WriteLine("AES编码后数据（16+16）：" + dataEncode1);
            Console.WriteLine("AES解密后数据（16+16）：" + data1);

            dataEncrypt1 = Mc.Web.Util.EncryptHelper.DesEncrypt(DecryptString, Key1);
            dataEncode1 = System.Web.HttpUtility.UrlEncode(dataEncrypt1);
            data1 = Mc.Web.Util.EncryptHelper.DesDecrypt(dataEncrypt1, Key1);
            Console.WriteLine("");
            Console.WriteLine("");
            Console.WriteLine("DES加密后数据（16+16）：" + dataEncrypt1);
            Console.WriteLine("DES编码后数据（16+16）：" + dataEncode1);
            Console.WriteLine("DES解密后数据（16+16）：" + data1);

            //#####################################################
            Console.WriteLine("");
            Console.WriteLine("################################");
            Console.WriteLine("");

            var Key2 = Mc.Web.Util.EncryptHelper.MD5EncryptTo32(privateKey);

            RijndaelManaged rijndaelCipher2 = new RijndaelManaged();
            rijndaelCipher2.Key = Convert.FromBase64String(privateKey);
            rijndaelCipher2.GenerateIV();
            var iv2 = rijndaelCipher2.IV;
            string ivstr2 = "byte[] iv = { ";
            foreach (var item in iv2)
            {
                ivstr2 += item.ToString() + ", ";
            }
            ivstr2 = ivstr2.Substring(0, ivstr2.Length - 2) + " }";
            Console.WriteLine("AES向量（32）：" + ivstr2);
            //加密后数据
            var dataEncrypt2 = Mc.Web.Util.EncryptHelper.AESEncrypt(DecryptString, Key2, iv2);
            //编码后数据
            var dataEncode2 = System.Web.HttpUtility.UrlEncode(dataEncrypt2);
            //解密后数据
            var data2 = Mc.Web.Util.EncryptHelper.AESDecrypt(dataEncrypt2, Key2, iv2);

            Console.WriteLine("加密Key（32）：" + Key2);
            Console.WriteLine("待加密数据（32）：" + DecryptString);
            Console.WriteLine("AES加密后数据（32）：" + dataEncrypt2);
            Console.WriteLine("AES编码后数据（32）：" + dataEncode2);
            Console.WriteLine("AES解密后数据（32）：" + data2);

            dataEncrypt2 = Mc.Web.Util.EncryptHelper.DesEncrypt(DecryptString, Key2);
            dataEncode2 = System.Web.HttpUtility.UrlEncode(dataEncrypt2);
            data2 = Mc.Web.Util.EncryptHelper.DesDecrypt(dataEncrypt2, Key2);
            Console.WriteLine("");
            Console.WriteLine("");
            Console.WriteLine("DES加密后数据（32）：" + dataEncrypt2);
            Console.WriteLine("DES编码后数据（32）：" + dataEncode2);
            Console.WriteLine("DES解密后数据（32）：" + data2);

            #endregion







            string guid1 = Convert.ToBase64String(Guid.NewGuid().ToByteArray()).TrimEnd('=').Replace("/", "_").Replace("+", "-");

            //string guid2 = Program.GenerateStringID();

            //var EnableTime = DateTime.Now.Date.AddDays(0);
            //var OverdueTime = DateTime.Now.Date.AddDays(0 + 30).AddSeconds(-1);


            //Dictionary<string, string> dic = new Dictionary<string, string>();
            //dic.Add("mallcoo", "http://www.mallcoo.cn");
            //dic.Add("baidu", "http://www.baidu.com");

            //var json = Newtonsoft.Json.JsonConvert.SerializeObject(dic);

            //var jsonData = Newtonsoft.Json.JsonConvert.DeserializeObject<Dictionary<string, string>>(json);

            //var ts = new TimeSpan(1, 0, 0);
            //var time = ts.ToString();
            //var timeStr = time.Substring(0, time.Length - 3);

            //var pwd0 = Mc.Web.Util.XSSHelper.XSSFilter("aa<");

            //var tpvc__ = new ThirdPartyVCode();
            //tpvc__.BatchNumber = "a";
            //tpvc__.DeleteName = "b";
            //tpvc__.ImportName = "c";
            //tpvc__.RuleNo = "d";
            //tpvc__.VCode = "e";
            //var t = typeof(ThirdPartyVCode);

            //PropertyInfo[] myPropertyInfo;
            //myPropertyInfo = t.GetProperties();

            //for (int i = 0; i < myPropertyInfo.Length; i++)
            //{
            //    if (myPropertyInfo[i].PropertyType.Name == nameof(System.String))
            //    {
            //        ;
            //    }
            //}

            //TimeSpan ts0 = new TimeSpan(23, 59, 0);

            //TimeSpan ts1 = new TimeSpan();

            //List<string> a = new List<string>() { "1", "2", "3", "6", "8", "7" };
            //List<string> b = new List<string>() { "1", "2", "3", "4", "5", "6" };
            //List<string> c = b.Except(a).ToList();

            //var date0 = DateTime.Now;

            //var date1 = GetSundayDate(date0, 1);//星期一
            //var date2 = GetSundayDate(date0, 2);//星期二
            //var date3 = GetSundayDate(date0, 3);//星期三
            //var date4 = GetSundayDate(date0, 4);//星期四
            //var date5 = GetSundayDate(date0, 5);//星期五
            //var date6 = GetSundayDate(date0, 6);//星期六
            //var date7 = GetSundayDate(date0, 7);//星期日


            //var cscmList = new List<ContractModel.DTO.Lapp.CouponSearchCriteriaRequest>();
            //for (int i = 0; i < 10; i++)
            //{
            //    cscmList.Add(new ContractModel.DTO.Lapp.CouponSearchCriteriaRequest() { MallID = ((i % 2 == 0 || i == 1) ? 2 : 3), UserID = i });
            //}

            //var query = (from cscm in cscmList where cscm.MallID == 3 select cscm).ToList();

            //var cscm = new ContractModel.DTO.Lapp.CouponSearchCriteriaRequest();
            //cscm.MallID = 1;
            //cscm.UserID = 1000196;
            //cscm.UseState = CardVoucher.Enum.UseCouponState.Normal;
            //cscm.State = CardVoucher.Enum.State.Normal;
            //cscm.PageSize = 9999;
            //cscm.VerdueTimeBegin = Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd") + " 00:00:00");
            //cscm.VerdueTimeEnd = Convert.ToDateTime(DateTime.Now.AddDays(3).ToString("yyyy-MM-dd") + " 23:59:59");

            //var data = cviService.GetUserCouponByMallList(cscm).Result;


            //var listOfStrings = (new[] { "4", "5", "6" }).ToList();
            //var listOfInts = listOfStrings.Select<string, int>(q => Convert.ToInt32(q)).ToList();


            //List<ThirdPartyVCode> tpvclist111 = new List<ThirdPartyVCode>();

            //var test1 = tpvclist111.Find(x => x.DeleteID == 1);

            //var date = DateTime.Now.DayOfWeek;

            //List<int> ilist = new List<int>() { 11, 12, 13, 14, 15, 16, 17, 18, 19, 20 };

            //foreach (var item in ilist)
            //{
            //    int index = ilist.IndexOf(item);
            //}

            //TimeSpan ts = new TimeSpan(23, 59, 0);
            //int number = -100;
            //if(number > 0)
            //{
            //    number = -number;
            //}
            //else
            //{
            //    number = Math.Abs(number);
            //}

            //new Program().CouponPage();

            #region 新增测试

            //for (int i = 1; i <= 100; i++)
            //{
            //    BusineService bs = new BusineService();
            //    bs.CreateID = 1;
            //    bs.CreateName = "Test";
            //    bs.CreateTime = DateTime.Now;
            //    bs.MallID = 86;
            //    bs.Name = "免费WIFI" + i;
            //    bs.State = Enum.State.Normal;
            //    bs.UpdateID = bs.CreateID;
            //    bs.UpdateName = bs.CreateName;
            //    bs.UpdateTime = bs.CreateTime;

            //    var data = basicinfoService.AddBS(bs).Result;

            //    string value = Jil.JSON.Serialize(data);

            //    Console.WriteLine(value);
            //} 

            #endregion

            #region 前台和接口使用的分页测试

            //new Program().Page();

            #endregion


            //int i = 0;
            //bool isNumeric = int.TryParse("a", out i);


            //List<ThirdPartyVCode> TPVCList = new List<ThirdPartyVCode>();

            //for (int i = 0; i < 10; i++)
            //{


            //    TPVCList.Add(new ThirdPartyVCode() { VCode = "1" });
            //}

            //var data = cviService.Verification(0, null, 86, "test", 5150, "jxd633", 86, "123456789", 5150, "18621300601").Result;

            //new Program().AddCouponList();

            //var data = vsService.GetDailyUserToShopVerifyStatistics(86, 5147, 28822).Result;

            //初始化数据库
            //new Program().initDB();

            Console.ReadLine();

        }

        ///// <summary>
        ///// 初始化数据库
        ///// </summary>
        //private void initDB()
        //{
        //    var time = DateTime.Now;

        //    picService.Add(new PutInChannel() { CreateID = 6464, CreateName = "杨江军", CreateTime = time, State = Enum.State.Normal, Name = "微信" }).Wait();
        //    picService.Add(new PutInChannel() { CreateID = 6464, CreateName = "杨江军", CreateTime = time, State = Enum.State.Normal, Name = "活动" }).Wait();
        //    picService.Add(new PutInChannel() { CreateID = 6464, CreateName = "杨江军", CreateTime = time, State = Enum.State.Normal, Name = "优惠" }).Wait();
        //    picService.Add(new PutInChannel() { CreateID = 6464, CreateName = "杨江军", CreateTime = time, State = Enum.State.Normal, Name = "团购" }).Wait();
        //    picService.Add(new PutInChannel() { CreateID = 6464, CreateName = "杨江军", CreateTime = time, State = Enum.State.Normal, Name = "抽奖" }).Wait();
        //    picService.Add(new PutInChannel() { CreateID = 6464, CreateName = "杨江军", CreateTime = time, State = Enum.State.Normal, Name = "签到" }).Wait();

        //    var mallList = cmsService.GetAll().Result;

        //    foreach (var item in mallList)
        //    {
        //        var data1 = basicinfoService.AddBS(new BusineService() { CreateID = 6464, CreateName = "杨江军", CreateTime = time, MallID = item.ID, State = Enum.State.Normal, Name = "外卖服务", UpdateID = 6464, UpdateName = "杨江军", UpdateTime = time }).Result;
        //        var data2 = basicinfoService.AddBS(new BusineService() { CreateID = 6464, CreateName = "杨江军", CreateTime = time, MallID = item.ID, State = Enum.State.Normal, Name = "停车位", UpdateID = 6464, UpdateName = "杨江军", UpdateTime = time }).Result;
        //        var data3 = basicinfoService.AddBS(new BusineService() { CreateID = 6464, CreateName = "杨江军", CreateTime = time, MallID = item.ID, State = Enum.State.Normal, Name = "可带宠物", UpdateID = 6464, UpdateName = "杨江军", UpdateTime = time }).Result;
        //        var data4 = basicinfoService.AddBS(new BusineService() { CreateID = 6464, CreateName = "杨江军", CreateTime = time, MallID = item.ID, State = Enum.State.Normal, Name = "免费wifi", UpdateID = 6464, UpdateName = "杨江军", UpdateTime = time }).Result;
        //    }
        //}

        #region 前台和接口使用的分页测试

        ///// <summary>
        ///// 前台和接口使用的分页测试
        ///// </summary>
        //private void Page()
        //{
        //    Console.WriteLine("请输入minID：");
        //    long maxID = Convert.ToInt64(Console.ReadLine());

        //    BusineService bs = new BusineService();
        //    bs.MallID = 86;
        //    bs.State = Enum.State.Normal;

        //    var data = basicinfoService.GetPageListBS(bs, DateTime.MinValue, DateTime.MinValue, 10, maxID).Result;

        //    string value = Jil.JSON.Serialize(data);

        //    Console.WriteLine(value);

        //    new Program().Page();
        //}

        #endregion

        //private void CouponPage()
        //{
        //    Console.WriteLine("请输入minID：");
        //    long minID = Convert.ToInt64(Console.ReadLine());

        //    var data = cviService.GetVerifyList(86, 5147, 10, minID).Result;

        //    string value = Jil.JSON.Serialize(data);

        //    Console.WriteLine(value);

        //    new Program().CouponPage();
        //}

        //private void AddCouponList()
        //{
        //    for (int i = 1; i <= 500; i++)
        //    {
        //        cviService.Add(new CardVoucherInfo()
        //        {
        //            CardVoucherRuleID = 1,
        //            ChannelNo = "QD201603250005",
        //            CreateTime = DateTime.Now,
        //            IsExistWX = false,
        //            IsThirdVCode = false,
        //            MallID = 10002,
        //            Name = "商场代金券01",
        //            OverdueTime = DateTime.Now.AddDays(30),
        //            ReceiveState = Enum.ReceiveState.Receive,
        //            ReceiveTime = DateTime.Now,
        //            State = Enum.State.Normal,
        //            Type = Enum.CardVoucherType.Vouchers,
        //            UserID = 5150,
        //            OriginalUID = 5150,
        //            UserName = "jxd633",
        //            VCode = "123456789" + i,
        //            UseState = Enum.UseCouponState.Normal,
        //            Verification = Enum.VerificationType.MallVerification
        //        }).Wait();


        //        cviService.Add(new CardVoucherInfo()
        //        {
        //            CardVoucherRuleID = 2,
        //            ChannelNo = "QD201603250005",
        //            CreateTime = DateTime.Now,
        //            IsExistWX = false,
        //            IsThirdVCode = false,
        //            MallID = 10002,
        //            Name = "商户代金券01",
        //            OverdueTime = DateTime.Now.AddDays(30),
        //            ReceiveState = Enum.ReceiveState.Receive,
        //            ReceiveTime = DateTime.Now,
        //            State = Enum.State.Normal,
        //            Type = Enum.CardVoucherType.Vouchers,
        //            UserID = 5150,
        //            OriginalUID = 5150,
        //            UserName = "jxd633",
        //            VCode = "951236547" + i,
        //            UseState = Enum.UseCouponState.Normal,
        //            Verification = Enum.VerificationType.ShopVerification
        //        }).Wait();
        //    }
        //}
    }
}
