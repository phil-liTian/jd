using Mc.Util;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Mp.Console.ActivityConsole
{
    public class ActivityRefundSignService
    {

        public static async Task DoUpdate()
        {
            System.Console.WriteLine("获取券明细Excel数据...");
            var filePath = Path.Combine(AppContext.BaseDirectory, "支付数据.xlsx");
            var dt = Mc.Web.Util.ExcelHelper.ExcelToDataTable(filePath, "Sheet1", true);
            if (dt == null)
            {
                System.Console.WriteLine("表格数据格式有误或者地址不正确，无法读取到相关的数据...");
                return;
            }
            var list = new List<RefundModeItem>();
            RefundModeItem model;
            bool isContinue = true;
            System.Console.WriteLine("共" + dt.Rows.Count + "条数据");
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                try
                {
                    model = new RefundModeItem();
                    var row = dt.Rows[i];

                    if (string.IsNullOrEmpty(row["pid"].ToString()))
                    {
                        isContinue = false;
                        System.Console.WriteLine($"第{i + 1}行的pid没填写\n");
                        break;
                    }
                    model.PayCenterOrderID = row["pid"].ToString();
                    model.RefundNo = GUDIHelper.GetBy22();


                    list.Add(model);
                }
                catch (Exception ex)
                {
                    isContinue = false;
                    System.Console.WriteLine($"第{i + 1}行的数据有问题\n");
                    break;
                }
                var index = 0;
                if (isContinue)
                {
                    if (list.Count > 0)
                    {
                        System.Console.WriteLine($"数据集合中共取到{list.Count}条数据");
                        System.Console.WriteLine($"开始处理");
                        foreach (var item in list)
                        {
                            index++;
                            await ExecuteRefund(item);
                        }
                        System.Console.WriteLine($"共处理完成{index}条数据");
                    }
                }
            }
        }

        private static async Task ExecuteRefund(RefundModeItem item)
        {
            var refundParam = new PayCenter.Protocol.RefundRequest();
            refundParam.RefundNo = item.RefundNo;
            refundParam.OrderNo = item.PayCenterOrderID;
            // 多场次多人次时 使用订单金额
            refundParam.Amount = decimal.Parse("0.01");
            refundParam.OperatorUserId = 11;
            refundParam.OperatorName = "手动申请退款[刷]";
            refundParam.RefundDes = "手动申请退款[刷]";
            try
            {
                var refundResult = await PayCenter.Client.PayService.Instance.RefundAsync(request: refundParam); ;
            }
            catch
            {

            }
        }
    }

}
