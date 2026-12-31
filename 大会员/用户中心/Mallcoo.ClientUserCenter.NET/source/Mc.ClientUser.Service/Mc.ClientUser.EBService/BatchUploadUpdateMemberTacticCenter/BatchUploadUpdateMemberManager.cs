using Mc.ClientUser.Business;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.Util;
using Mc.Mall.Code;
using Mc.Mall.Enum;
using MongoDB.Driver;
using MongoDB.Repository;
using Newtonsoft.Json;
using NPOI.Util;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Mc.ClientUser.EBService.BatchUploadUpdateMemberTacticCenter
{
    public class BatchUploadUpdateMemberManager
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
        private static ProjectConfigRepo projectConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ProjectConfigRepo>();
            }
        }
        private static MallCardSettingRepo mallCardSettingRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardSettingRepo>();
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

        private static UserInfoRepo userInfoRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserInfoRepo>();
            }
        }
        private static UserSNSInfoRepo userSNSInfoRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserSNSInfoRepo>();
            }
        }
        private static MemberCardConfigRepo memberCardConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MemberCardConfigRepo>();
            }
        }
        private static GradeRecordRepo gradeRecordRepo
        {
            get
            {
                return RepositoryContainer.Resolve<GradeRecordRepo>();
            }
        }
        private static SwapLogRepo swapLogRepo
        {
            get
            {
                return RepositoryContainer.Resolve<SwapLogRepo>();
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
            var res = new ResponseModel();

            try
            {
                var projectconfig = await projectConfigRepo.GetAsync(t => t.IDList.Contains(ebTask.MallID));
                if (projectconfig == null)
                {
                    res.Code = CodeEnum.Fail.GetValue();
                    res.Message = "商场基础配置-projectConfig不存在";
                    return res;
                }


                var mallCardSetting = await mallCardSettingRepo.GetAsync(t => t.MallID == ebTask.MallID);
                //是否第三方（真正的第三方CRM不包含私有化CRM）
                bool isThirdCRM = false;
                if (mallCardSetting == null)
                {
                    res.Code = CodeEnum.Fail.GetValue();
                    res.Message = "商场基础配置-mallCardSetting不存在";
                    return res;
                }

                //最大数据数量
                int maxDataCount = 200000;
                if (mallCardSetting.CRMType == 2)
                {
                    isThirdCRM = true;
                    maxDataCount = 1000000;
                }


                if (string.IsNullOrWhiteSpace(ebTask.FileUrl))
                {
                    res.Code = CodeEnum.Fail.GetValue();
                    res.Message = "上传文件地址为空";
                    return res;
                }

                var result = Mc.ClientUser.Business.MemberToolBusiness.ConvertToDataTable(ebTask.FileUrl, 1);
                if (result.Code != 1)
                {
                    res.Code = result.Code;
                    res.Message = result.Message;
                    return res;
                }

                var dt = result.Data;

                if (dt == null || dt.Rows.Count < 1)
                {
                    res.Code = -1;
                    res.Message = "Excel数据格式不正确，请参考模板";
                    return res;
                }

                //数据量不能大于
                if (dt != null && dt.Rows.Count > maxDataCount)
                {
                    res.Code = -1;
                    res.Message = "数据行数不能超过" + maxDataCount + "行。";
                    return res;
                }

                #region 验证

                bool isError = false;
                //异常文案
                StringBuilder sbError = new StringBuilder();
                List<Entity.Task.BatchUploadSubTask> subTaskList = new List<Entity.Task.BatchUploadSubTask>();
                dt.Columns.Add("错误信息提示", typeof(string));
                foreach (DataRow dr in dt.Rows)
                {
                    if (!dt.Columns.Contains("Mobile"))
                    {
                        sbError.Append("“Mobile”列不存在;");
                        isError = true;
                    }
                    if (dt.Columns.Contains("SourceMallID") && (dr["SourceMallID"] == null || dr["SourceMallID"].ToString().Trim() == ""))
                    {
                        sbError.Append($"“SourceMallID”必须填写;");
                        isError = true;
                    }

                    if (dt.Columns.Contains("CardNO") && (dr["CardNO"] == null || dr["CardNO"].ToString().Trim() == ""))
                    {
                        sbError.Append($"“CardNO”必须填写;");
                        isError = true;
                    }

                    if (dt.Columns.Contains("CardId") && (dr["CardId"] == null || dr["CardId"].ToString().Trim() == ""))
                    {
                        sbError.Append($"“CardId”必须填写;");
                        isError = true;
                    }

                    if (dt.Columns.Contains("CardLevel") && (dr["CardLevel"] == null || dr["CardLevel"].ToString().Trim() == ""))
                    {
                        sbError.Append($"“CardLevel”必须填写;");
                        isError = true;
                    }

                    if (dt.Columns.Contains("Bonus") && (dr["Bonus"] == null || dr["Bonus"].ToString().Trim() == ""))
                    {
                        sbError.Append($"“Bonus”必须填写;");
                        isError = true;
                    }

                    if (dt.Columns.Contains("ApplyTime") && (dr["ApplyTime"] == null || dr["ApplyTime"].ToString().Trim() == ""))
                    {
                        sbError.Append($"“ApplyTime”必须填写;");
                        isError = true;
                    }
                    if (dt.Columns.Contains("CreateTime") && (dr["CreateTime"] == null || dr["CreateTime"].ToString().Trim() == ""))
                    {
                        sbError.Append($"“CreateTime”必须填写;");
                        isError = true;
                    }
                    if (dt.Columns.Contains("Status") && (dr["Status"] == null || dr["Status"].ToString().Trim() == ""))
                    {
                        sbError.Append($"“Status”必须填写;");
                        isError = true;
                    }

                    var mobile = dt.Columns.Contains("Mobile") && dr["Mobile"] != null ? dr["Mobile"].ToString().Trim() : "";
                    // fix: 国际手机号不能这么校验 Mc.Web.Util.Verifyer.IsMobile
                    if (string.IsNullOrWhiteSpace(mobile))
                    {
                        sbError.Append($"“Mobile”必须填写正确的手机号;");
                        isError = true;
                    }

                    if (dt.Columns.Contains("Birthday") && dr["Birthday"] != null && dr["Birthday"].ToString() != "")
                    {
                        int birthday;
                        DateTime birthd;
                        if (int.TryParse(dr["Birthday"].ToString().Trim(), out birthday))
                        {

                        }
                        else if (DateTime.TryParse(dr["Birthday"].ToString().Trim(), out birthd))
                        {

                        }
                        else
                        {
                            sbError.Append($"“Birthday”必须填写正确的文本格式的日期;");
                            isError = true;
                        }
                    }

                    if (dt.Columns.Contains("SourceMallID") && dr["SourceMallID"] != null && dr["SourceMallID"].ToString().Trim() != "")
                    {
                        var sourceMallID = dr["SourceMallID"].ToString().Trim();
                        long sourceMallIDValue = 0;
                        if (long.TryParse(sourceMallID, out sourceMallIDValue))
                        {
                            if (sourceMallIDValue <= 0)
                            {
                                sbError.Append($"“SourceMallID”必须填写正确有效的大于0的数值;");
                                isError = true;
                            }
                        }
                        else
                        {
                            sbError.Append($"“SourceMallID”必须填写正确有效的数值;");
                            isError = true;
                        }
                    }

                    if (dt.Columns.Contains("Bonus") && dr["Bonus"] != null)
                    {
                        var bonusStr = dt.Columns.Contains("Bonus") && dr["Bonus"] != null ? dr["Bonus"].ToString().Trim() : "";
                        double bonus = 0;
                        if (double.TryParse(bonusStr, out bonus))
                        {
                            if (!isThirdCRM)
                            {
                                sbError.Append($"“Bonus”非第三方CRM不支持修改积分值;");
                                isError = true;
                            }
                        }
                    }

                    if (dt.Columns.Contains("CreateTime") && dr["CreateTime"] != null)
                    {
                        int createtime;
                        DateTime createtimed;
                        if (int.TryParse(dr["CreateTime"].ToString().Trim(), out createtime))
                        {

                        }
                        else if (DateTime.TryParse(dr["CreateTime"].ToString().Trim(), out createtimed))
                        {

                        }
                        else
                        {
                            sbError.Append($"“CreateTime”必须填写正确的文本格式的日期;");
                            isError = true;
                        }
                    }


                    if (dt.Columns.Contains("ApplyTime") && dr["ApplyTime"] != null)
                    {
                        int applytime;
                        DateTime applytimed;
                        if (int.TryParse(dr["ApplyTime"].ToString().Trim(), out applytime))
                        {

                        }
                        else if (DateTime.TryParse(dr["ApplyTime"].ToString().Trim(), out applytimed))
                        {

                        }
                        else
                        {
                            sbError.Append($"“ApplyTime”必须填写正确的文本格式的日期;");
                            isError = true;
                        }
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

                #endregion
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
                if (buTask.FileDataDict == null || buTask.FileDataDict.Count == 0)
                {
                    res.Code = -1;
                    res.Message = "文件数据异常";
                    return res;
                }

                var fileDataDict = buTask.FileDataDict;

                var projectConfig = await projectConfigRepo.GetAsync(x => x.IDList.Contains(buTask.MallID));
                if (projectConfig == null)
                {
                    res.Code = CodeEnum.Fail.GetValue();
                    res.Message = "商场基础配置未完成—projectConfig不存在";
                    return res;
                }

                var mallCardSetting = await mallCardSettingRepo.GetAsync(t => t.MallID == buTask.MallID);
                bool isThirdCRM = false;
                if (mallCardSetting != null)
                {
                    isThirdCRM = mallCardSetting.IsThirdCRM;
                }

                var mobile = fileDataDict.ContainsKey("Mobile") && fileDataDict["Mobile"] != null ? fileDataDict["Mobile"].ToString().Trim() : "";
                // fix: 国际手机号不能这么校验 Mc.Web.Util.Verifyer.IsMobile
                if (string.IsNullOrWhiteSpace(mobile))
                {
                    res.Code = -1;
                    res.Message = "必须填写正确的手机号";
                    return res;
                }

                Status status = Status.Normal;
                if (fileDataDict.ContainsKey("Status") && fileDataDict["Status"] != null)
                {
                    int statusValue = 0;
                    if (int.TryParse(fileDataDict["Status"].ToString().Trim(), out statusValue))
                    {
                        if (statusValue == 0)
                        {
                            status = Status.Freezed;
                        }
                    }
                }

                if (fileDataDict.ContainsKey("Status") && status != Status.Freezed)
                {
                    res.Code = -1;
                    res.Message = "只支持冻结会员操作";
                    return res;
                }

                long mallID = buTask.MallID;
                UserInfo userInfo = null;
                var user = await userRepo.GetAsync(t => t.Mobile == mobile && projectConfig.IDList.Contains(t.MallID) && t.Status == Status.Normal);
                if (user == null)
                {
                    var oldMallCard = await mallCardRepo.GetAsync(t => t.MallID == mallID && t.Mobile == mobile && t.Status == Status.Normal && t.IsBindUser == true);
                    if (oldMallCard != null)
                    {
                        res.Code = -1;
                        res.Message = "该手机号存在异常会员";
                        return res;
                    }
                }
                else
                {
                    userInfo = await userInfoRepo.GetAsync(t => t.UID == user.ID && t.Status == Status.Normal);
                }

                var userContext = await ThirdPartAgent.ThirdPartContext.GetUserHelper(mallID);

                var mallCard = await mallCardRepo.GetAsync(t => t.MallID == mallID && t.Mobile == mobile && t.Status == Status.Normal && t.IsBindUser == true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                if (mallCard == null)
                {
                    mallCard = await userContext.MemberToolsActiveMallCard(mallID, 0, mobile, "", "");
                }

                if (mallCard == null)
                {
                    mallCard = await mallCardRepo.GetAsync(t => t.MallID == mallID && t.Mobile == mobile && t.Status == Status.Freezed && t.IsBindUser == true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                    if (mallCard != null)
                    {
                        res.Code = CodeEnum.Fail.GetValue();
                        res.Message = "会员异常，存在冻结的会员数据，不允许再创建会员！";
                        return res;
                    }

                    //判断是否已经开卡或者已经处于开卡中状态
                    string key = string.Format("{0}{1}", mallID, mobile);
                    var isExis = await UniqueIndexCache.Instance.ExistByTens(2, key);
                    if (isExis)
                    {
                        res.Code = CodeEnum.Error.GetValue();
                        res.Message = "该手机号重复导入";
                        return res;
                    }
                }

                //会员卡效验
                if (fileDataDict.ContainsKey("CardNO") && !string.IsNullOrWhiteSpace(fileDataDict["CardNO"]))
                {
                    var mallCardByCardNo = await userContext.MemberToolsActiveMallCard(mallID, 0, "", fileDataDict["CardNO"], "");
                    if ((mallCard == null && mallCardByCardNo != null)
                        ||(mallCard != null&& mallCardByCardNo != null&& mallCard.UID != mallCardByCardNo.UID))
                    {
                        res.Code = CodeEnum.Error.GetValue();
                        res.Message = "会员卡号存在于其他会员中";
                        return res;
                    }
                }

                #region userInfoDict转换
                Dictionary<string, string> userInfoDict = new Dictionary<string, string>();
                if (fileDataDict.ContainsKey("UserName"))
                {
                    userInfoDict.Add("UserName", fileDataDict["UserName"]);
                }
                if (fileDataDict.ContainsKey("Gender"))
                {
                    userInfoDict.Add("Gender", fileDataDict["Gender"]);
                }
                if (fileDataDict.ContainsKey("Age"))
                {
                    userInfoDict.Add("Age", fileDataDict["Age"]);
                }
                if (fileDataDict.ContainsKey("Birthday"))
                {
                    userInfoDict.Add("Birthday", fileDataDict["Birthday"]);
                }
                if (fileDataDict.ContainsKey("IDNum"))
                {
                    userInfoDict.Add("IDNum", fileDataDict["IDNum"]);
                }
                if (fileDataDict.ContainsKey("Email"))
                {
                    userInfoDict.Add("Email", fileDataDict["Email"]);
                }
                if (fileDataDict.ContainsKey("Education"))
                {
                    userInfoDict.Add("Education", fileDataDict["Education"]);
                }
                if (fileDataDict.ContainsKey("Marital"))
                {
                    userInfoDict.Add("Marital", fileDataDict["Marital"]);
                }
                if (fileDataDict.ContainsKey("HasChildren"))
                {
                    userInfoDict.Add("HasChildren", fileDataDict["HasChildren"]);
                }
                if (fileDataDict.ContainsKey("ChildrenCount"))
                {
                    userInfoDict.Add("ChildrenCount", fileDataDict["ChildrenCount"]);
                }
                if (fileDataDict.ContainsKey("ProvincialAreas"))
                {
                    userInfoDict.Add("ProvincialAreas", fileDataDict["ProvincialAreas"]);
                }
                if (fileDataDict.ContainsKey("Address"))
                {
                    userInfoDict.Add("Address", fileDataDict["Address"]);
                }
                if (fileDataDict.ContainsKey("Business"))
                {
                    userInfoDict.Add("Business", fileDataDict["Business"]);
                }
                if (fileDataDict.ContainsKey("Income"))
                {
                    userInfoDict.Add("Income", fileDataDict["Income"]);
                }
                if (fileDataDict.ContainsKey("Conveyance"))
                {
                    userInfoDict.Add("Conveyance", fileDataDict["Conveyance"]);
                }
                if (fileDataDict.ContainsKey("Wechat"))
                {
                    userInfoDict.Add("Wechat", fileDataDict["Wechat"]);
                }
                if (fileDataDict.ContainsKey("Reference"))
                {
                    userInfoDict.Add("Reference", fileDataDict["Reference"]);
                }
                if (fileDataDict.ContainsKey("InviteCode"))
                {
                    userInfoDict.Add("InviteCode", fileDataDict["InviteCode"]);
                }
                if (fileDataDict.ContainsKey("HobbyList"))
                {
                    userInfoDict.Add("HobbyList", fileDataDict["HobbyList"]);
                }
                if (fileDataDict.ContainsKey("ThirdCardNo"))
                {
                    userInfoDict.Add("ThirdCardNo", fileDataDict["ThirdCardNo"]);
                }
                if (fileDataDict.ContainsKey("IsPostal"))
                {
                    userInfoDict.Add("IsPostal", fileDataDict["IsPostal"]);
                }
                if (fileDataDict.ContainsKey("FocusInfoList"))
                {
                    userInfoDict.Add("FocusInfoList", fileDataDict["FocusInfoList"]);
                }
                if (fileDataDict.ContainsKey("AcceptInfoTypeList"))
                {
                    userInfoDict.Add("AcceptInfoTypeList", fileDataDict["AcceptInfoTypeList"]);
                }
                if (fileDataDict.ContainsKey("ShoppingInterestList"))
                {
                    userInfoDict.Add("ShoppingInterestList", fileDataDict["ShoppingInterestList"]);
                }
                if (fileDataDict.ContainsKey("ActiveInterestList"))
                {
                    userInfoDict.Add("ActiveInterestList", fileDataDict["ActiveInterestList"]);
                }
                if (fileDataDict.ContainsKey("CarNo"))
                {
                    userInfoDict.Add("CarNO", fileDataDict["CarNo"]);
                }
                if (fileDataDict.ContainsKey("CredentialsType"))
                {
                    userInfoDict.Add("CredentialsType", fileDataDict["CredentialsType"]);
                }
                if (fileDataDict.ContainsKey("Credentials"))
                {
                    userInfoDict.Add("Credentials", fileDataDict["Credentials"]);
                }
                if (fileDataDict.ContainsKey("ChildrenBirthday1"))
                {
                    userInfoDict.Add("ChildrenBirthday1", fileDataDict["ChildrenBirthday1"]);
                }
                if (fileDataDict.ContainsKey("ChildrenBirthday2"))
                {
                    userInfoDict.Add("ChildrenBirthday2", fileDataDict["ChildrenBirthday2"]);
                }
                if (fileDataDict.ContainsKey("ChildrenBirthday3"))
                {
                    userInfoDict.Add("ChildrenBirthday3", fileDataDict["ChildrenBirthday3"]);
                }

                if (fileDataDict.ContainsKey("Remark1"))
                {
                    userInfoDict.Add("Remark1", fileDataDict["Remark1"]);
                }
                if (fileDataDict.ContainsKey("Remark2"))
                {
                    userInfoDict.Add("Remark2", fileDataDict["Remark2"]);
                }
                if (fileDataDict.ContainsKey("Remark3"))
                {
                    userInfoDict.Add("Remark3", fileDataDict["Remark3"]);
                }
                if (fileDataDict.ContainsKey("Remark4"))
                {
                    userInfoDict.Add("Remark4", fileDataDict["Remark4"]);
                }
                if (fileDataDict.ContainsKey("Remark5"))
                {
                    userInfoDict.Add("Remark5", fileDataDict["Remark5"]);
                }
                if (fileDataDict.ContainsKey("Remark6"))
                {
                    userInfoDict.Add("Remark6", fileDataDict["Remark6"]);
                }
                if (fileDataDict.ContainsKey("Remark7"))
                {
                    userInfoDict.Add("Remark7", fileDataDict["Remark7"]);
                }
                if (fileDataDict.ContainsKey("Remark8"))
                {
                    userInfoDict.Add("Remark8", fileDataDict["Remark8"]);
                }
                if (fileDataDict.ContainsKey("Remark9"))
                {
                    userInfoDict.Add("Remark9", fileDataDict["Remark9"]);
                }
                if (fileDataDict.ContainsKey("Remark10"))
                {
                    userInfoDict.Add("Remark10", fileDataDict["Remark10"]);
                }
                if (fileDataDict.ContainsKey("Remark11"))
                {
                    userInfoDict.Add("Remark11", fileDataDict["Remark11"]);
                }
                if (fileDataDict.ContainsKey("Remark12"))
                {
                    userInfoDict.Add("Remark12", fileDataDict["Remark12"]);
                }
                if (fileDataDict.ContainsKey("Remark13"))
                {
                    userInfoDict.Add("Remark13", fileDataDict["Remark13"]);
                }
                if (fileDataDict.ContainsKey("Remark14"))
                {
                    userInfoDict.Add("Remark14", fileDataDict["Remark14"]);
                }
                if (fileDataDict.ContainsKey("Remark15"))
                {
                    userInfoDict.Add("Remark15", fileDataDict["Remark15"]);
                }
                if (fileDataDict.ContainsKey("Remark16"))
                {
                    userInfoDict.Add("Remark16", fileDataDict["Remark16"]);
                }
                if (fileDataDict.ContainsKey("Remark17"))
                {
                    userInfoDict.Add("Remark17", fileDataDict["Remark17"]);
                }
                if (fileDataDict.ContainsKey("Remark18"))
                {
                    userInfoDict.Add("Remark18", fileDataDict["Remark18"]);
                }
                if (fileDataDict.ContainsKey("Remark19"))
                {
                    userInfoDict.Add("Remark19", fileDataDict["Remark19"]);
                }
                if (fileDataDict.ContainsKey("Remark20"))
                {
                    userInfoDict.Add("Remark20", fileDataDict["Remark20"]);
                }

                var userInfoStr = userInfoDict?.Count > 0 ? JsonConvert.SerializeObject(userInfoDict) : "";
                #endregion

                if (userInfo == null)
                {
                    userInfo = new UserInfo();
                }

                await UserInfoBusiness.MergeUserInfo(mallID, userInfo, userInfoStr);

                res = await userContext.MergeMember(buTask.MallID, mobile, user, mallCard, fileDataDict, userInfo, userInfoStr);
            }
            catch (Exception ex)
            {
                res.Code = -1;
                res.Message = ex.Message;
            }

            return res;
        }
    }
}
