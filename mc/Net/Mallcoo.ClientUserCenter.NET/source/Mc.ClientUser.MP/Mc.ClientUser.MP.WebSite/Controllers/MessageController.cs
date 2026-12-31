using Mallcoo.PMS.Client;
using Mc.ClientUser.Enum;
using Mc.ClientUser.MP.WebSite.Filters;
using Mc.ClientUser.MP.WebSite.Util;
using Mc.ClientUser.Repository;
using Microsoft.AspNetCore.Mvc;

namespace Mc.ClientUser.MP.WebSite.Controllers
{
    [CheckMaint("XTSCOMS")]
    [MallPermission]
    public class MessageController : BaseController
    {
        SMSVCodeRepo smsVCodeRepo = MongoDB.Repository.RepositoryContainer.Resolve<SMSVCodeRepo>();
        SMSVCodeListLogRepo smsVCodeListLogRepo = MongoDB.Repository.RepositoryContainer.Resolve<SMSVCodeListLogRepo>();
        SMSVCodeViewLogRepo smsVCodeViewLogRepo = MongoDB.Repository.RepositoryContainer.Resolve<SMSVCodeViewLogRepo>();
        /// <summary>
        /// 短信明细列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.SMSVCodeList)]
        public ActionResult SMSVCodeList()
        {
            ViewBag.mallID = Identity.MallID;
            return this.View();
        }

        /// <summary>
        /// 短信明细列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.SMSVCodeList)]
        public async Task<ActionResult> SMSVCodeListView(long? mallID, string mobile, DateTime? expTimeStart, DateTime? expTimeEnd, string jsFunc, int pageIndex = 1, int pageSize = 20)
        {
            if (!mallID.HasValue)
            {
                mallID = Identity.MallID;
            }
            var smsvcodelist = await smsVCodeRepo.GetList(mallID, mobile, expTimeStart, expTimeEnd, pageIndex, pageSize);
            long count = await smsVCodeRepo.GetCount(mallID, mobile, expTimeStart, expTimeEnd);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");

            // 脱敏：短信内容中的验证码替换为****，验证码字段不下发；明文只能通过单条查看接口获取
            if (smsvcodelist != null)
            {
                foreach (var item in smsvcodelist)
                {
                    if (!string.IsNullOrEmpty(item.Content) && !string.IsNullOrEmpty(item.VCode))
                    {
                        item.Content = item.Content.Replace(item.VCode, "****");
                    }
                    item.VCode = null;
                }
            }

            List<long> smsVcodeIDList = new List<long>();
            if (smsvcodelist?.Count > 0)
            {
                smsVcodeIDList = smsvcodelist.Select(t => t.ID).ToList();
            }

            await smsVCodeListLogRepo.InsertAsync(new Entity.SMSVCodeListLog()
            {
                MallID = mallID.Value,
                SMSVCodeIDList = smsVcodeIDList,
                OperatorID = Identity.CMSUser.ID,
                Operator = Identity.CMSUser.Name
            });

            ViewBag.SMSVCodeList = smsvcodelist;
            ViewBag.pager = pager;
            // 小眼睛按钮 data-mallid 的取值来源
            ViewBag.mallID = mallID;
            return View();
        }

        /// <summary>
        /// 查询单条短信验证码明文（每次调用落查看日志）
        /// 越权防护：双条件（记录ID+商场ID）查库，其他商场的记录查不到
        /// </summary>
        /// <param name="id">短信验证码记录id</param>
        /// <param name="mallID">商场id</param>
        /// <returns>该条短信内容与验证码明文</returns>
        [HttpPost]
        [CheckPermission(PermissionList.SMSVCodeList)]
        public async Task<JsonResult> GetSMSVCodeDetail(long id, long? mallID)
        {
            if (!mallID.HasValue)
            {
                mallID = Identity.MallID;
            }
            // ID+MallID 双条件：其他商场的记录查不到，天然防越权
            var smsVCode = await smsVCodeRepo.GetByID(id, mallID.Value);
            if (smsVCode == null)
            {
                return JsonError("没有找到该短信记录!");
            }

            // 留痕：每次明文下发落查看日志；写入失败不阻断明文返回，降级为错误日志
            try
            {
                await smsVCodeViewLogRepo.InsertAsync(new Entity.SMSVCodeViewLog()
                {
                    MallID = mallID.Value,
                    SMSVCodeID = smsVCode.ID,
                    Mobile = smsVCode.Mobile,
                    OperatorID = Identity.CMSUser.ID,
                    Operator = Identity.CMSUser.Name
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"GetSMSVCodeDetail插入验证码查看日志失败, mallID:{mallID.Value}, smsVCodeID:{id}, operator:{Identity.CMSUser.Name}, msg:{ex.Message}");
                Console.WriteLine($"堆栈跟踪: {ex.StackTrace}");
            }

            return JsonSuccess("查询成功!", new { smsVCode.Content, smsVCode.VCode });
        }

        /// <summary>
        /// 验证码查看历史记录
        /// mallID 由 URL 参数带入页面隐藏域，不在此赋值兜底；缺省时由类级 [MallPermission] 拦截
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.SMSVCodeViewLogList)]
        public ActionResult SMSVCodeViewLogList()
        {
            return this.View();
        }

        /// <summary>
        /// 验证码查看历史记录列表
        /// mallID 为必传参数，不做任何回落——缺省/非法时类级 [MallPermission] 已拦截"请指定商场"
        /// 越权防护：MallPermission 过滤器校验商场权限 + 数据层 Eq(MallID) 过滤双层
        /// </summary>
        /// <param name="mallID">商场id，必传</param>
        /// <param name="operator">操作人姓名，精确匹配</param>
        /// <param name="mobile">被查看记录的手机号码</param>
        /// <param name="viewTimeStart">查看时间起</param>
        /// <param name="viewTimeEnd">查看时间止</param>
        /// <param name="jsFunc">分页回调函数名</param>
        /// <param name="pageIndex">页码</param>
        /// <param name="pageSize">页大小</param>
        /// <returns>查看日志列表局部视图</returns>
        [CheckPermission(PermissionList.SMSVCodeViewLogList)]
        public async Task<ActionResult> SMSVCodeViewLogListView(long mallID, string @operator,
            string mobile, DateTime? viewTimeStart, DateTime? viewTimeEnd,
            string jsFunc, int pageIndex = 1, int pageSize = 20)
        {
            // Action 内局部解析 Repo 实例：不依赖类字段，保证本功能可独立编译（与 GetSMSVCodeDetail 解耦）
            var smsVCodeViewLogRepo = MongoDB.Repository.RepositoryContainer.Resolve<SMSVCodeViewLogRepo>();
            var logList = await smsVCodeViewLogRepo.GetList(mallID, @operator, mobile,
                viewTimeStart, viewTimeEnd, pageIndex, pageSize);
            long count = await smsVCodeViewLogRepo.GetCount(mallID, @operator, mobile,
                viewTimeStart, viewTimeEnd);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");

            ViewBag.LogList = logList;
            ViewBag.pager = pager;
            return View();
        }

        /// <summary>
        /// 导出用户列表(按条件导出)
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.SMSVCodeList)]
        public async Task ExportSMSVodeByCondition(long? mallID, string mobile, DateTime? expTimeStart, DateTime? expTimeEnd)
        {
            if (!mallID.HasValue)
            {
                mallID = Identity.MallID;
            }
            var smsvcodelist = await smsVCodeRepo.GetList(mallID, mobile, expTimeStart, expTimeEnd);

            if (smsvcodelist != null && smsvcodelist.Count() > 0)
            {
                var title = "验证码短信列表";
                //导出Excel文件
                string fileName = string.Format("{0}({1})", title, DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss"));
                Mc.ClientUser.Util.ExcelUtil.ExportDownload(DownExcelBLL.GetSMSVcodeHistoryDataTable(smsvcodelist), fileName);
            }
            else
            {
                await Response.WriteAsync("<script>alert('没有可以导出的数据')</script>");
                // TODO: Response.End();
            }
        }
    }
}