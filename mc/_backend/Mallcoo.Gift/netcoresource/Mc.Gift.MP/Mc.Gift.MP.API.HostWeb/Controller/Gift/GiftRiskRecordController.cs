using System.Data;
using Mc.Gift.MP.API.HostWeb.Filters;
using Mc.Gift.MP.API.HostWeb.Util;
using Mc.Gift.MP.ContractModel.Base;
using Mc.Gift.MP.ContractModel.Gift.Model.Risk;
using Mc.Gift.MP.ContractModel.Gift.Request;
using Mc.Gift.MP.Service.Gift;
using Microsoft.AspNetCore.Mvc;
using NLog;

namespace Mc.Gift.MP.API.HostWeb.Controller.Gift
{
    [CheckPermission(PermissionList.GiftRiskRecordList)]
    public class GiftRiskRecordController : BaseController
    {
        private static readonly Logger Log = LogManager.GetCurrentClassLogger();
        private readonly GiftRiskRecordService service;
        public GiftRiskRecordController(GiftRiskRecordService service)
        {
            this.service = service;
        }

        [HttpPost]
        public Task<BasePageResponse<GiftRiskRecordModel>> GetPageList(GiftRiskRecordPageRequest request) => service.GetPageList(request);
        [HttpGet]
        public async Task<IActionResult> ExportList([FromQuery] GiftRiskRecordPageRequest request)
        {
            try
            {
                var records = await service.ExportList(request);
                using var table = new DataTable();
                foreach (var name in new[]
                {
                    "事件ID",
                    "订单号",
                    "UID",
                    "手机号",
                    "礼品ID",
                    "礼品名称",
                    "数量",
                    "下单时间",
                    "支付方式",
                    "查询时间",
                    "风控是否响应",
                    "查询ID",
                    "结果返回时间",
                    "风险等级",
                    "处置类别",
                    "处置方式",
                    "处置时间",
                    "核验结果",
                    "拦截文案",
                    "实付积分",
                    "实付金额（元）",
                    "拦截资金（元）"
                }

                )
                {
                    table.Columns.Add(name);
                }

                foreach (var record in records)
                {
                    table.Rows.Add(record.EventID, record.OrderNo ?? "--", record.UID, record.Mobile ?? "--", record.GiftID, record.GiftName, record.Count, FormatTime(record.FirstRequestTime), PayTypeName(record.GiftPayType), FormatTime(record.QueryTime), record.HasResponse ? "是" : "否", record.QueryID ?? "--", FormatTime(record.ResponseTime), record.RiskLevel, DisposalName(record.DisposalType), record.DisposalMethod, FormatTime(record.DisposalTime), record.VerifyResult == "PASS" ? "通过" : record.VerifyResult == "FAIL" ? "失败" : "--", record.BlockMessage ?? "--", record.PaidBonus?.ToString("0.##") ?? "--", record.PaidMoney?.ToString("0.00") ?? "--", record.BlockedLossAmount.ToString("0.00"));
                }

                using var stream = ExcelUtil.ExportExcel(table);
                Log.Info("风控记录导出 mallID={0} rows={1}", request.MallID, records.Count);
                return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"GiftRiskRecord_{DateTime.Now:yyyyMMddHHmmss}.xlsx");
            }
            catch (Exception ex)
            {
                Log.Error(ex, "风控记录导出失败 mallID={0}", request.MallID);
                return new JsonResult(new BaseResponse<int> { Code = 0, Message = ex is UnauthorizedAccessException ? ex.Message : "导出失败，请稍后重试" });
            }
        }

        private static string FormatTime(DateTime? time) => time?.ToString("yyyy-MM-dd HH:mm:ss") ?? "--";
        private static string DisposalName(string type) => type == "ALLOWED" ? "通过" : type == "VERIFY" ? "核验" : type == "BLOCKED" ? "拦截" : "--";
        private static string PayTypeName(int type) => type == 0 ? "全积分支付" : type == 1 ? "混合支付" : type.ToString();
    }
}
