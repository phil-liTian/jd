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
                new Tuple<long,long,string>(10764,1,"上海新天地"),
                new Tuple<long,long,string>(10743,2,"虹桥天地"),
                new Tuple<long,long,string>(10775,3,"瑞虹天地"),
                new Tuple<long,long,string>(10776,4,"创智天地"),
                new Tuple<long,long,string>(10782,5,"重庆天地"),
                new Tuple<long,long,string>(10778,6,"岭南天地"),
                new Tuple<long,long,string>(10871,7,"中国新天地会员中心"),
                new Tuple<long,long,string>(10872,8,"翠湖天地-御苑会所"),
                new Tuple<long,long,string>(10873,9,"翠湖天地-POS餐厅"),
                new Tuple<long,long,string>(10874,10,"i 天地"),
                new Tuple<long,long,string>(10875,11,"翠湖天地"),
                new Tuple<long,long,string>(10876,12,"丰城物业管理有限公司"),
                new Tuple<long,long,string>(10780,13,"武汉天地"),
                new Tuple<long,long,string>(11153,14,"INNO 未来城"),
                new Tuple<long,long,string>(11176,15,"INNO 创智"),
                new Tuple<long,long,string>(11972,18,"南京IFCX"),
                new Tuple<long,long,string>(12152,19,"蟠龙天地"),
                new Tuple<long,long,string>(12638,20,"鸿寿坊"),
                new Tuple<long,long,string>(13087,21,"太平洋新天地"),
                new Tuple<long,long,string>(13140,22,"创新天地商业公园"),
                new Tuple<long,long,string>(13327,23,"新天地-测试2"),
                new Tuple<long,long,string>(13326,24,"新天地-测试1"),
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
                            BaseUrl = "https://crm3-openapi.itiandi.cn",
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


        public static async System.Threading.Tasks.Task OpenCustomService()
        {

            Console.WriteLine("--------------- 定制服务配置 开始------------");

            await Console.Out.WriteLineAsync($"一共切换商场数量{mallDict.Count}");
            var existMids = new List<long>();
            int idx = 0;
            foreach (var mallShip in mallDict)
            {
                await Console.Out.WriteLineAsync($"当前导入{++idx}个商场，剩余{mallDict.Count - idx}");
                // 保存MP后台数据
                var param = new SwitchCrmModel
                {
                    Business = 1000,
                    ID = 0,
                    MallID = mallShip.Item1,
                    MallName = mallShip.Item3,
                    ProviderList = new List<MallOpenServiceModel>
                    {
                        new MallOpenServiceModel
                        {
                            BaseUrl = "https://crm3-openapi.itiandi.cn",
                            InterfaceCount = 99,
                            ParamList = new List<FixedParamDTO>
                            {
                                new FixedParamDTO("项目ID","ProjectID",mallShip.Item2.ToString()),
                                new FixedParamDTO("公钥","PublicKey","123"),
                                new FixedParamDTO("私钥","PrivateKey","123")
                            },
                            SelectMethods = new List<string>{"GetMemberHjProject","UpdateMemberHjProject","ShopAddModify" },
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
            Console.WriteLine("---------------定制服务配置 结束--------------");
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
                "E5D24C505D8FFA1AD257E101AE40F50FF3155A3A6B8ABF6AD564BA79A30D205A92CC4183E7AE24A8D9E2FE921F8A5557C1FE9FFA96D0AEA7");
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
