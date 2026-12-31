using EmitMapper;
using Mc.ClientUser.Service.ContractModel;
using Mc.Custom.ClientApp.Repository.YXCMEGA;
using Mc.Custom.ClientApp.Service.ContractModel.MallCard;
using Mc.Custom.ClientApp.Service.ContractModel.NXYXC;
using Mc.Custom.Entity.Discount;
using Mc.Custom.Enum.YXC;
using Mc.Mall.Enum;
using Mc.MallCardHelper;
using MongoDB.Driver;
using MongoDB.Repository;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service
{
    /// <summary>
    /// 印象城
    /// </summary>
    public class YXCService
    {

        const string ExMallConfig_YXC_MemberTagIcon = "YXC_MemberTag_Icon"; //定制标签 ID及ICON

        public static AncillaryInfoSettingRepo infoSettingRepo => RepositoryContainer.Resolve<AncillaryInfoSettingRepo>();

        private static YXCAncillaryInfoRepo InfoRepo => RepositoryContainer.Resolve<YXCAncillaryInfoRepo>();

        private YXCOwnerMemberRepository yxcOwnerMemberRepository => RepositoryContainer.Resolve<YXCOwnerMemberRepository>();

        public static BlackCardActivityConfigRepo blackCardConfigRepo => RepositoryContainer.Resolve<BlackCardActivityConfigRepo>();

        public static BlackCardActivityRecordRepo blackCardRecordRepo => RepositoryContainer.Resolve<BlackCardActivityRecordRepo>();


        #region 漕河泾印象城 根据用户ID 获取 会员标签对应ICON
        /// <summary>
        /// 漕河泾印象城 根据用户ID 获取 会员标签对应ICON
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<Service.ContractModel.ResponseModel<string>> GetMemberTagIconByUserID(ContractModel.BaseMallIdUIDRequest request)
        {
            var tagConfig = await Custom.Client.APIClient.GetInstance.GetMallExtentionConfigAsync(new Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest
            {
                MallID = request.Mallid,
                ConfigKey = ExMallConfig_YXC_MemberTagIcon
            });
            if (tagConfig.Code != 1 || tagConfig.Data == null || string.IsNullOrEmpty(tagConfig.Data.ConfigKey))
            {
                return new Service.ContractModel.ResponseModel<string>
                {
                    Code = 0,
                    Message = tagConfig.Message
                };
            }

            var cardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMemberTagByUserIDAsync(new ClientUser.Service.ContractModel.GetMemberTagByUserIDRequest
            {
                MallID = request.Mallid,
                UserID = request.UID
            });
            if (cardRes.Code != 1)
            {
                return new Service.ContractModel.ResponseModel<string>
                {
                    Code = cardRes.Code,
                    Message = cardRes.Message
                };
            }

            if (cardRes.Data == null || cardRes.Data.MemberTagList == null || cardRes.Data.MemberTagList.Count <= 0)
            {
                return new Service.ContractModel.ResponseModel<string>
                {
                    Code = 0,
                    Message = "该用户没有相应标签"
                };
            }

            var configObj = Newtonsoft.Json.JsonConvert.DeserializeObject<List<ContractModel.BFC.BFCUserTagModel>>(tagConfig.Data.ConfigValue);

            if (configObj != null && configObj.Count > 0)
            {
                List<long> tagIDs = cardRes.Data.MemberTagList.Select(o => o.ID).ToList();
                List<ContractModel.BFC.BFCUserTagModel> tagModels = configObj.Where(x => tagIDs.Contains(x.TagID)).ToList();
                if (tagModels != null && tagModels.Count > 0)
                {
                    var tagModel = tagModels[0];
                    return new Service.ContractModel.ResponseModel<string>
                    {
                        Code = 1,
                        Data = tagModel.Icon
                    };
                }

            }

            return new Service.ContractModel.ResponseModel<string>
            {
                Code = 0,
                Message = "该用户没有相应标签"
            };
        }
        #endregion

        #region 漕河泾 印象城 获取信息收集配置
        public async Task<AncillaryInfoSettingResponse> GetAncillaryInfoSetting(GetAncillaryInfoSettingRequest request)
        {
            var res = new AncillaryInfoSettingResponse();

            var dbResult = await infoSettingRepo.GetAncillaryInfoSetting(request.MallID);
            if (dbResult == null)
            {
                res.Code = 0;
                res.Message = "未查到相关配置信息";
                return res;
            }
            var data = Mc.Util.ModelConverter.ConvertObject<Entity.YXCMEGA.YXCAncillaryInfoSetting, AncillaryInfoSettingModel>(dbResult);

            var infoItem = await InfoRepo.GetAsync(x => x.MallID == request.MallID && x.UID == request.UID);

            foreach (var settingItem in data.InfoFieldsSetting)
            {
                switch (settingItem.Type)
                {
                    case Enum.YXC.InfoFieldsType.Text:
                    case Enum.YXC.InfoFieldsType.Datepicker:
                    case Enum.YXC.InfoFieldsType.Number:
                        if (infoItem != null)
                        {
                            settingItem.Value = GetModelValue(settingItem.Name, infoItem);
                        }
                        break;
                    case Enum.YXC.InfoFieldsType.Dropdownbox:
                        var options = GetOptions(settingItem.Options);
                        settingItem.OptionModels = options;
                        if (infoItem != null)
                        {
                            var value = GetModelValue(settingItem.Name, infoItem);
                            foreach (var select in options)
                            {
                                if (value == select.ID)
                                {
                                    settingItem.Value = select.Name;
                                }
                            }
                        }
                        break;
                    default:
                        break;
                }
            }

            res.Code = 1;
            res.Data = data;
            return res;
        }
        /// <summary>
        /// 提交信息
        /// </summary>
        /// <typeparam name="RequestModel"></typeparam>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ContractModel.ResponseModel<long>> SubmitAncillaryInfo(SubmitInfoRequest request)
        {
            var settting = await infoSettingRepo.GetAsync(x => x.MallID == request.MallID);
            if (settting == null)
            {
                return new ContractModel.ResponseModel<long>
                {
                    Code = 0,
                    Message = "配置不存在"
                };
            }
            var info = await InfoRepo.GetAsync(x => x.MallID == request.MallID && x.UID == request.UID);
            if (info != null)
            {
                var infoLogs = new List<Entity.YXCMEGA.AncillaryInfoRecordLog>{
                    new Entity.YXCMEGA.AncillaryInfoRecordLog
                    {
                        Operation = $"业务系统 ---> 用户更新信息；",
                        UpdateTime = DateTime.Now,
                        UpdatorID = request.UID
                    }
                };

                if (info.Logs != null)
                {
                    infoLogs = info.Logs;
                    infoLogs.Add(new Entity.YXCMEGA.AncillaryInfoRecordLog
                    {
                        Operation = $"业务系统 ---> 用户更新信息；",
                        UpdateTime = DateTime.Now,
                        UpdatorID = request.UID
                    });
                }

                //编辑 更新
                var update = Builders<Entity.YXCMEGA.YXCAncillaryInfo>.Update.Set(x => x.UpdateTime, DateTime.Now).Set(x => x.Logs, infoLogs);
                foreach (var item in settting.InfoFieldsSetting)
                {
                    update = update.Set(item.Name, GetModelValue(item.Name, request));
                }
                await InfoRepo.FindOneAndUpdateAsync(x => x.ID == info.ID, update);
                return new ContractModel.ResponseModel<long>() { Data = info.ID };

            }
            var userResponse = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest()
            {
                MallID = request.MallID,
                UserID = request.UID
            });
            if (userResponse.Code != 1)
            {
                return new ContractModel.ResponseModel<long>
                {
                    Code = userResponse.Code,
                    Message = userResponse.Message
                };
            }

            // 新增
            var infoData = new Entity.YXCMEGA.YXCAncillaryInfo()
            {
                UID = request.UID,
                CardNo = userResponse.Data.CardNo,
                RefID = userResponse.Data.RefID,
                MemberMobile = userResponse.Data.Mobile,
                MallID = request.MallID,
                Title = settting.Title,
                IsAddTag = settting.IsAddTag,
                MemberTagName = settting.MemberTagName,
                IsDel = false,
                CreateTime = DateTime.Now,
                UpdateTime = DateTime.Now,
            };
            foreach (var item in settting.InfoFieldsSetting)
            {
                SetModelValue(item.Name, GetModelValue(item.Name, request), infoData);
            }

            var logs = new List<Entity.YXCMEGA.AncillaryInfoRecordLog>{
                 new Entity.YXCMEGA.AncillaryInfoRecordLog
                 {
                     Operation = $"业务系统 ---> 用户完善信息收集；",
                     UpdateTime = DateTime.Now,
                     UpdatorID = request.UID
                }
            };
            #region 打标签
            if (settting.IsAddTag)
            {
                if (settting.MemberTagID.HasValue)
                {
                    infoData.MemberTagID = settting.MemberTagID.Value;
                    var tagResult = await ClientUser.Service.Client.APIClient.GetInstance.AddMemberTagAsync(new AddMemberTagRequest
                    {
                        MallID = request.MallID,
                        Mobile = userResponse.Data.Mobile,
                        MemberTagIDList = new List<long> { settting.MemberTagID.Value }
                    });
                    if (tagResult.Code == 1)
                    {
                        infoData.MemberTagState = 1;
                        logs.Add(new Entity.YXCMEGA.AncillaryInfoRecordLog
                        {
                            Operation = $"业务系统 ---> 用户打会员标签 成功；",
                            UpdateTime = DateTime.Now,
                            UpdatorID = request.UID
                        });
                    }
                    else
                    {
                        logs.Add(new Entity.YXCMEGA.AncillaryInfoRecordLog
                        {
                            Operation = $"业务系统 ---> 用户打会员标签 失败：{tagResult.Message}",
                            UpdateTime = DateTime.Now,
                            UpdatorID = request.UID
                        });
                    }
                }
                if (settting.CRMTagID.HasValue)
                {
                    infoData.CRMTagID = settting.CRMTagID.Value;
                    var member = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                    {
                        MallID = request.MallID,
                        Method = "CreateMemberMark",
                        Args = new List<string> { userResponse.Data.RefID, settting.CRMTagID.Value.ToString(), "Y" }
                    })).ConfigureAwait(false);

                    if (member.Code == 1)
                    {
                        infoData.CRMTagState = 1;
                        logs.Add(new Entity.YXCMEGA.AncillaryInfoRecordLog
                        {
                            Operation = $"业务系统 ---> 用户增加线下会员卡属性 成功；",
                            UpdateTime = DateTime.Now,
                            UpdatorID = request.UID
                        });
                    }
                    else
                    {
                        logs.Add(new Entity.YXCMEGA.AncillaryInfoRecordLog
                        {
                            Operation = $"业务系统 ---> 用户增加线下会员卡属性 失败：{member.Message}",
                            UpdateTime = DateTime.Now,
                            UpdatorID = request.UID
                        });
                    }
                }
            }
            infoData.Logs = logs;
            await InfoRepo.InsertAsync(infoData);

            #endregion
            return new ContractModel.ResponseModel<long>() { Data = infoData.ID };
        }
        /// <summary>
        /// 添加值
        /// </summary>
        /// <param name="FieldName"></param>
        /// <param name="obj"></param>
        /// <param name="RsultModel"></param>
        /// <returns></returns>
        private static void SetModelValue(string FieldName, string FieldValue, object obj)
        {
            try
            {
                Type Ts = obj.GetType();
                Ts.GetProperty(FieldName).SetValue(obj, FieldValue, null);
            }
            catch
            {


            }
        }
        /// <summary>
        /// 获取值
        /// </summary>
        /// <param name="FieldName"></param>
        /// <param name="obj"></param>
        /// <returns></returns>
        private static string GetModelValue(string FieldName, object obj)
        {
            try
            {
                if (obj == null)
                {
                    return "";
                }
                Type Ts = obj.GetType();
                object o = Ts.GetProperty(FieldName).GetValue(obj, null);
                string Value = Convert.ToString(o);
                if (string.IsNullOrEmpty(Value)) return null;
                return Value;
            }
            catch
            {
                return "";
            }
        }
        /// <summary>
        /// 获取选项
        /// </summary>
        /// <param name="optionStr"></param>
        /// <returns></returns>
        private static List<OptionsModel> GetOptions(string optionStr)
        {
            var result = new List<OptionsModel>();
            try
            {
                if (string.IsNullOrEmpty(optionStr))
                {
                    return result;
                }
                else
                {
                    var options = optionStr.Split(',');
                    for (int i = 0; i < options.Count(); i++)
                    {
                        var itemStr = options[i];
                        if (string.IsNullOrEmpty(itemStr))
                        {
                            continue;
                        }
                        var items = itemStr.Split(':');
                        if (items.Length == 1)
                        {
                            result.Add(new OptionsModel()
                            {
                                ID = i.ToString(),
                                Name = items[0]
                            });
                        }
                        else if (items.Length > 1)
                        {
                            result.Add(new OptionsModel()
                            {
                                ID = items[0],
                                Name = items[1]
                            });
                        }
                    }
                    return result;
                }
            }
            catch
            {

                return result;
            }
        }
        #endregion

        #region  漕河泾印象城 业主会员
        /// <summary>
        /// 创建业主会员Job
        /// </summary>
        public async Task<ContractModel.ResponseModel> CreateOwnerMemberJob(ContractModel.BaseRequest request)
        {
            var firstOwnerMember = await yxcOwnerMemberRepository.FindOneAndUpdateAsync(Builders<Mc.Custom.Entity.YXCMEGA.YXCOwnerMember>.Filter.Where(x => !x.IsDel && x.MemberCreateStatus == OwnerMemberCreateStatus.Pending), Builders<Mc.Custom.Entity.YXCMEGA.YXCOwnerMember>.Update.Set(x => x.UpdateTime, DateTime.Now).Set(x => x.MemberCreateStatus, OwnerMemberCreateStatus.Creating).Push(x => x.Logs, new Mc.Custom.Entity.YXCMEGA.YXCOwnerMemberLog()
            {
                OperateTime = DateTime.Now,
                Operator = "",
                Operation = "业务系统---》开始创建会员"
            }), false, Builders<Mc.Custom.Entity.YXCMEGA.YXCOwnerMember>.Sort.Ascending(x => x.ID));
            if (firstOwnerMember != null) //有数据
            {
                if (firstOwnerMember.MallID <= 0)
                {
                    //写入日志
                    firstOwnerMember = await yxcOwnerMemberRepository.FindOneAndUpdateAsync(Builders<Mc.Custom.Entity.YXCMEGA.YXCOwnerMember>.Filter.Where(x => x.ID == firstOwnerMember.ID),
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
                    MallID = firstOwnerMember.MallID,
                    Mobile = firstOwnerMember.Mobile
                });
                if (cardRes.Code == 1 && cardRes.Data != null)
                {
                    //更新会员状态
                    firstOwnerMember = await yxcOwnerMemberRepository.FindOneAndUpdateAsync(Builders<Mc.Custom.Entity.YXCMEGA.YXCOwnerMember>.Filter.Where(x => x.ID == firstOwnerMember.ID), Builders<Mc.Custom.Entity.YXCMEGA.YXCOwnerMember>.Update.Set(x => x.UpdateTime, DateTime.Now).Set(x => x.MemberCreateStatus, OwnerMemberCreateStatus.Success).Set(x => x.UID, cardRes.Data.UID).Push(x => x.Logs, new Mc.Custom.Entity.YXCMEGA.YXCOwnerMemberLog()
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
                            MallID = firstOwnerMember.MallID,
                            Mobile = firstOwnerMember.Mobile,
                        }
                    });
                    if (createMemberRes.Code == 1 && createMemberRes.Data != null)
                    {
                        //写入日志
                        firstOwnerMember = await yxcOwnerMemberRepository.FindOneAndUpdateAsync(Builders<Mc.Custom.Entity.YXCMEGA.YXCOwnerMember>.Filter.Where(x => x.ID == firstOwnerMember.ID), Builders<Mc.Custom.Entity.YXCMEGA.YXCOwnerMember>.Update.Set(x => x.UpdateTime, DateTime.Now).Set(x => x.UID, createMemberRes.Data.UID).Push(x => x.Logs, new Mc.Custom.Entity.YXCMEGA.YXCOwnerMemberLog()
                        {
                            OperateTime = DateTime.Now,
                            Operator = "",
                            Operation = "业务系统---》提交创建会员任务成功"
                        }));
                    }
                    else
                    {
                        //写入日志
                        firstOwnerMember = await yxcOwnerMemberRepository.FindOneAndUpdateAsync(Builders<Mc.Custom.Entity.YXCMEGA.YXCOwnerMember>.Filter.Where(x => x.ID == firstOwnerMember.ID),
                            Builders<Mc.Custom.Entity.YXCMEGA.YXCOwnerMember>.Update.Set(x => x.UpdateTime, DateTime.Now).Set(x => x.MemberCreateStatus, OwnerMemberCreateStatus.Fail).Push(x => x.Logs, new Mc.Custom.Entity.YXCMEGA.YXCOwnerMemberLog()
                            {
                                OperateTime = DateTime.Now,
                                Operator = "",
                                Operation = "业务系统---》提交创建会员任务成功"
                            }));
                    }
                    #endregion
                }
                #endregion
            }
            return new ContractModel.ResponseModel() { };

        }
        /// <summary>
        ///打mp标签
        ///打CRM会员标签
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ContractModel.ResponseModel> AddOwnerTagJob(ContractModel.BaseRequest request)
        {
            var ownerMember = await yxcOwnerMemberRepository.GetAsync(Builders<Mc.Custom.Entity.YXCMEGA.YXCOwnerMember>.Filter.Where(x => !x.IsDel && x.MemberCreateStatus == OwnerMemberCreateStatus.Success&&x.TagStatus== OwnerMemberTagStatus.None),null,Builders<Mc.Custom.Entity.YXCMEGA.YXCOwnerMember>.Sort.Ascending(x => x.ID));
            if (ownerMember != null)
            {
                if (string.IsNullOrEmpty(ownerMember.RefID)) {
                    #region 查询会员是否存在
                    var cardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest()
                    {
                        MallID = ownerMember.MallID,
                        Mobile = ownerMember.Mobile
                    });
                    if (cardRes.Code==1&& cardRes.Data!=null) {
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
                                Operator = "",
                                Operation = "业务系统---》添加CRM会员标签成功"
                            }).Set(x => x.RefID, ownerMember.RefID));
                    }
                    else
                    {
                        await yxcOwnerMemberRepository.FindOneAndUpdateAsync(Builders<Mc.Custom.Entity.YXCMEGA.YXCOwnerMember>.Filter.Where(x => x.ID == ownerMember.ID), Builders<Mc.Custom.Entity.YXCMEGA.YXCOwnerMember>.Update.Set(x => x.UpdateTime, DateTime.Now)
                            .Set(x => x.CRMTagStatus, OwnerMemberTagStatus.Fail).Push(x => x.Logs, new Mc.Custom.Entity.YXCMEGA.YXCOwnerMemberLog()
                            {
                                OperateTime = DateTime.Now,
                                Operator = "",
                                Operation = $"业务系统---》添加CRM会员标签失败：{createMemberMarkRes.Message}"
                            }).Set(x => x.RefID, ownerMember.RefID));
                    }
                }
                else {
                    await yxcOwnerMemberRepository.FindOneAndUpdateAsync(Builders<Mc.Custom.Entity.YXCMEGA.YXCOwnerMember>.Filter.Where(x => x.ID == ownerMember.ID), Builders<Mc.Custom.Entity.YXCMEGA.YXCOwnerMember>.Update.Set(x => x.UpdateTime, DateTime.Now)
                               .Set(x => x.CRMTagStatus, OwnerMemberTagStatus.Fail).Push(x => x.Logs, new Mc.Custom.Entity.YXCMEGA.YXCOwnerMemberLog()
                               {
                                   OperateTime = DateTime.Now,
                                   Operator = "",
                                   Operation = $"业务系统---》添加CRM会员标签失败：未查询到用户的外部编号"
                               }).Set(x => x.RefID, ownerMember.RefID));

                }
              
                var tagResult = await ClientUser.Service.Client.APIClient.GetInstance.AddMemberTagAsync(new ClientUser.Service.ContractModel.DeleteMemberTagRequest
                {
                    MallID = ownerMember.MallID,
                    Mobile = ownerMember.Mobile,
                    MemberTagIDList = new List<long> { ownerMember.TagID }
                });

                if (tagResult.Code == 1)
                {
                    await yxcOwnerMemberRepository.FindOneAndUpdateAsync(Builders<Mc.Custom.Entity.YXCMEGA.YXCOwnerMember>.Filter.Where(x => x.ID == ownerMember.ID), Builders<Mc.Custom.Entity.YXCMEGA.YXCOwnerMember>.Update.Set(x => x.UpdateTime, DateTime.Now)
                       .Set(x=>x.TagStatus, OwnerMemberTagStatus.Normal).Push(x => x.Logs, new Mc.Custom.Entity.YXCMEGA.YXCOwnerMemberLog()
                    {
                        OperateTime = DateTime.Now,
                        Operator = "",
                           Operation = "业务系统---》添加会员标签成功"
                    }));
                }
                else
                {
                    await yxcOwnerMemberRepository.FindOneAndUpdateAsync(Builders<Mc.Custom.Entity.YXCMEGA.YXCOwnerMember>.Filter.Where(x => x.ID == ownerMember.ID), Builders<Mc.Custom.Entity.YXCMEGA.YXCOwnerMember>.Update.Set(x => x.UpdateTime, DateTime.Now)
                        .Set(x => x.TagStatus, OwnerMemberTagStatus.Fail).Push(x => x.Logs, new Mc.Custom.Entity.YXCMEGA.YXCOwnerMemberLog()
                    {
                        OperateTime = DateTime.Now,
                        Operator = "",
                        Operation = $"业务系统---》添加会员标签失败:{tagResult.Message}"
                    }));
                }
            }
            return new ContractModel.ResponseModel() { };
        }
        /// <summary>
        /// 消息订阅-开绑卡处理
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<MQOpenOrBindingMallCardResponse> MQOpenOrBindingMallCard(MQOpenOrBindingMallCardRequest request)
        {
            try
            {
                var ownerMember = await yxcOwnerMemberRepository.GetAsync(x => x.MallID == request.Data.MallID && x.Mobile == request.Data.Mobile&&x.MemberCreateStatus== OwnerMemberCreateStatus.Creating);
                if (ownerMember!=null) 
                {
                    //更新会员状态
                    ownerMember = await yxcOwnerMemberRepository.FindOneAndUpdateAsync(
                        Builders<Mc.Custom.Entity.YXCMEGA.YXCOwnerMember>.Filter.Where(x => x.ID == ownerMember.ID),
                        Builders<Mc.Custom.Entity.YXCMEGA.YXCOwnerMember>.Update.Set(x => x.UpdateTime, DateTime.Now)
                        .Set(x => x.MemberCreateStatus, OwnerMemberCreateStatus.Success).Set(x => x.UID, request.Data.UID).Set(x=>x.RefID,request.Data.RefID).Push(x => x.Logs, new Mc.Custom.Entity.YXCMEGA.YXCOwnerMemberLog()
                    {
                        OperateTime = DateTime.Now,
                        Operator = "",
                        Operation = "业务系统---》会员创建成功"
                    }));
                }
            }
            catch (Exception ex)
            {
                return new MQOpenOrBindingMallCardResponse()
                {
                    Code = 500,
                    Message = ex.InnerException?.Message
                };
            }
            return new MQOpenOrBindingMallCardResponse() { Code = 1 };
        }

        #endregion

        #region 漕河泾 印象城 特邀黑卡活动
        /// <summary>
        /// 获取黑卡活动配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ContractModel.ResponseModel<BlackCardActivityConfigModel>> GetBlackCardActivityConfig(GetBlackCardActivityConfigRequest request)
        {
            var result = new Service.ContractModel.ResponseModel<BlackCardActivityConfigModel>();

            if (string.IsNullOrEmpty(request.QRData))
            {
                result.Code = 2;
                result.Message = "参数错误";
                return result;
            }
            var recordInfo = await blackCardRecordRepo.GetBlackCardRecord(request.MallID,request.QRData);
            if (recordInfo == null)
            {
                result.Code = 2;
                result.Message = "活动二维码不存在";
                return result;
            }

            var configInfo = await blackCardConfigRepo.GetBlackCardConfig(request.MallID, recordInfo.ConfigID);
            if (configInfo == null)
            {
                result.Code = 2;
                result.Message = "活动二维码配置不存在";
                return result;
            }

            var dataModel = new BlackCardActivityConfigModel();
            dataModel.BGImage = configInfo.BGImage;//背景图
            dataModel.ActivityCode = 1;
            if (configInfo.StartTime >= DateTime.Now || DateTime.Now >= configInfo.EndTime)
            {
                dataModel.ActivityCode = -1;//不在有效期
                result.Code = 1;
                result.Data = dataModel;
                return result;
            }
            if (configInfo.Status == Enum.BasicStatus.Disabled)
            {
                dataModel.ActivityCode = -2;//活动已禁用
                result.Code = 1;
                result.Data = dataModel;
                return result;
            }
            if (configInfo.IsDel)
            {
                dataModel.ActivityCode = -3;//活动已删除
                result.Code = 1;
                result.Data = dataModel;
                return result;
            }

            dataModel.ReceiveStatus = 0;//当前二维码未领取
            if (recordInfo.IsUse)
            {
                dataModel.ReceiveStatus = 1;
            }
            if (request.UID > 0)
            {
                if (recordInfo.UID > 0 && recordInfo.UID == request.UID)
                {
                    dataModel.ReceiveStatus = 2;
                }
                var mallCardReq = new MallCardGetRequest() { MallID = request.MallID, UserID = request.UID };
                var mallCardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(mallCardReq);
                if (mallCardRes.Code == 1)
                {
                    var mallData = mallCardRes.Data;
                    dataModel.CardLevel = mallData.CardLevel;
                    dataModel.CardTitle = mallData.CardTitle;
                }

                if (dataModel.ReceiveStatus == 0)
                {
                    //验证当前用户是否有领取记录
                    var userRecordInfo = await blackCardRecordRepo.GetBlackCardRecordByUID(request.MallID, recordInfo.ConfigID, request.UID);
                    if (userRecordInfo != null)
                    {
                        dataModel.ReceiveStatus = 3;
                    }
                }
            }
            result.Code = 1;
            result.Data = dataModel;
            return result;
        }

        /// <summary>
        /// 领取黑卡
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ContractModel.ResponseModel<string>> ReceiveBlackCard(GetBlackCardActivityConfigRequest request)
        {
            var result = new Service.ContractModel.ResponseModel<string>();

            #region 参数验证
            if (string.IsNullOrEmpty(request.QRData) || request.UID <= 0)
            {
                result.Code = 2;
                result.Message = "参数错误";
                return result;
            }
            var recordInfo = await blackCardRecordRepo.GetBlackCardRecord(request.MallID, request.QRData);
            if (recordInfo == null)
            {
                result.Code = 2;
                result.Message = "活动二维码不存在";
                return result;
            }

            var configInfo = await blackCardConfigRepo.GetBlackCardConfig(request.MallID, recordInfo.ConfigID);
            if (configInfo == null)
            {
                result.Code = 2;
                result.Message = "活动二维码配置不存在";
                return result;
            }
            if (configInfo.StartTime >= DateTime.Now || DateTime.Now >= configInfo.EndTime)
            {
                result.Code = 0;
                result.Message = "活动已过期";
                return result;
            }
            if (configInfo.Status == Enum.BasicStatus.Disabled)
            {
                result.Code = 0;
                result.Message = "活动已被禁用";
                return result;
            }
            if (configInfo.IsDel)
            {
                result.Code = 0;
                result.Message = "活动已被删除";
                return result;
            }

            if (recordInfo.IsUse)
            {
                result.Code = 0;
                result.Message = "活动二维码已被领取";
                return result;
            }
            //验证当前用户是否有领取记录
            var userRecordInfo = await blackCardRecordRepo.GetBlackCardRecordByUID(request.MallID, recordInfo.ConfigID, request.UID);
            if (userRecordInfo != null)
            {
                result.Code = 0;
                result.Message = "当前用户已领取过该权益";
                return result;
            }
            #endregion

            var mallCardReq = new MallCardGetRequest() { MallID = request.MallID, UserID = request.UID };
            var mallCardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(mallCardReq);
            if (mallCardRes.Code != 1)
            {
                result.Code = mallCardRes.Code;
                result.Message = mallCardRes.Message;
                return result;
            }

            #region 打标签
            if (configInfo.MemberTagID.HasValue)
            {
                var tagResult = await ClientUser.Service.Client.APIClient.GetInstance.AddMemberTagAsync(new AddMemberTagRequest
                {
                    MallID = request.MallID,
                    Mobile = mallCardRes.Data.Mobile,
                    MemberTagIDList = new List<long> { configInfo.MemberTagID.Value }
                });
                if (tagResult.Code == 1)
                {
                    recordInfo.MemberTagState = 1;
                }
            }
            if (configInfo.CRMTagID.HasValue)
            {
                var member = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                {
                    MallID = request.MallID,
                    Method = "CreateMemberMark",
                    Args = new List<string> { mallCardRes.Data.RefID, configInfo.CRMTagID.Value.ToString(), "Y" }
                })).ConfigureAwait(false);

                if (member.Code == 1)
                {
                    recordInfo.CRMTagState = 1;
                }
            }
            #endregion
            var mallData = mallCardRes.Data;
            recordInfo.CardNo = mallData.CardNo;
            recordInfo.Mobile = mallData.Mobile;
            recordInfo.UID = request.UID;
            recordInfo.RewardTime = DateTime.Now;
            recordInfo.IsUse = true;

            await blackCardRecordRepo.UpdateBlackCardRecord(recordInfo);

            result.Code = 1;
            result.Data = "领取成功";
            return result;
        }
        #endregion

    }
}
