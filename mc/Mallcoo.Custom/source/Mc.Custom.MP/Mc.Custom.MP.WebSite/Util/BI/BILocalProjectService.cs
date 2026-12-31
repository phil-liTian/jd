using Mc.Custom.MP.WebSite.Util.BI;
using Newtonsoft.Json;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Custom.MP.WebSite.Util
{
    public class BILocalProjectService
    {
        private static readonly List<LocalProjectModel> Models = new List<LocalProjectModel>
            {
                            new LocalProjectModel()
        {
            CloudProjectID = 169L,
                    LocalProjectID = 17L,
                    LocalBIUrl = "https://middleware.spl-bi.com",
                    LocalIMSUrl = "https://imstkl.spl-bi.com",
                    Secret = "DWiqm%IU2Kf*P9fH3F*$"
                }, // 前滩太古里
                new LocalProjectModel()
        {
            CloudProjectID = 690L,
                    LocalProjectID = 5L,
                    LocalBIUrl = "https://middleware.spl-bi.com",
                    LocalIMSUrl = "https://imstkl.spl-bi.com",
                    Secret = "DWiqm%IU2Kf*P9fH3F*$"
                }, // 三里屯太古里
                new LocalProjectModel()
        {
            CloudProjectID = 161L,
                    LocalProjectID = 6L,
                    LocalBIUrl = "https://middleware.spl-bi.com",
                    LocalIMSUrl = "https://imstkl.spl-bi.com",
                    Secret = "DWiqm%IU2Kf*P9fH3F*$"
                }, // 北京颐堤港
                new LocalProjectModel()
        {
            CloudProjectID = 689L,
                    LocalProjectID = 7L,
                    LocalBIUrl = "https://middleware.spl-bi.com",
                    LocalIMSUrl = "https://imstkl.spl-bi.com",
                    Secret = "DWiqm%IU2Kf*P9fH3F*$"
                }, // 成都太古里
                new LocalProjectModel()
        {
            CloudProjectID = 748L,
                    LocalProjectID = 8L,
                    LocalBIUrl = "https://middleware.spl-bi.com",
                    LocalIMSUrl = "https://imstkl.spl-bi.com",
                    Secret = "DWiqm%IU2Kf*P9fH3F*$"
                }, // 兴业太古汇
                new LocalProjectModel()
        {
            CloudProjectID = 156L,
                    LocalProjectID = 9L,
                    LocalBIUrl = "https://middleware.spl-bi.com",
                    LocalIMSUrl = "https://imstkl.spl-bi.com",
                    Secret = "DWiqm%IU2Kf*P9fH3F*$"
                } // 测试用
    };

        public static LocalProjectModel Instance(long cloudProject = 161)
        {
            return Models.FirstOrDefault(m => m.CloudProjectID == cloudProject);
        }
    }

    public class LocalProjectModel
    {
        public long CloudProjectID { get; set; }

        public long LocalProjectID { get; set; }

        public string LocalBIUrl { get; set; }

        public string LocalIMSUrl { get; set; }

        public string Secret { get; set; }

        public string PostUrl_TagUser => LocalBIUrl + "/api/Project/NewTagGetUserWithID/1";

        public string PostUrl_GetTags => LocalBIUrl + "/api/Project/GetTags/1";

        public string PostUrl_TargetTagsCount => LocalBIUrl + "/api/Project/QueryTargetTagsCount/1";

        public string PostUrl_TagUsers => LocalBIUrl + "/api/Project/NewTagGetUsers/1";

        public string PostUrl_TempCode => LocalBIUrl + "/api/Project/TempCodeQuerySql/1";

        public string PostUrl_NewTagGetUserListByUniqID => LocalBIUrl + "/api/Project/NewTagGetUserListByUniqID/1";

        public string PostUrl_NewTagGetUniqIDCount => LocalBIUrl + "/api/Project/NewTagGetUniqIDCount/1";

        public string DefaultTagManageUrl => $"{LocalIMSUrl}/Segment/DefaultTagManage/{LocalProjectID}";

        public string NewTagManageUrl => $"{LocalIMSUrl}/Segment/NewTagManage/{LocalProjectID}";

        private string BuildUrl(string url)
        {
            return BIApiEncrypt.BuildApiUrl(null, Secret, url);
        }

        public List<Dictionary<string, object>> NewTagGetUserWithID(long userID, string[][] tags, out string msg, string target = "user")
        {
            var url = BuildUrl(PostUrl_TagUser);
            var response = BIApiEncrypt.PostData<List<Dictionary<string, object>>>(url, new { ProjectID = LocalProjectID, userID, tags, target });
            if (response.IsSuccess)
            {
                msg = response.ResponseString;
                return response.Result;
            }

            msg = "NewTagGetUserWithID请求异常:" + JsonConvert.SerializeObject(new
            {
                response.Exception.Message,
                response.Exception.StackTrace,
                url,
                LocalProjectID,
                userID,
                tags,
                target
            });
            return new List<Dictionary<string, object>>();
        }

        /// <summary>
        /// 按标签获取用户列表
        /// </summary>
        /// <param name="tags"></param>
        /// <param name="pageSize"></param>
        /// <param name="msg"></param>
        /// <param name="startIdx"></param>
        /// <returns></returns>
        public PostResult<List<Dictionary<string, object>>> NewTagGetUsers(string[][] tags, int startIdx = 0, int pageSize = 0)
        {
            var url = BuildUrl(PostUrl_TagUsers);
            return BIApiEncrypt.PostData<List<Dictionary<string, object>>>(url, new { ProjectID = LocalProjectID, tags, startIdx, pageSize }, 20);
        }

        public int QueryTargetTagsCount(List<List<string>> targetTags, out string msg)
        {
            var url = BuildUrl(PostUrl_TargetTagsCount);
            var response = BIApiEncrypt.PostData<string>(url, new { ProjectID = LocalProjectID, targetTags });
            if (response.IsSuccess)
            {
                msg = response.ResponseString;
                return response.Result.ToIntSafe();
            }

            msg = "QueryTargetTagsCount请求异常:" + JsonConvert.SerializeObject(new
            {
                response.Exception.Message,
                response.Exception.StackTrace,
                url,
                LocalProjectID,
                targetTags
            });
            return 0;
        }

        public GetTagsResp GetTags(out string msg)
        {
            var url = BuildUrl(PostUrl_GetTags);
            var response = BIApiEncrypt.PostData<GetTagsResp>(url, new { ProjectID = LocalProjectID });
            if (response.IsSuccess)
            {
                msg = response.ResponseString;
                return response.Result;
            }

            msg = "GetTags请求异常：" + JsonConvert.SerializeObject(new
            {
                response.Exception.Message,
                response.Exception.StackTrace,
                url,
                LocalProjectID,
                response.ResponseString
            });
            return null;
        }

        /// <summary>
        /// 根据标签打临时标签
        /// </summary>
        /// <param name="tags"></param>
        /// <returns></returns>
        public string GetTempCodeWithTags(ConcurrentBag<List<string>> tags)
        {
            var url = BuildUrl(PostUrl_TempCode);
            var response = BIApiEncrypt.PostData<Dictionary<string, object>>(url, new { tags, ProjectID = LocalProjectID });
            return response.IsSuccess ? response.Result.ToSafe().GetString("tempCode") : string.Empty;
        }

        /// <summary>
        /// 新版标签 uniqid 查询/导出用户列表
        /// </summary>
        /// <param name="uniqID"></param>
        /// <param name="pageSize"></param>
        /// <param name="startIndex"></param>
        /// <returns></returns>
        public PostResult<List<Dictionary<string, object>>> NewTagGetUserListByUniqID(string uniqID, int pageSize = 0, int startIndex = 0)
        {
            if (string.IsNullOrEmpty(uniqID))
            {
                return new PostResult<List<Dictionary<string, object>>>()
                {
                    IsSuccess = false,
                    Exception = new Exception("临时标签Code不能为空！")
                };
            }

            var postData = new Dictionary<string, object>
            {
                { "projectid", LocalProjectID },
                { "category", "user" },
                { "uniqueid", uniqID },
                { "type", "export" }
            };

            if (pageSize > 0)
            {
                var dslPageParam = new Dictionary<string, object>
                {
                    { "order", "mallcoo_id" },
                    { "direction", "desc" },
                    { "size", pageSize },
                    { "start", startIndex }
                };
                postData.Add("pages", dslPageParam);
            }

            var url = BuildUrl(PostUrl_NewTagGetUserListByUniqID);
            return BIApiEncrypt.PostData<List<Dictionary<string, object>>>(url, postData);
        }

        /// <summary> 
        /// 新版标签 查询uniqid 人数
        /// </summary>
        /// <param name="uniqID"></param>
        /// <returns></returns>
        public int NewTagGetUniqIDCount(string uniqID)
        {
            if (string.IsNullOrEmpty(uniqID))
            {
                return 0;
            }

            var postData = new Dictionary<string, object>
            {
                { "projectid", LocalProjectID },
                { "category", "user" },
                { "uniqueid", uniqID },
                { "type", "count" }
            };

            var url = BuildUrl(PostUrl_NewTagGetUniqIDCount);
            var response = BIApiEncrypt.PostData<Dictionary<string, object>>(url, postData);
            return response.IsSuccess ? response.Result.ToSafe().GetInt("Count") : 0;
        }


        #region BI 2.0 查询当前项目全量标签


        #endregion BI 2.0
    }
}