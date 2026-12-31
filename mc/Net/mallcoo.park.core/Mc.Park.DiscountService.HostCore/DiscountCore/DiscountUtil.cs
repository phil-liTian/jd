using Mc.Mall.Code;
using Mc.Park.DiscountService.ContractModel;
using Mc.Park.DiscountService.HostCore.StandardService;
using Mc.Park.Entity;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.DiscountService.HostCore.DiscountCore
{
    public class DiscountUtil : BasicParkService
    {
        /// <summary>
        ///  标准优惠规则设置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<DiscountDicResponse> SetDiscountDic(SetDiscountDicRequest request)
        {
            DiscountDicResponse result = new DiscountDicResponse() {  };
            var discountSettingDic = await discountSettingDicRepo.GetList(request.BusiType);
            var discountSettingList = await discountSettingRepo.GetList(request.MallID, request.BusiType, request.BusiID);
            List<DiscountSetting> needAdd = new List<DiscountSetting>();
            List<string> OrderRecordList = new List<string>();
            if (discountSettingDic?.Count > 0)
            {
                discountSettingDic.ForEach(item =>
                {
                    if (!discountSettingList.Exists(x=> x.OrderRecord == item.OrderRecord && x.DiscountName == item.DiscountName))
                    {
                        var itemDS = (new DiscountSetting()
                        {
                            MallID = request.MallID,
                            IsStandard = true,
                            DiscountName = item.DiscountName,
                            QueryUrl = item.QueryUrl,
                            DeductUrl = item.DeductUrl,
                            RollbackUrl = item.RollbackUrl,
                            IsOpen = true,
                            OrderRecord = item.OrderRecord,
                            SortWeight = item.SortWeight,
                            BackUrl = "",
                            BusiType = item.BusiType,
                            BusiID = string.IsNullOrWhiteSpace(request.BusiID) ? "" : request.BusiID
                        });
                        needAdd.Add(itemDS);
                        OrderRecordList.Add(item.OrderRecord);
                    }
                });
                if (needAdd.Count > 0)
                {
                    await discountSettingRepo.InsertBatchAsync(needAdd);
                }
                //添加整体权益按钮
                if (OrderRecordList.Count > 0)
                {
                    List<DiscountMallRightsItem> StandardTemp = new List<DiscountMallRightsItem>();
                    List<DiscountMallRightsItem> NosecTemp = new List<DiscountMallRightsItem>();
                    OrderRecordList.ForEach(item =>
                    {
                        StandardTemp.Add(new DiscountMallRightsItem()
                        {
                            OrderRecord = item,
                            IsOpen = request.needOpen
                        });
                        NosecTemp.Add(new DiscountMallRightsItem()
                        {
                            OrderRecord = item,
                            IsOpen = request.needOpen
                        });
                    });
                    var mallRight = await discountMallRightsRepo.GetItem(request.MallID, request.BusiType);
                    if(mallRight != null)
                    {
                        if(mallRight.Standard == null)
                        {
                            mallRight.Standard = new List<DiscountMallRightsItem>();
                        }
                        if (mallRight.Nosec == null)
                        {
                            mallRight.Nosec = new List<DiscountMallRightsItem>();
                        }
                        mallRight.Standard.AddRange(StandardTemp);
                        mallRight.Nosec.AddRange(NosecTemp);
                        mallRight.UpdateTime = DateTime.Now;
                        await discountMallRightsRepo.FindOneAndUpdateAsync(x => x.ID == mallRight.ID, mallRight);
                    }
                    else
                    {
                        var model = new DiscountMallRights()
                        {
                            MallID = request.MallID,
                            BusiType = request.BusiType,
                            Standard = StandardTemp,
                            Nosec = NosecTemp,
                            UpdateTime = DateTime.Now
                        };
                        await discountMallRightsRepo.InsertAsync(model);
                    }
                }
            }
            else
            {
                result.Code = Code.CodeEnum.NoConfigInfo.GetValue();
                result.Message = Code.CodeEnum.NoConfigInfo.GetDesc();
                return result;
            }
            result.Code = 1;
            return result;
        }

        /// <summary>
        ///  标准优惠规则互斥
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<DiscountDicResponse> SetDiscountDicMulti(SetDiscountDicRequest request)
        {
            DiscountDicResponse result = new DiscountDicResponse() { };
            var discountSettingDic = await discountSettingDicRepo.GetList(request.BusiType);
            if (discountSettingDic?.Count > 0)
            {
                var orderRecordList = discountSettingDic.Select(x => x.OrderRecord).ToList();
                var discountSettingList = await discountSettingRepo.GetList(request.MallID, request.BusiType, request.BusiID, null, orderRecordList);
                List<DiscountSetting> needAdd = new List<DiscountSetting>();
                List<string> OrderRecordList = new List<string>();
                if (discountSettingList?.Count > 0)
                {
                    OrderRecordList = discountSettingList.Select(x => x.OrderRecord).ToList();
                    //添加互斥
                    if (OrderRecordList.Count > 0)
                    {
                        var tempM = await discountRuleSettingRepo.GetItem(request.MallID, request.BusiType, request.BusiID);
                        if (tempM != null && !string.IsNullOrEmpty(tempM.ID))//编辑;
                        {
                            if(tempM.MutexList?.Count > 0)
                            {
                                int edit = -1;
                                var len = tempM.MutexList.Count;
                                for (var i = 0; i < len; i++)
                                {
                                    var item = tempM.MutexList[i];
                                    var unionList = item.OrderRecordList.Union(orderRecordList).ToList();
                                    var intersectList = item.OrderRecordList.Intersect(orderRecordList).ToList();
                                    if (unionList.Count == OrderRecordList.Count && intersectList.Count == OrderRecordList.Count)
                                    {
                                        edit = -1;
                                        break;
                                    }
                                    else
                                    {
                                        edit = i;
                                    }
                                }
                                if (edit > -1)
                                {
                                    var MutexList = tempM.MutexList;
                                    MutexList[edit].OrderRecordList = OrderRecordList;
                                    await discountRuleSettingRepo.FindOneAndUpdateAsync(x => x.ID == tempM.ID, x => x.Set(m => m.MutexList, MutexList), writeConcern: WriteConcern.Acknowledged);
                                }
                            }
                            else
                            {
                                List<Entity.MutexModel> MutexList =  new List<Entity.MutexModel>();
                                MutexList.Add(new Entity.MutexModel()
                                {
                                    OrderRecordList = OrderRecordList
                                });
                                await discountRuleSettingRepo.FindOneAndUpdateAsync(x => x.ID == tempM.ID, x => x.Set(m => m.MutexList, MutexList), writeConcern: WriteConcern.Acknowledged);
                            }
                        }
                        else//新增
                        {
                            DiscountRuleSetting model = new DiscountRuleSetting();
                            List<Entity.MutexModel> MutexList = new List<Entity.MutexModel>();
                            MutexList.Add(new Entity.MutexModel()
                            {
                                OrderRecordList = OrderRecordList
                            });
                            model.MutexList = MutexList;
                            model.MallID = request.MallID;
                            model.BusiType = request.BusiType;
                            model.BusiID = request.BusiID;
                            model.UpperList = new List<Entity.UpperLimitModel>();
                            await discountRuleSettingRepo.InsertAsync(model, writeConcern: WriteConcern.Acknowledged);
                        }
                    }
                }
                else
                {
                    result.Code = Code.CodeEnum.NoConfigInfo.GetValue();
                    result.Message = Code.CodeEnum.NoConfigInfo.GetDesc();
                    return result;
                }
            }
            else
            {
                result.Code = Code.CodeEnum.NoConfigInfo.GetValue();
                result.Message = Code.CodeEnum.NoConfigInfo.GetDesc();
                return result;
            }

            result.Code = 1;
            return result;
        }


        /// <summary>
        /// 优惠核心配置信息及开关信息, 针对标准优惠规则会默认创建并开启
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetDSInfoResponse> GetDSInfo(GetDiscountSettingListRequest request)
        {
            GetDSInfoResponse result = new GetDSInfoResponse() { Data = new List<GetDSInfoModel>() };
            List<DiscountSetting> listAdd = new List<DiscountSetting>();
            var discountSettingList = await discountSettingRepo.GetList(request.MallID, request.BusiType, request.BusiID);
            var discountSettingDicList = await discountSettingDicRepo.GetList(request.BusiType);
            if (discountSettingDicList?.Count > 0)
            {
                List<string> OrderRecord = new List<string>();
                if (discountSettingList?.Count > 0)
                {
                    OrderRecord = discountSettingList.Select(x => x.OrderRecord).ToList();
                }
                else
                {
                    discountSettingList = new List<DiscountSetting>();
                }
                discountSettingDicList.ForEach(x => {
                    if (!OrderRecord.Contains(x.OrderRecord))
                    {
                        var itemDiscountSetting = new DiscountSetting()
                        {
                            MallID = request.MallID,
                            IsStandard = true,
                            DiscountName = x.DiscountName,
                            QueryUrl = x.QueryUrl,
                            DeductUrl = x.DeductUrl,
                            RollbackUrl = x.RollbackUrl,
                            IsOpen = true,
                            OrderRecord = x.OrderRecord,
                            SortWeight = x.SortWeight,
                            BackUrl =  string.IsNullOrWhiteSpace(x.BackUrl) ? "" : x.BackUrl.Replace("{mallid}", request.MallID.ToString()),
                            BusiType = x.BusiType,
                            BusiID = request.BusiID
                        };
                        listAdd.Add(itemDiscountSetting);
                    }
                });
                if(listAdd.Count > 0)
                {
                    await discountSettingRepo.InsertBatchAsync(listAdd);
                    discountSettingList.AddRange(listAdd);
                }
            }
            if (discountSettingList?.Count > 0)
            {
                var discountMallRights = await discountMallRightsRepo.GetItem(request.MallID, request.BusiType);
                List<DiscountMallRightsItem> rightsItemList = new List<DiscountMallRightsItem>();
                if (discountMallRights != null)
                {
                    rightsItemList = request.mallRightsType == 0 ? discountMallRights.Standard : discountMallRights.Nosec;
                    #region 按钮编辑

                    if (listAdd.Count > 0)
                    {
                        List<DiscountMallRightsItem> resRights = new List<DiscountMallRightsItem>();
                        List<string> OrderRecordOld = rightsItemList.Select(x => x.OrderRecord).ToList();
                        listAdd.ForEach(item =>
                        {
                            if (!OrderRecordOld.Contains(item.OrderRecord))
                            {
                                resRights.Add(new DiscountMallRightsItem()
                                {
                                    OrderRecord = item.OrderRecord,
                                    IsOpen = request.IsOpen
                                });
                            }
                        });
                        if (resRights?.Count > 0)
                        {
                            rightsItemList.AddRange(resRights);
                            if (request.mallRightsType == 0)
                            {
                                await discountMallRightsRepo.FindOneAndUpdateAsync(x => x.MallID == request.MallID && x.BusiType == request.BusiType, x => x.Set(m => m.Standard, rightsItemList), writeConcern: WriteConcern.Acknowledged);
                            }
                            else
                            {
                                await discountMallRightsRepo.FindOneAndUpdateAsync(x => x.MallID == request.MallID && x.BusiType == request.BusiType, x => x.Set(m => m.Nosec, rightsItemList), writeConcern: WriteConcern.Acknowledged);
                            }
                        }

                    }

                    #endregion
                }
                else
                {
                    #region 按钮添加

                    if (listAdd.Count > 0)
                    {
                        List<DiscountMallRightsItem> rights = new List<DiscountMallRightsItem>();
                        listAdd.ForEach(item =>
                        {
                            rights.Add(new DiscountMallRightsItem()
                            {
                                OrderRecord = item.OrderRecord,
                                IsOpen = request.IsOpen
                            });
                        });
                        DiscountMallRights discountMallRightsModel = new DiscountMallRights()
                        {
                            MallID = request.MallID,
                            BusiType = request.BusiType,
                            Standard = request.mallRightsType == 0 ? rights : new List<DiscountMallRightsItem>(),
                            Nosec = request.mallRightsType == 1 ? rights : new List<DiscountMallRightsItem>(),
                            UpdateTime = DateTime.Now,
                            UpdatorID = 0,
                            Updator = ""
                        };
                        await discountMallRightsRepo.InsertAsync(discountMallRightsModel);

                    }

                    #endregion
                }

                discountSettingList.ForEach(item =>
                {
                    int status = 0;
                    var rights = rightsItemList.Where(x => x.OrderRecord == item.OrderRecord).FirstOrDefault();
                    var listAddOrderRecordList = listAdd.Select(x => x.OrderRecord).ToList();
                    if ((rights != null && rights.IsOpen) || (request.IsOpen && listAddOrderRecordList.Contains(item.OrderRecord)))
                    {
                        status = 1;
                    }
                    result.Data.Add(new GetDSInfoModel()
                    {
                        IsStandard = item.IsStandard,
                        DiscountName = item.DiscountName,
                        QueryUrl = item.QueryUrl,
                        DeductUrl = item.DeductUrl,
                        RollbackUrl = item.RollbackUrl,
                        IsOpen = item.IsOpen,
                        OrderRecord = item.OrderRecord,
                        SortWeight = item.SortWeight,
                        BackUrl = item.BackUrl,
                        BusiType = item.BusiType,
                        BusiID = item.BusiID,
                        Status = status
                    });
                });
            }

            return result;
        }

        /// <summary>
        /// 设置优惠核心配置信息及开关信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<SetDSInfoResponse> SetDSInfo(SetDSInfoRequest request)
        {
            SetDSInfoResponse result = new SetDSInfoResponse() {  };
            if (request.DMRItemList?.Count > 0)
            {
                var discountMallRightsT = await discountMallRightsRepo.GetItem(request.MallID, request.BusiType);
                List<DiscountMallRightsItem> rightsItemList = new List<DiscountMallRightsItem>();
                List<DiscountMallRightsItem> resRights = new List<DiscountMallRightsItem>();
                if (discountMallRightsT != null)
                {
                    List<string> OrderRecords = new List<string>();
                    rightsItemList = request.mallRightsType == 0 ? discountMallRightsT.Standard : discountMallRightsT.Nosec;
                    rightsItemList.ForEach(item =>
                    {
                        var tempItem = request.DMRItemList.Where(x => x.OrderRecord == item.OrderRecord).FirstOrDefault();
                        if(tempItem != null)
                        {
                            item.IsOpen = tempItem.IsOpen;
                            OrderRecords.Add(tempItem.OrderRecord);
                        }
                        resRights.Add(item);
                    });
                    request.DMRItemList.ForEach(itemD => 
                    {
                        if (!OrderRecords.Contains(itemD.OrderRecord))
                        {
                            resRights.Add(new DiscountMallRightsItem()
                            {
                                IsOpen = itemD.IsOpen,
                                OrderRecord = itemD.OrderRecord
                            });
                        }
                    });
                    if (resRights?.Count > 0)
                    {
                        if (request.mallRightsType == 0)
                        {
                            await discountMallRightsRepo.FindOneAndUpdateAsync(x => x.MallID == request.MallID && x.BusiType == request.BusiType,
                                x => x.Set(m => m.Standard, resRights)
                                .Set(m => m.UpdateTime, DateTime.Now)
                                .Set(m => m.UpdatorID, request.UpdatorID)
                                .Set(m => m.Updator, request.Updator), writeConcern: WriteConcern.Acknowledged);
                        }
                        else
                        {
                            await discountMallRightsRepo.FindOneAndUpdateAsync(x => x.MallID == request.MallID && x.BusiType == request.BusiType,
                                x => x.Set(m => m.Nosec, resRights)
                                .Set(m => m.UpdateTime, DateTime.Now)
                                .Set(m => m.UpdatorID, request.UpdatorID)
                                .Set(m => m.Updator, request.Updator), writeConcern: WriteConcern.Acknowledged);
                        }
                    }
                }
                else
                {
                    List<DiscountMallRightsItem> rights = new List<DiscountMallRightsItem>();
                    request.DMRItemList.ForEach(item =>
                    {
                        rights.Add(new DiscountMallRightsItem()
                        {
                            OrderRecord = item.OrderRecord,
                            IsOpen = item.IsOpen
                        });
                    });
                    DiscountMallRights discountMallRights = new DiscountMallRights()
                    {
                        MallID = request.MallID,
                        BusiType = request.BusiType,
                        Standard = request.mallRightsType == 0 ? rights : new List<DiscountMallRightsItem>(),
                        Nosec = request.mallRightsType == 1 ? rights : new List<DiscountMallRightsItem>(),
                        UpdateTime = DateTime.Now,
                        UpdatorID = request.UpdatorID,
                        Updator = request.Updator
                    };
                    await discountMallRightsRepo.InsertAsync(discountMallRights);
                }
            }
            result.Code = 1;
            return result;
        }
    }
}
