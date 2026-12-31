using CustomConsole.Util;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace CustomConsole.Task
{
    public class CheckBillTaskJDY
    {
        public static void CheckBill()
        {
            var basePath = "E:\\接口文档\\Crm接口【2020-05&2020-10】\\淼赢\\小票训练数据2020519.xlsx";
            var dataset = ExcelHelper.ReadExcel(basePath, 2, new NpoiDataType[] { });
            if (dataset.Tables[0] != null)
            {
                var table = dataset.Tables[0];
                if (table.Rows.Count > 0)
                {
                    var dt = new DataTable();
                    // 标题
                    dt.Columns.Add("文件名", typeof(string));
                    dt.Columns.Add("识别结果", typeof(string));
                    dt.Columns.Add("小票置信度", typeof(string));
                    dt.Columns.Add("小票模板置信度", typeof(string));

                    dt.Columns.Add("金额", typeof(string));
                    dt.Columns.Add("金额置信度", typeof(string));

                    dt.Columns.Add("消费时间", typeof(string));
                    dt.Columns.Add("时间置信度", typeof(string));

                    dt.Columns.Add("商户", typeof(string));
                    dt.Columns.Add("商户置信度", typeof(string));

                    dt.Columns.Add("单号", typeof(string));
                    dt.Columns.Add("单号置信度", typeof(string));

                    Console.WriteLine("---------------小票识别开始------------");
                    var numbersToShow = new List<int>();
                    for (int i = 0; i < table.Rows.Count; i++)
                    {
                        var imgurl = table.Rows[i][0];
                        Console.WriteLine("当前执行第：" + (i + 1) + "条，URL：" + imgurl);
                        if (!imgurl.ToString().ToLower().Contains("http"))
                        {
                            continue;
                        }
                        DataRow dr = dt.NewRow();
                        dr["文件名"] = imgurl;
                        try
                        {
                            var result = Mc.MallCardHelper.MallCardOutSideHelper.RecognizeReceipt(new Mc.MVip.Contract.Param.RecognizeReceiptParam()
                            {
                                MallID = 11468,
                                ImageData = imgurl.ToString().ToLower()
                            });
                            if (result.Code == 1)
                            {
                                var recognize = result;
                                if (recognize.Data.code == 200)
                                {
                                    dr["识别结果"] = "成功";
                                    dr["小票置信度"] = recognize.Data.result.WholeConfidence;
                                    dr["小票模板置信度"] = recognize.Data.result.ReceiptTemplateConfidence;
                                    if (recognize.Data.result.ocr_data_list != null && recognize.Data.result.ocr_data_list.Any())
                                    {
                                        foreach (var ocr in recognize.Data.result.ocr_data_list)
                                        {
                                            if (ocr.key == "money")
                                            {
                                                dr["金额"] = ocr.value;
                                                dr["金额置信度"] = ocr.confidence;
                                            }
                                            if (ocr.key == "date")
                                            {
                                                dr["消费时间"] = ocr.value;
                                                dr["时间置信度"] = ocr.confidence;
                                            }
                                            if (ocr.key == "shop")
                                            {
                                                dr["商户"] = ocr.value;
                                                dr["商户置信度"] = ocr.confidence;
                                            }
                                        }
                                    }
                                }
                                else
                                {
                                    dr["识别结果"] = "失败";
                                    dr["文件名"] = imgurl;
                                }
                            }
                            else
                            {
                                dr["识别结果"] = "失败";
                                dr["文件名"] = imgurl;
                            }

                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine("当前执行第：" + (i + 1) + "条，异常：" + ex.Message);
                            dr["识别结果"] = "失败";
                            dr["文件名"] = imgurl;
                        }
                        dt.Rows.Add(dr);
                    }

                    //Parallel.For(0, 10,
                    //    new ParallelOptions() { MaxDegreeOfParallelism = 5 },
                    //    (i, loopState) =>
                    //    {

                    //    });
                    //Parallel.ForEach(numbersToShow, new ParallelOptions() { MaxDegreeOfParallelism = 1 }, (number, loopState) =>
                    //{                                                      
                    //});
                    Console.WriteLine("---------------识别结束--------------");

                    ExcelHelper.DataTableToExcel(dt, "bill", "E:\\" + "[淼赢]小票识别结果" + DateTime.Now.ToString("yyyyMMdd") + ".xls");//+ "\\" 
                }
            }
        }
    }

    /// <summary>
    /// 图像识别结果
    /// </summary>
    public class RecognizeReceiptModel
    {
        /// <summary>
        /// 返回的状态码
        /// </summary>
        public int code { get; set; }

        /// <summary>
        /// 状态码对应信息
        /// </summary>
        public string message { get; set; }

        /// <summary>
        /// 返回结果
        /// </summary>
        public RecognizeReceiptResult result { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public RecognizeReceiptModel()
        {
            result = new RecognizeReceiptResult();
        }
    }
    /// <summary>
    /// 小票识别返回结果
    /// </summary>
    public class RecognizeReceiptResult
    {
        /// <summary>
        /// 旋转后图片宽度
        /// </summary>
        public int rotated_image_width { get; set; }
        /// <summary>
        /// 旋转后图片高度
        /// </summary>
        public int rotated_image_height { get; set; }
        /// <summary>
        /// 图片旋转角度（原图经过顺时针旋转该角度后获得正确方向图片）
        /// </summary>
        public int image_angle { get; set; }
        /// <summary>
        /// 模板编号
        /// </summary>
        public string TemplateNumber { get; set; }
        /// <summary>
        /// 整体阈值置信度
        /// </summary>
        public string WholeConfidence { get; set; }
        /// <summary>
        /// 小票模板阈值置信度
        /// </summary>
        public string ReceiptTemplateConfidence { get; set; }
        /// <summary>
        /// OCR识别结果
        /// </summary>
        public List<OcrDataList> ocr_data_list { get; set; }
        /// <summary>
        /// 字段 sku 识别结果(名称、数量、金额)集合
        /// </summary>
        public List<OcrObjectDataList> ocr_object_data_list { get; set; }

        public RecognizeReceiptResult()
        {
            ocr_data_list = new List<OcrDataList>();
            ocr_object_data_list = new List<OcrObjectDataList>();
        }
    }
    /// <summary>
    /// 字段 sku 识别结果(名称、数量、金额)集合
    /// </summary>
    public class OcrObjectDataList
    {
        public OcrObjectDataList()
        {
            value = new List<Value>();
        }
        /// <summary>
        /// 字段sku
        /// </summary>
        public string object_key { get; set; }
        /// <summary>
        /// 识别字段结果集合
        /// </summary>
        public List<Value> value { get; set; }
    }

    /// <summary>
    /// 识别字段结果集合
    /// </summary>
    public class Value
    {
        /// <summary>
        /// sku名称
        /// </summary>
        public string data { get; set; }
        /// <summary>
        /// sku数量
        /// </summary>
        public string amount { get; set; }
        /// <summary>
        /// sku金额
        /// </summary>
        public string price { get; set; }
    }

    /// <summary>
    /// OCR识别结果
    /// </summary>
    public class OcrDataList
    {
        /// <summary>
        /// 识别字段类型
        /// </summary>
        public string key { get; set; }
        /// <summary>
        /// 识别字段结果
        /// </summary>
        public string value { get; set; }
        /// <summary>
        /// 识别字段在图片中的坐标位置
        /// </summary>
        public string position { get; set; }
        /// <summary>
        /// 识别字段置信度
        /// </summary>
        public string confidence { get; set; }
        /// <summary>
        /// 识别字段描述
        /// </summary>
        public string description { get; set; }
        /// <summary>
        /// Code (暂时只有商户使用 ShopID)
        /// </summary>
        public string Code { get; set; }
    }

}
