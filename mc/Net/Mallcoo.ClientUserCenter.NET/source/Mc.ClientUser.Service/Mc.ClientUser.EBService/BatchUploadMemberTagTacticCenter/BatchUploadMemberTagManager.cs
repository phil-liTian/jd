using Mc.ClientUser.Entity;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.Util;
using Mc.Mall.Code;
using MongoDB.Driver;
using MongoDB.Repository;
using NPOI.SS.Formula.Functions;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Mc.ClientUser.EBService.BatchUploadMemberTagTacticCenter
{
    public class BatchUploadMemberTagManager
    {
        #region
        private static BatchUpLoadTaskRepo batchUpLoadTaskRepo
        {
            get
            {
                return RepositoryContainer.Resolve<BatchUpLoadTaskRepo>();
            }
        }
        private static BatchUpLoadTaskLogRepo batchUpLoadTaskLogRepo
        {
            get
            {
                return RepositoryContainer.Resolve<BatchUpLoadTaskLogRepo>();
            }
        }
        private static UserRepo userRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserRepo>();
            }
        }
        private static MallCardRepo mallCardRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardRepo>();
            }
        }
        private static ProjectConfigRepo projectConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ProjectConfigRepo>();
            }
        }
        private static MemberTagRepo memberTagRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MemberTagRepo>();
            }
        }
        private static UserInfoRepo userInfoRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserInfoRepo>();
            }
        }
        private static BatchUpLoadSubTaskRepo batchUpLoadSubTaskRepo
        {
            get
            {
                return RepositoryContainer.Resolve<BatchUpLoadSubTaskRepo>();
            }
        }
        #endregion
        public static async Task<ResponseModel> Exec(Mc.ClientUser.Entity.Task.BatchUploadTask ebTask)
        {
            var mallID = ebTask.MallID;
            var res = new ResponseModel();
            try
            {
                var projectconfig = await projectConfigRepo.GetAsync(t => t.IDList.Contains(ebTask.MallID));
                if (projectconfig == null)
                {
                    res.Code = CodeEnum.Fail.GetValue();
                    res.Message = "商场基础配置不存在";
                    return res;
                }

                if (string.IsNullOrWhiteSpace(ebTask.FileUrl))
                {
                    res.Code = CodeEnum.Fail.GetValue();
                    res.Message = "上传文件地址为空";
                    return res;
                }

                var result = Mc.ClientUser.Business.MemberToolBusiness.ConvertToDataTable(ebTask.FileUrl, 2);
                if (result.Code != 1)
                {
                    res.Code = result.Code;
                    res.Message = result.Message;
                    return res;
                }

                var dt = result.Data;

                if (dt == null || dt.Rows.Count < 1)
                {
                    res.Code = CodeEnum.Fail.GetValue();
                    res.Message = "Excel数据格式不正确，请参考模板";
                    return res;
                }

                //数据量不能大于100w
                if (dt != null && dt.Rows.Count > 1000000)
                {
                    res.Code = CodeEnum.Fail.GetValue();
                    res.Message = "数据行数不能超过100W行。";
                    return res;
                }

                bool isError = false;
                //异常文案
                StringBuilder sbError = new StringBuilder();
                List<Entity.Task.BatchUploadSubTask> subTaskList = new List<Entity.Task.BatchUploadSubTask>();
                dt.Columns.Add("错误信息提示", typeof(string));
                foreach (DataRow dr in dt.Rows)
                {
                    #region 判断用户是否存在
                    var mobileStr = dt.Columns.Contains("手机号") && dr["手机号"] != null ? dr["手机号"].ToString().Trim() : "";
                    var useridStr = dt.Columns.Contains("userid") && dr["userid"] != null ? dr["userid"].ToString().Trim() : "";
                    var cardStr = dt.Columns.Contains("会员卡号") && dr["会员卡号"] != null ? dr["会员卡号"].ToString().Trim() : "";
                    if (string.IsNullOrEmpty(mobileStr) && string.IsNullOrEmpty(useridStr) && string.IsNullOrEmpty(cardStr))
                    {
                        sbError.Append($"“手机号码”、“userid”和“会员卡号”每行中必须有一个填写，");
                        isError = true;

                    }
                    // fix: 国际手机号不能这么校验 Mc.Web.Util.Verifyer.IsMobile
                   /* if (string.IsNullOrWhiteSpace(mobileStr))
                    {
                        sbError.Append($"“手机号码”必须填写正确的手机号码;");
                        isError = true;
                    }*/


                    long userId1 = 0;
                    if (!string.IsNullOrEmpty(useridStr))
                    {
                        long userId = 0;
                        if (!long.TryParse(useridStr, out userId))
                        {
                            sbError.Append($"用户ID格式错误，");
                            isError = true;
                        }

                        var user = await userRepo.GetAsync(w => w.ProjectType == projectconfig.ID && w.ID == userId && w.Status != Mall.Enum.Status.Deleted, includeFieldExp: p => new { p.ID });
                        if (user != null)
                        {
                            userId1 = user.ID;
                        }
                    }
                    else if (!string.IsNullOrEmpty(mobileStr))
                    {
                        var user = await userRepo.GetAsync(w => w.ProjectType == projectconfig.ID && w.Mobile == mobileStr && w.Status != Mall.Enum.Status.Deleted, includeFieldExp: p => new { p.ID });
                        if (user != null)
                        {
                            userId1 = user.ID;
                        }
                    }
                    else if (!string.IsNullOrEmpty(cardStr))
                    {
                        var mallCard = await mallCardRepo.GetAsync(w => w.MallID == mallID && w.CardNo == cardStr && w.Status != Mall.Enum.Status.Deleted && w.IsBindUser, includeFieldExp: p => new { p.UID });
                        if (mallCard != null)
                        {
                            userId1 = mallCard.UID;
                        }
                    }
                    if (userId1 == 0)
                    {
                        sbError.Append($"用户数据不存在，");
                        isError = true;
                    }
                    #endregion

                    long memberTagId = 0;
                    if (!long.TryParse(dr["标签id"].ToString(), out memberTagId))
                    {
                        sbError.Append($"标签id格式错误，");
                        isError = true;
                    }
                    long memberTagCount = await memberTagRepo.CountAsync(w => w.MallID == mallID && w.ID == memberTagId);
                    if (memberTagCount == 0)
                    {
                        sbError.Append($"标签id不存在，");
                        isError = true;
                    }

                    var subTask = new Entity.Task.BatchUploadSubTask()
                    {
                        MallID = ebTask.MallID,
                        BatchUploadTaskID = ebTask.ID,
                        BusinessType = ebTask.BusinessType
                    };

                    if (isError)
                    {
                        subTask.ProcessState = BatchUploadProcessState.Fail;
                        dr["错误信息提示"] = sbError;
                        isError = false;
                        sbError.Clear();
                    }

                    Dictionary<string, string> fileDataDict = new Dictionary<string, string>();
                    foreach (var columns in dt.Columns)
                    {
                        fileDataDict.Add(columns.ToString(), dr[columns.ToString()] == null ? "" : dr[columns.ToString()].ToString());
                    }

                    subTask.FileDataDict = fileDataDict;

                    subTaskList.Add(subTask);
                }
                if (subTaskList?.Count > 0)
                {
                    await batchUpLoadTaskRepo.FindOneAndUpdateAsync(t => t.ID == ebTask.ID, BatchUpLoadTaskRepo.Update.Set(t => t.SumNumber, subTaskList.Count));

                    LinkedList<Entity.Task.BatchUploadSubTask> ll = new LinkedList<Entity.Task.BatchUploadSubTask>();
                    foreach (var sl in subTaskList)
                    {
                        ll.AddLast(sl);
                        if (ll.Count > 1000)
                        {
                            await batchUpLoadSubTaskRepo.InsertBatchAsync(ll, writeConcern: WriteConcern.W1);
                            ll.Clear();
                        }
                    }
                    if (ll.Count > 0)
                    {
                        await batchUpLoadSubTaskRepo.InsertBatchAsync(ll, writeConcern: WriteConcern.W1);
                        ll.Clear();
                    }
                }
            }
            catch (Exception ex)
            {
                res.Code = -1;
                res.Message = ex.Message;
            }

            return res;
        }

        public static async Task<ResponseModel> ExecuteSubTask(Mc.ClientUser.Entity.Task.BatchUploadSubTask buTask)
        {
            var res = new ResponseModel();
            try
            {
                var projectConfig = await projectConfigRepo.GetAsync(t => t.IDList.Contains(buTask.MallID));
                if (projectConfig == null)
                {
                    res.Code = CodeEnum.Fail.GetValue();
                    res.Message = "商场基础配置不存在";
                    return res;
                }

                if (buTask.FileDataDict == null || buTask.FileDataDict.Count == 0)
                {
                    res.Code = -1;
                    res.Message = "文件数据异常";
                    return res;
                }

                var mallID = buTask.MallID;
                var fileDataDict = buTask.FileDataDict;
                var userIDStr = fileDataDict.ContainsKey("userid") && fileDataDict["userid"] != null ? fileDataDict["userid"].ToString().Trim() : "";
                var mobile = fileDataDict.ContainsKey("手机号") && fileDataDict["手机号"] != null ? fileDataDict["手机号"].ToString().Trim() : "";
                var cardNo = fileDataDict.ContainsKey("会员卡号") && fileDataDict["会员卡号"] != null ? fileDataDict["会员卡号"].ToString().Trim() : "";
                long userId1 = 0;
                if (!string.IsNullOrEmpty(userIDStr))
                {
                    long userId = 0;
                    if (!long.TryParse(userIDStr, out userId))
                    {
                        res.Code = CodeEnum.Fail.GetValue();
                        res.Message = "用户ID格式错误";
                        return res;
                    }

                    var user = await userRepo.GetAsync(w => w.ProjectType == projectConfig.ID && w.ID == userId && w.Status != Mall.Enum.Status.Deleted, includeFieldExp: p => new { p.ID });
                    if (user != null)
                    {
                        userId1 = user.ID;
                    }
                }
                else if (!string.IsNullOrEmpty(mobile))
                {
                    var user = await userRepo.GetAsync(w => w.ProjectType == projectConfig.ID && w.Mobile == mobile && w.Status != Mall.Enum.Status.Deleted, includeFieldExp: p => new { p.ID });
                    if (user != null)
                    {
                        userId1 = user.ID;
                    }
                }
                else if (!string.IsNullOrEmpty(cardNo))
                {
                    var mallCard = await mallCardRepo.GetAsync(w => w.MallID == mallID && w.CardNo == cardNo && w.Status != Mall.Enum.Status.Deleted && w.IsBindUser, includeFieldExp: p => new { p.UID });
                    if (mallCard != null)
                    {
                        userId1 = mallCard.UID;
                    }
                }
                if (userId1 == 0)
                {
                    res.Code = CodeEnum.Fail.GetValue();
                    res.Message = "用户数据不存在";
                    return res;
                }

                long memberTagId = 0;
                if (!long.TryParse(fileDataDict["标签id"].ToString(), out memberTagId))
                {
                    res.Code = CodeEnum.Fail.GetValue();
                    res.Message = "标签id格式错误";
                    return res;
                }
                long memberTagCount = await memberTagRepo.CountAsync(w => w.MallID == mallID && w.ID == memberTagId);
                if (memberTagCount == 0)
                {
                    res.Code = CodeEnum.Fail.GetValue();
                    res.Message = "标签id不存在";
                    return res;
                }

                var userInfo = await userInfoRepo.GetAsync(w => w.UID == userId1, readPreference: ReadPreference.PrimaryPreferred);
                if (userInfo == null)
                {
                    userInfo = new UserInfo();
                    List<long> listTag = new List<long> { memberTagId };
                    userInfo.MemberTagIDList = listTag;
                    userInfo.UID = userId1;
                    await userInfoRepo.InsertAsync(userInfo);
                }
                else
                {
                    List<long> listTag = userInfo.MemberTagIDList ?? new List<long>();
                    if (listTag.Contains(memberTagId))
                    {
                        return res;
                    }
                    listTag.Add(memberTagId);
                    await userInfoRepo.FindOneAndUpdateAsync(f => f.ID == userInfo.ID, UserInfoRepo.Update.Set("MemberTagIDList", listTag).Set(t => t.UpdateTime, DateTime.Now));
                }
            }
            catch (Exception ex)
            {
                res.Code = -1;
                res.Message = "系统异常：" + ex.Message;
            }

            return res;
        }
    }
}
