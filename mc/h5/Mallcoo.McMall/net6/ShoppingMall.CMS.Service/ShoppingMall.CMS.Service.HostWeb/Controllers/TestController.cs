using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using ShoppingMall.CMS.Business;
using ShoppingMall.CMS.Business.BatchCustom;
using ShoppingMall.CMS.Business.Custom;
using ShoppingMall.CMS.Business.Export.ExcelHelper;
using ShoppingMall.CMS.Business.Flush;
using ShoppingMall.CMS.Business.Flush.Custom;
using ShoppingMall.CMS.Business.JDVOP;
using ShoppingMall.CMS.Business.McProduct;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.ExcelModel;
using ShoppingMall.CMS.BusinessModel.Test;
using ShoppingMall.Entity;
using ShoppingMall.Entity.McProduct;
using ShoppingMall.Enum;
using ShoppingMall.Enum.Custom;
using ShoppingMall.ThirdParty.Service.Impl.HKECM.Request;
using ShoppingMall.ThirdParty.Service.Impl.HKECM.Service;
using ShoppingMall.ThirdParty.Service.Impl.JDPOP.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;

namespace ShoppingMall.CMS.Service.HostWeb.Controllers
{
    [Route("[controller]/[action]")]
    [ApiController]
    public class TestController : ControllerBase
    {
        //[HttpGet]
        //public string A()
        //{
        //    var path = "D:\\wwwroot\\ec.mpapi-t.mallcoo.cn\\cofco\\";
        //    System.IO.File.AppendAllText(path + "ExportStopwatch.txt", string.Format("拼接查询条件用时：{0}毫秒\r\n", 1111), System.Text.Encoding.Default);
        //    return "1";
        //}

        /// <summary>
        /// 点火
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<string> Invoke()
        {
            await TestBusiness.GetInstance.TestJDJX();
            return "OK";
        }

        //[HttpGet]
        //public Result GetCPTSaleOrder(long orderId)
        //{
        //    return ReturnOrderBusiness.GetInstance.GetCPTSaleOrder(orderId);
        //}


        ///// <summary>
        ///// 自动化测试脚本 使用接口
        ///// </summary>
        ///// <param name="orderTradeId"></param>
        ///// <returns></returns>
        //[HttpGet]
        //public Result<List<GetOrderDTO>> GetOrder(long orderTradeId)
        //{
        //    var result = new Result<List<GetOrderDTO>>();
        //    var order = TestBusiness.GetInstance.GetOrder(orderTradeId);
        //    result.Data = order;
        //    return result;
        //}


        ///// <summary>
        ///// excel 测试
        ///// </summary>
        //[Route("excel")]
        //[HttpGet]
        //public void Excel_Test()
        //{
        //    new ExcelUtils<ExcelModelBase>().SetHeader();
        //}

        ///// <summary>
        ///// 享库存 ras测试
        ///// </summary>
        //[HttpGet]
        //public void XKCUNRSATest()
        //{
        //    TestBusiness.GetInstance.XKCUNRSATest("appid=4aef498ef80511df959bc98d3046f5cd&appsecret=5963EC4F-F6FB-4878-926E-6C4C0D60D6E0&city=&end_time=&goods_name=&is_distribution=0&list_rows=5&page=1&sourceType=JingDongKeJi&start_time=&supply_goods_id=");
        //}

        ///// <summary>
        ///// 修改发票任务执行时间 线上测试使用 后面删除
        ///// </summary>
        ///// <param name="id"></param>
        ///// <returns></returns>
        //[HttpGet]
        //public string UpdateInvoiceTime(long id)
        //{
        //    TestBusiness.GetInstance.UpdateInvoiceTime(id);
        //    return "OK";
        //}
        /// <summary>
        /// 券订单未解冻 数据修复
        /// </summary>
        /// <returns></returns>
        //[HttpGet]
        //public string CouponOrderFlush() {
        //    TradeRebateFlushBusiness.GetInstance.CouponOrderFlush();
        //    return "OK";
        //}


        /// <summary>
        /// 自提过期时间数据接口
        /// </summary>
        /// <returns></returns>
        //[HttpGet]
        //public string FlushPickUpExpire() {
        //  var count=  OrderDetailPickUpFlushBusiness.GetInstance.FlushPickUpExpire(10708);
        //    return count.ToString();
        //}

        //[HttpGet]
        //public string DrpTaskDelete()
        //{
        //    OrderDetailPickUpFlushBusiness.GetInstance.DeletDrpTask();
        //    return "OK";
        //}

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        //[HttpGet]
        //public string DrpTaskUpdate()
        //{
        //    OrderDetailPickUpFlushBusiness.GetInstance.UpdateOrderCreateTask();
        //    return "OK";
        //}


        ///
        //[HttpGet]
        //public string UpdateActType()
        //{
        //    ProductFlushBusiness.GetInstance.UpdateActType();
        //    return "OK";
        //}

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="skuCode"></param>
        /// <returns></returns>
        //[HttpGet]
        //public string UpdateOrderDetailSkuCode(long id, string skuCode)
        //{
        //    CustomOrderBusiness.GetInstance.UpdateOrderDetailSkuCode(id, skuCode);
        //    return "OK";
        //}
        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="skuCode"></param>
        /// <returns></returns>
        //[HttpGet]
        //public string DeleteConfig(long id)
        //{
        //    CustomActivityBusiness.GetInstance.DeleteConfig(id);
        //    return "OK";
        //}
        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="skuCode"></param>
        /// <returns></returns>
        //[HttpGet]
        //public string DeleteBatch(long id, string b = "000")
        //{
        //    CustomBarCodeRecordBusiness.GetInstance.DeleteBatch(id, b);
        //    return "OK";
        //}
        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="skuCode"></param>
        /// <returns></returns>
        //[HttpGet]
        //public string DeleteProductBatch(long id)
        //{
        //    CustomBarCodeRecordBusiness.GetInstance.DeleteProductBatch(id);
        //    return "OK";
        //}

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="skuCode"></param>
        /// <returns></returns>
        //[HttpGet]
        //public string UpdateGroupOrderStatus(long id)
        //{
        //    GroupOrderBusiness.GetInstance.UpdateGroupOrderStatus(id);
        //    return "OK";
        //}

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        //[HttpGet]
        //public string FlushSkuDaily()
        //{
        //    CustomMgBusiness.GetInstance.FlushSkuDaily();
        //    return "OK";
        //}

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        //[HttpGet]
        //public string DeletDrpTask()
        //{
        //    OrderDetailPickUpFlushBusiness.GetInstance.DeletDrpTask(10008);
        //    return "OK";
        //}

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        //[HttpGet]
        //public string ProductFlush()
        //{
        //    //ProductFlushBusiness.GetInstance.ProductFlush(12317, 2168413, 7); 
        //    ProductFlushBusiness.GetInstance.ProductFlush(12317, 2168411, 1);
        //    return "OK";
        //}



        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        //[HttpGet]
        //public string UpdateCOrderDetailActID()
        //{
        //    CustomOrderBusiness.GetInstance.UpdateCOrderDetailActID();
        //    return "OK";
        //}

        //[HttpGet]
        //public string FlushOrderStatus()
        //{
        //    var orderIds = new List<long> {
        //        2673772
        //    //2674551,
        //    //2674112,
        //    //2675882,
        //    //2673867,
        //    //2673848,
        //    //2673777,
        //    //2673765,
        //    //2673766,
        //    //2673767,
        //    //2673768,
        //    //2673769,
        //    //2673770,
        //    //2673770
        //    };
        //    OrderAutoReturnBusiness.GetInstance.FlushOrderStatus(orderIds, Enum.OrderStatus.Accepted);
        //    return "OK";
        //}

        //[HttpGet]
        //public string UpdateCOrderStateTime()
        //{

        //    var dict = new Dictionary<long, DateTime>();
        //    dict.Add(2675882, Convert.ToDateTime("2022-10-26 14:30:42"));
        //    dict.Add(2675240, Convert.ToDateTime("2022-10-26 13:27:00"));
        //    dict.Add(2675238, Convert.ToDateTime("2022-10-26 13:27:56"));
        //    dict.Add(2674112, Convert.ToDateTime("2022-10-26 14:03:04"));
        //    dict.Add(2673872, Convert.ToDateTime("2022-10-25 15:17:40"));
        //    dict.Add(2673867, Convert.ToDateTime("2022-10-26 08:54:20"));
        //    dict.Add(2673848, Convert.ToDateTime("2022-10-26 15:14:06"));
        //    dict.Add(2673812, Convert.ToDateTime("2022-10-26 10:06:14"));
        //    dict.Add(2673777, Convert.ToDateTime("2022-10-26 13:31:34"));
        //    dict.Add(2673772, Convert.ToDateTime("2022-10-26 10:45:36"));
        //    dict.Add(2673770, Convert.ToDateTime("2022-10-24 15:42:16"));
        //    dict.Add(2673769, Convert.ToDateTime("2022-10-25 15:29:14"));
        //    dict.Add(2673768, Convert.ToDateTime("2022-10-25 15:30:00"));
        //    dict.Add(2673767, Convert.ToDateTime("2022-10-26 09:59:06"));
        //    dict.Add(2673766, Convert.ToDateTime("2022-10-24 16:01:18"));
        //    dict.Add(2673765, Convert.ToDateTime("2022-10-26 09:55:02"));

        //    CustomOrderBusiness.GetInstance.UpdateCOrderStateTime(dict);
        //    return "OK";
        //}

        //[HttpGet]
        //public string UpdateCOrderEndTime()
        //{
        //    var dict = new Dictionary<long, DateTime>();
        //    dict.Add(2674112, Convert.ToDateTime("2022-10-26 14:29:38"));
        //    dict.Add(2673872, Convert.ToDateTime("2022-10-26 11:18:54"));
        //    dict.Add(2673867, Convert.ToDateTime("2022-10-26 13:30:44"));
        //    CustomOrderBusiness.GetInstance.UpdateCOrderEndTime(dict);
        //    return "OK";
        //}


        //[HttpGet]
        //public string UpdateOrderCustomizeDetail()
        //{
        //    Dictionary<long, Tuple<string, string>> dict = new Dictionary<long, Tuple<string, string>>();
        //    dict.Add(170468, new Tuple<string, string>("廖俊", "我行过许多地方的桥，看过许多次数的云，喝过许多种类的酒，挑选我最爱的一款，送给一生珍视的你。"));
        //    dict.Add(170459, new Tuple<string, string>("可以", "我行过许多地方的桥，看过许多次数的云，喝过许多种类的酒，挑选我最爱的一款，送给一生珍视的你。"));
        //    CustomOrderBusiness.GetInstance.UpdateOrderCustomizeDetail(dict);
        //    return "OK";
        //}

        //[HttpGet]
        //public string UpdateOrderPromotionDetail()
        //{
        //    var orderIds = new List<long> {
        //    2673772,
        //    2673848
        //    };
        //    CustomOrderBusiness.GetInstance.UpdateOrderPromotionDetail(orderIds);
        //    return "OK";
        //}


        //[HttpGet]
        //public string CellarDeliveryCancel(long id)
        //{
        //    //71
        //    WineCellarBusiness.GetInstance.CellarDeliveryCancel(id);
        //    return "OK";
        //}

        //[HttpGet]
        //public string ExpressSubscribe(long expressId)
        //{
        //    var count = MallConfigFlushBusiness.GetInstance.Express(expressId);
        //    return "ok-" + count;
        //}

        //[HttpGet]
        //public string FlushCustomOrder()
        //{

        //    CustomMgBusiness.GetInstance.FlushCustomOrder(38318, 57751);
        //    return "ok";
        //}

        //[HttpGet]
        //public string FlushBarCodeRecod()
        //{
        //    CustomBarCodeRecordBusiness.GetInstance.UpdateBarCodeRecod(115, 440, "JGGC190060001-JGGC190060969");
        //    CustomBarCodeRecordBusiness.GetInstance.UpdateBarCodeRecod(116, 470, "JGGC190070001-JGGC190070959");
        //    CustomBarCodeRecordBusiness.GetInstance.UpdateBarCodeRecod(117, 469, "JGGC190080001-JGGC190080938");

        //    CustomBarCodeRecordBusiness.GetInstance.UpdateBarCodeRecod(119, -150, "JGRN190060001-JGRN190060339");
        //    CustomBarCodeRecordBusiness.GetInstance.UpdateBarCodeRecod(120, -150, "JGRN190070001-JGRN190070319");
        //    CustomBarCodeRecordBusiness.GetInstance.UpdateBarCodeRecod(121, -110, "JGRN190080001-JGRN190080329");
        //    return "ok";
        //}


        //[HttpGet]
        //public string DeleDeliveryTask()
        //{
        //    CustomOrderBusiness.GetInstance.DeleDeliveryTask(35953);
        //    return "OK";
        //}

        //[HttpGet]
        //public string InsertDeliveryTask()
        //{

        //    CustomOrderBusiness.GetInstance.InsertDeliveryTask(35953, "smo1348CB61231710822238_1");
        //    return "OK";
        //}


        //[HttpGet]
        //public string UpdateOrderExpressNumber()
        //{
        //    CustomOrderBusiness.GetInstance.UpdateOrderExpressNumber(2693903, "SF1613186100207", 56723);
        //    return "OK";
        //}


        //[HttpGet]
        //public string UpdateWish()
        //{
        //    //CustomOrderBusiness.GetInstance.UpdateWish(200345, "安徽岩合 周定喜");
        //    //CustomOrderBusiness.GetInstance.UpdateWish(200958, " 酒鬼大师版");
        //    //CustomOrderBusiness.GetInstance.UpdateWish(200858, " 无上妙品");
        //    //CustomOrderBusiness.GetInstance.UpdateWish(200958, " 酒鬼世界杯纪念版");
        //    //CustomOrderBusiness.GetInstance.UpdateWishContent(200958, " 酒鬼背酒鬼，千斤不嫌赘；酒鬼喝酒鬼，千杯不会醉。无上妙品，酒鬼酒");

        //    //CustomOrderBusiness.GetInstance.UpdateWish(197401, "沈超♡卢佩");
        //    //CustomOrderBusiness.GetInstance.UpdateWish(197908, "XHJ♡ZCY");
        //    //CustomOrderBusiness.GetInstance.UpdateWish(194044, "郭浩♡刘双宇");
        //    //CustomOrderBusiness.GetInstance.UpdateWish(192562, "王♡愉");
        //    //CustomOrderBusiness.GetInstance.UpdateWish(195852, "冷甲程♡徐彩梅");


        //    //CustomOrderBusiness.GetInstance.UpdateWish(200575, "卡塔尔世界杯");
        //    //CustomOrderBusiness.GetInstance.UpdateWish(185427, "王承佑");
        //    //CustomOrderBusiness.GetInstance.UpdateWish(200863, "宴客家酒");
        //    //CustomOrderBusiness.GetInstance.UpdateWishContent(200863, "宴客，客欢。");

        //    //CustomOrderBusiness.GetInstance.UpdateWish(216768, "创始版", "https://i1.mallcoo.cn/sp_mall/73acw8ce-35b9-4f35-bafa-a717335a024e.png");
        //    //CustomOrderBusiness.GetInstance.UpdateWish(218341, "创始版", "https://i1.mallcoo.cn/sp_mall/73acw8ce-35b9-4f35-bafa-a717335a024e.png");

        //    //CustomOrderBusiness.GetInstance.UpdateWishForCellar(1942, "龚伟", "百年轮回千年等，\n他世不做陌路人。\n物事人非性已改，\n依旧不泯过来恩。\n\t弟 晶");

        //    //CustomOrderBusiness.GetInstance.UpdateWishContent(268853, "椿萱并茂\n棠棣同馨");
        //    //CustomOrderBusiness.GetInstance.UpdateCustomPhoto(115742, "https://i1.mallcoo.cn/sp_mall/79c80f93-83eb-4309-999c-2e7e22fbec63.png");
        //    //BatchCustomImportDetailBusiness.GetInstance.UpdateImportDetail(548, "【双鱼座】段俊华占星状态.守护星木星.海王星.水象.阴性；海蓝时见鲸，一切都是最好的安排，且听风吟。祝2023段俊华新年快乐!", "https://i1.mallcoo.cn/sp_mall/77b9x61e-a8a1-43fb-989b-1545a464826f.png");

        //    //CustomOrderBusiness.GetInstance.UpdateWishContent(426225, "<div class=\"part1_text_huaqiao\"><img src=\"https://i1.mallcoo.cn/sp_mall/7eiao1e8-d560-456b-ace7-4e917a660857.png\"/>三十功名尘与土</div>");
        //    //CustomOrderBusiness.GetInstance.UpdateCustomPhoto(203123, "https://i1.mallcoo.cn/sp_mall/7aibp18a-8616-4a0e-b094-940262c6410d.png");

        //    //CustomOrderBusiness.GetInstance.UpdateWish(437515, "吴进国同志专供");
        //    //CustomOrderBusiness.GetInstance.UpdateWishForCellar(6065, "吴进国同志专供");
        //    //CustomOrderBusiness.GetInstance.UpdateWishContent(433719, "总之岁月漫长，然而值得陪伴！\n   \n                          李   剑");

        //    CustomOrderBusiness.GetInstance.UpdateCustomPhoto(220840, "https://i1.mallcoo.cn/sp_mall/79kb9813-cc3b-4f08-bab7-1bab8acd443a.png");
        //    return "OK";
        //}

        //[HttpGet]
        //public string UpdateCustomPhoto()
        //{
        //    //CustomOrderBusiness.GetInstance.UpdateCustomPhoto(84153, "https://i1.mallcoo.cn/sp_mall/7aa9ia26-31f5-447a-8d5c-68e0a1e05d59.png");
        //    //CustomOrderBusiness.GetInstance.UpdateCustomPhoto(84555, "https://i1.mallcoo.cn/sp_mall/7da7iad8-f2e6-4034-945e-bd60c83056bb.png");
        //    //CustomOrderBusiness.GetInstance.UpdateCustomPhoto(84491, "https://i1.mallcoo.cn/sp_mall/7aabib35-27fc-4a0a-a647-6bdd054195e3.png");
        //    //CustomOrderBusiness.GetInstance.UpdateCustomPhoto(84555, "https://i1.mallcoo.cn/sp_mall/79a2j029-07fd-4338-a41d-af3c21c0529c.png");
        //    //CustomOrderBusiness.GetInstance.UpdateCustomPhoto(84556, "https://i1.mallcoo.cn/sp_mall/7fa8jc44-beb6-4b26-b0ab-e2d412d9b9f4.png");
        //    //CustomOrderBusiness.GetInstance.UpdateCustomPhoto(76271, "https://i1.mallcoo.cn/sp_mall/76a3j6bb-4473-4981-8b7e-e6c991b23f58.png");
        //    //CustomOrderBusiness.GetInstance.UpdateCustomPhoto(79473, "https://i1.mallcoo.cn/sp_mall/71a2j894-1add-4455-b137-dc38ad117eed.png");
        //    //CustomOrderBusiness.GetInstance.UpdateCustomPhoto(78001, "https://i1.mallcoo.cn/sp_mall/73a3j1fb-17ad-4343-84af-648d5d1a1c36.png");
        //    //CustomOrderBusiness.GetInstance.UpdateCustomPhoto(77599, "https://i1.mallcoo.cn/sp_mall/73acj0a3-4e32-450d-af55-8701df20e894.png");
        //    //CustomOrderBusiness.GetInstance.UpdateCustomPhoto(84127, "https://i1.mallcoo.cn/sp_mall/7da8j226-f9d5-46e9-88b3-4e398fcc4e3b.png");
        //    //CustomOrderBusiness.GetInstance.UpdateCustomPhoto(81457, "https://i1.mallcoo.cn/sp_mall/7da0jdb2-06b4-4f8d-a525-380081e696c7.png");


        //    //CustomOrderBusiness.GetInstance.UpdateCustomPhoto(73637, "https://i1.mallcoo.cn/sp_mall/79aejd37-1ae9-413d-8c8a-af05ae940a2e.png");
        //    //CustomOrderBusiness.GetInstance.UpdateCustomPhoto(82007, "https://i1.mallcoo.cn/sp_mall/79abje35-1a30-4075-aba0-a0e462937bfe.png");
        //    //CustomOrderBusiness.GetInstance.UpdateCustomPhoto(84133, "https://i1.mallcoo.cn/sp_mall/73adj829-e00c-47c7-99c6-8b84dd238361.png");
        //    //CustomOrderBusiness.GetInstance.UpdateCustomPhoto(83009, "https://i1.mallcoo.cn/sp_mall/7fa2jce9-39e5-45a8-9288-873edcf2dec0.png");
        //    //CustomOrderBusiness.GetInstance.UpdateCustomPhoto(80225, "https://i1.mallcoo.cn/sp_mall/79a4je87-552f-438f-9d56-c4042dcf9ffe.png");
        //    //CustomOrderBusiness.GetInstance.UpdateCustomPhoto(74899, "https://i1.mallcoo.cn/sp_mall/76a1jd47-b914-4581-806e-98457d275a93.png");

        //    //CustomOrderBusiness.GetInstance.UpdateCustomPhoto(78761, "https://i1.mallcoo.cn/sp_mall/70a6jc0f-1f08-411e-9c11-bda8de966d79.png");
        //    //CustomOrderBusiness.GetInstance.UpdateCustomPhoto(75309, "https://i1.mallcoo.cn/sp_mall/71aejd53-e746-42f5-acf4-930d4102800e.png");
        //    //CustomOrderBusiness.GetInstance.UpdateCustomPhoto(78159, "https://i1.mallcoo.cn/sp_mall/7aa9j0e8-236f-4ec2-b663-076fdddddf05.png");
        //    //CustomOrderBusiness.GetInstance.UpdateCustomPhoto(84283, "https://i1.mallcoo.cn/sp_mall/77a9n395-0e61-46a9-bfe5-5687179c7d27.png");
        //    //CustomOrderBusiness.GetInstance.UpdateCustomPhoto(77471, "https://i1.mallcoo.cn/sp_mall/7baen2ae-2aa0-4e79-8410-23f0c350dad1.png");
        //    //CustomOrderBusiness.GetInstance.UpdateCustomPhoto(84493, "https://i1.mallcoo.cn/sp_mall/73afn5c6-aec0-4ac1-91e1-99d5ff303102.png");
        //    //CustomOrderBusiness.GetInstance.UpdateCustomPhoto(84494, "https://i1.mallcoo.cn/sp_mall/79abn277-106e-40cc-a6f1-699b9f722b69.png");
        //    //CustomOrderBusiness.GetInstance.UpdateCustomPhoto(100899, "https://i1.mallcoo.cn/sp_mall/77acu5f9-41a7-48d9-a58e-eec6b25d916a.png");
        //    //CustomOrderBusiness.GetInstance.UpdateCustomPhoto(98637, "https://i1.mallcoo.cn/sp_mall/74a4u9c1-5e6e-43c0-9843-257a11d16727.png");
        //    //CustomOrderBusiness.GetInstance.UpdateCustomPhoto(99017, "https://i1.mallcoo.cn/sp_mall/7ca2u896-27a0-4fc1-9535-a16619e3431f.png");
        //    //CustomOrderBusiness.GetInstance.UpdateCustomPhoto(102717, "https://i1.mallcoo.cn/sp_mall/74a3u45f-8a38-453a-a3f0-1d132409985f.png");
        //    //CustomOrderBusiness.GetInstance.UpdateCustomPhoto(100059, "https://i1.mallcoo.cn/sp_mall/7fa2u7be-149d-4d69-80d0-6f572a0a4615.png");
        //    //CustomOrderBusiness.GetInstance.UpdateCustomPhoto(98475, "https://i1.mallcoo.cn/sp_mall/76a2ub6b-7331-40cc-962a-fb07b22293d5.png");
        //    //CustomOrderBusiness.GetInstance.UpdateCustomPhoto(101049, "https://i1.mallcoo.cn/sp_mall/7caeu185-a482-4404-95fa-f018901aa81a.png");
        //    //CustomOrderBusiness.GetInstance.UpdateCustomPhoto(100143, "https://i1.mallcoo.cn/sp_mall/7aa1u342-41d4-4af9-991c-cdfda66b12b3.png");
        //    //CustomOrderBusiness.GetInstance.UpdateCustomPhoto(102407, "https://i1.mallcoo.cn/sp_mall/7ca7u481-3eec-486f-b376-9b6e5237dd85.png");
        //    //CustomOrderBusiness.GetInstance.UpdateCustomPhoto(87981, "https://i1.mallcoo.cn/sp_mall/70a7u359-35c2-4187-b53a-498ca87b0e40.png");
        //    //CustomOrderBusiness.GetInstance.UpdateCustomPhoto(106439, "https://i1.mallcoo.cn/sp_mall/7aabu5ac-d317-4790-a58f-d44e5a476623.png");


        //    //CustomOrderBusiness.GetInstance.UpdateCustomPhoto(87711, "https://i1.mallcoo.cn/sp_mall/7eadud99-d155-4c51-8b88-959bcca39a57.png");
        //    //CustomOrderBusiness.GetInstance.UpdateCustomPhoto(92899, "https://i1.mallcoo.cn/sp_mall/76a1u06c-e49f-4771-a2a2-007a0579f7d3.png");
        //    //CustomOrderBusiness.GetInstance.UpdateCustomPhoto(86591, "https://i1.mallcoo.cn/sp_mall/72aaubdb-d04a-4633-b9e4-edd27951c852.png");
        //    //CustomOrderBusiness.GetInstance.UpdateCustomPhoto(96161, "https://i1.mallcoo.cn/sp_mall/70a2ua11-7bdb-4b0d-b1c7-4a0210f34db0.png");
        //    //CustomOrderBusiness.GetInstance.UpdateCustomPhoto(96029, "https://i1.mallcoo.cn/sp_mall/79acuc2b-9c80-4502-b882-5be367045cd2.png");
        //    //CustomOrderBusiness.GetInstance.UpdateCustomPhoto(100761, "https://i1.mallcoo.cn/sp_mall/76abu36f-6b04-428d-9dd2-0e12d7ead8b1.png");
        //    //CustomOrderBusiness.GetInstance.UpdateCustomPhoto(99415, "https://i1.mallcoo.cn/sp_mall/73aaue94-87ac-4346-bd44-ca3a939449cd.png");
        //    //CustomOrderBusiness.GetInstance.UpdateCustomPhoto(102727, "https://i1.mallcoo.cn/sp_mall/7da7ua18-af33-411a-893c-a3a2418d4601.png");
        //    //CustomOrderBusiness.GetInstance.UpdateCustomPhoto(98169, "https://i1.mallcoo.cn/sp_mall/72a7u268-9953-4f95-805f-19a3650ecfce.png");
        //    //CustomOrderBusiness.GetInstance.UpdateCustomPhoto(107715, "https://i1.mallcoo.cn/sp_mall/71aeu796-bef6-4f13-b1d1-0835100971ae.png");


        //    //CustomOrderBusiness.GetInstance.UpdateCustomPhoto(209097, "https://i1.mallcoo.cn/sp_mall/7bjf7aa4-31d8-4e66-a844-efff694eed11.png");
        //    //CustomOrderBusiness.GetInstance.UpdateCustomPhoto(209311, "https://i1.mallcoo.cn/sp_mall/7bjf7aa4-31d8-4e66-a844-efff694eed11.png");

        //    CustomOrderBusiness.GetInstance.UpdateCustomPhoto(220840, "https://i1.mallcoo.cn/sp_mall/79kb9813-cc3b-4f08-bab7-1bab8acd443a.png");

        //    return "OK";
        //}

        //[HttpGet]
        //public string UpdateWishFont()
        //{
        //    //CustomOrderBusiness.GetInstance.UpdateWishFont(182592, "正楷体");
        //    //CustomOrderBusiness.GetInstance.UpdateWishFont(190030, "正楷体");
        //    //CustomOrderBusiness.GetInstance.UpdateWishFont(186651, "正楷体");
        //    //CustomOrderBusiness.GetInstance.UpdateWishFont(185729, "正楷体");
        //    //CustomOrderBusiness.GetInstance.UpdateWishFont(200292, "正楷体");
        //    //CustomOrderBusiness.GetInstance.UpdateWishFont(194546, "正楷体");

        //    //CustomOrderBusiness.GetInstance.UpdateWishFont(176345, "正楷体");
        //    //CustomOrderBusiness.GetInstance.UpdateWishFont(195793, "正楷体");
        //    //CustomOrderBusiness.GetInstance.UpdateWishFont(200307, "正楷体");
        //    //CustomOrderBusiness.GetInstance.UpdateWishFont(197933, "正楷体");
        //    //CustomOrderBusiness.GetInstance.UpdateWishFont(191763, "正楷体");
        //    //CustomOrderBusiness.GetInstance.UpdateWishFont(179331, "正楷体");

        //    //CustomOrderBusiness.GetInstance.UpdateWishFont(188412, "正楷体");
        //    //CustomOrderBusiness.GetInstance.UpdateWishFont(180315, "正楷体");
        //    //CustomOrderBusiness.GetInstance.UpdateWishFont(187014, "正楷体");
        //    //CustomOrderBusiness.GetInstance.UpdateWishFont(238446, "正楷体");
        //    //CustomOrderBusiness.GetInstance.UpdateWishFont(233113, "正楷体");
        //    //CustomOrderBusiness.GetInstance.UpdateWishFont(233992, "正楷体");
        //    //CustomOrderBusiness.GetInstance.UpdateWishFont(242710, "正楷体");
        //    //CustomOrderBusiness.GetInstance.UpdateWishFont(236420, "正楷体");
        //    //CustomOrderBusiness.GetInstance.UpdateWishFont(232729, "正楷体");
        //    //CustomOrderBusiness.GetInstance.UpdateWishFont(238798, "正楷体");
        //    //CustomOrderBusiness.GetInstance.UpdateWishFont(236622, "正楷体");
        //    //CustomOrderBusiness.GetInstance.UpdateWishFont(241977, "正楷体");
        //    //CustomOrderBusiness.GetInstance.UpdateWishFont(208277, "正楷体");
        //    //CustomOrderBusiness.GetInstance.UpdateWishFont(251323, "正楷体");

        //    //CustomOrderBusiness.GetInstance.UpdateWishFont(207658, "正楷体");
        //    //CustomOrderBusiness.GetInstance.UpdateWishFont(219611, "正楷体");
        //    //CustomOrderBusiness.GetInstance.UpdateWishFont(205051, "正楷体");
        //    //CustomOrderBusiness.GetInstance.UpdateWishFont(227225, "正楷体");
        //    //CustomOrderBusiness.GetInstance.UpdateWishFont(226910, "正楷体");
        //    //CustomOrderBusiness.GetInstance.UpdateWishFont(238102, "正楷体");
        //    //CustomOrderBusiness.GetInstance.UpdateWishFont(234957, "正楷体");
        //    //CustomOrderBusiness.GetInstance.UpdateWishFont(242735, "正楷体");
        //    //CustomOrderBusiness.GetInstance.UpdateWishFont(232014, "正楷体");
        //    //CustomOrderBusiness.GetInstance.UpdateWishFont(254226, "正楷体");
        //    //CustomOrderBusiness.GetInstance.UpdateWishFontSize(265346, "22");
        //    //CustomOrderBusiness.GetInstance.UpdateWishFontSize(270994, "22");
        //    CustomOrderBusiness.GetInstance.UpdateWishFontSizeForCellar(6369, "22");
        //    return "OK";
        //}

        //[HttpGet]
        //public string UpdateCellarCustomizeDetail()
        //{
        //    List<long> deliveryIds = new List<long>
        //    {
        //        105,
        //        111,
        //        112,
        //        113,
        //        119,
        //        122,
        //        124,
        //        126,
        //        128,
        //        131,
        //        132
        //    };
        //    foreach (var id in deliveryIds)
        //    {
        //        WineCellarBusiness.GetInstance.UpdateCellarCustomizeDetail(id);
        //    }
        //    return "OK";
        //}
        ///// <summary>
        ///// 刷操作记录数据
        ///// </summary>
        ///// <param name="mallID">商场ID</param>
        ///// <param name="shopID">商家ID</param>
        ///// <returns></returns>
        //[HttpGet]
        //public string RefreshOrderOperateRecord(long? mallID, long? shopID)
        //{
        //    long _shopID = 1327261; long _mallID = 12317;
        //    if (mallID.HasValue && mallID.Value > 0)
        //    {
        //        _mallID = mallID.Value;
        //    }
        //    if (shopID.HasValue && shopID.Value > 0)
        //    {
        //        _shopID = shopID.Value;
        //    }
        //    WarehousingRecordBusiness.GetInstance.Execute(_mallID, _shopID);
        //    return "OK";
        //}
        ///// <summary>
        ///// 把已打印改为未打印
        ///// </summary>
        ///// <returns></returns>
        //[HttpGet]
        //public string RefreshCOrderPrintStatus()
        //{
        //    var id = 42942;
        //    PrintTicketBusiness.GetInstance.Execute(id);
        //    return "OK";
        //}

        //[HttpGet]
        //public string OrderSendBatch()
        //{
        //    OrderAutoReturnBusiness.GetInstance.OrderSendBatch(100);
        //    return "OK";
        //}

        //[HttpGet]
        //public string FlushOrderPickUp(long orderId)
        //{
        //    OrderDetailPickUpFlushBusiness.GetInstance.FlushOrderPickUp(orderId);
        //    return "OK";
        //}

        //[HttpGet]
        //public string FlushProductSale()
        //{
        //    WineActivityFlushBusiness.GetInstance.FlushProductSaleTotal();
        //    return "OK";
        //}

        //[HttpGet]
        //public string DeleteExpress(long expressId)
        //{
        //    CustomOrderBusiness.GetInstance.DeleteExpress(expressId);
        //    return "OK";
        //}

        //[HttpGet]
        //public string UpdateActConfig()
        //{
        //    CustomActivityBusiness.GetInstance.UpdateConfig(242, "摩羯座");
        //    return "OK";
        //}

        //[HttpGet]
        //public string AddSyncConfig()
        //{
        //    MallProductBusiness.GetInstance.AddSyncConfig(10016, Enum.ProductSource3TP.JDVOP);
        //    return "OK";
        //}


        //[HttpGet]
        //public async Task<string> HKECMOrderQuery(long mallId, string orderNo, string warehouseCode = "")
        //{
        //    var request = new HKECMOrderQueryRequest();
        //    request.WarehouseCode = "1LKLJS";
        //    request.SourcePlatformCode = "KJD98SK";
        //    request.OrderCode = orderNo;
        //    if (!string.IsNullOrWhiteSpace(warehouseCode))
        //    {
        //        request.WarehouseCode = warehouseCode;
        //    }
        //    var res = await HKECMOrderQueryService.GetInstance.Execute(request, mallId);

        //    return "OK";
        //}

        //[HttpGet]
        //public async Task<string> HKECMOrderCreate()
        //{
        //    var request = new HKECMOrderCreateRequest();
        //    request.DeliveryOrder = new DeliveryOrder()
        //    {
        //        DeliveryOrderCode = "a",
        //        OrderType = "b",
        //        //SenderInfo = new SenderInfo()
        //        //{
        //        //    Company = "东东公司",
        //        //    Name = "李先生"
        //        //}
        //    };
        //    request.OrderLines = new List<OrderLine>()
        //    {
        //        new OrderLine(){
        //            OrderLineNo = "xykg",
        //            SourceOrderCode = "jikdsf"
        //        }
        //    };

        //    var res = await HKECMOrderCreateService.GetInstance.Execute(request, 10296);

        //    return "OK";
        //}

        //[HttpGet]
        //public string UpdateExpressNo()
        //{
        //    //ExpressBusiness.GetInstance.UpdateExpressNo(85919, "SF1148847008765");
        //    //ExpressBusiness.GetInstance.UpdateExpressNo(86205, "JDX013540735751");
        //    ExpressBusiness.GetInstance.UpdateExpressNo(86313, "SF1504572628667");
        //    return "OK";
        //}

        //[HttpGet]
        //public string UpdateOrderPayTime()
        //{
        //    CustomOrderBusiness.GetInstance.UpdateOrderPayTime();
        //    return "OK";
        //}


        //[HttpGet]
        //public string UpdatePickUpTask(long orderId)
        //{
        //    ProductPickUpConfigBussiness.GetInstance.UpdatePickUpTask(orderId);
        //    return "OK";
        //}

        //[HttpGet]
        //public string UpdateImportDetailStatus()
        //{
        //    BatchCustomImportDetailBusiness.GetInstance.UpdateImportDetailStatus(new List<long> {
        //    410,
        //    409,
        //    408,
        //    407,
        //    406,
        //    405
        //    });
        //    return "OK";
        //}

        //[HttpGet]
        //public string UpdateOrderPhone()
        //{
        //    CustomOrderBusiness.GetInstance.UpdateOrderPhone(54253, "18689839916");
        //    return "OK";
        //}

        //[HttpGet]
        //public string DeleteExpressSubscribeTask()
        //{
        //    OrderBusiness.GetInstance.DeleteExpressSubscribeTask(new List<long> {
        //    1560,
        //    1405,
        //    1294
        //    });
        //    return "OK";
        //}


        //[HttpGet]
        //public string UpdateCellarCustonizeConfigID()
        //{
        //    //CustomBusiness.GetInstance.UpdateConfigId(213,98,Enum.Custom.CustomConfigType.WineLabelBack);
        //    CustomBusiness.GetInstance.UpdateConfigId(211, 99, Enum.Custom.CustomConfigType.WineLabelBack);
        //    CustomBusiness.GetInstance.UpdateConfigId(209, 100, Enum.Custom.CustomConfigType.WineLabelBack);
        //    CustomBusiness.GetInstance.UpdateConfigId(214, 101, Enum.Custom.CustomConfigType.WineLabelBack);
        //    CustomBusiness.GetInstance.UpdateConfigId(210, 102, Enum.Custom.CustomConfigType.WineLabelBack);
        //    CustomBusiness.GetInstance.UpdateConfigId(207, 104, Enum.Custom.CustomConfigType.WineLabelBack);
        //    CustomBusiness.GetInstance.UpdateConfigId(208, 105, Enum.Custom.CustomConfigType.WineLabelBack);
        //    CustomBusiness.GetInstance.UpdateConfigId(212, 106, Enum.Custom.CustomConfigType.WineLabelBack);
        //    CustomBusiness.GetInstance.UpdateConfigId(215, 142, Enum.Custom.CustomConfigType.WineLabelBack);
        //    CustomBusiness.GetInstance.UpdateConfigId(216, 143, Enum.Custom.CustomConfigType.WineLabelBack);
        //    CustomBusiness.GetInstance.UpdateConfigId(217, 205, Enum.Custom.CustomConfigType.WineLabelBack);
        //    CustomBusiness.GetInstance.UpdateConfigId(235, 206, Enum.Custom.CustomConfigType.WineLabel);
        //    return "OK";
        //}


        //[HttpGet]
        //public string UpdateSpecCode(long pid)
        //{
        //    ProductFlushBusiness.GetInstance.UpdateSpecCode(pid);
        //    return "OK";
        //}

        //[HttpGet]
        //public string UpdateNewCustom(long mallId, string dUniqueId, int month)
        //{
        //    CustomOrderFlushBusiness.GetInstance.UpdateNewCustom(mallId, dUniqueId, month);
        //    return "OK";
        //}

        //[HttpGet]
        //public string UpdateCellarExpireTime(long id, long mid, string dUniqueId, int month)
        //{

        //    CustomOrderFlushBusiness.GetInstance.UpdateCellarExpireTime(id, mid, dUniqueId, month);
        //    return "OK";
        //}


        //[HttpGet]
        //public string UpdateCellarCustomize()
        //{
        //    long id = 2427;
        //    long configId = 213;
        //    long productId = 2142986;
        //    CustomOrderFlushBusiness.GetInstance.UpdateCellarCustomize(id, configId, CustomConfigType.WineLabelBack, productId);
        //    return "OK";
        //}

        //[HttpGet]
        //public string UpdateOrderSkuStatus(long mid)
        //{
        //    WineCellarBusiness.GetInstance.UpdateOrderSkuStatus(mid);
        //    WineCellarBusiness.GetInstance.UpdateWineQty(mid, 2585, 1);
        //    return "OK";
        //}


        //[HttpGet]
        //public string UpdateProductSaleTotal()
        //{
        //    CustomOrderBusiness.GetInstance.UpdateProductSaleTotal(18, 1);
        //    return "OK";
        //}

        //[HttpGet]
        //public string UpdConfigStatus(long id)
        //{
        //    CustomActivityBusiness.GetInstance.UpdConfigStatus(id);
        //    return "OK";
        //}

        //[HttpGet]
        //public string SaveCellarExpireTask(long mid)
        //{
        //    WineCellarBusiness.GetInstance.SaveCellarExpireTask(mid);
        //    return "OK";
        //}

        //[HttpGet]
        //public string UpdateOrderInvoiceStatus(long id)
        //{
        //    OrderBusiness.GetInstance.UpdateOrderInvoiceStatus(id);
        //    return "OK";
        //}

        //[HttpGet]
        //public string UpdThirdOrderTask(long mid)
        //{
        //    RMISOrderFlushBusiness.GetInstance.UpdThirdOrderTask(mid);
        //    return "OK";
        //}

        //[HttpGet]
        //public string UpdateOrderInvoiceType(long mid)
        //{
        //    int count = CustomOrderBusiness.GetInstance.UpdateOrderInvoiceType(mid);
        //    return "OK-" + count;
        //}

        //[HttpGet]
        //public string FlushProductChangeOnSale()
        //{
        //    MallConfigBusiness.GetInstance.FlushProductChangeOnSale();
        //    return "OK";
        //}

        //[HttpGet]
        //public string DelWeChatActRule()
        //{
        //    WeChatActRuleBusiness.GetInstance.DelRecord(12450);
        //    return "OK";
        //}

        //[HttpGet]
        //public string UpdateRecycleTime()
        //{
        //    CustomBusiness.GetInstance.UpdateRecycleTime(12317);
        //    return "OK";
        //}

        //[HttpGet]
        //public string UpdateCellarExpireTime(long mallId)
        //{
        //    var cellarIds = new List<long>() {
        //    1774,1775,1777,1776,1772,1773,1780,1783,1832,1830,7421,1779,1778 };
        //    var newExprireTime = Convert.ToDateTime("2024-12-31 23:59:59");
        //    foreach (var cellarId in cellarIds)
        //    {
        //        WineCellarBusiness.GetInstance.UpdateCellarExpireTime(mallId, cellarId, newExprireTime);
        //    }

        //    return "OK";
        //}


        //[HttpGet]
        //public string UpdCouponAutoRefundTask(long id)
        //{
        //    OrderAutoReturnBusiness.GetInstance.UpdCouponAutoRefundTask(id);
        //    return "OK";
        //}
        //[HttpGet]
        //public string UpdCouponAutoRefundTasks(int page, int size)
        //{
        //    OrderAutoReturnBusiness.GetInstance.UpdCouponAutoRefundTasks(page, size);
        //    return "OK";
        //}

        //[HttpGet]
        //public async Task<string> UpdateDrpOrderChannel(int pageIndex = 1, int pageSize = 50)
        //{
        //    return await CustomOrderBusiness.GetInstance.UpdateDrpOrderChannel(pageIndex, pageSize);
        //}

        //[HttpGet]
        //public string SaveProductSaleCountHistory(long mallId, int day)
        //{
        //    return ProductFlushBusiness.GetInstance.SaveProductSaleCountHistory(mallId, day);
        //}

        //[HttpGet]
        //public string UpdateOrderSku()
        //{
        //    CustomOrderFlushBusiness.GetInstance.UpdaterOrdersku();
        //    return "OK";
        //}

        //[HttpGet]
        //public string UpdateJDHKCreateDeliveryTask(long orderId)
        //{
        //    TradeRebateFlushBusiness.GetInstance.UpdateJDHKCreateDeliveryTask(orderId);
        //    return "OK";
        //}

        //[HttpGet]
        //public string UpdateOrderDetailPickUp(int page = 1, int size = 1000)
        //{
        //    return OrderDetailPickUpFlushBusiness.GetInstance.UpdateOrderDetailPickUp(page, size);
        //}

        //[HttpGet]
        //public async Task<string> CancelHKOrder(string orderNo)
        //{
        //    var res = await OrderAutoReturnBusiness.GetInstance.CancelHKOrder(orderNo);
        //    return JsonConvert.SerializeObject(res);
        //}

        //[HttpGet]
        //public async Task<string> CreateDeliveryOrder(long orderId)
        //{
        //    return await OrderAutoReturnBusiness.GetInstance.CreateDeliveryOrder(orderId);
        //}

        //[HttpGet]
        //public async Task<string> UpdateTask(long orderId)
        //{
        //    OrderAutoReturnBusiness.GetInstance.UpdateTask(orderId);
        //    return "ok";
        //}

        //[HttpGet]
        //public async Task<string> FlushOrderChannel(long mallId, string orderNo)
        //{
        //    await CustomOrderBusiness.GetInstance.FlushOrderChannel(mallId, orderNo);
        //    return "OK";
        //}

        //[HttpGet]
        //public string GetUserParent(int index, int size = 1000)
        //{
        //    return CustomOrderFlushBusiness.GetInstance.GetUserParent(index, size);
        //}

        //[HttpGet]
        //public string GetAgentStock(int index, int size = 1000)
        //{
        //    return CustomOrderFlushBusiness.GetInstance.GetAgentStock(index, size);
        //}

        //[HttpGet]
        //public string DelProductSyncConfig(long mallId, long id)
        //{
        //    ProductFlushBusiness.GetInstance.DelProductSyncConfig(mallId, id);
        //    return "OK";
        //}

        //[HttpGet]
        //public string FlushCellarStatus(long mallId)
        //{
        //    return CustomOrderFlushBusiness.GetInstance.FlushCellarStatus(mallId);
        //}



        //[HttpGet]
        //public string UpdatePlatformBrokerageConfig(long id, long mallId)
        //{
        //    PlatformShareConfigBusiness.GetInstance.UpdatePlatformBrokerageConfig(id, mallId);
        //    return "OK";
        //}

        ////[HttpGet]
        ////public string UpdateCustomOrder() {
        ////    //手机号13920064358
        ////    CustomOrderFlushBusiness.GetInstance.FlushOrderUID(12317, 196964872, 231945195);
        ////    //手机号15968806013
        ////    CustomOrderFlushBusiness.GetInstance.FlushOrderUID(12317, 196965032, 196964872);
        ////    return "OK";
        ////}

        //[HttpGet]
        //public string FlushDrpUser()
        //{
        //    CustomOrderFlushBusiness.GetInstance.FlushDrpUser(12317, 228);
        //    return "OK";
        //}

        //[HttpGet]
        //public string UpdateOrderSourceTask(long mallId)
        //{
        //    CustomOrderFlushBusiness.GetInstance.UpdateOrderSourceTask(mallId, 990);
        //    return "OK";
        //}

        //[HttpGet]
        //public string UpdateUserType()
        //{
        //    CustomOrderFlushBusiness.GetInstance.UpdateUserType();
        //    return "OK";
        //}

        //[HttpGet]
        //public string UpdateSeckill()
        //{
        //    SeckillBusiness.GetInstance.UpdateSeckill();
        //    return "OK";
        //}

        //[HttpGet]
        //public string UpdateShareTask(long mallId, long orderId, string shareAccount)
        //{
        //    OrderAutoReturnBusiness.GetInstance.UpdateShareTask(mallId, orderId, shareAccount);
        //    return "OK";
        //}

        //[HttpGet]
        //public string UpdateHKFundOverseaTask()
        //{
        //    OrderAutoReturnBusiness.GetInstance.UpdateHKFundOverseaTask();
        //    return "OK";
        //}

        //[HttpGet]
        //public string CancelCoupon()
        //{
        //    return OrderAutoReturnBusiness.GetInstance.CancelCoupon(10895, 2986007);
        //}

        ///// <summary>
        ///// 修改商品的商户id
        ///// </summary>
        ///// <returns></returns>
        //[HttpPost]
        //public string UpdateProductShopId()
        //{
        //    var files = Request.Form.Files;
        //    if (files == null)
        //    {
        //        return "文件不能为空";
        //    }
        //    var file = files[0];
        //    string currFileExtension = file.FileName.Substring(file.FileName.LastIndexOf("."));
        //    if (currFileExtension != ".xlsx" && currFileExtension != ".xls")
        //    {
        //        return "请上传Excel文件";
        //    }
        //    using (var stream = file.OpenReadStream())
        //    {
        //        return ProductFlushBusiness.GetInstance.UpdateProductShopId(stream, currFileExtension, 12667, 1411005);
        //    }
        //}

        //[HttpGet]
        //public string UpdatePhote(long delId, long defId)
        //{
        //    ProductFlushBusiness.GetInstance.UpdatePhote(delId, defId);
        //    return "OK";
        //}


        //[HttpGet]
        //public string FlushCellarStatus1()
        //{
        //    CustomOrderFlushBusiness.GetInstance.FlushCellarStatus(12317, 2155, CellarStatus.Send);
        //    return "OK";
        //}

        //[HttpGet]
        //public string UpdateProductStore()
        //{

        //    var res = ProductFlushBusiness.GetInstance.UpdateStore(5, 2217101, 2641814);
        //    return "ok" + res;
        //}


        //[HttpGet]
        //public string UpdateOrderDetailExpand(int page, int size)
        //{

        //    var res = OrderAutoReturnBusiness.GetInstance.UpdateOrderDetailExpand(page, size);
        //    return "ok" + res;
        //}

        //[HttpGet]
        //public async Task<string> UpdateOrderBindDistrType(long mallId, long startId, int page = 1, int size = 10)
        //{
        //    return await CustomOrderFlushBusiness.GetInstance.UpdateOrderBindDistrType(mallId, startId, page, size);
        //}

        //[HttpGet]
        //public string UpdateOrderAddress()
        //{
        //    CustomOrderFlushBusiness.GetInstance.UpdateOrderAddress(12317, 93395, 430111, "雨花区", 430111009, "黎托街道", "明昇壹城二期21栋1单元1202", "18608403113");
        //    return "ok";
        //}

        //[HttpGet]
        //public string OrderComplete()
        //{
        //    AutoRefundBusiness.GetInstance.OrderComplete(3033890, 10895);
        //    return "ok";
        //}

        //[HttpGet]
        //public string UpdateOrderDetailStatus()
        //{
        //    ReturnOrderFlushBusiness.GetInstance.UpdateOrderDetailStatus(3245716, 3031725, Enum.OrderDetailStatus.Refunding);
        //    return "Ok";
        //}

        //[HttpGet]
        //public Result<string> XinHeProductSync()
        //{
        //    return ProductBusiness.GetInstance.Job();

        //}


        //[HttpGet]
        //public string UpdateUserPlatform(int index, int size = 1000)
        //{
        //    return CustomOrderFlushBusiness.GetInstance.UpdateUserPlatform(index, size);
        //}


        //#region 电商商品中心接口

        //[HttpGet]
        //public List<third_msg_task> GetMsgList(DateTime lastTime, int limit = 10)
        //{
        //    return ThirdMsgTaskBusiness.GetInstance.GetList(lastTime, limit);
        //}

        //[HttpPost]
        //public void Save(third_msg_task task)
        //{
        //    ThirdMsgTaskBusiness.GetInstance.Instert(task);
        //}
        //[HttpGet]
        //public ThirdSecretKey GetKey()
        //{
        //    return ThirdMsgTaskBusiness.GetInstance.GetKey();
        //}

        //[HttpPost]
        //public void SaveKey(ThirdSecretKey key)
        //{
        //    ThirdMsgTaskBusiness.GetInstance.Save(key);
        //}
        //#endregion

        //[HttpGet]
        //public string DelteTask(long id)
        //{
        //    ProductPriceBusiness.GetInstance.DelteTask(id);
        //    return "ok";
        //}

        //[HttpGet]
        //public string SalesOrderOut()
        //{

        //    return RMISOrderFlushBusiness.GetInstance.RMIS_SalesOrderOut("smo134B42C1195811222087");
        //}

        //[HttpGet]
        //public string UpdateOrderPromotion(long orderId, decimal promoition)
        //{
        //    OrderPromotionDetailBusiness.GetInstance.UpdateOrderPromotion(orderId, promoition);
        //    return "OK";
        //}

        ////[HttpGet]
        ////public string UpdateExpressTask()
        ////{
        ////    OrderBusiness.GetInstance.UdpateExpressTask(40895, 40954);
        ////    return "OK";
        ////}

        //[HttpGet]
        //public string UpdateExpressSubscribeTask(long taskId)
        //{
        //    OrderBusiness.GetInstance.UdpateExpressTask(taskId);
        //    return "OK";
        //}

        //[HttpGet]
        //public string XinHeTest(long id)
        //{

        //    ProductBusiness.GetInstance.testTask(id);
        //    return "OK";
        //}

        //[HttpGet]
        //public string updateOrder()
        //{
        //    ReturnOrderFlushBusiness.GetInstance.updateOrder(12207, 3126242);
        //    return "OK";
        //}

        //[HttpGet]
        //public string GetParentDistriborInfo(long mallId, long startId, int page = 1, int size = 10)
        //{
        //    return CustomOrderFlushBusiness.GetInstance.GetParentDistriborInfo(mallId, startId, page, size);
        //}

        //[HttpGet]
        //public Result<int> UpdateJdVopProductTax(int page, int size = 10)
        //{
        //    return JDVOPBusiness.GetInstance.UpdateJdVopProductTax(page, size);
        //}

        //[HttpGet]
        //public string JDCTAccessTokenUpd()
        //{
        //    TestBusiness.GetInstance.JDCTAccessTokenUpd();
        //    return "ok";
        //}


        //[HttpGet]
        //public string UpdateCouponAct(long mallId, bool isCouponAndMoneyOff = true)
        //{
        //    TestBusiness.GetInstance.UpdateCouponAct(mallId, isCouponAndMoneyOff);
        //    return "ok";
        //}

        //[HttpGet]
        //public async Task<Object> GetAppId(long mallId)
        //{
        //    return await TestBusiness.GetInstance.GetAppId(mallId);
        //}

        //[HttpGet]
        //public async Task<object> CancelDeliveryOrder(long orderId)
        //{
        //    return await TestBusiness.GetInstance.CancelDelivery(orderId);
        //}

        //[HttpGet]
        //public async Task<object> TestUpdateOrder(long orderId, string action_type, string action_msg)
        //{
        //    return await TestBusiness.GetInstance.TestUpdateOrder(orderId, action_type, action_msg);
        //}

        //[HttpGet]
        //public string UpdatePhote1(long id)
        //{
        //    ProductFlushBusiness.GetInstance.UpdatePhoto(id, "mc/7a/n3/z0/01-8dc7-4498-8b66-1141dd459e82.png");
        //    return "OK";
        //}

        //[HttpGet]
        //public string UpdateCart()
        //{
        //    TestBusiness.GetInstance.UpdateCart();
        //    return "OK";
        //}


        //[HttpGet]
        //public string UpdateWineCellarExp()
        //{
        //    CustomOrderFlushBusiness.GetInstance.UpdateWineCellarExp(2204);
        //    return "OK";
        //}

        //[HttpGet]
        //public string UpOpenServiceLabel()
        //{
        //    ProductFlushBusiness.GetInstance.UpOpenServiceLabel(12706);
        //    return "OK";
        //}



        //[HttpGet]
        //public async Task TestFulu()
        //{
        //    await TestBusiness.GetInstance.TestFulu();
        //}


        //[HttpGet]
        //public string updateXGTask(long id)
        //{
        //    TestBusiness.GetInstance.updateXGTask(id);
        //    return "ok";
        //}


        //[HttpGet]
        //public string updateXGNotifyTask(long id)
        //{
        //    TestBusiness.GetInstance.updateXGNotifyTask(id);
        //    return "ok";
        //}

        //[HttpGet]
        //public async Task<object> TestDY()
        //{
        //    return TestBusiness.GetInstance.TestDY();
        //}

        //[HttpGet]
        //public void TestDYSign()
        //{
        //    TestBusiness.GetInstance.TestDYSign();
        //}

        //[HttpGet]
        //public string UpdateDailySaleProduct(long mallid, string date)
        //{
        //    ProductFlushBusiness.GetInstance.UpdateDailySaleProduct(mallid, date);
        //    return "ok";
        //}

        //[HttpGet]
        //public string ReturnConsume(long orderId, long orderDetailId)
        //{
        //    return ReturnOrderFlushBusiness.GetInstance.ReturnConsume(orderId, orderDetailId);
        //}


        //[HttpGet]
        //public string UpdOrderData(string orderNo, string buyer)
        //{
        //    CustomOrderFlushBusiness.GetInstance.UpdOrderData(orderNo, buyer);
        //    return "ok";
        //}

        //[HttpGet]
        //public string UpdAllowThirdProductTypeList(long mallId, ProductSource3TP productSource3TP)
        //{
        //    MallConfigFlushBusiness.GetInstance.UpdAllowThirdProductTypeList(mallId, productSource3TP);
        //    return "ok";
        //}

        //[HttpGet]
        //public string RepairOrderConsume(long mallId, string payOrderID)
        //{
        //    return OrderAutoReturnBusiness.GetInstance.RepairOrderConsume(mallId, payOrderID);
        //}

        //[HttpGet]
        //public string UpdateTTStatus()
        //{
        //    TradeRebateFlushBusiness.GetInstance.UpdateTTTaskStatus();
        //    return "ok";
        //}



        ///// <summary>
        ///// 满减活动就数据刷新
        ///// </summary>
        ///// <returns></returns>
        //[HttpGet]
        //public string FlushCrossShop()
        //{
        //    MoneyOffFlushBusiness.GetInstance.FlushCrossShop();
        //    return "ok";
        //}

    }
}
