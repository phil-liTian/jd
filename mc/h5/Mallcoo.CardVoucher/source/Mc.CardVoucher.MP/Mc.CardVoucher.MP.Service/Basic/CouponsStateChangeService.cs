using Mc.CardVoucher.ContractModel;
using Mc.CardVoucher.ContractModel.DTO.API.CouponsStateChange;
using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
using Mc.CardVoucher.MP.Repository;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.MP.Service.Basic
{
    /// <summary>
    /// 券状态变更服务
    /// </summary>
    public class CouponsStateChangeService
    {
        #region 初始化

        /// <summary>
        /// 卡券信息-异步仓储
        /// </summary>
        private CardVoucherInfoRepositoryAsync cviRepAsync
        {
            get { return RepositoryContainer.Resolve<CardVoucherInfoRepositoryAsync>(); }
        }

        /// <summary>
        /// 卡券模板信息-异步仓储
        /// </summary>
        private CardVoucherRuleRepositoryAsync cvrRepAsync
        {
            get { return RepositoryContainer.Resolve<CardVoucherRuleRepositoryAsync>(); }
        }

        /// <summary>
        /// 卡券系统配置服务-异步仓储
        /// </summary>
        private CouponConfigRepositoryAsync ccRepAsync
        {
            get
            {
                return RepositoryContainer.Resolve<CouponConfigRepositoryAsync>();
            }
        }

        /// <summary>
        /// 每日核销统计-异步仓储
        /// </summary>
        private DailyVerifyStatisticsRepositoryAsync dvsRepAsync
        {
            get
            {
                return RepositoryContainer.Resolve<DailyVerifyStatisticsRepositoryAsync>();
            }
        }

        /// <summary>
        /// 第三方VCode-异步仓储
        /// </summary>
        private ThirdPartyVCodeRepositoryAsync tpvcRepAsync
        {
            get { return RepositoryContainer.Resolve<ThirdPartyVCodeRepositoryAsync>(); }
        }

        #endregion

        //#region 取消核销接口

        ///// <summary>
        ///// 取消核销接口
        ///// </summary>
        ///// <param name="param"></param>
        ///// <param name="BatchAPIMaxCount">批量接口每次最多处理数据的数量</param>
        ///// <returns></returns>
        //public async Task<Response<CancelVerificationModel>> CancelVerification(CancelVerificationParam param, int BatchAPIMaxCount)
        //{
        //    var result = new Response<CancelVerificationModel>();
        //    if (param.CouponInfoList == null || param.CouponInfoList.Count == 0 || param.ChangeChannel == CouponChangeChannel.None || param.ChangePeopleID < 1 || string.IsNullOrWhiteSpace(param.ChangePeople) || param.ChangePlatform == CouponChangePlatform.None)
        //    {
        //        result.Code = Code.ParameterError;
        //        result.Message = result.Code.Description();
        //        return result;
        //    }

        //    if (param.CouponInfoList.Count > BatchAPIMaxCount)
        //    {
        //        result.Code = Code.DataOverflow;
        //        result.Message = result.Code.Description();
        //        return result;
        //    }

        //    result.Data = new CancelVerificationModel();
        //    CouponInfo_CancelVerification_Model model;

        //    //商场ID集合
        //    var mallIDList = param.CouponInfoList.Select(x => x.MallID).ToList();
        //    ///获取商场配置信息
        //    List<CouponConfig> conouponConfiList = new List<CouponConfig>();
        //    if (param.IsAllowCouponConfig == true && mallIDList.Count > 0)
        //    {
        //        conouponConfiList = await ccRepAsync.GetByMallIDList(mallIDList);
        //    }
        //    if (param.IsAllowCouponConfig == true && conouponConfiList.Count == 1)
        //    {
        //        var couponConfigEn = conouponConfiList[0];
        //        //不允许撤销核销
        //        if (!couponConfigEn.IsAllowCancelRecord)
        //        {
        //            result.Code = Code.NotAllowCancelRecord;
        //            result.Message = result.Code.Description();
        //            return result;
        //        }
        //    }

        //    //查询券
        //    var CouponList = await cviRepAsync.GetMallAndUserAndVCodeList(param.CouponInfoList);

        //    #region 查询券模板列表 为了导出方便直接查询出来放入表中

        //    var cvrList = new List<CardVoucherRule>();
        //    var cvrIdList = CouponList.Select(x => x.CardVoucherRuleID).ToList();
        //    if (cvrIdList.Count > 0)
        //    {
        //        cvrList = await cvrRepAsync.GetListByIDList(idList: cvrIdList);
        //    }

        //    //撤销核销列表
        //    List<VerCancelRecord> addRecordList = new List<VerCancelRecord>();
        //    VerCancelRecord recordModel;

        //    //List<CouponOperating> addCouponOperatingList = new List<CouponOperating>();
        //    //CouponOperating couponOperatModel;
        //    #endregion

        //    var CouponDic = CouponList.ToDictionary(k => k.MallID.ToString() + k.UserID.ToString() + k.VCode.ToString());

        //    #region 第三方VCode处理

        //    var paramList = new List<CouponInfo_CancelVerification_Param>();
        //    foreach (var item in param.CouponInfoList)
        //    {
        //        if (CouponList.Where(x => x.VCode == item.VCode && x.MallID == item.MallID && x.UserID == item.UserID).ToList().Count == 0)
        //        {
        //            paramList.Add(item);
        //        }
        //    }
        //    if (paramList.Count > 0)
        //    {
        //        var ThirdPartyVCodeList = await tpvcRepAsync.GetVCodeList(paramList);
        //        if (ThirdPartyVCodeList != null && ThirdPartyVCodeList.Count != 0)
        //        {
        //            var idList = ThirdPartyVCodeList.Select(x => x.CardVoucherInfoID).ToList();
        //            var ThirdCouponList = await cviRepAsync.GetByIDList(idList);
        //            foreach (var item in ThirdCouponList)
        //            {
        //                var key = item.MallID.ToString() + item.UserID.ToString() + item.VCode.Substring(2, item.VCode.Length - 2);
        //                CouponDic.Add(key, item);
        //            }
        //        }
        //    }

        //    #endregion

        //    #region foreach

        //    foreach (var item in param.CouponInfoList)
        //    {
        //        model = new CouponInfo_CancelVerification_Model();
        //        model.MallID = item.MallID;
        //        model.UserID = item.UserID;
        //        model.VCode = item.VCode;

        //        #region 撤销核销配置
        //        if (param.IsAllowCouponConfig == true)
        //        {
        //            var couponConfigEntity = conouponConfiList.Find(x => x.MallID == item.MallID);
        //            if (couponConfigEntity != null)
        //            {
        //                if (!couponConfigEntity.IsAllowCancelRecord)
        //                {
        //                    model.IsSuccess = false;
        //                    model.Code = Code.NotAllowCancelRecord;
        //                    model.Msg = result.Code.Description();
        //                    result.Data.CouponInfoList.Add(model);
        //                    continue;
        //                }
        //                else
        //                {
        //                    var cviEntity = await cviRepAsync.GetByVCodeAndMallID(mallid: item.MallID, vcode: item.VCode);
        //                    if (cviEntity != null)
        //                    {
        //                        var intervaltime = (DateTime.Now - cviEntity.OperatorTime);//间隔天数
        //                        int day = intervaltime.Days;
        //                        int hour = intervaltime.Hours;
        //                        int minu = intervaltime.Minutes;
        //                        int second = intervaltime.Seconds;
        //                        int intervalhour = day * 24 + hour;
        //                        if (intervalhour > couponConfigEntity.AllowRevokeHours || (intervalhour == couponConfigEntity.AllowRevokeHours && (minu > 0 || second > 0)))
        //                        {
        //                            model.IsSuccess = false;
        //                            model.Code = Code.GtAllowRevokeHours;
        //                            model.Msg = Code.GtAllowRevokeHours.Description();
        //                            result.Data.CouponInfoList.Add(model);
        //                            continue;
        //                        }
        //                        if (couponConfigEntity.AllowRevokeCount > 0)
        //                        {
        //                            ///核销次数
        //                            /// 查询被撤销核销次数
        //                            //var writeOffCount = await copRepAsync.GetCountByMallIDAVCode(mallID: model.MallID, vcode: model.VCode);
        //                            if (couponConfigEntity.AllowRevokeCount <= cviEntity.CancelCount)
        //                            {
        //                                model.IsSuccess = false;
        //                                model.Code = Code.GtAllowRevokeCount;
        //                                model.Msg = Code.GtAllowRevokeCount.Description();
        //                                result.Data.CouponInfoList.Add(model);
        //                                continue;
        //                            }
        //                        }

        //                        #region 增加撤销核销统计数据

        //                        if (item.ShopID > 0)
        //                        {
        //                            await dvsRepAsync.CancelStatistics(mallID: item.MallID, shopID: item.ShopID, userID: item.UserID, userName: param.ChangePeople, createTimeCount: Entity.Util.GetDaysNumber(), operatingID: param.ChangePeopleID);

        //                            await dvsRepAsync.CancelStatistics(mallID: item.MallID, shopID: 0, userID: item.UserID, userName: param.ChangePeople, createTimeCount: Entity.Util.GetDaysNumber(), operatingID: param.ChangePeopleID);

        //                            await dvsRepAsync.CancelStatistics(mallID: item.MallID, shopID: 0, userID: 0, userName: param.ChangePeople, createTimeCount: Entity.Util.GetDaysNumber(), operatingID: param.ChangePeopleID);
        //                        }
        //                        else
        //                        {
        //                            await dvsRepAsync.CancelStatistics(mallID: item.MallID, shopID: 0, userID: 0, userName: param.ChangePeople, createTimeCount: Entity.Util.GetDaysNumber(), operatingID: param.ChangePeopleID);

        //                            await dvsRepAsync.CancelStatistics(mallID: item.MallID, shopID: 0, userID: item.UserID, userName: param.ChangePeople, createTimeCount: Entity.Util.GetDaysNumber(), operatingID: param.ChangePeopleID);
        //                        }

        //                        #endregion 

        //                    }
        //                    else
        //                    {
        //                        model.IsSuccess = false;
        //                        model.Code = Code.DataEmpty;
        //                        model.Msg = Code.DataEmpty.Description();
        //                        result.Data.CouponInfoList.Add(model);
        //                        continue;
        //                    }
        //                }
        //            }
        //        }
        //        #endregion 

        //        var key = item.MallID.ToString() + item.UserID.ToString() + item.VCode.ToString();
        //        if (!CouponDic.ContainsKey(key))
        //        {
        //            model.Code = Code.DataEmpty;
        //            model.IsSuccess = false;
        //            model.Msg = "数据不存在";
        //            result.Data.CouponInfoList.Add(model);
        //            continue;
        //        }

        //        var entity = CouponDic[key];
        //        if (entity.State != State.Normal)
        //        {
        //            model.Code = Code.NotVerification;
        //            model.IsSuccess = false;
        //            model.Msg = "券状态异常，无法撤销核销";
        //            result.Data.CouponInfoList.Add(model);
        //            continue;
        //        }

        //        if (entity.UseState != UseCouponState.Used)
        //        {
        //            model.Code = Code.NotVerification;
        //            model.IsSuccess = false;
        //            model.Msg = "券使用状态不是已使用状态，无法撤销核销";
        //            result.Data.CouponInfoList.Add(model);
        //            continue;
        //        }

        //        if (item.ShopID > 0 && item.ShopID != entity.OperatorShopID)
        //        {
        //            model.Code = Code.VerificationShopError;
        //            model.IsSuccess = false;
        //            model.Msg = "券不是该商家核销，不能撤销核销";
        //            result.Data.CouponInfoList.Add(model);
        //            continue;
        //        }

        //        UseCouponState useState;
        //        if (entity.OverdueTime > DateTime.Now)
        //        {
        //            useState = UseCouponState.Normal;
        //        }
        //        else
        //        {
        //            useState = UseCouponState.Expire;
        //        }

        //        //couponOperatModel = new CouponOperating();
        //        //couponOperatModel.CancelDesc = item.CancelDesc;
        //        //couponOperatModel.CancelTypeList = item.CancelTypeList;
        //        //couponOperatModel.CardVoucherInfoID = entity.ID;
        //        //couponOperatModel.MallID = item.MallID;


        //        recordModel = new VerCancelRecord();//撤销核销记录
        //        recordModel.MallID = item.MallID;
        //        recordModel.VCode = item.VCode;
        //        recordModel.CancelDesc = item.CancelDesc;
        //        recordModel.CancelTypeList = item.CancelTypeList;

        //        //更新券使用状态
        //        var updateResult = await cviRepAsync.UpdateUseState_API(entity.ID, useState, param.ChangePeopleID, param.ChangePeople, param.ChangePlatform, param.ChangeChannel, item.CancelDesc, item.CancelTypeList);

        //        if (updateResult != null)
        //        {
        //            model.Code = Code.Success;
        //            model.IsSuccess = true;
        //            model.Msg = "撤销核销成功";
        //            if (param.IsAllowCouponConfig)
        //            {
        //                //如果使用商场配置 则记录撤销次数
        //                await cviRepAsync.UpdateCancelCount(cviID: entity.ID);
        //            }
        //            //couponOperatModel.CardVoucherRuleID = updateResult.CardVoucherRuleID;
        //            //couponOperatModel.ChangeChannel = param.ChangeChannel.Description();
        //            //couponOperatModel.ChangePeople = param.ChangePeople;
        //            //couponOperatModel.ChangePeopleID = param.ChangePeopleID;
        //            //couponOperatModel.ChangePlatform = param.ChangePlatform.Description();
        //            //couponOperatModel.ChangeTime = DateTime.Now;
        //            //couponOperatModel.ChangeType = CouponChangeType.CancelVerification.Description();
        //            //couponOperatModel.ChangeTypeID = CouponChangeType.CancelVerification;
        //            //couponOperatModel.Mobile = updateResult.Mobile;
        //            //couponOperatModel.NickName = updateResult.NickName;
        //            //couponOperatModel.RuleName = updateResult.Name;
        //            //couponOperatModel.Type = updateResult.Type;
        //            //couponOperatModel.VCode = updateResult.VCode;

        //            //addCouponOperatingList.Add(couponOperatModel);

        //            recordModel.CardVoucherInfoID = updateResult.ID;
        //            recordModel.CardVoucherRuleID = updateResult.CardVoucherRuleID;
        //            recordModel.CreateTime = DateTime.Now;
        //            recordModel.Type = updateResult.Type;
        //            recordModel.Mobile = updateResult.Mobile;
        //            recordModel.Name = updateResult.Name;
        //            recordModel.NickName = updateResult.NickName;
        //            recordModel.OperatorID = updateResult.OperatorID;
        //            if (updateResult.Verification == VerificationType.MallVerification)
        //            {
        //                recordModel.Verification = "商场";
        //            }
        //            else if (updateResult.Verification == VerificationType.ShopVerification)
        //            {
        //                recordModel.Verification = "商家";
        //            }
        //            recordModel.OperatorName = updateResult.OperatorName;
        //            recordModel.OperatorTime = updateResult.OperatorTime;
        //            var cvrEn = cvrList.Find(x => x.ID == updateResult.CardVoucherRuleID);
        //            if (cvrEn != null)
        //            {
        //                recordModel.RuleNo = cvrEn.RuleNo;
        //            }
        //        }
        //        else
        //        {
        //            model.Code = Code.DataEmpty;
        //            model.IsSuccess = false;
        //            model.Msg = "撤销核销失败";
        //        }
        //        addRecordList.Add(recordModel);
        //        result.Data.CouponInfoList.Add(model);
        //    }

        //    #endregion

        //    //if(addCouponOperatingList.Count>0 && param.IsAllowCouponConfig)
        //    //{
        //    //    //增加状态变更记录
        //    //   // await copRepAsync.InsertBatchAsync(addCouponOperatingList);
        //    //}

        //    if (addRecordList.Count > 0)
        //    {
        //        //await vcrecordRepAsync.InsertBatchAsync(addRecordList);
        //    }

        //    result.Code = Code.Success;
        //    result.Message = result.Code.Description();
        //    return result;
        //}

        //#endregion
    }
}
