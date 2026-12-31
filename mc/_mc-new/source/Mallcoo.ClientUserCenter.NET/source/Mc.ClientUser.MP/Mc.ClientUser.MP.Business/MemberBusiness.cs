using Mc.ClientUser.BaseRepository;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Repository;
using Mc.Mall.Entity;
using Microsoft.AspNetCore.Http;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Mc.ClientUser.MP.Business
{
    public class MemberBusiness
    {
        private MallRepo mallRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallRepo>();
            }
        }

        private MallCategoryRepo mallCategoryRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCategoryRepo>();
            }
        }
        
        private MBonusActivityRuleRepo mBonusActivityRuleRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MBonusActivityRuleRepo>();
            }
        }

        private MemberCardConfigRepo memberCardConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MemberCardConfigRepo>();
            }
        }

        private MBonusRuleRepo mBonusRuleRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MBonusRuleRepo>();
            }
        }

        /// <summary>
        /// 根据规则层级获取可选的会员卡。
        /// 获取总的，保留自己，排除异已
        /// </summary>
        /// <returns></returns>
        public async Task<List<MemberCardConfig>> GetMBonusActivityRuleCardList(long? id, long mallID, MBonusRuleLevel ruleLevel)
        {
            var allList = await memberCardConfigRepo.GetList(mallID);

            //商场层时，对已配置过的卡进行排除
            if (ruleLevel == MBonusRuleLevel.Mall)
            {
                //同层级已经配置过的卡
                var settedtemp = await mBonusActivityRuleRepo.GetList(mallID: mallID, RuleLevel: ruleLevel);
                var setted = settedtemp.Where(t => t.MemberCardConfigIDList != null).Select(t => t.MemberCardConfigIDList).ToList();
                var settedList = new List<long>();
                setted.ForEach(t =>
                {
                    settedList.AddRange(t);
                });
                var distSettedList = settedList.Distinct().ToList();

                //自身选择的会员卡
                var myList = new List<long>();
                if (id.HasValue)
                {
                    var rule = await mBonusActivityRuleRepo.GetAsync(id.Value);
                    if (rule != null && rule.MemberCardConfigIDList != null)
                    {
                        myList = rule.MemberCardConfigIDList;
                    }
                }

                //排除同层级已经配置过的卡，不排除自身选择的会员卡
                distSettedList.RemoveAll(t => myList.Contains(t));//在等移除列表中先减掉自身
                allList.RemoveAll(t => distSettedList.Contains(t.ID));
            }

            return allList;
        }

        /// <summary>
        /// 根据当前所选会员卡类型获取可选的业态列表。
        /// 获取总的，保留自己，排除异已
        /// </summary>
        /// <returns></returns>
        public async Task<List<MallCategory>> GetMBonusActivityRuleCategoryList(long? id, long mallID, List<long> selCardIDs)
        {
            List<MallCategory> allList = new List<MallCategory>();
            if (selCardIDs == null || selCardIDs.Count == 0)
            {//没有选中会员卡类型时
                return new List<MallCategory>();
            }

            #region 获取总的商场业态
            var mall = await mallRepo.GetAsync(mallID);
            if (mall != null)//独有业态
            {
                allList = await mallCategoryRepo.GetList(mallID: mallID, parentID: 0);
            }

            #endregion
            
            //业态层级已经配置过的业态（不包含自身选择的业态）
            var settedtemp = await mBonusActivityRuleRepo.GetListByCards(mallID, selCardIDs);
            var setted = settedtemp.Where(t => t.MallCategoryIDList != null && (id.HasValue ? t.ID != id.Value : true)).Select(t => t.MallCategoryIDList).ToList();
            var settedList = new List<long>();
            setted.ForEach(t =>
            {
                settedList.AddRange(t);
            });
            var distSettedList = settedList.Distinct().ToList();


            //排除同层级已经配置过的业态，不排除自身选择的业态（会员卡与业态对）
            allList.RemoveAll(t => distSettedList.Contains(t.ID));

            return allList;
        }


        /// <summary>
        /// 根据规则层级获取可选的会员卡。
        /// 获取总的，保留自己，排除异已
        /// </summary>
        /// <returns></returns>
        public async Task<List<MemberCardConfig>> GetMBonusRuleCardList(long? id, long mallID, Mc.ClientUser.Enum.MBonusRuleLevel ruleLevel)
        {
            var allList =await memberCardConfigRepo.GetList(mallID);

            //商场层时，对已配置过的卡进行排除
            if (ruleLevel == Mc.ClientUser.Enum.MBonusRuleLevel.Mall)
            {
                //同层级已经配置过的卡
                var settedtemp = await mBonusRuleRepo.GetList(mallID: mallID, RuleLevel: ruleLevel);
                var setted= settedtemp.Where(t => t.MemberCardMBonusRuleList != null).Select(t => t.MemberCardMBonusRuleList).ToList();
                var settedList = new List<long>();
                setted.ForEach(t =>
                {
                    var memberCardConfigIDList = t.Select(k => k.MemberCardConfigID).ToList();
                    settedList.AddRange(memberCardConfigIDList);
                });
                var distSettedList = settedList.Distinct().ToList();

                //自身选择的会员卡
                var myList = new List<long>();
                if (id.HasValue)
                {
                    var rule =await mBonusRuleRepo.GetAsync(id.Value);
                    if (rule != null && rule.MemberCardMBonusRuleList != null)
                    {
                        myList = rule.MemberCardMBonusRuleList.Select(k => k.MemberCardConfigID).ToList(); ;
                    }
                }

                //排除同层级已经配置过的卡，不排除自身选择的会员卡
                distSettedList.RemoveAll(t => myList.Contains(t));//在等移除列表中先减掉自身
                allList.RemoveAll(t => distSettedList.Contains(t.ID));
            }

            return allList;
        }

        /// <summary>
        /// 根据当前所选会员卡类型获取可选的业态列表。
        /// 获取总的，保留自己，排除异已
        /// </summary>
        /// <returns></returns>
        public async Task<List<MallCategory>> GetMBonusRuleCategoryList(long? id, long mallID, List<long> selCardIDs)
        {
            List<MallCategory> allList = null;
            if (selCardIDs == null || selCardIDs.Count == 0)
            {//没有选中会员卡类型时
                return new List<MallCategory>();
            }

            #region 获取总的商场业态

            allList =await mallCategoryRepo.GetList(mallID, 0);


            #endregion


            //业态层级已经配置过的业态（不包含自身选择的业态）
            var settedtemp = await mBonusRuleRepo.GetListByCards(mallID, selCardIDs);
            var setted = settedtemp.Where(t => t.MallCategoryIDList != null && (id.HasValue ? t.ID != id.Value : true)).Select(t => t.MallCategoryIDList).ToList();
            var settedList = new List<long>();
            setted.ForEach(t =>
            {
                settedList.AddRange(t);
            });
            var distSettedList = settedList.Distinct().ToList();


            //排除同层级已经配置过的业态，不排除自身选择的业态（会员卡与业态对）
            allList.RemoveAll(t => distSettedList.Contains(t.ID));

            return allList;
        }

        /// <summary>
        /// 获取文件(下载)
        /// </summary>
        /// <param name="responseBase"></param>
        /// <param name="downloadUrl"></param>
        public static async Task GetFileContent(Microsoft.AspNetCore.Http.HttpResponse responseBase, string downloadUrl)
        {
            if (downloadUrl.StartsWith("//"))
            {
                downloadUrl = "https:" + downloadUrl;
            }

            Uri uri = new Uri(downloadUrl);
            if (uri.Host.Contains("mallcoo"))
            {
                //OSS客户端
                await MultiMedia.OSS.Client.Core.PubUtil.DownLoad(downloadUrl, MultiMedia.OSS.Client.Core.Enum.AuthType.MP);
            }
            else
            {

                #region 获取文件名文件类型
                string fileName = uri.Segments[uri.Segments.Length - 1];
                string type = fileName.Substring(fileName.LastIndexOf("."), fileName.Length - fileName.LastIndexOf("."));
                string contentType = $"application/{type}";
                string alias = HttpUtility.ParseQueryString(uri.Query).Get("alias");
                if (!string.IsNullOrEmpty(alias))
                {
                    fileName = HttpUtility.UrlDecode(alias);
                }
                #endregion
                HttpWebRequest request = WebRequest.Create(downloadUrl) as HttpWebRequest;

                request.AllowAutoRedirect = true;
                request.Method = "GET";
                //发送请求并获取相应回应数据
                var response = await  request.GetResponseAsync().ConfigureAwait(false) as HttpWebResponse;
                Stream stream = response.GetResponseStream();
                byte[] buffer = new byte[1024 * 100];
                int bytesRead;
                responseBase.ContentType = "application/octet-stream";
                //responseBase.AppendHeader("Content-Disposition", "attachment;filename=" + fileName);
                //responseBase.AddHeader("Content-Length", response.ContentLength.ToString());
                //responseBase.Buffer = true;
                responseBase.Headers.Append("Content-Disposition", "attachment;filename=" + fileName);
                responseBase.Headers.TryAdd("Content-Length", response.ContentLength.ToString());

                while ((bytesRead = stream.Read(buffer, 0, buffer.Length)) > 0)
                {
                    await responseBase.Body.WriteAsync(buffer.Take(bytesRead).ToArray());
                    await responseBase.Body.FlushAsync();
                    //responseBase.BinaryWrite(buffer.Take(bytesRead).ToArray());
                    //responseBase.Flush();
                }


                responseBase.Body.Close();

            }
        }
    }
}
