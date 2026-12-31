using Mc.ClientUser.Entity;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.Util;
using Mc.Mall.Code;
using Mc.Mall.Entity.PageBuild;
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

namespace Mc.ClientUser.EBService.BatchUploadOpenCardTacticCenter
{
    public class BatchUploadOpenCardManager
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
                var result = Mc.ClientUser.Business.MemberToolBusiness.ConvertToDataTable(ebTask.FileUrl, 3);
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
                if (dt != null && dt.Rows.Count > 50000)
                {
                    res.Code = CodeEnum.Fail.GetValue();
                    res.Message = "数据行数不能超过5W行。";
                    return res;
                }

                bool isError = false;
                //异常文案
                StringBuilder sbError = new StringBuilder();
                List<Entity.Task.BatchUploadSubTask> subTaskList = new List<Entity.Task.BatchUploadSubTask>();
                dt.Columns.Add("错误信息提示", typeof(string));
                foreach (DataRow dr in dt.Rows)
                {
                    var mobile = dt.Columns.Contains("Mobile") && dr["Mobile"] != null ? dr["Mobile"].ToString().Trim() : "";
                    // fix: 国际手机号不能这么校验 Mc.Web.Util.Verifyer.IsMobile
                    if (string.IsNullOrWhiteSpace(mobile))
                    {
                        sbError.Append($"“Mobile”必须填写正确的手机号;");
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
                res.Message = "系统异常："+ex.Message;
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
                var mobile = fileDataDict.ContainsKey("Mobile") && fileDataDict["Mobile"] != null ? fileDataDict["Mobile"].ToString().Trim() : "";
                var userName = fileDataDict.ContainsKey("UserName") && !string.IsNullOrWhiteSpace(fileDataDict["UserName"].ToString()) ? fileDataDict["UserName"].ToString().Trim() : "";
                var gender = fileDataDict.ContainsKey("Gender") && fileDataDict["Gender"] != null ? fileDataDict["Gender"].ToString().Trim() : "";
                int g = 0;
                if (!string.IsNullOrWhiteSpace(gender) && int.TryParse(gender, out g) && (g == 0 || g == 1 || g == 2))
                {

                }
                else
                {
                    g = 0;
                }
                dynamic ss = new
                {
                    UserName = userName,
                    Gender = g
                };
                var userInfo = JsonConvert.SerializeObject(ss);

                var response = await Mc.ClientUser.Service.MallCardService.PostMallCard(new Service.ContractModel.MallCardPostRequestV2()
                {
                    MallCardPostCModel = new Service.ContractModel.MallCardPostCModel() { MallID = mallID, Mobile = mobile, BusinessSourceID = 202, BusinessSourceData = buTask.ID.ToString() },
                    UserInfo = userInfo
                });

                if (response.Code != 1)
                {
                    res.Code = response.Code;
                    res.Message = response.Message;
                }
            }
            catch (Exception ex)
            {
                res.Code = -1;
                res.Message = "系统异常："+ex.Message;
            }

            return res;
        }
        
    }
}
