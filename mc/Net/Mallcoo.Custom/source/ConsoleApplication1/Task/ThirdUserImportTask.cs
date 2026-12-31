using CustomConsole.Model;
using CustomConsole.Util;
using Mallcoo.Core.Util;
using Mc.ClientUser.Service.ContractModel;
using Mc.Custom.ClientApp.Repository.Deposit;
using Mc.Custom.Entity.Deposit;
using MongoDB.Repository;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace CustomConsole.Task
{
    public class ThirdUserImportTask
    {
        public static void ThirdUserImport()
        {

            var filePath = @"D:\penghaiqing3\Desktop\宜家账号联登收集表（刷）.xlsx";

            var dataTable = ExcelHelper.ExcelToDataTable("联登账号权限收集表", filePath, true);

            Console.WriteLine("---------------第三方用户导入 开始------------");
            foreach (DataRow row in dataTable.Rows)
            {
                if (row[0] != null && !string.IsNullOrEmpty(row[0].ToString()))
                {
                    var mallid = row[0].ToString();
                    var mallName = row[1].ToString();
                    var accountName = row[3].ToString();
                    var name = row[4].ToString();
                    var mobile = row[5].ToString();
                    var roleName = row[6].ToString();
                    var roleId = row[7].ToString();
                    Console.WriteLine($"{mallid}-{mallName}-{accountName}-{name}-{mobile}-{roleName}-{roleId}");
                    var param = new ThirdUserModel { 
                        AccountName = accountName,
                        AccountType = 2,
                        RealName = name,
                        Mobile = mobile,
                        PrjID = 9,
                        GroupID = 0,
                        MallList = new List<Malllist>
                        {
                            new Malllist
                            {
                                MallID = int.Parse(mallid),
                                MallName = mallName
                            }
                        },
                        RoleList = new List<Rolelist> { }
                    };
                    var roleNames = roleName.Split('，');
                    var roleIds = roleId.Split('&');
                    if (roleNames.Length > 1 && roleIds.Length > 1)
                    {
                        for (int i = 0; i < roleIds.Length; i++)
                        {
                            param.RoleList.Add(new Rolelist
                            {
                                MallID = int.Parse(mallid),
                                RoleID = int.Parse(roleIds[i]),
                                Desc = "",
                                RoleName = roleNames[i],
                                RoleType = 2,
                            });
                        }
                    }
                    else
                    {
                        param.RoleList = new List<Rolelist>
                        {
                            new Rolelist
                            {
                                MallID = int.Parse(mallid),
                                RoleID = int.Parse(roleId),
                                Desc = "",
                                RoleName = roleName,
                                RoleType = 2,
                            }
                        };
                    }

                    // 导入
                    HttpWebRequest httpWebRequest = WebRequest.Create("https://mp.mallcoo.cn/api/custom/JinDi/AddOrEditAccount") as HttpWebRequest;
                    httpWebRequest.Method = "POST";
                    httpWebRequest.ContentType = "application/json";
                    // cookie
                    CookieContainer cc = new CookieContainer();
                    System.Net.Cookie mpsession = new System.Net.Cookie("mp_session", "AEFA06117AB76039A20848F72A86600604F1F597079715425CD9A8E113D0C894A3B23ECB030D15F543B898E9B489D59C6F248393BA4AC322");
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
                        var responseText = streamReader.ReadToEnd();
                        Console.WriteLine(responseText);
                    }
                }
            }
            Console.WriteLine("---------------第三方用户导入 结束--------------");
        }

        public static void ThirdUserUpdate()
        {
            var mallids = new List<int> { 10229, 10435, 10553, 11842, 12068, 12170,12036 };
            var mallNames = new List<string> { "无锡荟聚", "北京荟聚", "武汉荟聚", "长沙荟聚", "福州荟聚", "昆明荟聚","南宁荟聚" };
            var accountName = "judy.zhou";
            var name = "judy";
            var mobile = "13817318709";

            var param = new ThirdUserModel
            {
                ID = 58,
                AccountName = accountName,
                AccountType = 4,
                RealName = name,
                Mobile = mobile,
                PrjID = 9,
                GroupID = 0,// 
                MallList = new List<Malllist>(),
                RoleList = new List<Rolelist> {
                   new Rolelist {
                        RoleID= 2317,
                        RoleName= "权限4_bj",
                        RoleType= 2
                    },
                   new Rolelist {
                        RoleID= 10246,
                        RoleName= "BJ账号联登权限",
                        RoleType= 2
                    },
                    new Rolelist   {
                        RoleID= 1725,
                        RoleName= "无锡荟聚中心-超管",
                        RoleType= 2
                    },
                    new Rolelist   {
                        RoleID= 10245,
                        RoleName= "账号联登权限",
                        RoleType= 2
                    },
                    new Rolelist    {
                        RoleID= 2746,
                        RoleName= "权限4- wh",
                        RoleType= 2
                    },
                    new Rolelist    {
                        RoleID= 10247,
                        RoleName= "WH账号联登权限",
                        RoleType= 2
                    },
                    new Rolelist     {
                        RoleID= 10248,
                        RoleName= "CS账号联登权限",
                        RoleType= 2
                    },
                    new Rolelist    {
                        RoleID= 8885,
                        RoleName= "长沙荟聚-商户信息编辑",
                        RoleType= 2
                    },
                    new Rolelist   {
                        RoleID= 9189,
                        RoleName= "昆明荟聚 管理员",
                        RoleType= 2
                    },
                    new Rolelist    {
                        RoleID = 9858,
                        RoleName= "商场管理补充",
                        RoleType= 2
                    },
                    new Rolelist    {
                        RoleID = 10353,
                        RoleName= "南宁荟聚中心-管理员",
                        RoleType= 2
                    }
                }
            };
            for (int i = 0; i < mallids.Count; i++)
            {
                param.MallList.Add(new Malllist { 
                    MallID = mallids[i],
                    MallName = mallNames[i]
                });
            }

            // 导入
            HttpWebRequest httpWebRequest = WebRequest.Create("https://mp.mallcoo.cn/api/custom/JinDi/AddOrEditAccount") as HttpWebRequest;
            httpWebRequest.Method = "POST";
            httpWebRequest.ContentType = "application/json";
            // cookie
            CookieContainer cc = new CookieContainer();
            System.Net.Cookie mpsession = new System.Net.Cookie("mp_session", "AEFA06117AB76039A20848F72A86600604F1F597079715425CD9A8E113D0C894A3B23ECB030D15F543B898E9B489D59C6F248393BA4AC322");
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
                var responseText = streamReader.ReadToEnd();
                Console.WriteLine(responseText);
            }
            Console.WriteLine("---------------第三方用户导入 结束--------------");
        }
    }
}
