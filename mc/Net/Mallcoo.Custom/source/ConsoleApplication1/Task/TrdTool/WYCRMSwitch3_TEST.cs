using CustomConsole.Model;
using CustomConsole.Util;
using CustomConsole.Util.Client;
using MallCoo.CustomApi.Helper.MPUser.ContractModel;
using Mc.Custom.ClientApp.Repository.Mall;
using Mc.Custom.Entity.Mall;
using Mc.Mall.Service.ContractModel;
using MongoDB.Repository;
using Newtonsoft.Json;
using Org.BouncyCastle.Asn1.Ocsp;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace CustomConsole
{
    public class WYCRMSwitch3_TEST
    {

        private static readonly List<Tuple<long, long, string>> mallDict = new List<Tuple<long, long, string>> {
                new Tuple<long,long,string>(10653,  63   ,"青浦吾悦广场"),
                new Tuple<long,long,string>(10658,  8   ,"武进吾悦广场"),
                new Tuple<long,long,string>(10985,  2   ,"常州天宁吾悦广场")
            };

        public static async System.Threading.Tasks.Task SwitchCRM3()
        {

            Console.WriteLine("--------------- 切换 开始------------");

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
                
                var responseText = await InvokeMPApi(param, "https://mp-t.mallcoo.cn/api/customtools/MallOpenService/SaveOrUpdate");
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
            Console.WriteLine("---------------导入 结束--------------");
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
                var responseText = await InvokeMPApi(searchParam, "https://mp-t.mallcoo.cn/api/customtools/MallOpenService/GetMallOpenServiceList");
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
                    var del_res = await InvokeMPApi(status_req, "https://mp-t.mallcoo.cn/api/customtools/MallOpenService/ChangeMallServiceStatus");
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
            Console.WriteLine("--------------- 切换 开始------------");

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

                var responseText = await InvokeMPApi(param, "https://mp-t.mallcoo.cn/api/customtools/MallOpenService/SaveOrUpdate");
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
            Console.WriteLine("---------------导入 结束--------------");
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
                "92543C38E0CCE134AFFED802102B9E3AA28AB56A87449B766CF373BC7CF67A9224F63B9AF94ADDF4608FDDAB1181AF4283885E08FAAA2FE3");
            mpsession.Domain = ".mp-t.mallcoo.cn";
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
