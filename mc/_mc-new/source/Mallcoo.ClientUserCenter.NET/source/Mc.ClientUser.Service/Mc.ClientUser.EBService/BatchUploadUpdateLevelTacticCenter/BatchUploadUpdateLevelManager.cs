using Mc.ClientUser.Entity;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.Util;
using Mc.Mall.Code;
using Mc.Mall.Entity.PageBuild;
using Mc.Mall.Enum;
using MongoDB.Driver;
using MongoDB.Repository;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Mc.ClientUser.EBService.BatchUploadUpdateLevelTacticCenter
{
    public class BatchUploadUpdateLevelManager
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

        private static BatchUpLoadSubTaskRepo batchUpLoadSubTaskRepo
        {
            get
            {
                return RepositoryContainer.Resolve<BatchUpLoadSubTaskRepo>();
            }
        }
        private static MemberCardConfigRepo memberCardConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MemberCardConfigRepo>();
            }
        }
        private static MallCardRepo mallCardRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardRepo>();
            }
        }
        #endregion
        public static async Task<ResponseModel> Exec(Mc.ClientUser.Entity.Task.BatchUploadTask ebTask)
        {
            var res = new ResponseModel();

            try
            {
                if (string.IsNullOrWhiteSpace(ebTask.FileUrl))
                {
                    res.Code = CodeEnum.Fail.GetValue();
                    res.Message = "上传文件地址为空";
                    return res;
                }
                var result = Mc.ClientUser.Business.MemberToolBusiness.ConvertToDataTable(ebTask.FileUrl, 4);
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

                //数据量不能大于5w
                if (dt != null && dt.Rows.Count > 200000)
                {
                    res.Code = CodeEnum.Fail.GetValue();
                    res.Message = "数据行数不能超过20W行。";
                    return res;
                }

                bool isError = false;
                //异常文案
                StringBuilder sbError = new StringBuilder();
                List<Entity.Task.BatchUploadSubTask> subTaskList = new List<Entity.Task.BatchUploadSubTask>();
                dt.Columns.Add("错误信息提示", typeof(string));
                foreach (DataRow dr in dt.Rows)
                {
                    var mobile = dt.Columns.Contains("PhoneNumber") && dr["PhoneNumber"] != null ? dr["PhoneNumber"].ToString().Trim() : "";
                    var cardno = dt.Columns.Contains("CardNumber") && dr["CardNumber"] != null ? dr["CardNumber"].ToString().Trim() : "";
                    var cardCode = dt.Columns.Contains("CardLevel") && dr["CardLevel"] != null ? dr["CardLevel"].ToString().Trim() : "";
                    if (string.IsNullOrEmpty(mobile) && string.IsNullOrEmpty(cardno))
                    {
                        sbError.Append($"“手机号码”和“会员卡号”每行中必须有一个填写;");
                        isError = true;

                    }
                    // fix: 国际手机号不能这么校验 Mc.Web.Util.Verifyer.IsMobile
                    /*if (string.IsNullOrWhiteSpace(mobile))
                    {
                        sbError.Append($"“手机号码”必须填写正确的手机号码;");
                        isError = true;
                    }*/
                    if (string.IsNullOrWhiteSpace(cardCode))
                    {
                        sbError.Append($"“会员卡样等级”必须填写;");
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
                res.Message = "系统异常：" + ex.Message;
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

                var mallID = buTask.MallID;
                var fileDataDict = buTask.FileDataDict;
                var mobile = fileDataDict.ContainsKey("PhoneNumber") && fileDataDict["PhoneNumber"] != null ? fileDataDict["PhoneNumber"].ToString().Trim() : "";
                var cardNo = fileDataDict.ContainsKey("CardNumber") && fileDataDict["CardNumber"] != null ? fileDataDict["CardNumber"].ToString().Trim() : "";
                var cardCode = fileDataDict.ContainsKey("CardLevel") && fileDataDict["CardLevel"] != null ? fileDataDict["CardLevel"].ToString().Trim() : "";
                if (string.IsNullOrEmpty(mobile) && string.IsNullOrEmpty(cardNo))
                {
                    res.Code = CodeEnum.Fail.GetValue();
                    res.Message = "“手机号码”和“会员卡号”每行中必须有一个填写;";
                    return res;
                }
                // fix: 国际手机号不能这么校验 Mc.Web.Util.Verifyer.IsMobile
                /*if (string.IsNullOrWhiteSpace(mobile))
                {
                    res.Code = CodeEnum.Fail.GetValue();
                    res.Message = "“手机号码”必须填写正确的手机号码;";
                    return res;
                }*/
                if (string.IsNullOrWhiteSpace(cardCode))
                {
                    res.Code = CodeEnum.Fail.GetValue();
                    res.Message = "“会员卡类别代码”必须填写;";
                    return res;
                }

                var adjustmentWayStr = fileDataDict.ContainsKey("AdjustmentWay") && fileDataDict["AdjustmentWay"] != null ? fileDataDict["AdjustmentWay"].ToString().Trim() : "";
                var adjustmentWay = 0;
                if (int.TryParse(adjustmentWayStr, out adjustmentWay))
                {

                }

                var userContext = await ThirdPartAgent.ThirdPartContext.GetUserHelper(mallID);
                MallCard mallCard = null;
                if (!string.IsNullOrWhiteSpace(mobile))
                {
                    mallCard = await mallCardRepo.GetAsync(t => t.MallID == mallID && t.Mobile == mobile && t.Status == Status.Normal && t.IsBindUser == true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                    
                }
                else if (!string.IsNullOrWhiteSpace(cardNo))
                {
                    mallCard = await mallCardRepo.GetAsync(t => t.MallID == mallID && t.CardNo == cardNo && t.Status == Status.Normal && t.IsBindUser == true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                }

                if (mallCard == null)
                {
                    mallCard = await userContext.MemberToolsActiveMallCard(mallID, 0, mobile, cardNo, "");
                }

                if (mallCard == null)
                {
                    res.Code = CodeEnum.MallCardIsNull.GetValue();
                    res.Message = CodeEnum.MallCardIsNull.GetDesc();
                    return res;
                }

                var memberCardConfig = await memberCardConfigRepo.GetAsync(t => t.MallID == mallID && t.Code == cardCode && t.Status == Mall.Enum.Status.Normal);
                if (memberCardConfig == null)
                {
                    res.Code = CodeEnum.MemberCardConfigIsNull.GetValue();
                    res.Message = CodeEnum.MemberCardConfigIsNull.GetDesc();
                    return res;
                }

                var curMemberCard = await memberCardConfigRepo.GetAsync(t => t.MallID == mallID && t.ID == mallCard.CardTypeID.Value && t.Status == Mall.Enum.Status.Normal);
                if (curMemberCard == null)
                {
                    res.Code = CodeEnum.MemberCardConfigIsNull.GetValue();
                    res.Message = CodeEnum.MemberCardConfigIsNull.GetDesc();
                    return res;
                }

                if (curMemberCard.ID == memberCardConfig.ID) 
                {
                    res.Code = CodeEnum.Fail.GetValue();
                    res.Message = "当前等级等于目标调整等级，无需调整。";
                    return res;
                }

                if (adjustmentWay == 1)
                {
                    if (curMemberCard.ID == memberCardConfig.ID || curMemberCard.CardLevel >= memberCardConfig.CardLevel)
                    {
                        res.Code = CodeEnum.Fail.GetValue();
                        res.Message = "当前等级高于目标调整等级，无法升级。";
                        return res;
                    }
                }

                if (adjustmentWay == 2)
                {
                    if (curMemberCard.ID == memberCardConfig.ID || curMemberCard.CardLevel <= memberCardConfig.CardLevel)
                    {
                        res.Code = CodeEnum.Fail.GetValue();
                        res.Message = "当前等级低于目标调整等级，无法降级。";
                        return res;
                    }
                }

                var response = await userContext.UpdateMemberLevel(mallID,mallCard,cardCode,adjustmentWay, buTask.UpdatorID, buTask.Updator);
                if (response.Code != 1)
                {
                    res.Code = response.Code;
                    res.Message = response.Message;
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
