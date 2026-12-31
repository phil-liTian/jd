using CustomConsole.Util;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomConsole.Task
{
    public class CheckBillTask
    {
        public static void CheckBill()
        {
            var basePath = AppDomain.CurrentDomain.BaseDirectory + "小票图片-包括bmpjpgpng";
            var directorys = Directory.GetDirectories(basePath);
            foreach (var directory in directorys)
            {
                var curr_dir = directory;// + "\\png";
                Console.WriteLine(directory);
                var files = Directory.GetFiles(curr_dir);
                var dt = new DataTable();
                // 标题
                dt.Columns.Add("文件名", typeof(string));
                dt.Columns.Add("识别结果", typeof(string));
                dt.Columns.Add("识别时间", typeof(string));

                dt.Columns.Add("金额", typeof(string));
                dt.Columns.Add("金额置信度", typeof(string));

                dt.Columns.Add("消费时间", typeof(string));
                dt.Columns.Add("时间置信度", typeof(string));

                dt.Columns.Add("商户", typeof(string));
                dt.Columns.Add("商户置信度", typeof(string));

                dt.Columns.Add("单号", typeof(string));
                dt.Columns.Add("单号置信度", typeof(string));

                DataColumn dc = new DataColumn();
                var currentIndex = 0;
                foreach (var file in files)
                {
                    Console.WriteLine("当前商户第"+ (++currentIndex) +"张，"+ file.Substring(file.LastIndexOf('\\') + 1));
                    DataRow dr = dt.NewRow();
                    dr["文件名"] = file.Substring(file.LastIndexOf('\\') + 1);
                    //Console.WriteLine("---------------上传开始--------------------");
                    //var up_result = UploadFileToOss.UploadFileT(file);
                    //if (!up_result.Item1)
                    //{
                    //    continue;
                    //}
                    //Console.WriteLine(up_result.Item2);
                    //Console.WriteLine("---------------上传结束--------------------");
                    // 文件转成base64
                    var base64file = UploadFileToOss.ConvertToBase64(file);
                    if (string.IsNullOrEmpty(base64file))
                    {
                        continue;
                    }
                    Console.WriteLine("---------------识别开始------------");
                    var checkRes = Mc.MallCardHelper.MallCardOutSideHelper.Any(new Mc.MVip.Contract.Param.AnyParam
                    {
                        MallID = 10435,
                        Method = "RecognizeReceipt",
                        Args = new List<string> { base64file }
                    });
                    try
                    {
                        var checkObj = Newtonsoft.Json.JsonConvert.DeserializeObject<CheckResult>(checkRes.Data.Response);
                        if (checkObj.code == 200)
                        {
                            dr["识别结果"] = "成功";
                            dr["识别时间"] = checkObj.cost_time.ToString();
                            // 识别信息
                            var ocrDatas = checkObj.result.ocr_data_list;
                            if (ocrDatas != null)
                            {
                                var money_ocr = ocrDatas.FirstOrDefault(e => e.key == "money");
                                if (money_ocr != null)
                                {
                                    dr["金额"] = money_ocr.value;
                                    dr["金额置信度"] = money_ocr.confidence;
                                }

                                var date_ocr = ocrDatas.FirstOrDefault(e => e.key == "date");
                                if (date_ocr != null)
                                {
                                    dr["消费时间"] = date_ocr.value;
                                    dr["时间置信度"] = date_ocr.confidence;
                                }

                                var shop_ocr = ocrDatas.FirstOrDefault(e => e.key == "shop");
                                if (shop_ocr != null)
                                {
                                    dr["商户"] = shop_ocr.value;
                                    dr["商户置信度"] = shop_ocr.confidence;
                                }

                                var no_ocr = ocrDatas.FirstOrDefault(e => e.key == "no");
                                if (no_ocr != null)
                                {
                                    dr["单号"] = no_ocr.value;
                                    dr["单号置信度"] = no_ocr.confidence;
                                }
                            }
                        }
                        else
                        {
                            dr["识别结果"] = "失败";
                        }
                    }
                    catch (Exception ex)
                    {
                        dr["识别结果"] = "失败";
                    }
                    Console.WriteLine("---------------识别结束--------------");
                    
                    dt.Rows.Add(dr);
                }
                ExcelHelper.DataTableToExcel(dt, "bill", directory + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xls");//+ "\\" 
            }
        }
    }

    public class CheckBillModel
    {
        public string filename { get; set; }

        public string checkresult { get; set; }

        /// <summary>
        /// 时间
        /// </summary>
        public string date { get; set; }

        /// <summary>
        /// 时间-置信度
        /// </summary>
        public string date_confidence { get; set; }

        /// <summary>
        /// 单号
        /// </summary>
        public string no { get; set; }

        /// <summary>
        /// 单号-置信度
        /// </summary>
        public string no_confidence { get; set; }

        /// <summary>
        /// 商户
        /// </summary>
        public string shop { get; set; }

        /// <summary>
        /// 商户-置信度
        /// </summary>
        public string shop_confidence { get; set; }

        /// <summary>
        /// 金额
        /// </summary>
        public string money { get; set; }

        /// <summary>
        /// 金额-置信度
        /// </summary>
        public string money_confidence { get; set; }

        /// <summary>
        /// 时间
        /// </summary>
        public string cost_time { get; set; }
    }


    public class CheckResult
    {
        public int cost_time { get; set; }
        public Result result { get; set; }
        public int code { get; set; }
        public string message { get; set; }
    }

    public class Result
    {
        public int rotated_image_height { get; set; }
        public int image_angle { get; set; }
        public object[] ocr_object_data_list { get; set; }
        public int rotated_image_width { get; set; }
        public Ocr_Data_List[] ocr_data_list { get; set; }
    }

    public class Ocr_Data_List
    {
        public string value { get; set; }
        public string description { get; set; }
        public string position { get; set; }
        public string key { get; set; }
        public string confidence { get; set; }
    }

}
