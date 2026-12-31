using CustomConsole.Util;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Mc.Mall.Service.ContractModel;

namespace CustomConsole.TestMallCard
{
    public class QueryMallCard
    {
        public static async System.Threading.Tasks.Task Invoke()
        {
            int pageIndex = 1, pageSize = 30; var getMore = true;
            List<MallInfoModel> mallInfos = new List<MallInfoModel>();
            do
            {
                var getMallList = Mc.Mall.Client.APIClient.GetInstance.GetMallList(new Mc.Mall.Service.ContractModel.GetMallListRequest()
                {
                    PageIndex = pageIndex++,
                    PageSize = pageSize
                });
                if (getMallList.Code != 1)
                {
                    getMore = false;
                }
                else
                {
                    if (getMallList.Data == null || !getMallList.Data.Any())
                    {
                        getMore = false;
                    }
                    else
                    {
                        mallInfos.AddRange(getMallList.Data);
                        if (getMallList.Data.Count < pageSize)
                        {
                            getMore = false;
                        }
                    }
                }
            } while (getMore);

            if (mallInfos != null)
            {
                Console.WriteLine("总条数：" + mallInfos.Count);
                List<QueryResult> queryResults = new List<QueryResult>();
                int sortIndex = 0;
                foreach (var item in mallInfos)
                {
                    Console.WriteLine($"当前执行条数：{++sortIndex}，商场MallID：{item.MallID}，商场名称：{item.MallName}");
                    try
                    {
                        var result = await Mc.MallCardHelper.MallCardOutSideHelper.QueryUserAsync(new Mc.MVip.Contract.Param.QueryMemberParam()
                        {
                            MallID = item.MallID,
                            Query = "18827506221",
                            QueryType = Mc.MVip.Code.Enum.QueryType.Mobile,
                            QueryMode = new Mc.MVip.Contract.Param.QueryMode()
                            {
                                Mobile = "18827506221"
                            }
                        });
                        MallCardInfo info = new MallCardInfo();
                        if (result.Code == 1)
                        {
                            info = new MallCardInfo()
                            {
                                CardNo = result.Data?.CardNo,
                                DisplayCardNo = result.Data?.DisplayCardNo,
                                Mobile = result.Data?.Mobile,
                                VipGrade = result.Data.VipGrade
                            };
                        }
                        QueryResult query = new QueryResult()
                        {
                            MallID = item.MallID,
                            MallName = item.MallName,
                            BusCode = result.Code,
                            Result = JsonConvert.SerializeObject(info),
                            Exception = result.Message
                        };
                        queryResults.Add(query);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.Message);
                        continue;
                    }
                }

                var memoryStream = GetCleanupBonusDataTable(queryResults).ExportExcel();
                var filename = string.Format("3rdMallCard_接口调用执行结果_{0}.xlsx", DateTime.Now.ToString("yyyyMMddHHmmss"));
                string path = AppDomain.CurrentDomain.BaseDirectory + "//QueryUser";
                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }
                path = path + "//" + filename;
                using (MemoryStream stream = new MemoryStream(memoryStream.ToArray()))
                {
                    using (FileStream fileStream = new FileStream(path, FileMode.Create, FileAccess.Write))
                    {
                        stream.WriteTo(fileStream);
                    }
                }

            }
        }

        public static DataTable GetCleanupBonusDataTable(List<QueryResult> list)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("MallID", typeof(string));
            dt.Columns.Add("MallName", typeof(string));
            dt.Columns.Add("BusCode", typeof(string));
            dt.Columns.Add("Result", typeof(string));
            dt.Columns.Add("Exception", typeof(string));
            if (list != null)
            {
                foreach (var order in list)
                {
                    DataRow dr = dt.NewRow();
                    dr["MallID"] = order.MallID;
                    dr["MallName"] = order.MallName;
                    dr["BusCode"] = order.BusCode;
                    dr["Result"] = order.Result;
                    dr["Exception"] = order.Exception;
                    dt.Rows.Add(dr);
                }
            }
            return dt;
        }


    }

    public class QueryResult
    {
        public long MallID { get; set; }
        public string MallName { get; set; }
        public int BusCode { get; set; }
        public string Result { get; set; }
        public string Exception { get; set; }
    }

    public class MallCardInfo
    {
        public string CardNo { get; set; }
        public string DisplayCardNo { get; set; }
        public string VipGrade { get; set; }
        public string Mobile { get; set; }
    }
}
