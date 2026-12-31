using CustomConsole.Model;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace CustomConsole
{
    public class WYCRMSwitch3_PROD
    {
        public static readonly List<Tuple<long, long, string>> mallDict = new List<Tuple<long, long, string>> {
                new Tuple<long,long,string>(10760,  7   ,"义乌吾悦广场"),
                new Tuple<long,long,string>(10754,  8   ,"瑞安吾悦广场"),
                new Tuple<long,long,string>(10752,  9   ,"渭南吾悦广场"),
                new Tuple<long,long,string>(10741,  10  ,"扬州吾悦广场"),
                new Tuple<long,long,string>(10739,  11  ,"昆山吾悦广场"),
                new Tuple<long,long,string>(10737,  12  ,"平湖吾悦广场"),
                new Tuple<long,long,string>(10735,  13  ,"台州黄岩吾悦广场"),
                new Tuple<long,long,string>(10733,  14  ,"淮南吾悦广场"),
                new Tuple<long,long,string>(10710,  15  ,"安庆吾悦广场"),
                new Tuple<long,long,string>(10708,  16  ,"常州吾悦广场"),
                new Tuple<long,long,string>(10706,  17  ,"成都龙泉吾悦广场"),
                new Tuple<long,long,string>(10704,  18  ,"成都武侯吾悦广场"),
                new Tuple<long,long,string>(10702,  19  ,"丹阳吾悦广场"),
                new Tuple<long,long,string>(10700,  20  ,"金坛吾悦广场"),
                new Tuple<long,long,string>(10698,  21  ,"南昌高新吾悦广场"),
                new Tuple<long,long,string>(10696,  22  ,"晋江吾悦广场"),
                new Tuple<long,long,string>(10694,  23  ,"南京吾悦广场"),
                new Tuple<long,long,string>(10692,  24  ,"宁波吾悦广场"),
                new Tuple<long,long,string>(10690,  25  ,"青岛吾悦广场"),
                new Tuple<long,long,string>(10687,  26  ,"衢州吾悦广场"),
                new Tuple<long,long,string>(10685,  27  ,"如皋吾悦广场"),
                new Tuple<long,long,string>(10683,  28  ,"嵊州吾悦广场"),
                new Tuple<long,long,string>(10681,  29  ,"桐乡吾悦广场"),
                new Tuple<long,long,string>(10679,  30  ,"吴江吾悦广场"),
                new Tuple<long,long,string>(10675,  32  ,"张家港吾悦广场"),
                new Tuple<long,long,string>(10673,  33  ,"镇江吾悦广场"),
                new Tuple<long,long,string>(10658,  34  ,"武进吾悦广场"),
                new Tuple<long,long,string>(10656,  35  ,"长春绿园吾悦广场"),
                new Tuple<long,long,string>(10654,  36  ,"海口吾悦广场"),
                new Tuple<long,long,string>(10653,  37  ,"青浦吾悦广场"),
                new Tuple<long,long,string>(10817,  39  ,"台州仙居吾悦广场"),
                new Tuple<long,long,string>(10815,  40  ,"启东吾悦广场"),
                new Tuple<long,long,string>(10813,  41  ,"临沂河东吾悦广场"),
                new Tuple<long,long,string>(10811,  42  ,"福州长乐吾悦广场"),
                new Tuple<long,long,string>(10809,  43  ,"台州玉环吾悦广场"),
                new Tuple<long,long,string>(10807,  44  ,"句容吾悦广场"),
                new Tuple<long,long,string>(10805,  45  ,"南宁兴宁吾悦广场"),
                new Tuple<long,long,string>(10803,  46  ,"长沙松雅湖吾悦广场"),
                new Tuple<long,long,string>(10801,  47  ,"泰兴吾悦广场"),
                new Tuple<long,long,string>(10799,  48  ,"昆明五华吾悦广场"),
                new Tuple<long,long,string>(10797,  49  ,"南昌新建吾悦广场"),
                new Tuple<long,long,string>(10866,  50  ,"慈溪吾悦广场"),
                new Tuple<long,long,string>(11003,  51  ,"宿州吾悦广场"),
                new Tuple<long,long,string>(11000,  52  ,"宝鸡吾悦广场"),
                new Tuple<long,long,string>(10997,  53  ,"蚌埠吾悦广场"),
                new Tuple<long,long,string>(10995,  54  ,"高邮吾悦广场"),
                new Tuple<long,long,string>(10993,  55  ,"溧阳吾悦广场"),
                new Tuple<long,long,string>(10991,  56  ,"天津津南吾悦广场"),
                new Tuple<long,long,string>(10989,  57  ,"淮北吾悦广场"),
                new Tuple<long,long,string>(10987,  58  ,"汉中吾悦广场"),
                new Tuple<long,long,string>(10985,  59  ,"常州天宁吾悦广场"),
                new Tuple<long,long,string>(10983,  60  ,"扬州宝应吾悦广场"),
                new Tuple<long,long,string>(10981,  61  ,"延安吾悦广场"),
                new Tuple<long,long,string>(10979,  62  ,"西安西咸吾悦广场"),
                new Tuple<long,long,string>(10977,  63  ,"淮安吾悦广场"),
                new Tuple<long,long,string>(10975,  64  ,"合肥肥东吾悦广场"),
                new Tuple<long,long,string>(10973,  65  ,"长沙高铁吾悦广场"),
                new Tuple<long,long,string>(10971,  66  ,"盐城吾悦广场"),
                new Tuple<long,long,string>(10969,  67  ,"连云港海州吾悦广场"),
                new Tuple<long,long,string>(10967,  68  ,"桂林吾悦广场"),
                new Tuple<long,long,string>(10965,  69  ,"连云港赣榆吾悦广场"),
                new Tuple<long,long,string>(10963,  70  ,"钦州吾悦广场"),
                new Tuple<long,long,string>(10961,  71  ,"上饶吾悦广场"),
                new Tuple<long,long,string>(11106,  72  ,"哈西吾悦广场"),
                new Tuple<long,long,string>(11311,  73  ,"襄阳吾悦广场"),
                new Tuple<long,long,string>(11313,  74  ,"长春北湖吾悦广场"),
                new Tuple<long,long,string>(11315,  75  ,"昆明呈贡吾悦广场"),
                new Tuple<long,long,string>(11317,  76  ,"徐州贾汪吾悦广场"),
                new Tuple<long,long,string>(11323,  77  ,"阜阳颍州吾悦广场"),
                new Tuple<long,long,string>(11325,  78  ,"苏州高铁吾悦广场"),
                new Tuple<long,long,string>(11327,  79  ,"荆州吾悦广场"),
                new Tuple<long,long,string>(11329,  80  ,"昭通吾悦广场"),
                new Tuple<long,long,string>(11330,  81  ,"西安沣西吾悦广场"),
                new Tuple<long,long,string>(11333,  82  ,"贵港吾悦广场"),
                new Tuple<long,long,string>(11321,  83  ,"北海吾悦广场"),
                new Tuple<long,long,string>(11337,  84  ,"湖州吾悦广场"),
                new Tuple<long,long,string>(11339,  85  ,"兴化吾悦广场"),
                new Tuple<long,long,string>(11401,  86  ,"郑州惠济吾悦广场"),
                new Tuple<long,long,string>(11341,  87  ,"盐城射阳吾悦广场"),
                new Tuple<long,long,string>(11343,  88  ,"滁州吾悦广场"),
                new Tuple<long,long,string>(11319,  89  ,"包头昆区吾悦广场"),
                new Tuple<long,long,string>(11345,  90  ,"嘉兴海盐吾悦广场"),
                new Tuple<long,long,string>(11347,  91  ,"六安吾悦广场"),
                new Tuple<long,long,string>(11335,  92  ,"包头东河吾悦广场"),
                new Tuple<long,long,string>(11349,  93  ,"唐山吾悦广场"),
                new Tuple<long,long,string>(11351,  94  ,"随州吾悦广场"),
                new Tuple<long,long,string>(11353,  95  ,"盐城大丰吾悦广场"),
                new Tuple<long,long,string>(11355,  96  ,"西宁城东吾悦广场"),
                new Tuple<long,long,string>(11357,  97  ,"南京雨花吾悦广场"),
                new Tuple<long,long,string>(11359,  98  ,"贵阳清镇吾悦广场"),
                new Tuple<long,long,string>(11361,  99  ,"泰安吾悦广场"),
                new Tuple<long,long,string>(11362,  100 ,"遵义吾悦广场"),
                new Tuple<long,long,string>(11365,  101 ,"潍坊吾悦广场"),
                new Tuple<long,long,string>(11367,  102 ,"淮安涟水吾悦广场"),
                new Tuple<long,long,string>(11369,  103 ,"盐城东台吾悦广场"),
                new Tuple<long,long,string>(11375,  105 ,"德阳吾悦广场"),
                new Tuple<long,long,string>(11377,  106 ,"安宁吾悦广场"),
                new Tuple<long,long,string>(11379,  107 ,"孝感吾悦广场"),
                new Tuple<long,long,string>(11372,  108 ,"温州吾悦广场"),
                new Tuple<long,long,string>(11381,  109 ,"滁州天长吾悦广场"),
                new Tuple<long,long,string>(11469,  110 ,"铜陵吾悦广场"),
                new Tuple<long,long,string>(11588,  111 ,"长沙望城吾悦广场"),
                new Tuple<long,long,string>(11723,  113 ,"长沙宁乡吾悦广场"),
                new Tuple<long,long,string>(11724,  114 ,"湖州南浔吾悦广场"),
                new Tuple<long,long,string>(11725,  115 ,"扬中吾悦广场"),
                new Tuple<long,long,string>(11726,  116 ,"济宁吾悦广场"),
                new Tuple<long,long,string>(11727,  117 ,"沧州吾悦广场"),
                new Tuple<long,long,string>(11728,  118 ,"徐州新沂吾悦广场"),
                new Tuple<long,long,string>(11729,  119 ,"内江吾悦广场"),
                new Tuple<long,long,string>(11730,  120 ,"沈阳沈北吾悦广场"),
                new Tuple<long,long,string>(11731,  121 ,"郑州荥阳吾悦广场"),
                new Tuple<long,long,string>(11732,  122 ,"宿迁泗洪吾悦广场"),
                new Tuple<long,long,string>(11733,  123 ,"宿迁宿城吾悦广场"),
                new Tuple<long,long,string>(11734,  124 ,"湖州织里吾悦广场"),
                new Tuple<long,long,string>(11735,  125 ,"天津宁河吾悦广场"),
                new Tuple<long,long,string>(11736,  126 ,"银川兴庆吾悦广场"),
                new Tuple<long,long,string>(11737,  127 ,"天津滨海吾悦广场"),
                new Tuple<long,long,string>(11738,  128 ,"宿迁泗阳吾悦广场"),
                new Tuple<long,long,string>(11739,  129 ,"淄博吾悦广场"),
                new Tuple<long,long,string>(11740,  130 ,"四会吾悦广场"),
                new Tuple<long,long,string>(11741,  131 ,"泰安新泰吾悦广场"),
                new Tuple<long,long,string>(11915,  133 ,"靖江泰和吾悦广场"),
                new Tuple<long,long,string>(12024,  134 ,"芜湖华强吾悦广场"),
                new Tuple<long,long,string>(12061,  136 ,"保山吾悦广场"),
                new Tuple<long,long,string>(12085,  137 ,"重庆大足吾悦广场"),
                new Tuple<long,long,string>(12079,  138 ,"齐鲁吾悦广场"),
                new Tuple<long,long,string>(12112,  139 ,"广安吾悦广场"),
                new Tuple<long,long,string>(12258,  140 ,"安庆汇峰吾悦广场"),
                new Tuple<long,long,string>(12296,  141 ,"安康吾悦广场"),
                new Tuple<long,long,string>(12298,  142 ,"大同吾悦广场"),
                new Tuple<long,long,string>(12299,  143 ,"乌鲁木齐米东吾悦广场"),
                new Tuple<long,long,string>(12300,  144 ,"重庆江津吾悦广场"),
                new Tuple<long,long,string>(12301,  145 ,"宿迁沭阳吾悦广场"),
                new Tuple<long,long,string>(12302,  146 ,"大连吾悦广场"),
                new Tuple<long,long,string>(12303,  147 ,"滨州滨城吾悦广场项目"),
                new Tuple<long,long,string>(12322,  148 ,"南昌进贤吾悦广场"),
                new Tuple<long,long,string>(12323,  149 ,"安阳文峰吾悦广场"),
                new Tuple<long,long,string>(12324,  150 ,"鄂州吾悦广场"),
                new Tuple<long,long,string>(12325,  151 ,"运城吾悦广场"),
                new Tuple<long,long,string>(12297,  152 ,"宜昌吾悦广场"),
                new Tuple<long,long,string>(12331,  153 ,"兰州安宁吾悦广场"),
                new Tuple<long,long,string>(12338,  154 ,"乌鲁木齐会展吾悦广场"),
                new Tuple<long,long,string>(12352,  155 ,"昆明晋宁吾悦广场"),
                new Tuple<long,long,string>(11869,  156 ,"徐州丰县吾悦广场"),
                new Tuple<long,long,string>(12378,  157 ,"徐州丰县吾悦广场"),
                new Tuple<long,long,string>(12404,  158 ,"沈阳中街吾悦广场"),
                new Tuple<long,long,string>(12395,  159 ,"重庆铜梁吾悦广场"),
                new Tuple<long,long,string>(12430,  160 ,"黄石大冶吾悦广场"),
                new Tuple<long,long,string>(12429,  161 ,"淄博周村吾悦广场"),
                new Tuple<long,long,string>(12428,  162 ,"金强吾悦广场"),
                new Tuple<long,long,string>(12427,  163 ,"许昌魏都吾悦广场"),
                new Tuple<long,long,string>(12426,  164 ,"宜宾吾悦广场"),
                new Tuple<long,long,string>(12425,  165 ,"福州平潭吾悦广场"),
                new Tuple<long,long,string>(12424,  166 ,"日照东港吾悦广场"),
                new Tuple<long,long,string>(12423,  167 ,"太原吾悦广场"),
                new Tuple<long,long,string>(12422,  168 ,"阜阳淮河吾悦广场"),
                new Tuple<long,long,string>(12421,  169 ,"云浮云城吾悦广场"),
                new Tuple<long,long,string>(12420,  170 ,"贵阳经开吾悦广场"),
                new Tuple<long,long,string>(12442,  171 ,"惠州灿邦吾悦广场"),
                new Tuple<long,long,string>(12448,  172 ,"四平铁西吾悦广场"),
                new Tuple<long,long,string>(12518,  173 ,"滕州吾悦广场"),
                new Tuple<long,long,string>(12509,  174 ,"盐城滨海吾悦广场"),
                new Tuple<long,long,string>(12556,  175 ,"烟台芝罘吾悦广场"),
                new Tuple<long,long,string>(12564,  176 ,"台州路桥吾悦广场"),
                new Tuple<long,long,string>(12592,  177 ,"漳州吾悦广场"),
                new Tuple<long,long,string>(12605,  178 ,"东营吾悦广场"),
                new Tuple<long,long,string>(12603,  179 ,"潍坊高新吾悦广场"),
                new Tuple<long,long,string>(12617,  181 ,"石家庄长安吾悦广场"),
                new Tuple<long,long,string>(12067,  104 ,"南京建邺吾悦广场"),
                new Tuple<long,long,string>(11742,  132 ,"重庆渝北吾悦广场"),
                new Tuple<long,long,string>(12760,  401 ,"娄底娄星吾悦广场"),
                new Tuple<long,long,string>(12759,  400 ,"常德鼎城吾悦广场"),
                new Tuple<long,long,string>(12613,  180 ,"仙桃吾悦广场")
            };

        public static async System.Threading.Tasks.Task SwitchCRM3()
        {

            Console.WriteLine("--------------- 切换CRM3 开始------------");

            await Console.Out.WriteLineAsync($"一共切换商场数量{mallDict.Count}");
            var existMids = new List<long>();
            int idx = 0;
            foreach (var mallShip in mallDict)
            {
                await Console.Out.WriteLineAsync($"当前导入{++idx}个商场，剩余{mallDict.Count - idx}");
                // 保存MP后台数据
                var param = new SwitchCrmModel
                {
                    Business = 100,
                    ID = 0,
                    MallID = mallShip.Item1,
                    MallName = mallShip.Item3,
                    ProviderList = new List<MallOpenServiceModel>
                    {
                        new MallOpenServiceModel
                        {
                            BaseUrl = "http://openapi3-crm.xincheng.com",
                            InterfaceCount = 99,
                            ParamList = new List<FixedParamDTO>
                            {
                                new FixedParamDTO("项目ID","ProjectID",mallShip.Item2.ToString()),
                                new FixedParamDTO("公钥","PublicKey","123"),
                                new FixedParamDTO("私钥","PrivateKey","123")
                            },
                            SelectMethods = new List<string>(),
                            ServiceProvider = 300,
                            ServiceProviderStr = "猫酷CRM",
                            ServiceVersion = 3,
                            VerDiagram  ="https://i1.mallcoo.cn/sp_mall/6ey9yf36-8f62-4a5b-b4c8-6b1e7da46b22.png",
                        }
                    }
                };
                
                var responseText = await InvokeMPApi(param, "https://mp.mallcoo.cn/api/customtools/MallOpenService/SaveOrUpdate");
                var res = JsonConvert.DeserializeObject<dynamic>(responseText);
                if (res.m == 1)
                {
                    Console.WriteLine(mallShip.Item1 + "-切换成功");
                }
                else
                {
                    existMids.Add(mallShip.Item1);
                    Console.WriteLine("切换失败," + res.e);
                }
            }
            if (existMids.Count > 0)
            {
                Console.WriteLine("以下商场需要手动处理，" + string.Join(",", existMids));
            }
            Console.WriteLine("---------------切换CRM3 结束--------------");
        }

        public static async System.Threading.Tasks.Task DeleteCRM3()
        {
            Console.WriteLine("--------------- 删除 开始------------");

            await Console.Out.WriteLineAsync($"一共删除商场数量{mallDict.Count}");
            var existMids = new List<long>();
            int idx = 0;
            foreach (var mallShip in mallDict)
            {
                await Console.Out.WriteLineAsync($"当前{++idx}个商场，剩余{mallDict.Count - idx}");

                var searchParam = new {
                    MallID = mallShip.Item1,
                    Business = 100,
                    ServiceProvider=300,
                    pageInfo = new {
                        PageIndex = 1,
                        PageSize = 10,
                        pageIndex = 1
                    }
                };
                // 查询
                var responseText = await InvokeMPApi(searchParam, "https://mp.mallcoo.cn/api/customtools/MallOpenService/GetMallOpenServiceList");
                var res = JsonConvert.DeserializeObject<MpBaseResponse<List<MallOpenServiceMd>>>(responseText);
                if (res.m == 1 && res.d != null && res.d.Count>0)
                {
                    if (res.d.Count > 1)
                    {
                        existMids.Add(mallShip.Item1);
                        continue;
                    }
                    var mallOpen = res.d.FirstOrDefault();
                    Console.WriteLine("商场服务查询成功-id="+ mallOpen.ID);
                    // 查询
                    var status_req = new
                    {
                        ID = mallOpen.ID,
                        Status = -1
                    };
                    var del_res = await InvokeMPApi(status_req, "https://mp.mallcoo.cn/api/customtools/MallOpenService/ChangeMallServiceStatus");
                    var del_obj = JsonConvert.DeserializeObject<dynamic>(del_res);
                    if (del_obj.m == 1)
                    {
                        Console.WriteLine(mallShip.Item1 + "-删除成功");
                    }
                }
            }
            if(existMids.Count>0)
            {
                Console.WriteLine("以下商场需要手动处理，" + string.Join(",", existMids));
            }
            Console.WriteLine("---------------删除 结束--------------");
        }


        public static async System.Threading.Tasks.Task SwitchCRM2()
        {
            Console.WriteLine("--------------- 切换CRM2 开始------------");


            await Console.Out.WriteLineAsync($"一共切换商场数量{mallDict.Count}");
            var existMids = new List<long>();
            int idx = 0;
            foreach (var mallShip in mallDict)
            {
                await Console.Out.WriteLineAsync($"当前导入{++idx}个商场，剩余{mallDict.Count - idx}");
                // 保存MP后台数据
                var param = new SwitchCrmModel
                {
                    Business = 100,
                    ID = 0,
                    MallID = mallShip.Item1,
                    MallName = mallShip.Item3,
                    ProviderList = new List<MallOpenServiceModel>
                    {
                        new MallOpenServiceModel
                        {
                            BaseUrl = "http://openapi.xincheng.com",
                            InterfaceCount = 99,
                            ParamList = new List<FixedParamDTO>
                            {
                                new FixedParamDTO("项目ID","CrmMallID",mallShip.Item2.ToString()),
                                new FixedParamDTO("公钥","PublicKey","123"),
                                new FixedParamDTO("私钥","PrivateKey","123")
                            },
                            SelectMethods = new List<string>(),
                            ServiceProvider = 300,
                            ServiceProviderStr = "猫酷CRM",
                            ServiceVersion = 2,
                            VerDiagram  ="https://i1.mallcoo.cn/sp_mall/63yducd3-bde4-4cf3-a514-817d233b005a.png",
                        }
                    }
                };

                var responseText = await InvokeMPApi(param, "https://mp.mallcoo.cn/api/customtools/MallOpenService/SaveOrUpdate");
                var res = JsonConvert.DeserializeObject<dynamic>(responseText);
                if (res.m == 1)
                {
                    Console.WriteLine(mallShip.Item1 + "-切换成功");
                }
                else
                {
                    existMids.Add(mallShip.Item1);
                    Console.WriteLine("切换失败," + res.e);
                }
            }
            if (existMids.Count > 0)
            {
                Console.WriteLine("以下商场需要手动处理，" + string.Join(",", existMids));
            }
            Console.WriteLine("---------------切换CRM2 结束--------------");
        }

        private static async Task<string> InvokeMPApi(object param,string url)
        {
            // 导入
            HttpWebRequest httpWebRequest = WebRequest.Create(url) as HttpWebRequest;
            httpWebRequest.Method = "POST";
            httpWebRequest.ContentType = "application/json";
            // cookie
            CookieContainer cc = new CookieContainer();
            System.Net.Cookie mpsession = new System.Net.Cookie("mp_session",
                "473F2DC5BACB544BC5693FCDBFE66186C1F57DF369614465613398B7C7D1EC60F21149C3A7347EFD81C0A67038573C2DF760B5A5989E6BF1");
            mpsession.Domain = ".mp.mallcoo.cn";
            cc.Add(mpsession);
            httpWebRequest.CookieContainer = cc;

            // request
            byte[] data = Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(param));
            httpWebRequest.ContentLength = data.Length;
            Stream requestStream = httpWebRequest.GetRequestStream();
            requestStream.Write(data, 0, data.Length);
            requestStream.Close();
            // response
            HttpWebResponse response = httpWebRequest.GetResponse() as HttpWebResponse;
            using (var streamReader = new StreamReader(response.GetResponseStream()))
            {
                return await streamReader.ReadToEndAsync();
            }
        }
    }
}
