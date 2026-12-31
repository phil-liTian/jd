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
using System.Text;
using System.Threading.Tasks;

namespace CustomConsole
{
    public class JMMPuserImport
    {

        public static async System.Threading.Tasks.Task MPuserImport()
        {

            var filePath = @"D:\penghaiqing3\Desktop\金茂账号账号权限基础数据.xlsx";

            Console.WriteLine("--------------- 导入 开始------------");

            var sheetName = "Sheet1";
            var dataTable = ExcelHelper.ExcelToDataTable(sheetName, filePath, true);

            var mallDict = new Dictionary<long, string> {
                {11230,"长沙金茂览秀城" },
                {11249,"青岛金茂湾购物中心" },
                {11255,"北外滩金茂时尚生活中心" },
                {11257,"南京金茂览秀城" },
                {11258,"上海金茂时尚生活中心" },
                {11927,"张家港金茂览秀城" },
                {12195,"青岛金茂览秀城" },
                {11256,"丽江金茂时尚生活中心" },
                {12240,"天津金茂汇" }
            };
            // 联登项目
            var prjId = 12;
            // 集团ID
            var groupID = 1189;

            MPUserIAuthOutSideHelper.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient("https://m.mallcoo.cn/api/iauth"));
            //角色集合
            var roleListRes =  MPUserIAuthOutSideHelper.GetInstance.GetMcRoleAsync(new GetMcRoleRequest
            {
                ProjectConfigID = prjId,
                MallIdList = mallDict.Keys.ToList()
            }).GetAwaiter().GetResult();

            foreach (DataRow row in dataTable.Rows)
            {
                // 账号名称
                var jmAccount = row[2].ToString().Split('@')[0];
                // 真实姓名
                var realName = row[1].ToString();
                // 手机号
                var mobile = row[7].ToString();
               
                // 用户类型 1:集团 2:单商场 3:多商场
                var accountType = int.Parse(row[4].ToString());
                // 商场集合
                var mids = row[5].ToString().Replace(" ","").Replace("，",",").Split(',');
                var mallList = mids.Select(e => {
                    var mid = int.Parse(e);
                    var name = mallDict[mid];
                    return new Malllist
                    {
                        MallID = mid,
                        MallName = name
                    };
                }).ToList();
                // 角色集合
                var rids = row[6].ToString().Replace(" ", "").Replace("，", ",").Split(',')
                    .Select(e=>long.Parse(e)).ToList();
                var roleList = roleListRes.Data.Where(e => rids.Contains(e.ID)).Select(e => new Rolelist
                {
                    Desc = e.Desc,
                    MallID = e.RoleType == 2 ? 0 : (int)e.MallID.Value,
                    RoleID = (int)e.ID,
                    RoleType = e.RoleType == 2 ? 1 : 2,
                    RoleName = e.Name
                }).ToList() ;
                // 保存MP后台数据
                var param = new ThirdUserModel
                {
                    AccountName = jmAccount,
                    AccountType = accountType,
                    RealName = realName,
                    Mobile = mobile,
                    PrjID = prjId,
                    GroupID = groupID,
                    MallList = mallList,
                    RoleList = roleList
                };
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
                    // 同步至联登后台
                    var new_rids =  param.RoleList.Select(e => (long)e.RoleID).ToList();
                    rids.AddRange(new_rids);
                    await MPUserIAuthOutSideHelper.GetInstance.InsertUserRoleAsync(new InsertUserRoleRequest
                    {
                        McRoleIdList = rids.Distinct().ToList(),
                        ThirdRoleID = param.AccountName + "_" + (param.AccountType == 1 ? "GroupAccount" : "MallAccount"),
                        ThirdRoleName = param.RealName + "_" + param.AccountName,
                        ProjectConfigID = param.PrjID
                    });
                }

                Console.WriteLine("导入成功"+ row[9].ToString());
            }

            Console.WriteLine("---------------导入 结束--------------");
        }
    }
}
