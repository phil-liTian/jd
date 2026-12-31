using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http;
using WuYue.WeChat.API.Filter;
using WuYue.WeChat.API.Util;
using WuYue.WeChat.ContractModel;
using WuYue.WeChat.Service;

namespace WuYue.WeChat.API.Controllers
{
    [RoutePrefix("download")]
    public class ExportDownLoadController : BaseAPIController
    {
        private static WeChatArticleDailyService wechatArticleServive => new WeChatArticleDailyService();
        private static WeChatArticleSubService wechatArticleSubServive => new WeChatArticleSubService();
        AppUserRegisterDailyCountService appUserRegisterDailyCountService => new AppUserRegisterDailyCountService();
        AppUserRegisterDailyCountSubService appUserRegisterDailyCountSubService => new AppUserRegisterDailyCountSubService();
        private static WeChatSourceChannelCountService wechatSourceChannelServive => new WeChatSourceChannelCountService();
        private static WeChatSourceChannelCountSubService wechatSourceChannelSubServive => new WeChatSourceChannelCountSubService();
        private static WeChatService wechatServive => new WeChatService();
        private static WeChatSubService wechatSubServive => new WeChatSubService();

        [HttpPost]
        [Route("appliststaticdownload")]
        [CheckPermission(PermissionList.WuYueWeChat_Basic)]
        public async Task<ResponseModel> AppListStatisticsDownload(WeChatRequest request)
        {
            var title = "首页数据统计";
            if (await DownLoadService.CheckCanDownload(title, CMSUser.ID) == false)
            {
                //30分钟内有导出，终止
                return new ResponseModel() { Code = 2 };
            }
            var id = await DownLoadService.AddNewOne(title, CMSUser);
            //异步导出
            ThreadPool.QueueUserWorkItem(async (o) =>
            {
                var etm = o as ExportTableModel<WeChatRequest>;

                DataTable dt = new DataTable();
                dt.Columns.Add("时间", typeof(string));
                dt.Columns.Add("商场ID", typeof(string));
                dt.Columns.Add("商场名称", typeof(string));
                dt.Columns.Add("粉丝数", typeof(string));
                dt.Columns.Add("新增粉丝数", typeof(string));
                dt.Columns.Add("取关粉丝数", typeof(string));
                dt.Columns.Add("净关注用户数", typeof(string));
                dt.Columns.Add("文章总数", typeof(string));
                dt.Columns.Add("发文次数", typeof(string));
                dt.Columns.Add("总阅读数", typeof(string));
                dt.Columns.Add("头条阅读数", typeof(string));
                dt.Columns.Add("平均阅读数", typeof(string));
                dt.Columns.Add("新开卡会员数", typeof(string));
                var list = new AppListResponse();
                switch (request.WeChatType)
                {
                    case 1:
                        list = await wechatSubServive.GetAllAppList(request);
                        break;
                    case 2:
                        list = await wechatServive.GetAllAppList(request);
                        break;
                    default:
                        var dic1 = await wechatServive.GetAllAppDic(request);
                        var dic2 = await wechatSubServive.GetAllAppDic(request);
                        foreach (var item in dic2)
                        {
                            if (dic1.ContainsKey(item.Key))
                            {
                                dic1[item.Key].MallID = item.Value.MallID;
                                dic1[item.Key].MallName = item.Value.MallName;
                                dic1[item.Key].CancelCount += item.Value.CancelCount;
                                dic1[item.Key].FollowCount += item.Value.FollowCount;
                                dic1[item.Key].ReadCount += item.Value.ReadCount;
                                dic1[item.Key].WxCount += item.Value.WxCount;
                                dic1[item.Key].DisPathCount += item.Value.DisPathCount;
                                dic1[item.Key].TotalDisPathCount += item.Value.TotalDisPathCount;
                                dic1[item.Key].HeadLineCount += item.Value.HeadLineCount;
                                dic1[item.Key].AvgCount += item.Value.AvgCount;
                            }
                            else
                            {
                                dic1.Add(item.Key, item.Value);
                            }
                        }
                        list = new AppListResponse() { Data = dic1.Values };
                        break;
                }
                if (list != null)
                {
                    foreach (var item in list.Data.OrderByDescending(x => x.Date))
                    {
                        DataRow dr = dt.NewRow();
                        dr["时间"] = item.Date.ToString("yyyy-MM-dd");
                        dr["商场名称"] = item.MallName;
                        dr["粉丝数"] = item.WxCount;
                        dr["新增粉丝数"] = item.FollowCount;
                        dr["取关粉丝数"] = item.CancelCount;
                        dr["净关注用户数"] = item.NetFollowCount;
                        dr["文章总数"] = item.TotalDisPathCount;
                        dr["发文次数"] = item.DisPathCount;
                        dr["总阅读数"] = item.ReadCount;
                        dr["头条阅读数"] = item.HeadLineCount;
                        dr["平均阅读数"] = item.AvgCount;
                        dr["新开卡会员数"] = item.CardOpenCount;
                        dt.Rows.Add(dr);
                    }
                }
                var fileName = etm.Name + " " + DateTime.Now.ToString("yyyyMMddHHmmss");
                var filePath = "";
                try
                {
                    filePath = Export.ExportExcel(dt, fileName, title, id);
                }
                catch (Exception ex)
                {
                    //异常暂不处理，fileName为空时回更改状态为导出失败
                }
                await DownLoadService.UpdateOne(etm.ID, fileName, filePath);
            }, new ExportTableModel<WeChatRequest>
            {
                ID = id,
                Name = title,
                Request = request
            });
            return new ResponseModel()
            {
            };
        }

        [HttpPost]
        [Route("userstatisticsdownload")]
        [CheckPermission(PermissionList.WuYueWeChat_Basic)]
        public async Task<ResponseModel> RevenueStatisticsDownload(WeChatRequest request)
        {
            var title = "用户数据统计";
            if (await DownLoadService.CheckCanDownload(title, CMSUser.ID) == false)
            {
                //30分钟内有导出，终止
                return new ResponseModel() { Code = 2 };
            }
            var id = await DownLoadService.AddNewOne(title, CMSUser);
            //异步导出
            ThreadPool.QueueUserWorkItem(async (o) =>
           {
               var etm = o as ExportTableModel<WeChatRequest>;

               DataTable dt = new DataTable();
               dt.Columns.Add("时间", typeof(string));
               dt.Columns.Add("商场名称", typeof(string));
               dt.Columns.Add("粉丝数", typeof(string));
               dt.Columns.Add("新增粉丝数", typeof(string));
               dt.Columns.Add("取关粉丝数", typeof(string));
               dt.Columns.Add("净关注用户数", typeof(string));
               dt.Columns.Add("激活用户数", typeof(string));
               dt.Columns.Add("注册用户数", typeof(string));
               dt.Columns.Add("注册率", typeof(string));
               dt.Columns.Add("会员转化率", typeof(string));
               dt.Columns.Add("新开卡会员数", typeof(string));
               dt.Columns.Add("绑定卡会员数", typeof(string));
               var list = new UserListResponse();
               switch (request.WeChatType)
               {
                   case 1:
                       list = await appUserRegisterDailyCountSubService.GetAllUserList(request);
                       break;
                   case 2:
                       list = await appUserRegisterDailyCountService.GetAllUserList(request);
                       break;
                   default:
                       var dic1 = await appUserRegisterDailyCountSubService.GetAllUserDic(request);
                       var dic2 = await appUserRegisterDailyCountService.GetAllUserDic(request);
                       foreach (var item in dic2)
                       {
                           var key = $"{item.Value.Date}_{item.Value.MallID}";
                           if (dic1.ContainsKey(item.Key))
                           {
                               dic1[item.Key].CancelCount += item.Value.CancelCount;
                               dic1[item.Key].FollowCount += item.Value.FollowCount;
                               dic1[item.Key].InstallCount += item.Value.InstallCount;
                               dic1[item.Key].RegRate += item.Value.RegRate;
                               dic1[item.Key].WXCount += item.Value.WXCount;
                               dic1[item.Key].Date = item.Value.Date;
                               dic1[item.Key].MallName = item.Value.MallName;
                               dic1[item.Key].CardCount = item.Value.CardCount;
                               dic1[item.Key].CardOpenCount += item.Value.CardOpenCount;
                               dic1[item.Key].CardBindCount += item.Value.CardBindCount;
                               dic1[item.Key].NetFollowCount += item.Value.NetFollowCount;
                               dic1[item.Key].CardRate += item.Value.CardRate;
                               dic1[item.Key].WXCount += item.Value.WXCount;

                           }
                           else
                           {
                               dic1.Add(item.Key, item.Value);
                           }
                       }
                       list = new UserListResponse() { Data = dic1.Values };
                       break;
               }
               if (list != null)
               {
                   foreach (var item in list.Data.OrderByDescending(x => x.Date))
                   {

                       DataRow dr = dt.NewRow();
                       dr["时间"] = item.Date.ToString("yyyy-MM-dd");
                       dr["商场名称"] = item.MallName;
                       dr["粉丝数"] = item.WXCount;
                       dr["新增粉丝数"] = item.FollowCount;
                       dr["取关粉丝数"] = item.CancelCount;
                       dr["净关注用户数"] = item.NetFollowCount;
                       dr["激活用户数"] = item.InstallCount;
                       dr["注册用户数"] = item.WXCount;
                       dr["注册率"] = item.RegRate;
                       dr["会员转化率"] = item.CardRate;
                       dr["新开卡会员数"] = item.CardOpenCount;
                       dr["绑定卡会员数"] = item.CardBindCount;
                       dt.Rows.Add(dr);
                   }
               }
               var fileName = etm.Name + " " + DateTime.Now.ToString("yyyyMMddHHmmss");
               var filePath = "";
               try
               {
                   filePath = Export.ExportExcel(dt, fileName, title, id);
               }
               catch (Exception ex)
               {
                   //异常暂不处理，fileName为空时回更改状态为导出失败
               }
               await DownLoadService.UpdateOne(etm.ID, fileName, filePath);
           }, new ExportTableModel<WeChatRequest>
           {
               ID = id,
               Name = title,
               Request = request
           });
            return new ResponseModel()
            {
            };
        }
        /// <summary>
        /// 图文数据下载导出
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("articlestatisticsdownload")]
        [CheckPermission(PermissionList.WuYueWeChat_Basic)]
        public async Task<ResponseModel> ArticleStatisticsDownload(WeChatRequest request)
        {
            var title = "图文数据统计";
            if (await DownLoadService.CheckCanDownload(title, CMSUser.ID) == false)
            {
                //30分钟内有导出，终止
                return new ResponseModel() { Code = 2 };
            }
            var id = await DownLoadService.AddNewOne(title, CMSUser);
            //异步导出
            ThreadPool.QueueUserWorkItem(async (o) =>
            {
                var etm = o as ExportTableModel<WeChatRequest>;

                DataTable dt = new DataTable();
                dt.Columns.Add("时间", typeof(string));
                dt.Columns.Add("商场名称", typeof(string));
                dt.Columns.Add("图文页阅读人数", typeof(string));
                dt.Columns.Add("图文页阅读次数", typeof(string));
                dt.Columns.Add("原文页阅读人数", typeof(string));
                dt.Columns.Add("原文页阅读次数", typeof(string));
                dt.Columns.Add("分享人数", typeof(string));
                dt.Columns.Add("分享次数", typeof(string));
                dt.Columns.Add("收藏人数", typeof(string));
                dt.Columns.Add("收藏次数", typeof(string));
                var list = new ArticleListResponse();
                switch (request.WeChatType)
                {
                    case 1:
                        list = await wechatArticleSubServive.GetAllArticleList(request);
                        break;
                    case 2:
                        list = await wechatArticleServive.GetAllArticleList(request);
                        break;
                    default:
                        var dic1 = await wechatArticleSubServive.GetAllArticleDic(request);
                        var dic2 = await wechatArticleServive.GetAllArticleDic(request);
                        foreach (var item in dic2)
                        {
                            var key = $"{item.Value.Date}_{item.Value.MallID}";
                            if (dic1.ContainsKey(item.Key))
                            {
                                dic1[item.Key].MallID += item.Value.MallID;
                                dic1[item.Key].MallName = item.Value.MallName;
                                dic1[item.Key].ReadUser += item.Value.ReadUser;
                                dic1[item.Key].ReadCount += item.Value.ReadCount;
                                dic1[item.Key].OriUser += item.Value.OriUser;
                                dic1[item.Key].OriCount += item.Value.OriCount;
                                dic1[item.Key].ShareUser += item.Value.ShareUser;
                                dic1[item.Key].ShareCount += item.Value.ShareCount;
                                dic1[item.Key].CollectUser += item.Value.CollectUser;
                                dic1[item.Key].CollectCount += item.Value.CollectCount;
                                dic1[item.Key].Date = item.Value.Date;

                            }
                            else
                            {
                                dic1.Add(item.Key, item.Value);
                            }
                        }
                        list = new ArticleListResponse() { Data = dic1.Values };
                        break;
                }


                if (list != null)
                {
                    foreach (var item in list.Data.OrderByDescending(x => x.Date))
                    {
                        DataRow dr = dt.NewRow();
                        dr["时间"] = item.Date.ToString("yyyy-MM-dd");
                        dr["商场名称"] = item.MallName;
                        dr["图文页阅读人数"] = item.ReadUser;
                        dr["图文页阅读次数"] = item.ReadCount;
                        dr["原文页阅读人数"] = item.OriUser;
                        dr["原文页阅读次数"] = item.OriCount;
                        dr["分享人数"] = item.ShareUser;
                        dr["分享次数"] = item.ShareCount;
                        dr["收藏人数"] = item.CollectUser;
                        dr["收藏次数"] = item.CollectCount;
                        dt.Rows.Add(dr);
                    }
                }
                var fileName = etm.Name + " " + DateTime.Now.ToString("yyyyMMddHHmmss");
                var filePath = "";
                try
                {
                    filePath = Export.ExportExcel(dt, fileName, title, id);
                }
                catch (Exception ex)
                {
                    //异常暂不处理，fileName为空时回更改状态为导出失败
                }
                await DownLoadService.UpdateOne(etm.ID, fileName, filePath);
            }, new ExportTableModel<WeChatRequest>
            {
                ID = id,
                Name = title,
                Request = request
            });
            return new ResponseModel()
            {
            };
        }
        /// <summary>
        /// 用户来源数据下载导出
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("usersourcestatisticsdownload")]
        [CheckPermission(PermissionList.WuYueWeChat_Basic)]
        public async Task<ResponseModel> UserSpurceStatisticsDownload(WeChatRequest request)
        {
            var title = "图文数据统计";
            if (await DownLoadService.CheckCanDownload(title, CMSUser.ID) == false)
            {
                //30分钟内有导出，终止
                return new ResponseModel() { Code = 2 };
            }
            var id = await DownLoadService.AddNewOne(title, CMSUser);
            //异步导出
            ThreadPool.QueueUserWorkItem(async (o) =>
            {
                var etm = o as ExportTableModel<WeChatRequest>;

                DataTable dt = new DataTable();
                dt.Columns.Add("时间", typeof(string));
                dt.Columns.Add("商场名称", typeof(string));
                dt.Columns.Add("直接关注公众号", typeof(string));
                dt.Columns.Add("固定带参二维码", typeof(string));
                dt.Columns.Add("周边摇一摇", typeof(string));
                dt.Columns.Add("一键上网", typeof(string));
                dt.Columns.Add("分享关注", typeof(string));
                dt.Columns.Add("现金红包", typeof(string));
                dt.Columns.Add("扫码积分", typeof(string));
                var list = new WeChatSourceChanneListResponse();
                switch (request.WeChatType)
                {
                    case 1:
                        list = await wechatSourceChannelSubServive.GetAllSourceChanneList(request);
                        break;
                    case 2:
                        list = await wechatSourceChannelServive.GetAllSourceChanneList(request);
                        break;
                    default:
                        var dic1 = await wechatSourceChannelSubServive.GetAllSourceChannelDic(request);
                        var dic2 = await wechatSourceChannelServive.GetAllSourceChannelDic(request);
                        foreach (var item in dic2)
                        {
                            var key = $"{item.Value.Date}_{item.Value.MallID}";
                            if (dic1.ContainsKey(item.Key))
                            {
                                dic1[item.Key].MallID = item.Value.MallID;
                                dic1[item.Key].MallName += item.Value.MallName;
                                dic1[item.Key].AccumulatePoints += item.Value.AccumulatePoints;
                                dic1[item.Key].DirectAttention += item.Value.DirectAttention;
                                dic1[item.Key].QRCode += item.Value.QRCode;
                                dic1[item.Key].AroundShake += item.Value.AroundShake;
                                dic1[item.Key].OneClickInternet += item.Value.OneClickInternet;
                                dic1[item.Key].CashBonus += item.Value.CashBonus;

                                dic1[item.Key].Date = item.Value.Date;

                            }
                            else
                            {
                                dic1.Add(item.Key, item.Value);
                            }
                        }
                        list = new WeChatSourceChanneListResponse() { Data = dic1.Values };
                        break;
                }


                if (list != null)
                {
                    foreach (var item in list.Data.OrderByDescending(x => x.Date))
                    {
                        DataRow dr = dt.NewRow();
                        dr["时间"] = item.Date.ToString("yyyy-MM-dd");
                        dr["商场名称"] = item.MallName;
                        dr["直接关注公众号"] = item.DirectAttention;
                        dr["固定带参二维码"] = item.QRCode;
                        dr["周边摇一摇"] = item.AroundShake;
                        dr["一键上网"] = item.OneClickInternet;
                        dr["分享关注"] = item.SharingAttention;
                        dr["现金红包"] = item.CashBonus;
                        dr["扫码积分"] = item.AccumulatePoints;

                        dt.Rows.Add(dr);
                    }
                }
                var fileName = etm.Name + " " + DateTime.Now.ToString("yyyyMMddHHmmss");
                var filePath = "";
                try
                {
                    filePath = Export.ExportExcel(dt, fileName, title, id);
                }
                catch (Exception ex)
                {
                    //异常暂不处理，fileName为空时回更改状态为导出失败
                }
                await DownLoadService.UpdateOne(etm.ID, fileName, filePath);
            }, new ExportTableModel<WeChatRequest>
            {
                ID = id,
                Name = title,
                Request = request
            });
            return new ResponseModel()
            {
            };
        }
    }
}