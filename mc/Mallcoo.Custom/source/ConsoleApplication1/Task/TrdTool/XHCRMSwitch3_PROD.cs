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
    public class XHCRMSwitch3_PROD
    {
        public static readonly List<Tuple<long, long, string>> mallDict = new List<Tuple<long, long, string>> {
                new Tuple<long,long,string>(12661,12661,"广州南沙星河COCOPark"),
                new Tuple<long,long,string>(12662,12662,"广州健康港"),
                new Tuple<long,long,string>(12660,12660,"六安COCOCity"),
                new Tuple<long,long,string>(12658,12658,"济宁星河iCO"),
                new Tuple<long,long,string>(12657,12657,"山东日照星河iCO"),
                new Tuple<long,long,string>(12659,12659,"江阴星河COCOCity"),
                new Tuple<long,long,string>(12716,12716,"中山天奕COCOCity"),
                new Tuple<long,long,string>(12715,12715,"鄂尔多斯COCOCity"),
                new Tuple<long,long,string>(12714,12714,"嘉兴星河COCOCity"),
                new Tuple<long,long,string>(12713,12713,"常州COCOCity"),
                new Tuple<long,long,string>(12712,12712,"厦门星河COCOPark"),
                new Tuple<long,long,string>(12717,12717,"星河第三空间"),
                new Tuple<long,long,string>(12711,12711,"惠州COCOGarden"),
                new Tuple<long,long,string>(12710,12710,"龙华iCO"),
                new Tuple<long,long,string>(12709,12709,"龙华COCOCity"),
                new Tuple<long,long,string>(12708,12708,"龙岗COCOPark"),
                new Tuple<long,long,string>(12707,12707,"星河WORLD·COCOPark"),
                new Tuple<long,long,string>(12706,12706,"福田COCOPark"),
                new Tuple<long,long,string>(12756,12756,"星盛商业")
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
                            BaseUrl = "http://openapi-crm.g-cre.com",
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
