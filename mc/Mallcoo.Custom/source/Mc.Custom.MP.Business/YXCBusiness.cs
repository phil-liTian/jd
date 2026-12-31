using Mc.Custom.Entity;
using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.MP.Repository;
using Mc.Mall.Service.ContractModel;
using MongoDB.Driver;
using MongoDB.Driver.Core.Connections;
using MongoDB.Repository;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using Mc.Custom.MP.Repository.YXCMEGA;
using Mc.Custom.Entity.YXCMEGA;
using Mc.MallCardHelper;
using System.IO;
using NPOI.XSSF.UserModel;
using NPOI.SS.UserModel;
using System.Data;
using Mc.Custom.Enum.YXC;
using Mc.Mall.Enum;

namespace Mc.Custom.MP.Business
{
    /// <summary>
    /// 印象城 -【漕河泾印象城】
    /// </summary>
    public class YXCBusiness : BaseBusiness
    {


        private static YXCAncillaryInfoSettingRepository yxcAncillaryInfoSettingRepository
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<YXCAncillaryInfoSettingRepository>(); }
        }
        /// <summary>
        /// 业主会员
        /// </summary>
        private static YXCOwnerMemberRepository yxcOwnerMemberRepository
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<YXCOwnerMemberRepository>(); }
        }
        /// <summary>
        /// 业主会员导入日志
        /// </summary>
        private static MLong_CustomRepostory<YXCOwnerImportRecord> yxcOwnerImportRecordRepository
        {

            get { return MongoDB.Repository.RepositoryContainer.Resolve<MLong_CustomRepostory<YXCOwnerImportRecord>>(); }
        }
        #region 信息配置
        private static YXCAncillaryInfoRepository yxcAncillaryInfoRepository
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<YXCAncillaryInfoRepository>(); }
        }
        /// <summary>
        /// 获取收集信息配置
        /// </summary>
        /// <returns></returns>
        public static async Task<YXCAncillaryInfoSetting> GetInfoSetting(long mallid)
        {
            return await yxcAncillaryInfoSettingRepository.GetAsync(x => x.MallID == mallid);
        }
        /// <summary>
        /// 更新
        /// </summary>
        /// <returns></returns>
        public static async Task EditInfoSetting(YXCAncillaryInfoSetting setting)
        {
            if (setting.ID > 0)
            {
                await yxcAncillaryInfoSettingRepository.UpdateSettingAsync(setting.ID, setting);
            }
            else
            {

                await yxcAncillaryInfoSettingRepository.InsertAsync(setting);
            }

        }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public static async Task<Tuple<List<YXCAncillaryInfoSetting>, long>> GetAncillaryInfoSettingList(long mallID, int pageIndex, int pageSize, string title)
        {

            return await yxcAncillaryInfoSettingRepository.GetInfoSettingList(mallID, pageIndex, pageSize, title);
        }
        #endregion

        #region 信息收集列表
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public static async Task<Tuple<List<YXCAncillaryInfo>, long>> GetAncillaryInfoList(long mallID, int pageIndex, int pageSize, string cardNo, long? uid, string title, DateTime? TimeStart, DateTime? TimeEnd, int? Status, string Name, string Gender, string Birthday, string Age, string IDNum, string Email, string Education, string Occupation, string Mobile, string CorporateName, string Remark1, string Remark2, string Remark3, string Remark4, string Remark5)
        {

            return await yxcAncillaryInfoRepository.GetAncillaryInfoList(mallID, pageIndex, pageSize, cardNo, uid, title, TimeStart, TimeEnd, Status, Name, Gender, Birthday, Age, IDNum, Email, Education, Occupation, Mobile, CorporateName, Remark1, Remark2, Remark3, Remark4, Remark5);
        }

        public static async Task<YXCAncillaryInfo> GetAncillaryInfo(long mallID, long id)
        {

            return await yxcAncillaryInfoRepository.GetAsync(o => o.MallID == mallID && o.IsDel == false && o.ID == id);
        }
        /// <summary>
        /// </summary>
        /// <param name="id"></param>
        /// <param name="status">1： 0：  -1：</param>
        /// <returns></returns>
        public async Task<Tuple<bool, string>> ChangeAncillaryInfoTagState(long id, int state)
        {
            var info = await yxcAncillaryInfoRepository.GetAsync(x => x.ID == id && x.IsDel == false);
            if (info == null)
            {
                return new Tuple<bool, string>(false, "操作的数据不存在");
            }
            var update = Builders<YXCAncillaryInfo>.Update.Set(x => x.UpdateTime, DateTime.Now)
                                                          .Set(x => x.Updator, CurrentUser.UserName)
                                                          .Set(x => x.OperatorTime, DateTime.Now)
                                                          .Set(x => x.UpdatorID, CurrentUser.UserId);

            var infoLogs = new List<Entity.YXCMEGA.AncillaryInfoRecordLog>();
            if (info.Logs != null)
            {
                infoLogs = info.Logs;
            }
            if (state == -1)
            {
                if (info.MemberTagID.HasValue)
                {
                    var tagResult = await ClientUser.Service.Client.APIClient.GetInstance.DeleteMemberTagAsync(new ClientUser.Service.ContractModel.DeleteMemberTagRequest
                    {
                        MallID = info.MallID,
                        Mobile = info.MemberMobile,
                        MemberTagIDList = new List<long> { info.MemberTagID.Value }
                    });

                    if (tagResult.Code == 1)
                    {
                        infoLogs.Add(new Entity.YXCMEGA.AncillaryInfoRecordLog
                        {
                            Operation = $"业务系统 ---> 管理员 {CurrentUser.UserName} 删除当前用户会员标签；",
                            UpdateTime = DateTime.Now,
                            UpdatorID = CurrentUser.UserId,
                            Updator = CurrentUser.UserName
                        });
                        update = update.Set(x => x.MemberTagState, -1);
                    }
                    else
                    {
                        infoLogs.Add(new Entity.YXCMEGA.AncillaryInfoRecordLog
                        {
                            Operation = $"业务系统 ---> 管理员 {CurrentUser.UserName} 删除当前用户会员标签 失败：{tagResult.Message}",
                            UpdateTime = DateTime.Now,
                            UpdatorID = CurrentUser.UserId,
                            Updator = CurrentUser.UserName
                        });
                    }

                }
                if (info.CRMTagID.HasValue)
                {
                    var member = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                    {
                        MallID = info.MallID,
                        Method = "CreateMemberMark",
                        Args = new List<string> { info.RefID, info.CRMTagID.Value.ToString(), "N" }
                    })).ConfigureAwait(false);

                    if (member.Code == 1)
                    {
                        infoLogs.Add(new Entity.YXCMEGA.AncillaryInfoRecordLog
                        {
                            Operation = $"业务系统 ---> 管理员 {CurrentUser.UserName} 取消当前用户CRM会员卡属性；",
                            UpdateTime = DateTime.Now,
                            UpdatorID = CurrentUser.UserId,
                            Updator = CurrentUser.UserName
                        });
                        update = update.Set(x => x.CRMTagState, -1);
                    }
                    else
                    {
                        infoLogs.Add(new Entity.YXCMEGA.AncillaryInfoRecordLog
                        {
                            Operation = $"业务系统 ---> 管理员 {CurrentUser.UserName} 取消当前用户CRM会员卡属性 失败：{member.Message}",
                            UpdateTime = DateTime.Now,
                            UpdatorID = CurrentUser.UserId,
                            Updator = CurrentUser.UserName
                        });
                    }

                }
            }
            else
            {
                if (info.MemberTagID.HasValue)
                {
                    var tagResult = await ClientUser.Service.Client.APIClient.GetInstance.AddMemberTagAsync(new ClientUser.Service.ContractModel.AddMemberTagRequest
                    {
                        MallID = info.MallID,
                        Mobile = info.MemberMobile,
                        MemberTagIDList = new List<long> { info.MemberTagID.Value }
                    });

                    if (tagResult.Code == 1)
                    {
                        infoLogs.Add(new Entity.YXCMEGA.AncillaryInfoRecordLog
                        {
                            Operation = $"业务系统 ---> 管理员 {CurrentUser.UserName} 恢复当前用户会员标签；",
                            UpdateTime = DateTime.Now,
                            UpdatorID = CurrentUser.UserId,
                            Updator = CurrentUser.UserName
                        });
                        update = update.Set(x => x.MemberTagState, 1);
                    }
                    else
                    {
                        infoLogs.Add(new Entity.YXCMEGA.AncillaryInfoRecordLog
                        {
                            Operation = $"业务系统 ---> 管理员 {CurrentUser.UserName} 恢复当前用户会员标签 失败：{tagResult.Message}",
                            UpdateTime = DateTime.Now,
                            UpdatorID = CurrentUser.UserId,
                            Updator = CurrentUser.UserName
                        });
                    }

                }
                if (info.CRMTagID.HasValue)
                {
                    var member = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                    {
                        MallID = info.MallID,
                        Method = "CreateMemberMark",
                        Args = new List<string> { info.RefID, info.CRMTagID.Value.ToString(), "Y" }
                    })).ConfigureAwait(false);

                    if (member.Code == 1)
                    {
                        infoLogs.Add(new Entity.YXCMEGA.AncillaryInfoRecordLog
                        {
                            Operation = $"业务系统 ---> 管理员 {CurrentUser.UserName} 恢复当前用户CRM会员卡属性；",
                            UpdateTime = DateTime.Now,
                            UpdatorID = CurrentUser.UserId,
                            Updator = CurrentUser.UserName
                        });
                        update = update.Set(x => x.CRMTagState, 1);
                    }
                    else
                    {
                        infoLogs.Add(new Entity.YXCMEGA.AncillaryInfoRecordLog
                        {
                            Operation = $"业务系统 ---> 管理员 {CurrentUser.UserName} 恢复当前用户CRM会员卡属性 失败：{member.Message}",
                            UpdateTime = DateTime.Now,
                            UpdatorID = CurrentUser.UserId,
                            Updator = CurrentUser.UserName
                        });
                    }

                }

            }
            update = update.Set(x => x.Logs, infoLogs);
            await yxcAncillaryInfoRepository.FindOneAndUpdateAsync(e => e.ID == id, update);
            return new Tuple<bool, string>(true, "操作成功");
        }
        #endregion

        #region  业主会员
        /// <summary>
        /// 业主会员
        /// </summary>
        /// <returns></returns>
        public async Task<List<YXCOwnerMember>> GetYXCOwnerMemberList(long MallID, string Mobile, string FullName, string CompanyName, string TagName, string CRMTagName
            , DateTime? StartTime, DateTime? EndTime)
        {
            return await yxcOwnerMemberRepository.GetOwnerMemberList(MallID, Mobile, FullName, CompanyName, TagName, CRMTagName, StartTime, EndTime);
        }
        /// <summary>
        /// 业主会员列表
        /// </summary>
        /// <returns></returns>
        public async Task<Tuple<List<YXCOwnerMember>, long>> GetYXCOwnerMemberList(long MallID, string Mobile, string FullName, string CompanyName, string TagName, string CRMTagName, int pageIndex, int pageSize
            , DateTime? StartTime, DateTime? EndTime)
        {
            return await yxcOwnerMemberRepository.GetTupleOwnerMember(MallID, Mobile, FullName, CompanyName, TagName, CRMTagName, pageIndex, pageSize
            , StartTime, EndTime);
        }
        /// <summary>
        /// 根据ID查询会员
        /// </summary>
        /// <returns></returns>
        public async Task<YXCOwnerMember> GetOwnerMember(long id)
        {
            return await yxcOwnerMemberRepository.GetAsync(e => e.ID == id && !e.IsDel);
        }
        /// <summary>
        /// 插入导入记录
        /// </summary>
        /// <returns></returns>
        public async Task<long> InsertYXCOwnerImportRecord(long MallID, string Url)
        {
            var record = new YXCOwnerImportRecord()
            {
                MallID = MallID,
                OriginalFileUrl = Url,
            };
            record = DefaultVal<YXCOwnerImportRecord>(record);
            await yxcOwnerImportRecordRepository.InsertAsync(record);

            return record.ID;
        }
        /// <summary>
        /// 更新状态
        /// </summary>
        /// <param name="MallID"></param>
        /// <param name="Url"></param>
        /// <returns></returns>

        public async Task UploadYXCOwnerImportRecord(YXCOwnerImportRecord record)
        {
            await yxcOwnerImportRecordRepository.FindOneAndUpdateAsync(x => x.ID == record.ID,
                Builders<YXCOwnerImportRecord>.Update.Set(x => x.Remarks, record.Remarks)
                .Set(x => x.Status, record.Status).Set(x => x.UpdateTime, DateTime.Now).Set(x => x.ResultFileUrl, record.ResultFileUrl));
        }
        /// <summary>
        /// 导入
        /// </summary>
        /// <returns></returns>
        public async Task<Tuple<bool, DataTable, List<ErrorOwnerModel>, int, int, int>> ImportOwnerMember(long mallId, DataTable dt, long recordId)
        {
            var errData = new List<ErrorOwnerModel>();
            var sumCount = 0;
            var failCount = 0;
            var successCount = 0;
            if (dt != null && dt.Rows != null && dt.Rows.Count > 0)
            {
                dt.Columns.Add("备注", Type.GetType("System.String"));//添加一行备注
                var yxcOwnerMembers = new List<YXCOwnerMember>();
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    sumCount++;
                    string mobile = dt.Rows[i][0].ToString();
                    string fullName = dt.Rows[i][1].ToString();
                    string companyName = dt.Rows[i][2].ToString();
                    string tagIDStr = dt.Rows[i][3].ToString();
                    string tagName = dt.Rows[i][4].ToString();
                    string crmTagID = dt.Rows[i][5].ToString();
                    string crmTagName = dt.Rows[i][6].ToString();
                    long tagID = 0;
                    if (string.IsNullOrEmpty(mobile))
                    {
                        dt.Rows[i]["备注"] = $"手机号必须填写";
                        errData.Add(new ErrorOwnerModel()
                        {
                            LineNum = i + 1,
                            Mobile = mobile,
                            ErrMsg = "手机号必须填写"
                        });
                        failCount++;//累计错误数量
                        continue;
                    }
                    else if (mobile.Length != 11)
                    {
                        dt.Rows[i]["备注"] = $"请输入正确的手机号";
                        errData.Add(new ErrorOwnerModel()
                        {
                            LineNum = i + 1,
                            Mobile = mobile,
                            ErrMsg = "请输入正确的手机号"
                        });
                        failCount++;//累计错误数量
                        continue;
                    }
                    if (string.IsNullOrEmpty(tagIDStr))
                    {

                        dt.Rows[i]["备注"] = $"标签ID必须填写";
                        errData.Add(new ErrorOwnerModel()
                        {
                            LineNum = i + 1,
                            Mobile = mobile,
                            ErrMsg = "标签ID必须填写"
                        });
                        failCount++;//累计错误数量
                        continue;
                    }
                    if (string.IsNullOrEmpty(crmTagID))
                    {
                        dt.Rows[i]["备注"] = $"CRM系统标签ID必须填写";
                        errData.Add(new ErrorOwnerModel()
                        {
                            LineNum = i + 1,
                            Mobile = mobile,
                            ErrMsg = "CRM系统标签ID必须填写"
                        });
                        failCount++;//累计错误数量
                        continue;
                    }
                    try
                    {
                        tagID = long.Parse(tagIDStr);
                    }
                    catch (Exception ex)
                    {
                        dt.Rows[i]["备注"] = $"标签ID不正确：${ex.Message}";
                        errData.Add(new ErrorOwnerModel()
                        {
                            LineNum = i + 1,
                            Mobile = mobile,
                            ErrMsg = $"标签ID不正确：${ex.Message}"
                        });
                        failCount++;//累计错误数量
                        continue;
                    }
                    yxcOwnerMembers.Add(DefaultVal<YXCOwnerMember>(new YXCOwnerMember()
                    {
                        MallID = mallId,
                        Mobile = mobile,
                        FullName = fullName,
                        CompanyName = companyName,
                        TagID = tagID,
                        TagName = tagName,
                        CRMTagID = crmTagID,
                        CRMTagName = crmTagName,
                        Logs = new List<YXCOwnerMemberLog>() {
                          new YXCOwnerMemberLog(){
                            OperateTime=DateTime.Now,
                            Operator=CurrentUser.UserName,
                            OperatorID=CurrentUser.UserId,
                            Operation="导入业主会员数据"
                          }
                        }
                    }));
                    successCount++;
                }
                if (yxcOwnerMembers.Count > 0)
                {
                    await yxcOwnerMemberRepository.InsertBatchAsync(yxcOwnerMembers);
                }
                return new Tuple<bool, DataTable, List<ErrorOwnerModel>, int, int, int>(true, dt, errData, sumCount, failCount, successCount);
            }
            else
            {
                await yxcOwnerImportRecordRepository.FindOneAndUpdateAsync(x => x.ID == recordId, Builders<YXCOwnerImportRecord>.Update.Set(x => x.Remarks, "没有可取的数据").Set(x => x.Status, OwnerImportStatus.Fail).Set(x => x.UpdateTime, DateTime.Now));
            }
            return new Tuple<bool, DataTable, List<ErrorOwnerModel>, int, int, int>(false, dt, errData, sumCount, failCount, successCount);

        }
        /// <summary>
        /// 变更标签状态
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="id"></param>
        /// <param name="type"></param>
        /// <returns></returns>

        public async Task<Tuple<bool, string>> changeTagState(long mallid, long id)
        {
            var ownerMember = await yxcOwnerMemberRepository.GetAsync(e => e.ID == id && !e.IsDel);
            if (ownerMember == null)
            {
                return new Tuple<bool, string>(false, "业主会员不存在");
            }
            if (ownerMember.TagStatus == OwnerMemberTagStatus.Normal && ownerMember.CRMTagStatus == OwnerMemberTagStatus.Normal)
            {
                return new Tuple<bool, string>(false, "没有待恢复的标签");
            }
            if (ownerMember.CRMTagStatus != OwnerMemberTagStatus.Normal)
            {
                if (string.IsNullOrEmpty(ownerMember.RefID))
                {
                    #region 查询会员是否存在
                    var cardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest()
                    {
                        MallID = ownerMember.MallID,
                        Mobile = ownerMember.Mobile
                    });
                    if (cardRes.Code == 1 && cardRes.Data != null)
                    {
                        ownerMember.RefID = cardRes.Data.RefID;
                    }
                    #endregion
                }
                if (!string.IsNullOrEmpty(ownerMember.RefID))
                {
                    var createMemberMarkRes = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                    {
                        MallID = ownerMember.MallID,
                        Method = "CreateMemberMark",
                        Args = new List<string> { ownerMember.RefID, ownerMember.CRMTagID, "Y" }
                    })).ConfigureAwait(false);
                    if (createMemberMarkRes.Code == 1)
                    {
                        await yxcOwnerMemberRepository.FindOneAndUpdateAsync(Builders<Mc.Custom.Entity.YXCMEGA.YXCOwnerMember>.Filter.Where(x => x.ID == ownerMember.ID), Builders<Mc.Custom.Entity.YXCMEGA.YXCOwnerMember>.Update.
                            Set(x => x.UpdateTime, DateTime.Now).Set(x => x.CRMTagStatus, OwnerMemberTagStatus.Normal).Push(x => x.Logs, new Mc.Custom.Entity.YXCMEGA.YXCOwnerMemberLog()
                            {
                                OperateTime = DateTime.Now,
                                Operator = CurrentUser.UserName,
                                OperatorID = CurrentUser.UserId,
                                Operation = "业务系统---》恢复CRM会员标签成功"
                            }).Set(x => x.RefID, ownerMember.RefID));
                    }
                    else
                    {
                        await yxcOwnerMemberRepository.FindOneAndUpdateAsync(Builders<Mc.Custom.Entity.YXCMEGA.YXCOwnerMember>.Filter.Where(x => x.ID == ownerMember.ID), Builders<Mc.Custom.Entity.YXCMEGA.YXCOwnerMember>.Update.Set(x => x.UpdateTime, DateTime.Now)
                            .Set(x => x.CRMTagStatus, OwnerMemberTagStatus.Fail).Push(x => x.Logs, new Mc.Custom.Entity.YXCMEGA.YXCOwnerMemberLog()
                            {
                                OperateTime = DateTime.Now,
                                Operator = CurrentUser.UserName,
                                OperatorID = CurrentUser.UserId,
                                Operation = $"业务系统---》恢复CRM会员标签失败：{createMemberMarkRes.Message}"
                            }).Set(x => x.RefID, ownerMember.RefID));
                    }
                }
                else
                {
                    await yxcOwnerMemberRepository.FindOneAndUpdateAsync(Builders<Mc.Custom.Entity.YXCMEGA.YXCOwnerMember>.Filter.Where(x => x.ID == ownerMember.ID), Builders<Mc.Custom.Entity.YXCMEGA.YXCOwnerMember>.Update.Set(x => x.UpdateTime, DateTime.Now)
                               .Set(x => x.CRMTagStatus, OwnerMemberTagStatus.Fail).Push(x => x.Logs, new Mc.Custom.Entity.YXCMEGA.YXCOwnerMemberLog()
                               {
                                   OperateTime = DateTime.Now,
                                   Operator = CurrentUser.UserName,
                                   OperatorID = CurrentUser.UserId,
                                   Operation = $"业务系统---》添加CRM会员标签失败：未查询到用户的外部编号"
                               }).Set(x => x.RefID, ownerMember.RefID));

                }
            }
            if (ownerMember.TagStatus != OwnerMemberTagStatus.Normal)
            {
                var tagResult = await ClientUser.Service.Client.APIClient.GetInstance.AddMemberTagAsync(new ClientUser.Service.ContractModel.DeleteMemberTagRequest
                {
                    MallID = ownerMember.MallID,
                    Mobile = ownerMember.Mobile,
                    MemberTagIDList = new List<long> { ownerMember.TagID }
                });

                if (tagResult.Code == 1)
                {
                    await yxcOwnerMemberRepository.FindOneAndUpdateAsync(Builders<Mc.Custom.Entity.YXCMEGA.YXCOwnerMember>.Filter.Where(x => x.ID == ownerMember.ID), Builders<Mc.Custom.Entity.YXCMEGA.YXCOwnerMember>.Update.Set(x => x.UpdateTime, DateTime.Now)
                       .Set(x => x.TagStatus, OwnerMemberTagStatus.Normal).Push(x => x.Logs, new Mc.Custom.Entity.YXCMEGA.YXCOwnerMemberLog()
                       {
                           OperateTime = DateTime.Now,
                           Operator = CurrentUser.UserName,
                           OperatorID = CurrentUser.UserId,
                           Operation = "业务系统---》恢复会员标签成功"
                       }));
                }
                else
                {
                    await yxcOwnerMemberRepository.FindOneAndUpdateAsync(Builders<Mc.Custom.Entity.YXCMEGA.YXCOwnerMember>.Filter.Where(x => x.ID == ownerMember.ID), Builders<Mc.Custom.Entity.YXCMEGA.YXCOwnerMember>.Update.Set(x => x.UpdateTime, DateTime.Now)
                        .Set(x => x.TagStatus, OwnerMemberTagStatus.Fail).Push(x => x.Logs, new Mc.Custom.Entity.YXCMEGA.YXCOwnerMemberLog()
                        {
                            OperateTime = DateTime.Now,
                            Operator = CurrentUser.UserName,
                            OperatorID = CurrentUser.UserId,
                            Operation = $"业务系统---》恢复会员标签失败:{tagResult.Message}"
                        }));
                }
            }
            return new Tuple<bool, string>(true, "恢复标签成功");
        }
        /// <summary>
        /// 删除标签
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<Tuple<bool, string>> deleteTagState(long mallid, long id)
        {
            var ownerMember = await yxcOwnerMemberRepository.GetAsync(e => e.ID == id && !e.IsDel);
            if (ownerMember == null)
            {
                return new Tuple<bool, string>(false, "业主会员不存在");
            }
            if (ownerMember.TagStatus != OwnerMemberTagStatus.Normal || ownerMember.CRMTagStatus != OwnerMemberTagStatus.Normal)
            {
                return new Tuple<bool, string>(false, "没有待删除的标签");
            }
            var member = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = ownerMember.MallID,
                Method = "CreateMemberMark",
                Args = new List<string> { ownerMember.RefID, ownerMember.CRMTagID, "N" }
            })).ConfigureAwait(false);
            if (member.Code == 1)
            {
                await yxcOwnerMemberRepository.FindOneAndUpdateAsync(Builders<Mc.Custom.Entity.YXCMEGA.YXCOwnerMember>.Filter.Where(x => x.ID == ownerMember.ID), Builders<Mc.Custom.Entity.YXCMEGA.YXCOwnerMember>.Update.
                       Set(x => x.UpdateTime, DateTime.Now).Set(x => x.CRMTagStatus, OwnerMemberTagStatus.Delete).Push(x => x.Logs, new Mc.Custom.Entity.YXCMEGA.YXCOwnerMemberLog()
                       {
                           OperateTime = DateTime.Now,
                           Operator = CurrentUser.UserName,
                           OperatorID = CurrentUser.UserId,
                           Operation = "业务系统---》删除CRM会员标签成功"
                       }));
            }
            else
            {
                await yxcOwnerMemberRepository.FindOneAndUpdateAsync(Builders<Mc.Custom.Entity.YXCMEGA.YXCOwnerMember>.Filter.Where(x => x.ID == ownerMember.ID), Builders<Mc.Custom.Entity.YXCMEGA.YXCOwnerMember>.Update.
                      Set(x => x.UpdateTime, DateTime.Now).Push(x => x.Logs, new Mc.Custom.Entity.YXCMEGA.YXCOwnerMemberLog()
                      {
                          OperateTime = DateTime.Now,
                          Operator = CurrentUser.UserName,
                          OperatorID = CurrentUser.UserId,
                          Operation = "业务系统---》删除CRM会员标签失败"
                      }));
            }
            var tagResult = await ClientUser.Service.Client.APIClient.GetInstance.DeleteMemberTagAsync(new ClientUser.Service.ContractModel.DeleteMemberTagRequest
            {
                MallID = ownerMember.MallID,
                Mobile = ownerMember.Mobile,
                MemberTagIDList = new List<long> { ownerMember.TagID }
            });
            if (tagResult.Code == 1)
            {
                await yxcOwnerMemberRepository.FindOneAndUpdateAsync(Builders<Mc.Custom.Entity.YXCMEGA.YXCOwnerMember>.Filter.Where(x => x.ID == ownerMember.ID), Builders<Mc.Custom.Entity.YXCMEGA.YXCOwnerMember>.Update.
                     Set(x => x.UpdateTime, DateTime.Now).Set(x => x.TagStatus, OwnerMemberTagStatus.Delete).Push(x => x.Logs, new Mc.Custom.Entity.YXCMEGA.YXCOwnerMemberLog()
                     {
                         OperateTime = DateTime.Now,
                         Operator = CurrentUser.UserName,
                         OperatorID = CurrentUser.UserId,
                         Operation = "业务系统---》删除会员标签成功"
                     }));
            }
            else
            {
                await yxcOwnerMemberRepository.FindOneAndUpdateAsync(Builders<Mc.Custom.Entity.YXCMEGA.YXCOwnerMember>.Filter.Where(x => x.ID == ownerMember.ID), Builders<Mc.Custom.Entity.YXCMEGA.YXCOwnerMember>.Update.
                    Set(x => x.UpdateTime, DateTime.Now).Push(x => x.Logs, new Mc.Custom.Entity.YXCMEGA.YXCOwnerMemberLog()
                    {
                        OperateTime = DateTime.Now,
                        Operator = CurrentUser.UserName,
                        OperatorID = CurrentUser.UserId,
                        Operation = "业务系统---》删除会员标签失败"
                    }));
            }
            return new Tuple<bool, string>(true, "删除标签成功");
        }
        /// <summary>
        /// 重新创建会员
        /// </summary>
        /// <returns></returns>
        public async Task<Tuple<bool, string>> createOwnerMember(long mallid, long id)
        {
            var ownerMember = await yxcOwnerMemberRepository.FindOneAndUpdateAsync(Builders<Mc.Custom.Entity.YXCMEGA.YXCOwnerMember>.Filter.Where(x => !x.IsDel && x.MemberCreateStatus == OwnerMemberCreateStatus.Fail && x.ID == id), Builders<Mc.Custom.Entity.YXCMEGA.YXCOwnerMember>.Update.Set(x => x.UpdateTime, DateTime.Now).Set(x => x.MemberCreateStatus, OwnerMemberCreateStatus.Creating).Pull(x => x.Logs, new Mc.Custom.Entity.YXCMEGA.YXCOwnerMemberLog()
            {
                OperateTime = DateTime.Now,
                Operator = "",
                Operation = "业务系统---》重新开始创建会员"
            }), false, Builders<Mc.Custom.Entity.YXCMEGA.YXCOwnerMember>.Sort.Ascending(x => x.ID));
            if (ownerMember != null) //有数据
            {
                if (ownerMember.MallID <= 0)
                {
                    //写入日志
                    ownerMember = await yxcOwnerMemberRepository.FindOneAndUpdateAsync(Builders<Mc.Custom.Entity.YXCMEGA.YXCOwnerMember>.Filter.Where(x => x.ID == ownerMember.ID),
                        Builders<Mc.Custom.Entity.YXCMEGA.YXCOwnerMember>.Update.Set(x => x.UpdateTime, DateTime.Now).Set(x => x.MemberCreateStatus, OwnerMemberCreateStatus.Fail).Push(x => x.Logs, new Mc.Custom.Entity.YXCMEGA.YXCOwnerMemberLog()
                        {
                            OperateTime = DateTime.Now,
                            Operator = "",
                            Operation = "业务系统---》原数据异常"
                        }));
                }

                #region 查询会员是否存在
                var cardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest()
                {
                    MallID = ownerMember.MallID,
                    Mobile = ownerMember.Mobile
                });
                if (cardRes.Code == 1 && cardRes.Data != null)
                {
                    //更新会员状态
                    ownerMember = await yxcOwnerMemberRepository.FindOneAndUpdateAsync(Builders<Mc.Custom.Entity.YXCMEGA.YXCOwnerMember>.Filter.Where(x => x.ID == ownerMember.ID), Builders<Mc.Custom.Entity.YXCMEGA.YXCOwnerMember>.Update.Set(x => x.UpdateTime, DateTime.Now).Set(x => x.MemberCreateStatus, OwnerMemberCreateStatus.Success).Set(x => x.UID, cardRes.Data.UID).Push(x => x.Logs, new Mc.Custom.Entity.YXCMEGA.YXCOwnerMemberLog()
                    {
                        OperateTime = DateTime.Now,
                        Operator = "",
                        Operation = "业务系统---》会员已存在"
                    }));
                }
                else
                {
                    #region 插入会员
                    var createMemberRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.PostMallCardAsync(new ClientUser.Service.ContractModel.MallCardPostRequestV2()
                    {
                        MallCardPostCModel = new ClientUser.Service.ContractModel.MallCardPostCModel()
                        {
                            DataSource = DataSource.ManagementBackstage,
                            BusinessSourceID = 20005,
                            BusinessSourceData = "漕河泾印象城业主会员",
                            MallID = ownerMember.MallID,
                            Mobile = ownerMember.Mobile,
                        }
                    });
                    if (createMemberRes.Code == 1 && createMemberRes.Data != null)
                    {
                        //写入日志
                        ownerMember = await yxcOwnerMemberRepository.FindOneAndUpdateAsync(Builders<Mc.Custom.Entity.YXCMEGA.YXCOwnerMember>.Filter.Where(x => x.ID == ownerMember.ID), Builders<Mc.Custom.Entity.YXCMEGA.YXCOwnerMember>.Update.Set(x => x.UpdateTime, DateTime.Now).Set(x => x.UID, createMemberRes.Data.UID).Push(x => x.Logs, new Mc.Custom.Entity.YXCMEGA.YXCOwnerMemberLog()
                        {
                            OperateTime = DateTime.Now,
                            Operator = "",
                            Operation = "业务系统---》重新提交创建会员任务成功"
                        }));
                    }
                    else
                    {
                        //写入日志
                        ownerMember = await yxcOwnerMemberRepository.FindOneAndUpdateAsync(Builders<Mc.Custom.Entity.YXCMEGA.YXCOwnerMember>.Filter.Where(x => x.ID == ownerMember.ID),
                            Builders<Mc.Custom.Entity.YXCMEGA.YXCOwnerMember>.Update.Set(x => x.UpdateTime, DateTime.Now).Set(x => x.MemberCreateStatus, OwnerMemberCreateStatus.Fail).Push(x => x.Logs, new Mc.Custom.Entity.YXCMEGA.YXCOwnerMemberLog()
                            {
                                OperateTime = DateTime.Now,
                                Operator = "",
                                Operation = "业务系统---》重新提交创建会员任务成功"
                            }));
                    }
                    #endregion
                }
                #endregion
            }
            else
            {
                return new Tuple<bool, string>(false, "没有可操作的会员");
            }
            return new Tuple<bool, string>(true, "没有可操作的会员");
        }
        #endregion

        #region 漕河泾 黑卡
        private static YXCBlackCardConfigRepository yxcBlackCardConfigRepository
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<YXCBlackCardConfigRepository>(); }
        }
        public async Task<Tuple<List<YXCBlackCardConfig>, long>> GetBlackCardConfigList(long MallID,int PageIndex, int PageSize, string Name, int? Status, DateTime? StartTime, DateTime? EndTime)
        {
            return await yxcBlackCardConfigRepository.GetConfigList(MallID, PageIndex, PageSize, Name, StartTime, EndTime, Status);
        }


        public static async Task<YXCBlackCardConfig> GetBlackCardConfig(long mallID, long id)
        {
            return await yxcBlackCardConfigRepository.GetAsync(o => o.MallID == mallID && o.IsDel == false && o.ID == id);
        }

        /// <summary>
        /// 更新
        /// </summary>
        /// <returns></returns>
        public static async Task UpdateBlackCardConfig(YXCBlackCardConfig setting)
        {
            if (setting.ID > 0)
            {
                await yxcBlackCardConfigRepository.UpdateConfigAsync(setting.ID, setting);
            }
            else
            {
                await yxcBlackCardConfigRepository.InsertAsync(setting);
            }

        }


        private static YXCBlackCardRecordRepository yxcBlackCardRecordRepository
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<YXCBlackCardRecordRepository>(); }
        }


        public static async Task SaveBlackCardRecordListAsync(IEnumerable<YXCBlackCardRecord> entitys)
        {
            await yxcBlackCardRecordRepository.InsertBatchAsync(entitys);
        }
        public static async Task<List<YXCBlackCardRecord>> GetBlackCardRecordListAsync(long mallId, long? configId, bool? isUse)
        {
            return await yxcBlackCardRecordRepository.GetListAsync(mallId, configId, isUse);
        }
        public async Task<Tuple<List<YXCBlackCardRecord>, long>> GetBlackCardRecordList(long MallID, long? ConfigID, int? isUse, int PageIndex, int PageSize, string Mobile, DateTime? StartTime, DateTime? EndTime)
        {
            return await yxcBlackCardRecordRepository.GetRecordList(MallID, ConfigID, isUse, PageIndex, PageSize, Mobile, StartTime, EndTime);
        }

        #endregion
    }
    #region 业主认证
    /// <summary>
    /// 业主认证失败
    /// </summary>
    public class ErrorOwnerModel
    {
        /// <summary>
        /// 行号
        /// </summary>
        [SubDisplayName("行号", 1)]
        public int LineNum { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        [SubDisplayName("手机号", 2)]
        public string Mobile { get; set; }
        /// <summary>
        /// 错误
        /// </summary>
        [SubDisplayName("错误信息", 3)]
        public string ErrMsg { get; set; }


    }
    #endregion
}
