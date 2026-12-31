using CustomConsole.Util;
using Mallcoo.Core.Util;
using Mc.ClientUser.Service.ContractModel;
using Mc.Custom.ClientApp.Repository.Deposit;
using Mc.Custom.Entity.Deposit;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace CustomConsole.Task
{
    public class DepositMemberTask
    {
         public static  DepositMemberRepo memberRepo => RepositoryContainer.Resolve<DepositMemberRepo>();

        public static void InputMemberMobile()
        {
            var mallID = 10535;
           // mallID = 10232;

            var filePath = "D:\\储值卡会员列表.xlsx";
            var dt = new DataTable();
            // 标题
            dt.Columns.Add("姓名", typeof(string));
            dt.Columns.Add("手机号", typeof(string));
            dt.Columns.Add("失败原因", typeof(string));

            var data = ExcelHelper.ReadExcel(filePath, 1, new NpoiDataType[] { });

            Console.WriteLine("---------------储值卡会员导入 开始------------");

            for (var i = 0; i<1; i++)
            {
                var sheetName = "Sheet0";// "铂金会员";
                if(i == 1)
                {
                    sheetName = "黄金会员";
                } else if (i == 2)
                {
                    sheetName = "白银会员";
                }
                Console.WriteLine($"---------------储值卡{sheetName}------------");


                var dataTable = ExcelHelper.ExcelToDataTable(sheetName, filePath, true);

                IEnumerable<int> squares = Enumerable.Range(0, dataTable.Rows.Count).Select(x => x);
                List<int> numbersToShow = squares.ToList();

                Parallel.ForEach(numbersToShow, new ParallelOptions() { MaxDegreeOfParallelism = 3 }, (number, loopState) =>
                {
                    DataRow row = dataTable.Rows[number];
                    if (row != null)
                    {
                        var name = row[0].ToString();
                        var mobile = row[4].ToString();
                        if (!string.IsNullOrEmpty(mobile))
                        {
                            var mallCardReq = new MallCardGetRequest() { MallID = mallID, Mobile = mobile };
                            var mallCardRes = Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(mallCardReq).GetAwaiter().GetResult();
                            if (mallCardRes.Code == 1)
                            {
                                var memberdata = memberRepo.GetMemberInfoByID(mallID, mallCardRes.Data.UID).GetAwaiter().GetResult();
                                if (memberdata == null)
                                {
                                    var sumbited = new DepositMember()
                                    {
                                        MallID = mallID,
                                        Name = name,
                                        UID = mallCardRes.Data.UID,
                                        Mobile = mobile,
                                        CardNo = mallCardRes.Data.CardNo,
                                        CardPwd = "",
                                        Birthday = "",
                                        City = "",
                                        CityCodes = "",
                                        Address = "",
                                        CertificateType = "",
                                        IdentificationNumber = "",
                                        RecommenderNo = "",
                                        Children = new List<Child>(),
                                        OpenCardTime = DateTime.Now
                                    };
                                    memberRepo.InsertDepositInfo(sumbited).GetAwaiter().GetResult();
                                    Console.WriteLine($"姓名:{name},手机号:{mobile},导入成功");
                                }
                                else
                                {
                                    DataRow dr = dt.NewRow();
                                    dr["姓名"] = name;
                                    dr["手机号"] = mobile;
                                    dr["失败原因"] = "储值卡会员已存在";
                                    Console.WriteLine($"姓名:{name},手机号:{mobile},错误信息：储值卡会员已存在");
                                    dt.Rows.Add(dr);
                                }
                            }
                            else
                            {
                                DataRow dr = dt.NewRow();
                                dr["姓名"] = name;
                                dr["手机号"] = mobile;
                                dr["失败原因"] = mallCardRes.Message;
                                Console.WriteLine($"姓名:{name},手机号:{mobile},错误信息：{mallCardRes.Message}");
                                dt.Rows.Add(dr);
                            }
                        }
                    }
                });



                //foreach (DataRow row in dataTable.Rows)
                //{
                    //var name = row[0].ToString();
                    //var mobile = row[4].ToString();
                    //if (!string.IsNullOrEmpty(mobile))
                    //{
                    //    var mallCardReq = new MallCardGetRequest() { MallID = mallID, Mobile = mobile };
                    //    var mallCardRes = Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(mallCardReq).GetAwaiter().GetResult();
                    //    if (mallCardRes.Code == 1)
                    //    {
                    //        var memberdata = memberRepo.GetMemberInfoByID(mallID, mallCardRes.Data.UID).GetAwaiter().GetResult();
                    //        if (memberdata == null)
                    //        {
                    //            var sumbited = new DepositMember()
                    //            {
                    //                MallID = mallID,
                    //                Name = name,
                    //                UID = mallCardRes.Data.UID,
                    //                Mobile = mobile,
                    //                CardNo = mallCardRes.Data.CardNo,
                    //                CardPwd = "",
                    //                Birthday = "",
                    //                City = "",
                    //                CityCodes = "",
                    //                Address = "",
                    //                CertificateType = "",
                    //                IdentificationNumber = "",
                    //                RecommenderNo = "",
                    //                Children = new List<Child>(),
                    //                OpenCardTime = DateTime.Now
                    //            };
                    //            memberRepo.InsertDepositInfo(sumbited).GetAwaiter().GetResult();
                    //            Console.WriteLine($"姓名:{name},手机号:{mobile},导入成功");
                    //        }
                    //        else
                    //        {
                    //            DataRow dr = dt.NewRow();
                    //            dr["姓名"] = name;
                    //            dr["手机号"] = mobile;
                    //            dr["失败原因"] = "储值卡会员已存在";
                    //            Console.WriteLine($"姓名:{name},手机号:{mobile},错误信息：储值卡会员已存在");
                    //            dt.Rows.Add(dr);
                    //        }
                    //    }
                    //    else
                    //    {
                    //        DataRow dr = dt.NewRow();
                    //        dr["姓名"] = name;
                    //        dr["手机号"] = mobile;
                    //        dr["失败原因"] = mallCardRes.Message;
                    //        Console.WriteLine($"姓名:{name},手机号:{mobile},错误信息：{mallCardRes.Message}");
                    //        dt.Rows.Add(dr);
                    //    }
                    //}
                //}
            }

            Console.WriteLine("---------------储值卡会员导入 结束--------------");

            ExcelHelper.DataTableToExcel(dt, "deposit", @"D:\储值卡会员导入错误信息" + DateTime.Now.ToString("yyyyMMddHHmmssfff") + ".xls");//+ "\\" 

        }



    }
}
