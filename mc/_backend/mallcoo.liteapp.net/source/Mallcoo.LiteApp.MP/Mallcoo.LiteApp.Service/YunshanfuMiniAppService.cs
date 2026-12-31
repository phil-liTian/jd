using Mallcoo.LiteApp.Business;
using Mallcoo.LiteApp.Business.Http;
using Mallcoo.LiteApp.Code;
using Mallcoo.LiteApp.DataAccess;
using Mallcoo.LiteApp.DataAccess.lite;
using Mallcoo.LiteApp.DataAccess.op;
using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Entity.MiniApp;
using Mallcoo.LiteApp.Enum;
using Mc.Mall.Service.ContractModel;
using Mc.YunShanFu.Service.Entity;
using Microsoft.Extensions.DependencyInjection;
using System.Configuration;
using System.Data;

namespace Mallcoo.LiteApp.Service
{
    public class YunshanfuMiniAppService
    {
        #region init

        private const int YunshanfuSUCCESSCODE = 0;

        //小程序功能页面
        private readonly string LiteAppActionPath = "v/index/index";

        private YunshanfuMiniAppRepository miniAppRep = GlobalAppContext.ServiceProvider.GetRequiredService<YunshanfuMiniAppRepository>();

        /// <summary>
        /// 开放平台
        /// </summary>
        private AppAuthRepository op_miniAppRep = GlobalAppContext.ServiceProvider.GetRequiredService<AppAuthRepository>();
        private YunShanFuAppConfigRepository yunShanFuAppConfigRepository = GlobalAppContext.ServiceProvider.GetRequiredService<YunShanFuAppConfigRepository>();

        /// <summary>
        /// 小程序配置
        /// </summary>
        private ConfigRepository configRep = GlobalAppContext.ServiceProvider.GetRequiredService<ConfigRepository>();

        private TemplateRepository templateRepository = GlobalAppContext.ServiceProvider.GetRequiredService<TemplateRepository>();
        private BindQrCodeRepository bindQrCodeRepository = GlobalAppContext.ServiceProvider.GetRequiredService<BindQrCodeRepository>();
        private QRCodeBusinessConfigRepository qRCodeBusinessConfigRepository = GlobalAppContext.ServiceProvider.GetRequiredService<QRCodeBusinessConfigRepository>();

        /// <summary>
        /// 认证文件
        /// </summary>
        private AuthFileRepository authFileRep = GlobalAppContext.ServiceProvider.GetRequiredService<AuthFileRepository>();

        private readonly string QRCodePlaceHolder = "mallid";
        private readonly string QRCodePlaceHolder_miniAppId = "miniAppId";

        private HistoryService historyService = new HistoryService();

        #endregion

        /// <summary>
        /// 按条件查询小程序列表
        /// </summary>
        /// <returns></returns>
        public async Task<Pager<YunshanfuMiniApp>> GetYunshanfuMiniApps(YunshanfuMiniApp liteApp, int pageSize, int pageIndex)
        {
            var result = await miniAppRep.GetYunshanfuMiniApps(liteApp, pageSize, pageIndex);
            return result;
        }

        public async Task<string> ExportYunshanfuMiniApps(YunshanfuMiniApp liteApp)
        {
            var apps = await miniAppRep.GetExportYunshanfuMiniApps(liteApp);
            if (apps.IsEmptyList())
            {
                throw new McException(ApiReponseCode.ExportFail, "当前查询条件下无任何数据");
            }
            var releaseHistories = await historyService.GetReleaseHistories();
            //生成DataTable
            var dataTable = GetLiteAppsDataTable(apps, releaseHistories);
            //Excel文件名称
            var fileName = DateTime.Now.ToString("yyyyMMddHHmmss") + ".xls";
            //导出Excel
            var relativePath = "ExcelExport/";
            var absolutePath = HttpHelper.GetServerPath(relativePath);
            Util.ExportExcel(dataTable, absolutePath, fileName);
            return Path.Combine(absolutePath,fileName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="liteAppList"></param>
        /// <returns></returns>
        private DataTable GetLiteAppsDataTable(List<YunshanfuMiniApp> liteAppList, List<History> releaseHistories)
        {
            var table = new DataTable();
            table.Columns.Add("ID", typeof(string));
            table.Columns.Add("小程序昵称", typeof(string));
            table.Columns.Add("Appid", typeof(string));
            table.Columns.Add("商场", typeof(string));
            table.Columns.Add("创建时间", typeof(string));
            table.Columns.Add("第一次发布时间", typeof(string));
            table.Columns.Add("更改时间", typeof(string));
            table.Columns.Add("是否标准", typeof(string));
            table.Columns.Add("是否正式", typeof(string));

            foreach (var item in liteAppList)
            {
                var row = table.NewRow();
                row["ID"] = item.ID;
                row["小程序昵称"] = item.Name;
                row["Appid"] = item.AppID;
                row["商场"] = GetAllMallId(item);
                row["第一次发布时间"] = GetFirstReleaseTime(releaseHistories, item.ID);
                row["创建时间"] = item.CreateTime.ToString("yyyy-MM-dd HH:mm:ss");
                row["更改时间"] = item.LastUpdateTime?.ToString("yyyy-MM-dd HH:mm:ss") ?? "";
                row["是否标准"] = item.VersionType.GetDesc();
                row["是否正式"] = item.ReleaseType.GetDesc();
                table.Rows.Add(row);
            }
            return table;
        }

        private string GetFirstReleaseTime(List<History> releaseHistories, long id)
        {
            if (releaseHistories.IsEmptyList()) return "";
            var appReleaseHistories = releaseHistories.Where(x => x.MiniAppID == id).ToList();
            if (appReleaseHistories.IsEmptyList()) return "";
            appReleaseHistories = appReleaseHistories.OrderBy(x => x.LastUpdateTime).ToList();
            var lastUpdateTime = appReleaseHistories.First().LastUpdateTime;
            if (!lastUpdateTime.HasValue) return "";
            var result = lastUpdateTime.Value.ToString("yyyy-MM-dd HH:mm:ss");
            return result;
        }

        private static string GetAllMallId(YunshanfuMiniApp liteApp)
        {
            var mallId = liteApp.MallID.ToString();
            if (liteApp.Malls.IsEmptyList()) return mallId;
            var mallIds = string.Join(",", liteApp.Malls.Where(x => x.MallId != 0).Select(x => x.MallId));
            if (liteApp.Malls.Any(l => l.MallId == liteApp.MallID))
            {
                return mallIds;
            }
            else
            {
                mallId += "," + mallIds;
            }
            return mallId;
        }

        /// <summary>
        /// 获取小程序相关信息
        /// </summary>
        /// <param name="appid"></param>
        /// <returns></returns>
        public async Task<YunshanfuMiniApp> GetYunshanfuMiniApp(long miniAppId)
        {
            return await miniAppRep.GetYunshanfuMiniApp(miniAppId);
        }

        ///// <summary>
        ///// 查询支付宝授权的小程序列表
        ///// </summary>
        ///// <param name="mallId"></param>
        ///// <param name="pageIndex"></param>
        ///// <param name="pageSize"></param>
        ///// <returns></returns>
        //public async Task<Tuple<List<AppAuth>, long>> GetOpYunshanfuLiteAppList(long mallId, int pageIndex, int pageSize)
        //{
        //    return await op_miniAppRep.GetYunshanfuLiteAppList(mallId, pageIndex, pageSize);
        //}

        /// <summary>
        /// 添加小程序
        /// </summary>
        /// <param name="liteApp"></param>
        /// <returns></returns>
        public async Task AddYunshanfuMiniApp(YunshanfuMiniApp liteApp)
        {
            await miniAppRep.AddOne(liteApp);
        }

        /// <summary>
        /// 更新当前小程序的信息
        /// </summary>
        /// <param name="miniApp"></param>
        /// <returns></returns>
        public async Task UpdateMiniApp(YunshanfuMiniApp miniApp)
        {
            await miniAppRep.UpdateOne(miniApp);
        }



        /// <summary>
        /// 移除小程序
        /// </summary>
        /// <returns></returns>
        public async Task DeleteLiteApp(long miniAppId)
        {
            await miniAppRep.DeleteMiniApp(miniAppId);
        }

        public async Task<List<YunshanfuMiniApp>> GetLiteAppMalls(long? mallId)
        {
            return await miniAppRep.GetLiteAppMalls(mallId);
        }

        public List<YunshanfuMiniApp> GetMallList()
        {
            int pageIndex = 1;
            int pageSize = 300;
            var allMalls = new List<YunshanfuMiniApp>();
            List<YunshanfuMiniApp> malls = null;
            do
            {
                malls = GetPageMallList(pageIndex, pageSize);
                if (malls.IsEmptyList()) break;
                allMalls.AddRange(malls);
                pageIndex++;
            }
            while (malls != null && pageSize == malls.Count);
            return allMalls;
        }

        private List<YunshanfuMiniApp> GetPageMallList(int pageIndex, int pageSize)
        {
            try
            {
                var request = new GetMallListRequest
                {
                    Status = 1,
                    PageIndex = pageIndex,
                    PageSize = pageSize
                };
                var result = Mc.Mall.Client.APIClient.GetInstance.GetMallList(request);
                if (result != null && result.Data != null & result.Data.Count > 0)
                {
                    return result.Data.Select(x => new YunshanfuMiniApp { MallID = x.MallID, MallName = x.MallName }).ToList();
                }
                return new List<YunshanfuMiniApp>();
            }
            catch (Exception ex)
            {
                return new List<YunshanfuMiniApp>();
            }
        }


        /// <summary>
        /// 验证两个字典是否相等
        /// </summary>
        /// <param name="sourceDictionary"></param>
        /// <param name="targetDictionary"></param>
        /// <returns></returns>
        public bool EqualDictionary(Dictionary<string, string> sourceDictionary, Dictionary<string, string> targetDictionary)
        {
            //空字典直接返回False,即使是两个都是空字典,也返回False
            if (sourceDictionary == null && targetDictionary != null || sourceDictionary != null && targetDictionary == null)
            {
                return false;
            }

            if (object.ReferenceEquals(sourceDictionary, targetDictionary))
            {
                return true;
            }
            //如果字典键值对书目不同，则不相等
            if (sourceDictionary.Count != targetDictionary.Count)
            {
                return false;
            }

            //比较两个字典的Key与Value
            foreach (var item in sourceDictionary)
            {
                //如果目标字典不包含源字典任意一项,则不相等
                if (!targetDictionary.ContainsKey(item.Key))
                {
                    return false;
                }

                //如果同一个字典项的值不相等,则不相等
                if (!targetDictionary[item.Key].Equals(item.Value))
                {
                    return false;
                }
            }
            return true;
        }

        /// <summary>
        /// 手动更新小程序状态，当特殊情况下状态不对的时候
        /// </summary>
        /// <param name="miniAppId"></param>
        /// <param name="releaseState"></param>
        /// <returns></returns>
        public async Task UpdateMiniState(long miniAppId, ReleaseState oldState)
        {
            ReleaseState releaseState = ReleaseState.Offline;
            //更新小程序状态
            if (oldState == ReleaseState.Offline)
            {
                releaseState = ReleaseState.Online;
            }
            await miniAppRep.UpdateWxMiniAppState(miniAppId, oldState, releaseState);
        }

        /// <summary>
        /// 查询支付宝授权的小程序列表
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<Tuple<List<YunShanFuAppConfig>, long>> GetOpYunshanfuLiteAppList(long mallId, int pageIndex, int pageSize)
        {
            return await yunShanFuAppConfigRepository.GetYunshanfuLiteAppList(mallId, pageIndex, pageSize);
        }
    }
}
