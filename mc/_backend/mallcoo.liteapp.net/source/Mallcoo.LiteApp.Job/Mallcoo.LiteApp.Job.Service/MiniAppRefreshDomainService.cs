using Mallcoo.LiteApp.Business;
using Mallcoo.LiteApp.Business.Ioc;
using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Enum;
using Mallcoo.LiteApp.Job.Repository;
using Mallcoo.LiteApp.Wechat;
using Mallcoo.LiteApp.WechatEnity;
using Microsoft.Extensions.DependencyInjection;
using System.Configuration;

namespace Mallcoo.LiteApp.Job.Service
{
    [DependencyIoc(typeof(MiniAppRefreshDomainService))]

    public class MiniAppRefreshDomainService
    {
        private SourceCodeUtil sourceUtil = new SourceCodeUtil(new LiteLogService());
        private WxMiniAppRepository wxMiniAppRep = GlobalAppContext.ServiceProvider.GetRequiredService<WxMiniAppRepository>();
        private WxMiniAppDomainRepository wxMiniAppDomainRep = GlobalAppContext.ServiceProvider.GetRequiredService<WxMiniAppDomainRepository>();
        private WxMiniAppCommonDomainRepository commonDomainRep = GlobalAppContext.ServiceProvider.GetRequiredService<WxMiniAppCommonDomainRepository>();
        private WxMiniAppDomainJobRecordRepository wxMiniAppDomainJobRecordRep = GlobalAppContext.ServiceProvider.GetRequiredService<WxMiniAppDomainJobRecordRepository>();

        /// <summary>
        /// 
        /// </summary>
        /// <returns>bool 是否暂停执行，下次执行的小程序数据, record的id</returns>
        public async Task<Tuple<bool, WxMiniApp, long>> GetNextWxMiniApp()
        {
            Func<Task<Tuple<bool, WxMiniApp, long>>> beginFunc = async () =>
            {
                var newRecord = new WxMiniAppDomainJobRecord()
                {
                    BeginTime = DateTime.Now,
                    CurrentIndex = -1,
                    IsFinished = false
                };
                await wxMiniAppDomainJobRecordRep.AddRecord(newRecord);
                var nextWxMiniApp = await wxMiniAppRep.GetNextWxMiniApp(newRecord.CurrentIndex);
                return new Tuple<bool, WxMiniApp, long>(false, nextWxMiniApp, newRecord.ID);
            };
            var lastRecord = await wxMiniAppDomainJobRecordRep.GetLastRecord();
            if (lastRecord == null)//如果没有数据，就加一条，说明是第一次开始执行
            {
                return await beginFunc();
            }
            else//有最后一条记录数据
            {
                if (!lastRecord.IsFinished)//没有完成，就取下一条数据
                {
                    var nextWxMiniApp = await wxMiniAppRep.GetNextWxMiniApp(lastRecord.CurrentIndex);
                    return new Tuple<bool, WxMiniApp, long>(false, nextWxMiniApp, lastRecord.ID);
                }
                else//如果最后一条记录数据是完成的
                {
                    int interval = GetRefreshIntervalMinutes();
                    if (lastRecord.EndTime.Value.AddMinutes(interval) < DateTime.Now)//看结束时间到现在是否超过指定时间，超过的话，就重新开始下批次执行
                    {
                        return await beginFunc();
                    }
                    else//如果没超过就暂停执行
                    {
                        return new Tuple<bool, WxMiniApp, long>(true, null, 0);
                    }
                }
            }
        }

        private int GetRefreshIntervalMinutes()
        {
            var jobInterval = ConfigurationManager.AppSettings["JobDomainRefreshInterval"] ?? "20";
            int jobIntervalValue = 20;
            int.TryParse(jobInterval, out jobIntervalValue);
            return jobIntervalValue;
        }


        /// <summary>
        /// 完成一个批次执行
        /// </summary>
        /// <param name="currentAppId"></param>
        /// <returns></returns>
        public async Task FinsihOneBatchExecute(long recordId)
        {
            await wxMiniAppDomainJobRecordRep.UpdateRecord(recordId, isFinished: true);

        }

        /// <summary>
        /// 完成一次执行
        /// </summary>
        /// <param name="currentAppId"></param>
        /// <returns></returns>
        public async Task FinsihOneExecute(long recordId, long wxMiniAppId)
        {
            await wxMiniAppDomainJobRecordRep.UpdateRecord(recordId, wxMiniAppId);

        }

        /// <summary>
        /// 刷新域名数据
        /// </summary>
        /// <param name="wxMiniApp"></param>
        /// <returns></returns>
        public async Task RefreshDomain(WxMiniApp wxMiniApp)
        {
            var allAddedRequestDomaines = new List<string>();
            var allAddedWsRequestDomaines = new List<string>();
            var allAddedUploadDomaines = new List<string>();
            var allAddedDownloadDomaines = new List<string>();
            var allAddedWebViewDomaines = new List<string>();

            //wxMiniApp.AppID = "wx4b967a22c172d061";//测试数据
            //wxMiniApp.ID = 74;

            //1、从本地库获取当前小程序设置的域名列表，没有就去调用接口拉取一遍域名列表，更新到本地
            var wxMiniAppDomain = await wxMiniAppDomainRep.GetWxMiniAppDomain(wxMiniApp.ID);
            if (wxMiniAppDomain == null)//没有，新增，同时把通过get到的域名保存到数据库
            {
                //1.1从微信接口先获取当前小程序已经设置的服务器域名列表
                var result = await ModifyDomain(wxMiniApp.AppID, "get");
                // 测试数据
                //result = new WxaModifyDomainResponse()//测试数据，本地调不通
                //{
                //    requestdomain = new List<string>()
                //    {
                //        "https://upload.mallcoo.cn",
                //        "https://m-t.mallcoo.cn"
                //    },
                //    downloaddomain = new List<string>()
                //    {
                //        "https://i1.mallcoo.cn",
                //        "https://m-t.mallcoo.cn",
                //        "https://spfileupload.oss-cn-hangzhou.aliyuncs.com",
                //        "https://thirdwx.qlogo.cn",
                //        "https://wx.qlogo.cn"
                //    }
                //};
                var isGetDommianSuccess = false;
                if (result.errcode == 0)//成功
                {
                    isGetDommianSuccess = true;
                    allAddedRequestDomaines = result.requestdomain;
                    allAddedWsRequestDomaines = result.wsrequestdomain;
                    allAddedUploadDomaines = result.uploaddomain;
                    allAddedDownloadDomaines = result.downloaddomain;
                }
                //1.2再从微信接口获取当前小程序已经设置的业务域名列表
                var resultBusiness = await SetWebViewDomain(wxMiniApp.AppID, "get");
                var isGetBusinessDommianSuccess = false;
                if (resultBusiness.errcode == 0)//成功
                {
                    isGetBusinessDommianSuccess = true;
                    allAddedWebViewDomaines = resultBusiness.webviewdomain;
                }
                if(isGetDommianSuccess && isGetBusinessDommianSuccess)//两次get数据都拉取成功了才添加本地库数据，要不，下次就不会拉取，去调接口add，会出现已经存在域名错误，永远更新不了
                {
                    //1.3添加小程序域名数据到本地库
                    var newDomain = new WxMiniAppDomain()
                    {
                        WxMiniAppID = wxMiniApp.ID
                    };
                    SetDomainData(newDomain, allAddedRequestDomaines, allAddedWsRequestDomaines, allAddedUploadDomaines, allAddedDownloadDomaines, allAddedWebViewDomaines);
                    await wxMiniAppDomainRep.AddWxMiniAppDomain(newDomain);
                    wxMiniAppDomain = newDomain;
                }
            }
            if (wxMiniAppDomain == null) return; //上边list拉取有错误才会出现

            //2、找到通用域名列表里存在而没有设置到微信的域名数据，找到这种数据调用add接口进行设置，设置成功了就添加（更新）到本地库种
            Func<List<WxMiniAppCommonDomain>, DomainType, List<WxMiniAppCommonDomain>> funcGetTypeDomaines = (domainList, domainType) =>
            {
                return domainList.Where(x => x.DomainType == domainType).ToList();
            };
            //2.1、获取所有需要设置的通用域名数据
            var allCommonDomaines = await commonDomainRep.GetAllDomaines();
            if (allCommonDomaines != null && allCommonDomaines.Count > 0)
            {
                var isUpdatedServerDomain = false;
                var isUpdatedBusinessDomain = false;
                //2.2、获取需要添加的服务器域名数据，并调用接口设置
                var needAddedRequestDomaines = GetNeedAddDomainList(wxMiniAppDomain.RequestDomaines, funcGetTypeDomaines(allCommonDomaines, DomainType.Request));
                var needAddedWsRequestDomaines = GetNeedAddDomainList(wxMiniAppDomain.WsRequestDomaines, funcGetTypeDomaines(allCommonDomaines, DomainType.WsRequest));
                var needAddedUploadDomaines = GetNeedAddDomainList(wxMiniAppDomain.UploadDomaines, funcGetTypeDomaines(allCommonDomaines, DomainType.Upload));
                var needAddedDownloadDomaines = GetNeedAddDomainList(wxMiniAppDomain.DownloadDomains, funcGetTypeDomaines(allCommonDomaines, DomainType.Download));
                if (!needAddedRequestDomaines.IsEmptyList() || !needAddedWsRequestDomaines.IsEmptyList() || !needAddedUploadDomaines.IsEmptyList() || !needAddedDownloadDomaines.IsEmptyList())
                {//有数据要add时候才去调用接口
                    var result = await ModifyDomain(wxMiniApp.AppID, "add", needAddedRequestDomaines, needAddedWsRequestDomaines, needAddedUploadDomaines, needAddedDownloadDomaines);
                    if (result.errcode == 0)
                    {
                        isUpdatedServerDomain = true;
                    }
                    else
                    {
                        SetNullData(needAddedRequestDomaines, needAddedRequestDomaines, needAddedUploadDomaines, needAddedDownloadDomaines);
                    }
                }
                else
                {
                    SetNullData(needAddedRequestDomaines, needAddedRequestDomaines, needAddedUploadDomaines, needAddedDownloadDomaines);
                }

                //2.3、获取需要添加的业务域名数据，并调用接口设置
                var needAddedWebviewDomaines = GetNeedAddDomainList(wxMiniAppDomain.WebviewDomaines, funcGetTypeDomaines(allCommonDomaines, DomainType.Webview));
                if (!needAddedWebviewDomaines.IsEmptyList())
                {//有数据才去调用add接口
                    var resultBusiness = await SetWebViewDomain(wxMiniApp.AppID, "add", needAddedWebviewDomaines);
                    if (resultBusiness.errcode == 0)
                    {
                        isUpdatedBusinessDomain = true;
                    }
                    else
                    {
                        needAddedWebviewDomaines = null;
                    }
                }
                else
                {
                    needAddedWebviewDomaines = null;
                }

                if (isUpdatedServerDomain || isUpdatedBusinessDomain)//有数据添加才去更新
                {
                    SetDomainData(wxMiniAppDomain, needAddedRequestDomaines, needAddedWsRequestDomaines, needAddedUploadDomaines, needAddedDownloadDomaines, needAddedWebviewDomaines);
                    await wxMiniAppDomainRep.UpdateWxMiniAppDomain(wxMiniAppDomain);
                }
            }
        }

        private void SetNullData(List<string> alllAddedRequestDomaines, List<string> alllAddedWsRequestDomaines, List<string> alllAddedUploadDomaines, List<string> alllAddedDownloadDomaines)
        {
            alllAddedRequestDomaines = null;
            alllAddedWsRequestDomaines = null;
            alllAddedUploadDomaines = null;
            alllAddedDownloadDomaines = null;
        }
      
        private void SetDomainData(WxMiniAppDomain wxMiniAppDomain, List<string> alllAddedRequestDomaines, List<string> alllAddedWsRequestDomaines, List<string> alllAddedUploadDomaines, List<string> alllAddedDownloadDomaines, List<string> allAddedWebViewDomaines)
        {
            if (!alllAddedRequestDomaines.IsEmptyList())
            {
                wxMiniAppDomain.RequestDomaines.AddRange(alllAddedRequestDomaines);
            }
            if (!alllAddedWsRequestDomaines.IsEmptyList())
            {
                wxMiniAppDomain.WsRequestDomaines.AddRange(alllAddedWsRequestDomaines);
            }
            if (!alllAddedUploadDomaines.IsEmptyList())
            {
                wxMiniAppDomain.UploadDomaines.AddRange(alllAddedUploadDomaines);
            }
            if (!alllAddedDownloadDomaines.IsEmptyList())
            {
                wxMiniAppDomain.DownloadDomains.AddRange(alllAddedDownloadDomaines);
            }
            if (!allAddedWebViewDomaines.IsEmptyList())
            {
                wxMiniAppDomain.WebviewDomaines.AddRange(allAddedWebViewDomaines);
            }
        }

        private List<string> GetNeedAddDomainList(List<string> addedDomainList, List<WxMiniAppCommonDomain> allCommonDomaines)
        {
            //如果什么都没添加（调接口）过，就返回所有的
            if (addedDomainList == null || addedDomainList.Count == 0) return allCommonDomaines.Select(x => x.DomainName).ToList();
            var resultList = new List<string>();
            foreach(var commonDomain in allCommonDomaines)
            {
                var addedDomain = addedDomainList.FirstOrDefault(x => x == commonDomain.DomainName);
                if (addedDomain != null) continue;//存在了说明已经添加过
                resultList.Add(commonDomain.DomainName);
            }
            return resultList;
        }

        private async Task<WxaModifyDomainResponse> ModifyDomain(string appId, string action, List<string> requestdomain =null, List<string> wsrequestdomain = null, List<string> uploaddomain = null, List<string> downloaddomain = null)
        {
            var request = new WxaModifyDomainRequest()
            {
                access_token = await TokenUtils.GetMiniToken(appId),
                action = action,
                requestdomain = requestdomain,
                wsrequestdomain = wsrequestdomain,
                uploaddomain = uploaddomain,
                downloaddomain = downloaddomain,
            };
            var result = await sourceUtil.WxaModifyDomain(request, "JOB");
            return result;
        }

        private async Task<WxaSetWebViewDomainResponse> SetWebViewDomain(string appId, string action, List<string> webviewdomain = null)
        {
            var request = new WxaSetWebViewDomainRequest()
            {
                access_token = await TokenUtils.GetMiniToken(appId),
                action = action,
                webviewdomain = webviewdomain
            };
            var result = await sourceUtil.WxaSetWebViewDomain(request, "JOB");
            return result;
        }
    }
}
