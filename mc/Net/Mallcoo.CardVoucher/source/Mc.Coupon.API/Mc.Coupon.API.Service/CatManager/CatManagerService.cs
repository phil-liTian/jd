using Mc.CardVoucher.API.Business;
using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
using Mc.ClientUser.Service.ContractModel;
using Mc.Coupon.API.ContractModel;
using Mc.Coupon.API.ContractModel.DTO.V1;
using Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon;
using Mc.Coupon.API.Repository;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using Mc.Coupon.API.Repository.TaskR;
using Mc.CardVoucher.Entity.CatManager;

namespace Mc.Coupon.API.Service
{
    ///// <summary>
    ///// 猫管家发券服务
    ///// </summary>
    //public class CatManagerService
    //{
    //    #region 初始化

    //    private MallNewsMessageSendTaskRepositoryAsync mallRepAsync = RepositoryContainer.Resolve<MallNewsMessageSendTaskRepositoryAsync>();
    //    private CatMallMiniAppConfigRepository mallAppRepAsync = RepositoryContainer.Resolve<CatMallMiniAppConfigRepository>();
    //    /// <summary>
    //    /// 猫管家发券仓储
    //    /// </summary>
    //    private CatSendCouponRespositoryAsync catSendAsync
    //    {
    //        get { return RepositoryContainer.Resolve<CatSendCouponRespositoryAsync>(); }
    //    }

    //    /// <summary>
    //    /// 卡券信息-异步仓储
    //    /// </summary>
    //    private CardVoucherInfoRepositoryAsync cviRepAsync
    //    {
    //        get { return RepositoryContainer.Resolve<CardVoucherInfoRepositoryAsync>(); }
    //    }

    //    /// <summary>
    //    /// 投放券管理-异步仓储
    //    /// </summary>
    //    private PutInCouponManageRepositoryAsync picRepAsync
    //    {
    //        get { return RepositoryContainer.Resolve<PutInCouponManageRepositoryAsync>(); }
    //    }

    //    /// <summary>
    //    /// 卡券模板信息-异步仓储
    //    /// </summary>
    //    private CardVoucherRuleRepositoryAsync cvrRepAsync
    //    {
    //        get { return RepositoryContainer.Resolve<CardVoucherRuleRepositoryAsync>(); }
    //    }



    //    /// <summary>
    //    /// 猫管家投放券管理仓储 针对冻结
    //    /// </summary>
    //    private CatPutInCouponManageRespository picmRepAsync
    //    {
    //        get
    //        {
    //            return RepositoryContainer.Resolve<CatPutInCouponManageRespository>();
    //        }
    //    }

    //    /// <summary>
    //    /// 券冻结
    //    /// </summary>
    //    private CatOptCouponRespository cocRepAsync
    //    {
    //        get { return RepositoryContainer.Resolve<CatOptCouponRespository>(); }
    //    }



    //    /// <summary>
    //    /// 商场配置  如:获取长效二维码
    //    /// </summary>
    //    private CouponConfigRepositoryAsync configRepAsync
    //    {
    //        get
    //        {
    //            return RepositoryContainer.Resolve<CouponConfigRepositoryAsync>();
    //        }
    //    }



    //    /// <summary>
    //    /// 猫管家发券记录仓储
    //    /// </summary>
    //    private CatSendCouponRecordRespository catSendRecordAsync
    //    {
    //        get { return RepositoryContainer.Resolve<CatSendCouponRecordRespository>(); }
    //    }

    //    /// <summary>
    //    /// 领取明细
    //    /// </summary>
    //    private ReceiveOrderRespository receiveOdAsync
    //    {
    //        get
    //        {
    //            return RepositoryContainer.Resolve<ReceiveOrderRespository>();
    //        }
    //    }


    //    /// <summary>
    //    /// 发券服务
    //    /// </summary>
    //    private SendCouponService scService = new SendCouponService();

    //    #endregion

    //    /// <summary>
    //    /// 临时二维码有效时间（分钟）
    //    /// </summary>
    //    private int UnFreezeMinute = 6;

    //    #region 获取当前用户的猫管家发券列表

    //    /// <summary>
    //    /// 获取当前用户的猫管家发券列表
    //    /// </summary>
    //    /// <param name="param"></param>
    //    /// <returns></returns>
    //    public async Task<APIResponse<GetCouponListModel>> GetCouponRuleList(GetCouponListParam param)
    //    {
    //        APIResponse<GetCouponListModel> result = new APIResponse<GetCouponListModel>();
    //        result.Data = new GetCouponListModel() { Count = 0 };

    //        //传输参数判断
    //        if (param.MallID < 1)
    //        {
    //            result.Code = ClientCode.APIClientCode.ParamError;
    //            result.Message = ClientCode.APIClientCode.ParamError.Description();
    //            return result;
    //        }

    //        //获取主动发券集合
    //        var data = await catSendAsync.GetPageList(param);

    //        //没有找到发券集合数据
    //        if (data.Item1 == null || data.Item1.Count == 0)
    //        {
    //            result.Code = ClientCode.APIClientCode.Success;
    //            result.Message = ClientCode.APIClientCode.Success.Description();
    //            return result;
    //        }

    //        //获取券模板信息
    //        var cvridlist = data.Item1.Select(x => x.CardVoucherRuleID).Distinct().ToList();
    //        var cvrlist = await cvrRepAsync.GetCurrentUsableRule(cvridlist);
    //        if (cvrlist == null || cvrlist.Count == 0)
    //        {
    //            result.Code = ClientCode.APIClientCode.DataError;
    //            result.Message = ClientCode.APIClientCode.DataError.Description();
    //            return result;
    //        }

    //        //获取投放信息 GetListByPICMID
    //        var picidlist = data.Item1.Select(x => x.PICMID).Distinct().ToList();
    //        var piclist = await picmRepAsync.GetListByPICMID(mallID: param.MallID, picmid: picidlist);
    //        if (piclist == null || piclist.Count == 0)
    //        {
    //            result.Code = ClientCode.APIClientCode.DataError;
    //            result.Message = ClientCode.APIClientCode.DataError.Description();
    //            return result;
    //        }

    //        var rclist = ConvertCouponInfoModel(data.Item1, cvrlist, piclist);
    //        List<GetCouponListEntity> slist = new List<GetCouponListEntity>();

    //        //如果传入了冻结ID，则查询上一次冻结的券列表
    //        if (param.LastFreezeCatOptID > 0)
    //        {
    //            var lastCatOpt = await cocRepAsync.GetByID(param.LastFreezeCatOptID, param.MallID);//传输错误的LastFreezeCatOptID，有可能是切换商场导致的
    //            if (lastCatOpt == null)//走入查询
    //            {
    //                //跳过条数
    //                int skip2 = (param.pageIndex - 1) * param.pageSize;
    //                slist = (from a in rclist orderby a.PutCouponStatus ascending select a).Skip(skip2).Take(param.pageSize).ToList();
    //            }
    //            else
    //            {
    //                var sendIDs = lastCatOpt.OptCouponList.Select(l => l.CatSendID);
    //                var lastCouponList = rclist.Where(l => sendIDs.Contains(l.ID) && l.PutCouponStatus == 1).OrderBy(l => l.PutCouponStatus);//上次发券的猫管家发券投放数据
    //                lastCouponList.ToList().ForEach(l => l.LastSelected = true);
    //                var newRclist = rclist.Where(l => !sendIDs.Contains(l.ID) || l.PutCouponStatus != 1).OrderBy(l => l.PutCouponStatus);//筛选不包含上次发券的猫管家发券投放
    //                int skip = (param.pageIndex - 1) * param.pageSize;//跳过条数
    //                slist = (lastCouponList.Concat(newRclist)).Skip(skip).Take(param.pageSize).ToList();
    //            }
    //        }
    //        else
    //        {
    //            //跳过条数
    //            int skip = (param.pageIndex - 1) * param.pageSize;
    //            slist = (from a in rclist orderby a.PutCouponStatus ascending select a).Skip(skip).Take(param.pageSize).ToList();
    //        }

    //        result.Code = ClientCode.APIClientCode.Success;
    //        result.Message = ClientCode.APIClientCode.Success.Description();
    //        result.Data.CouponList = slist;
    //        result.Data.Count = data.Item2;
    //        return result;

    //    }



    //    /// <summary>
    //    /// 数据类型转换
    //    /// </summary>
    //    /// <param name="cvilist"></param>
    //    /// <param name="cvrlist"></param>
    //    /// <returns></returns>
    //    private List<GetCouponListEntity> ConvertCouponInfoModel(List<CatSendCoupon> csclist, List<CardVoucherRule> cvrlist, List<CatPutInCouponManage> piclist)
    //    {
    //        var couponlist = new List<GetCouponListEntity>();
    //        GetCouponListEntity refModel = null;

    //        CardVoucherRule cvr = null;
    //        CatPutInCouponManage picm = null;

    //        foreach (var item in csclist)
    //        {
    //            cvr = cvrlist.Find(x => x.ID == item.CardVoucherRuleID);
    //            picm = piclist.Find(x => x.PICMID == item.PICMID);

    //            if (cvr == null || picm == null)
    //            {
    //                continue;
    //            }
    //            refModel = new GetCouponListEntity();
    //            refModel.PutCouponStatus = 1;//默认正常券

    //            if (picm.StoreOverCount == 0)
    //            {
    //                refModel.PutCouponStatus = 2;
    //            }
    //            else if (cvr.IndateType == IndateType.Fixed)
    //            {
    //                if (DateTime.Compare(DateTime.Now, cvr.FixedDateEnd) > 0)
    //                {
    //                    refModel.PutCouponStatus = 3;
    //                }
    //            }
    //            refModel.ID = item.ID;
    //            refModel.CVRID = cvr.ID;
    //            refModel.CVRName = cvr.Name;
    //            refModel.PICMID = picm.PICMID;
    //            refModel.Type = cvr.Type;
    //            refModel.StoreOverCount = picm.StoreOverCount;
    //            refModel.LastSelected = false;//上次是否选中
    //            refModel.SubTitle = cvr.Subtitle;
    //            #region 拼接描述
    //            refModel.CVRValidity = CouponBusiness.GetUseSpanDsc(cvr.IndateType, cvr.FixedDateBegin, cvr.FixedDateEnd, cvr.DelayEffectiveDays, cvr.DelayEffectiveTime, cvr.EffectiveDays, cvr.EffectiveTime, cvr.DateCycleType);
    //            #endregion 
    //            //refModel.CVRValidity = desc;

    //            couponlist.Add(refModel);
    //        }
    //        return couponlist;
    //    }

    //    #endregion

    //    #region 生成发券二维码

    //    #region 生成发券二维码

    //    /// <summary>
    //    /// 生成发券二维码
    //    /// </summary>
    //    /// <param name="param"></param>
    //    /// <returns></returns>
    //    public async Task<APIResponse<GenerateCouponQRModel>> GenerateCouponQR(GenerateCouponQRParam param)
    //    {
    //        var result = new APIResponse<GenerateCouponQRModel>();
    //        DateTime dayTime = DateTime.Now;
    //        #region 判断是否是长时效数据
    //        //获取长时效 
    //        if (param.IsLTQrCode)
    //        {
    //            var days = 1;
    //            var configEn = await configRepAsync.Get(mallID: param.MallID);
    //            if (configEn != null)
    //            {
    //                days = configEn.LongDayQRCode == 0 ? 1 : configEn.LongDayQRCode;
    //            }
    //            dayTime = Convert.ToDateTime(DateTime.Now.AddDays(days).ToString("yyyy-MM-dd") + " 23:59:59");
    //        }
    //        #endregion

    //        #region 使用类
    //        CatOptCoupon entity = new CatOptCoupon();
    //        List<OptCoupon> optCouponList = new List<OptCoupon>();
    //        OptCoupon optEntity = null;
    //        List<CouponQRCouponDetailEntity> list = new List<CouponQRCouponDetailEntity>();
    //        bool isAllSuccess = true;
    //        #endregion
    //        //券总数量
    //        int totalCouponCount = 0;

    //        //如果QRID传值，则进行从冻结数据中取值出来
    //        if (param.QRID > 0)
    //        {
    //            var qrData = await cocRepAsync.GetByID(param.QRID, param.MallID);
    //            if (qrData == null)
    //            {
    //                result.Code = ClientCode.APIClientCode.DataIsNull;
    //                result.Message = ClientCode.APIClientCode.DataIsNull.Description();
    //                return result;
    //            }

    //            //开始替代原来数据中的Minutes和OptCouponList
    //            param.OptCouponList = (from a in qrData.OptCouponList
    //                                   select new CouponQRCouponDetailEntity()
    //                                   {
    //                                       CVRID = a.CVRID,
    //                                       MallID = a.MallID,
    //                                       OptNumber = a.OptCount,
    //                                       PICMID = a.PutID,
    //                                       ID = a.CatSendID,

    //                                   }).ToList();

    //        }


    //        #region 参数是否正常
    //        if (param.OptCouponList.Count < 1 || param.MallID < 1)
    //        {
    //            result.Code = ClientCode.APIClientCode.ParamError;
    //            result.Message = ClientCode.APIClientCode.ParamError.Description();
    //            return result;
    //        }
    //        #endregion

    //        var cvrIDList = param.OptCouponList.Select(o => o.CVRID).ToList();
    //        var cvrList = new List<CardVoucherRule>();
    //        //如果是长效二维码
    //        if (cvrIDList.Count > 0)
    //        {
    //            cvrList = await cvrRepAsync.GetCurrentUsableRule(cvrIDList);
    //        }

    //        var selCouponRecordList = new List<GenerateCouponQREntity>();
    //        GenerateCouponQREntity recordEntity = null;
    //        #region 冻结库存
    //        foreach (var item in param.OptCouponList)
    //        {
    //            recordEntity = new GenerateCouponQREntity();
    //            optEntity = new OptCoupon();
    //            totalCouponCount += item.OptNumber;
    //            var upEntity = await picmRepAsync.ReceiveCoupon(mallId: item.MallID, picmid: item.PICMID, storeCount: item.OptNumber);
    //            if (upEntity == null)
    //            {
    //                isAllSuccess = false;
    //                break;
    //            }
    //            else
    //            {
    //                #region 如果是长效二维码
    //                recordEntity = new GenerateCouponQREntity();
    //                var ruleEn = cvrList.Find(x => x.ID == item.CVRID);
    //                if (ruleEn != null)
    //                {
    //                    recordEntity.CouponDesc = CouponBusiness.GetUseSpanDsc(ruleEn.IndateType, ruleEn.FixedDateBegin,
    //                                                ruleEn.FixedDateEnd, ruleEn.DelayEffectiveDays, ruleEn.DelayEffectiveTime, ruleEn.EffectiveDays, ruleEn.EffectiveTime, ruleEn.DateCycleType);
    //                    recordEntity.CVRName = ruleEn.Name;
    //                    recordEntity.Type = ruleEn.Type;
    //                    recordEntity.SubTitle = ruleEn.Subtitle;
    //                }
    //                recordEntity.CVRID = item.CVRID;
    //                recordEntity.PICMID = item.PICMID;
    //                recordEntity.PutCount = item.OptNumber;
    //                selCouponRecordList.Add(recordEntity);
    //                #endregion
    //                optEntity.CatSendID = item.ID;
    //                optEntity.CVRID = upEntity.CardVoucherRuleID;
    //                optEntity.MallID = item.MallID;
    //                optEntity.PutID = item.PICMID;
    //                optEntity.OptCount = item.OptNumber;
    //                optCouponList.Add(optEntity);

    //                list.Add(item);
    //            }
    //        }
    //        #endregion 

    //        if (isAllSuccess)
    //        {
    //            #region 冻结成功存储冻结数据
    //            //添加选择的数据
    //            entity.MallID = param.MallID;
    //            entity.OperatName = param.UserName;
    //            entity.Operator = param.UserID;
    //            entity.OperatTime = DateTime.Now;
    //            entity.OptCouponList = optCouponList;
    //            entity.OptCouponTotal = totalCouponCount;
    //            entity.Status = GrantStatus.FrozenIn;
    //            entity.IsLongQRCode = param.IsLTQrCode;
    //            entity.IsSPMallUser = param.IsSPMallUser;
    //            entity.ShopName = param.ShopName;
    //            entity.ShopID = param.ShopID;
    //            //获取有效时间(秒)
    //            var expireSeconds = 0;
    //            if (!param.IsLTQrCode)
    //            {
    //                expireSeconds = 3 * 24 * 60 * 60; //默认3天
    //                //entity.EffectiveEndTime = dayTime.AddMinutes(param.Minutes == 0 ? UnFreezeMinute : param.Minutes);
    //                entity.EffectiveEndTime = dayTime.AddMinutes(UnFreezeMinute);
    //            }
    //            else
    //            {
    //                entity.EffectiveEndTime = dayTime;
    //                var timeSpan = (dayTime - DateTime.Now);
    //                expireSeconds = timeSpan.Days * 24 * 60 * 60 + timeSpan.Hours * 60 * 60 + timeSpan.Minutes * 60 + timeSpan.Seconds;
    //            }
    //            //调用微信获取二维码
    //            var request2 = new Mc.OPService.ContractModel.WxQrMapRequest
    //            {
    //                MallID = param.MallID,
    //                isTemp = true,
    //                ExpireSeconds = expireSeconds,
    //                qbt = OPService.Enum.QrBusinessType.CardVoucher_Cat //待变更
    //            };
    //            bool isSuccessQrCode = true;

    //            var res = OPService.Client.APIClient.GetInstance.GetWxQr(request2);
    //            if (res.Code == OPService.Code.CodeEnum.Success)
    //            {
    //                var qrData = res.Data;
    //                entity.QrID = qrData.QrID;
    //                entity.QrString = qrData.QrString;
    //            }
    //            else
    //            {
    //                //这边重新做的逻辑是，当调用表哥那边的接口失败，显示直接领券跳转领券连接
    //                entity.QrID = Mc.Util.GUDIHelper.GetBy16();
    //                string site_MP_Coupon = System.Configuration.ConfigurationManager.AppSettings["Site_MP_Coupon"].Trim();
    //                string sendCoupon_MallcooCallback = System.Configuration.ConfigurationManager.AppSettings["SendCoupon_MallcooCallback"].Trim();
    //                entity.QrString = string.Format(site_MP_Coupon + param.MallID + sendCoupon_MallcooCallback, entity.QrID);

    //                //result.Code = ClientCode.APIClientCode.GetWXQrCodeFailure;
    //                //result.Message = ClientCode.APIClientCode.GetWXQrCodeFailure.Description();
    //                //isSuccessQrCode = false;
    //            }
    //            if (isSuccessQrCode)
    //            {
    //                await cocRepAsync.Insert_Async(entity: entity);
    //                #region 拼接返回数据
    //                GenerateCouponQRModel refModel = new GenerateCouponQRModel();
    //                refModel.ID = entity.ID;
    //                refModel.MallID = entity.MallID;
    //                refModel.QrID = entity.QrID;
    //                refModel.QrString = entity.QrString;
    //                refModel.CouponRecordList = selCouponRecordList;
    //                refModel.QrCodeValidity = dayTime;
    //                #endregion
    //                #region 如果是长效二维码生成发券记录
    //                if (param.IsLTQrCode)
    //                {
    //                    //查询记录是否已经生成过
    //                    bool isExists = await catSendRecordAsync.IsQrExists(mallid: param.MallID, freezeID: entity.ID);
    //                    if (!isExists)
    //                    {
    //                        #region 券模板
    //                        List<CardVoucherRule> ruleList = new List<CardVoucherRule>();
    //                        //券模板ID列表
    //                        //var cvrIDList = param.OptCouponList.Select(o => o.CVRID).ToList();
    //                        if (cvrIDList.Count > 0)
    //                        {
    //                            ruleList = await cvrRepAsync.GetCurrentUsableRule(cvrIDList);
    //                        }
    //                        #endregion
    //                        var currentDay = DateTime.Now;
    //                        var plusDay = currentDay.Month + "" + currentDay.Day + "" + currentDay.Hour + "" + currentDay.Minute + "" + currentDay.Second + "" + currentDay.Millisecond;
    //                        var groupNo = GetGroupData(Convert.ToInt64(plusDay));

    //                        foreach (var item in param.OptCouponList)
    //                        {
    //                            var cvrEn = ruleList.Find(x => x.ID == item.CVRID);
    //                            for (int i = 0; i < item.OptNumber; i++)
    //                            {
    //                                CatSendCouponRecord record = new CatSendCouponRecord()
    //                                {
    //                                    FreezeID = entity.ID,
    //                                    CatSendID = item.ID,
    //                                    CardVoucherRuleID = item.CVRID,
    //                                    CardVoucherRuleName = cvrEn == null ? "" : cvrEn.Name,
    //                                    CardVoucherRuleNO = cvrEn == null ? "" : cvrEn.RuleNo,
    //                                    MallID = param.MallID,
    //                                    NickName = "",
    //                                    OperateTime = DateTime.Now,
    //                                    ReceiveTime = DateTime.MinValue,
    //                                    OperatorID = param.UserID,
    //                                    OperatorName = param.UserName,
    //                                    SendCouponGroup = groupNo,
    //                                    SendCouponType = CatSendCouponType.LongTermQRCode,
    //                                    SendResult = "待领取",
    //                                    UserCard = "",
    //                                    UserPhone = "",
    //                                    VCode = "",
    //                                    Verification = param.IsSPMallUser ? VerificationType.MallVerification : VerificationType.ShopVerification,
    //                                    VerificationName = param.IsSPMallUser ? "商场" : param.ShopName,
    //                                    GUID = ""
    //                                };
    //                                await catSendRecordAsync.InsertAsync(record);
    //                            }
    //                        }
    //                    }
    //                }
    //                #endregion
    //                result.Code = ClientCode.APIClientCode.Success;
    //                result.Message = Code.Success.Description();
    //                result.Data = refModel;
    //                return result;
    //            }
    //            else
    //            {
    //                #region  调用微信失败 回滚冻结数据                    
    //                foreach (var item in list)
    //                {
    //                    await picmRepAsync.ReceiveCoupon(mallId: item.MallID, picmid: item.PICMID, storeCount: item.OptNumber, isReset: true);
    //                }
    //                return result;
    //                #endregion
    //            }
    //            #endregion
    //        }
    //        else
    //        {
    //            #region 冻结失败回滚数据 库存不足
    //            foreach (var item in list)
    //            {
    //                await picmRepAsync.ReceiveCoupon(mallId: item.MallID, picmid: item.PICMID, storeCount: item.OptNumber, isReset: true);
    //            }
    //            #endregion

    //            result.Code = ClientCode.APIClientCode.StockNotEnough;
    //            result.Message = ClientCode.APIClientCode.StockNotEnough.Description();
    //            return result;
    //        }
    //    }

    //    #region 发券分组组号

    //    /// <summary>
    //    /// 获取分组号码
    //    /// </summary>
    //    /// <param name="id"></param>
    //    /// <param name="baseNum"></param>
    //    /// <returns></returns>
    //    private string GetGroupData(long id, int baseNum = 10000000)
    //    {
    //        string idStr = id.ToString();
    //        var beDivided = id / baseNum;
    //        if (beDivided > 0)
    //        {
    //            idStr = (id - (beDivided * baseNum)).ToString();
    //        }
    //        var cover = "";
    //        if (idStr.Length < baseNum.ToString().Length)
    //        {
    //            string plusZero = "0";
    //            for (int i = idStr.Length; i < baseNum.ToString().Length; i++)
    //            {
    //                cover += plusZero;
    //            }
    //        }
    //        return Gethundigit(id) + GetTen(id) + Individual(id) + cover + idStr;
    //    }

    //    /// <summary>
    //    /// 取个位
    //    /// </summary>
    //    /// <param name="addCount"></param>
    //    /// <returns></returns>
    //    private string Individual(long addCount)
    //    {
    //        char startChar = 'A';
    //        long numb = addCount % 26;
    //        var getChar = Convert.ToChar(startChar + numb);
    //        return getChar.ToString();
    //    }

    //    /// <summary>
    //    /// 取十位数量
    //    /// </summary>
    //    /// <param name="addCount"></param>
    //    /// <returns></returns>
    //    private string GetTen(long addCount)
    //    {
    //        long numb = addCount / 26;
    //        return Individual(numb);
    //    }

    //    /// <summary>
    //    /// 取百位数
    //    /// </summary>
    //    /// <param name="addCount"></param>
    //    /// <returns></returns>
    //    private string Gethundigit(long addCount)
    //    {
    //        long numb = addCount / 676;
    //        return Individual(numb);
    //    }
    //    #endregion

    //    #endregion

    //    #endregion

    //    #region 显示发券二维码中券的详情

    //    /// <summary>
    //    /// 显示发券二维码中券的详情
    //    /// </summary>
    //    /// <returns></returns>
    //    public async Task<APIResponse<GetQRCouponListModel>> GetQRCouponList(GetQRCouponListParam param)
    //    {
    //        var result = new APIResponse<GetQRCouponListModel>();
    //        #region 参数是否正常
    //        if (param.ID < 1 || param.MallID < 1)
    //        {
    //            result.Code = ClientCode.APIClientCode.ParamError;
    //            result.Message = ClientCode.APIClientCode.ParamError.Description();
    //            return result;
    //        }
    //        #endregion
    //        #region 查询数据是否存在
    //        var findEn = await cocRepAsync.GetByID(param.ID, param.MallID);
    //        if (findEn == null)
    //        {
    //            result.Code = ClientCode.APIClientCode.DataIsNull;
    //            result.Message = ClientCode.APIClientCode.DataIsNull.Description();
    //            return result;
    //        }
    //        #endregion

    //        #region 使用类
    //        GetQRCouponListModel optCouponModel = new GetQRCouponListModel();
    //        optCouponModel.FreezeID = param.ID;
    //        List<GenerateCouponQREntity> list = new List<GenerateCouponQREntity>();
    //        GenerateCouponQREntity selCouponModel = null;
    //        #endregion

    //        #region 查询券数据
    //        var cvrList = new List<CardVoucherRule>();
    //        var cvridList = findEn.OptCouponList.Select(o => o.CVRID).ToList();
    //        if (cvridList.Count > 0)
    //        {
    //            cvrList = await cvrRepAsync.GetCurrentUsableRule(cvridList);
    //        }
    //        #endregion

    //        #region 返回选择数据
    //        foreach (var item in findEn.OptCouponList)
    //        {
    //            var ruleEn = cvrList.Find(x => x.ID == item.CVRID);
    //            selCouponModel = new GenerateCouponQREntity();
    //            if (ruleEn != null)
    //            {
    //                selCouponModel.CouponDesc = CouponBusiness.GetUseSpanDsc(ruleEn.IndateType, ruleEn.FixedDateBegin, ruleEn.FixedDateEnd, ruleEn.DelayEffectiveDays, ruleEn.DelayEffectiveTime, ruleEn.EffectiveDays, ruleEn.EffectiveTime, ruleEn.DateCycleType);
    //                selCouponModel.CVRName = ruleEn.Name;
    //                selCouponModel.Type = ruleEn.Type;
    //                selCouponModel.SubTitle = ruleEn.Subtitle;
    //            }
    //            selCouponModel.CVRID = item.CVRID;
    //            selCouponModel.PICMID = item.PutID;
    //            selCouponModel.PutCount = item.OptCount;
    //            list.Add(selCouponModel);
    //        }
    //        #endregion 
    //        optCouponModel.CouponRecordList = list;
    //        result.Data = optCouponModel;
    //        result.Code = ClientCode.APIClientCode.Success;// Code.Success;
    //        return result;
    //    }


    //    #endregion

    //    #region 查询用户信息

    //    /// <summary>
    //    /// 查询用户信息
    //    /// </summary>
    //    /// <param name="param"></param>
    //    /// <returns></returns>
    //    public async Task<APIResponse<QueryUserInfoModel>> QueryUserInfo(QueryUserInfoParam param)
    //    {
    //        var result = new APIResponse<QueryUserInfoModel>();
    //        //返回data数据
    //        var model = new QueryUserInfoModel();
    //        model.MallID = param.MallID;

    //        #region 判断参数
    //        if (param.MallID < 1 || (string.IsNullOrEmpty(param.CardNo) && string.IsNullOrEmpty(param.Mobile)))
    //        {
    //            result.Code = ClientCode.APIClientCode.ParamError;
    //            result.Message = ClientCode.APIClientCode.ParamError.Description();
    //            return result;
    //        }
    //        #endregion

    //        #region 通过手机号OR会员卡号查询
    //        var cardParam = new MallCardGetRequest
    //        {
    //            MallID = param.MallID,
    //        };

    //        ///如果是手机号 则先通过手机号查询 再查询卡号信息
    //        if (!string.IsNullOrEmpty(param.Mobile))
    //        {
    //            #region 如果是手机号 先通过手机号查询然后通过UID再去查卡号相关信息
    //            var userParam = new UserGetRequest
    //            {
    //                MallID = param.MallID,
    //                Mobile = param.Mobile
    //            };
    //            //手机号查询用户相关信息
    //            var cardNoResult = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(request: userParam);
    //            if (cardNoResult.Code != 1 || cardNoResult == null || cardNoResult.Data == null)
    //            {
    //                cardParam.CardNO = param.Mobile;
    //                var cardModel = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(request: cardParam);
    //                if (cardModel != null && cardModel.Data != null && cardModel.Code == 1)
    //                {
    //                    model.UserCard = cardModel.Data.CardNo;
    //                    model.UserCardTitle = cardModel.Data.CardTitle;
    //                    model.UserID = cardModel.Data.UID;
    //                    //model.UserName = cardModel.Data.UserName;
    //                    model.UserMobile = cardModel.Data.Mobile;
    //                }
    //                else
    //                {
    //                    result.Code = ClientCode.APIClientCode.DataIsNull;
    //                    result.Message = "手机号或会员卡号不存在";
    //                    return result;
    //                }
    //            }
    //            else
    //            {
    //                model.UserID = cardNoResult.Data.ID;
    //                model.UserName = cardNoResult.Data.NickName;
    //                if (!string.IsNullOrEmpty(cardNoResult.Data.UserName))
    //                {
    //                    model.UserName = model.UserName + "(" + cardNoResult.Data.UserName + ")";
    //                }
    //                model.UserMobile = cardNoResult.Data.Mobile;
    //                model.NickName = cardNoResult.Data.NickName;

    //                cardParam.UserID = cardNoResult.Data.ID;
    //                var cardModel = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(request: cardParam);
    //                if (cardModel != null && cardModel.Data != null && cardModel.Code == 1)
    //                {
    //                    model.UserCard = cardModel.Data.CardNo;
    //                    model.UserCardTitle = cardModel.Data.CardTitle;
    //                }
    //            }
    //            #endregion
    //        }
    //        else
    //        {
    //            cardParam.CardNO = param.CardNo;
    //            var cardModel = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(request: cardParam);
    //            if (cardModel != null && cardModel.Code == 1 && cardModel.Data != null)
    //            {
    //                model.UserCard = cardModel.Data.CardNo;
    //                model.UserCardTitle = cardModel.Data.CardTitle;
    //                model.UserID = cardModel.Data.UID;
    //                //model.UserName = cardModel.Data.UserName;
    //                //model.UserMobile = cardModel.Data.Mobile;
    //                var userParam = new UserGetRequest
    //                {
    //                    MallID = param.MallID,
    //                    UID = cardModel.Data.UID
    //                };
    //                //手机号查询用户相关信息
    //                var userResult = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(request: userParam);
    //                if (userResult != null && userResult.Code == 1 && userResult.Data != null)
    //                {
    //                    model.UserName = userResult.Data.NickName;
    //                    model.UserMobile = userResult.Data.Mobile;
    //                    if (!string.IsNullOrEmpty(userResult.Data.UserName))
    //                    {
    //                        model.UserName = model.UserName + "(" + userResult.Data.UserName + ")";
    //                    }
    //                    model.NickName = userResult.Data.NickName;
    //                }
    //            }
    //            else//通过卡号查询不到相关用户信息
    //            {
    //                result.Data = model;
    //                result.Code = ClientCode.APIClientCode.DataIsNull;
    //                result.Message = "手机号或者会员卡号不存在";
    //                return result;
    //            }
    //        }
    //        #endregion

    //        result.Data = model;
    //        result.Code = ClientCode.APIClientCode.Success;
    //        return result;
    //    }

    //    #endregion

    //    #region 确认发券

    //    #region 确认发券

    //    /// <summary>
    //    /// 确认发券,后面有时间在优化
    //    /// </summary>
    //    /// <param name="param"></param>
    //    /// <param name="isLapp">是否是轻应用前段调用</param>
    //    /// <returns></returns>
    //    public async Task<APIResponse<SendCatCouponModel>> SendCatCoupon(SendCatCouponParam param, bool isLapp)
    //    {
    //        var result = new APIResponse<SendCatCouponModel>();
    //        var returnModel = new SendCatCouponModel();
    //        int failCount = 0; int successCount = 0;
    //        List<ResetCatPutManagerEntity> resetList = new List<ResetCatPutManagerEntity>();
    //        ResetCatPutManagerEntity resetCatPutManager = null;
    //        List<long> usedCatSendID = new List<long>();//代码比较绕，此处存放的是已经使用的发券记录数据

    //        var recordList = new List<CatSendCouponRecord>();

    //        #region 判断参数

    //        if (param.MallID < 1 || param.ID < 1 || param.UserID < 1)
    //        {
    //            result.Code = ClientCode.APIClientCode.ParamError;
    //            result.Message = ClientCode.APIClientCode.ParamError.Description();
    //            return result;
    //        }

    //        //如果是轻应用端，则必须传GUID
    //        if (isLapp)
    //        {
    //            if (string.IsNullOrEmpty(param.GUID))
    //            {
    //                result.Code = ClientCode.APIClientCode.ParamError;
    //                result.Message = ClientCode.APIClientCode.ParamError.Description();
    //                return result;
    //            }
    //        }

    //        #endregion

    //        #region 取券数据

    //        var frozenEntity = await cocRepAsync.GetByID(param.ID, param.MallID);
    //        if (frozenEntity == null || frozenEntity.OptCouponList == null || frozenEntity.OptCouponList.Count < 1)
    //        {
    //            result.Code = ClientCode.APIClientCode.DataIsNull;
    //            result.Message = ClientCode.APIClientCode.DataIsNull.Description();
    //            return result;
    //        }

    //        param.IsSPMallUser = frozenEntity.ShopID < 1;
    //        //如果是C端轻应用，则判断是否已经领取过优惠券
    //        if (isLapp)
    //        {
    //            if (frozenEntity.IsSend)
    //            {
    //                result.Code = ClientCode.APIClientCode.QrCodeIsInvalid;
    //                result.Message = ClientCode.APIClientCode.QrCodeIsInvalid.Description();
    //                return result;
    //            }
    //            //如果是c端的请求，则将其操作人设置为冻结券的相关人员信息
    //            param.OperatorID = frozenEntity.Operator;
    //            param.OperatorName = frozenEntity.OperatName;
    //        }
    //        else//判断是否进行过指定用户发券
    //        {
    //            if (frozenEntity.IsSend && frozenEntity.SendWithUser)
    //            {
    //                result.Code = ClientCode.APIClientCode.FrozenEntityIsUsed;
    //                result.Message = ClientCode.APIClientCode.FrozenEntityIsUsed.Description();
    //                return result;
    //            }
    //        }

    //        //长效二维码在加入发券记录的时候，为修改记录，因为创建长效二维码的时候，会主动创建一个发券状态是带领取的券的状态
    //        if (frozenEntity.IsLongQRCode)
    //        {
    //            recordList = await catSendRecordAsync.GetListByFreezeID(param.MallID, frozenEntity.ID);
    //        }

    //        returnModel.FrozenID = param.ID;

    //        #region 取得模板信息数据

    //        var cvrList = new List<CardVoucherRule>();
    //        var cvridList = frozenEntity.OptCouponList.Select(o => o.CVRID).ToList();
    //        if (cvridList.Count > 0)
    //        {
    //            cvrList = await cvrRepAsync.GetCurrentUsableRule(cvridList);
    //        }

    //        #endregion

    //        var currentDay = DateTime.Now;
    //        var plusDay = currentDay.Month + "" + currentDay.Day + "" + currentDay.Hour + "" + currentDay.Minute + "" + currentDay.Second + "" + currentDay.Millisecond;
    //        var groupNo = GetGroupData(Convert.ToInt64(plusDay));

    //        #region 定义正确与错误返回列表信息
    //        var successResultList = new List<SendCouponItemDetailEntity>();
    //        var faileResultList = new List<SendCouponItemDetailEntity>();
    //        #endregion

    //        //把冻结状态改为已发放
    //        var finEn = await cocRepAsync.FindAndModifySendStatus(mallId: param.MallID, id: param.ID);
    //        if (!isLapp)
    //        {
    //            await cocRepAsync.ModifySendWithUser(mallId: param.MallID, id: param.ID);
    //        }
    //        if (finEn == null)//如果冻结的数据已经被撤销
    //        {
    //            var storeEnouchEntity = await StoreIsEnough(frozenEntity);
    //            if (storeEnouchEntity != null && storeEnouchEntity.ID < 1)
    //            {
    //                result.Code = ClientCode.APIClientCode.StockNotEnough;
    //                result.Message = ClientCode.APIClientCode.StockNotEnough.Description();
    //                return result;
    //            }
    //            //先把状态变为已发放
    //            await cocRepAsync.FindAndModifySendStatus(mallId: param.MallID, id: storeEnouchEntity.ID);
    //            await cocRepAsync.ModifySendStatus(mallId: param.MallID, id: frozenEntity.ID);
    //            if (!isLapp)
    //            {
    //                await cocRepAsync.ModifySendWithUser(mallId: param.MallID, id: frozenEntity.ID);
    //            }
    //        }

    //        /*新版发券接口的写法 begin */

    //        Dictionary<string, OPTUserInfo> dict = new Dictionary<string, OPTUserInfo>();//定义此模型，通过发券结果的tracing得到返回结果
    //        const int MAXLENGTH = 50;
    //        foreach (var opCoupon in frozenEntity.OptCouponList)
    //        {
    //            for (int i = 0; i < opCoupon.OptCount; i++)
    //            {
    //                string traceID = Mc.Util.GUDIHelper.GetBy16();
    //                dict.Add(traceID, new OPTUserInfo()
    //                {
    //                    optCoupon = opCoupon,
    //                    UserInfo = new SendCoupon_UserInfo()
    //                    {
    //                        BussinessID = param.ID.ToString(),
    //                        CardNo = param.CardNumber,
    //                        Mobile = param.PhoneNumber,
    //                        NickName = param.NickName,
    //                        PICMID = opCoupon.PutID,
    //                        TraceID = traceID,
    //                        UserID = param.UserID,
    //                        UserName = param.UserName
    //                    }
    //                });
    //            }
    //        }
    //        //转换模型成新版发券接口需要的模型数据.
    //        List<SendCoupon_UserInfo> userInfos = dict.Select(l => l.Value).Select(l => l.UserInfo).ToList();

    //        //进行分页发券，以MAXLENGTH为每页的页码
    //        int pageCount = (userInfos.Count() - 1) / MAXLENGTH + 1;
    //        for (int i = 0; i < pageCount; i++)//进行分页发券
    //        {
    //            string index = i.ToString();
    //            SendCouponParam newParam = new SendCouponParam()
    //            {
    //                MallID = param.MallID,
    //                ChangeChannel = CouponChangeChannelV2.MallManager,
    //                ChangePeople = param.OperatorName,
    //                ChangePeopleID = param.OperatorID,
    //                ChangePlatform = CouponChangePlatformV2.WiXin,
    //                IsAllSuccess = false,
    //                ReceiveState = ReceiveState.Receive,
    //                SendType = param.IsSPMallUser ? OperationMethod.Mall : OperationMethod.Shop,
    //                SendShopID = frozenEntity.ShopID,//param.ShopID ，c端可能那不多shopid，所以这边改成从optentity中取数据
    //                UserList = userInfos.Skip(i * MAXLENGTH).Take(MAXLENGTH).ToList(),
    //            };
    //            var sendCouponResult = await scService.SendCoupon(newParam);
    //            if (sendCouponResult.Code != ClientCode.APIClientCode.Success)//如果多券发放接口除了异常，则
    //            {
    //                result.Code = sendCouponResult.Code;
    //                result.Message = sendCouponResult.Message;//todo 发券结果失败之后处理
    //                continue;
    //            }

    //            //调用接口成功，里面每张券可能依然有失败情况
    //            foreach (var item in sendCouponResult.Data)
    //            {
    //                //取出来optCoupon
    //                if (!dict.ContainsKey(item.TraceID))
    //                {
    //                    continue;//应该不会有这种情况出现
    //                }
    //                var optuserinfo = dict[item.TraceID];

    //                //成功列表
    //                var successResult = new SendCouponItemDetailEntity();
    //                var cvrEn = cvrList.Find(x => x.ID == optuserinfo.optCoupon.CVRID);
    //                int optcount = 0;
    //                int successRuleCount = 0;//该模板信息发放成功的次数
    //                var sendResult = "成功";
    //                int descID = 0;
    //                int sendResultID = 1;// 1成功2：待领取3：放弃发券4：重复领取5：库存不足6：服务器错误 7:已达到当日领取上限 8:已达到该用户领取上限
    //                if (item.Code != ClientCode.APIClientCode.Success)//这张券发放失败
    //                {
    //                    switch (item.Code)
    //                    {
    //                        case ClientCode.APIClientCode.CouponReceive: sendResult = "重复领取"; sendResultID = 4; descID = 4; break;
    //                        case ClientCode.APIClientCode.UpdateEPGetFailure: sendResult = "重复领取"; sendResultID = 4; descID = 4; break;
    //                        case ClientCode.APIClientCode.UserGetInventoryShortage: sendResult = "已达到该用户领取上限"; sendResultID = 5; descID = 4; break;
    //                        case ClientCode.APIClientCode.UpdateEDGetFailure: descID = 5; sendResultID = 5; sendResult = "库存不足"; break;
    //                        case ClientCode.APIClientCode.EDGetInventoryShortage: descID = 4; sendResultID = 5; sendResult = "已达到当日领取上限"; break;
    //                        case ClientCode.APIClientCode.UserEDGetInventoryShortage: descID = 4; sendResultID = 5; sendResult = "已达到该用户在当日的领取上限"; break;
    //                        case ClientCode.APIClientCode.StockNotEnough: descID = 5; sendResultID = 5; sendResult = "库存不足"; break;
    //                        default: sendResultID = 6; sendResult = "服务器错误"; break;
    //                    }
    //                    var faileResult = new SendCouponItemDetailEntity()
    //                    {
    //                        CVRName = cvrEn == null ? "" : cvrEn.Name,
    //                        LogoList = CouponBusiness.GetLogos(cvrEn),
    //                        Desc = sendResult,
    //                        DescID = descID,
    //                        TermOfValidity = cvrEn == null ? "" : CouponBusiness.GetUseSpanDsc(cvrEn.IndateType, cvrEn.FixedDateBegin, cvrEn.FixedDateEnd, cvrEn.DelayEffectiveDays, cvrEn.DelayEffectiveTime, cvrEn.EffectiveDays, cvrEn.EffectiveTime, cvrEn.DateCycleType),
    //                        Type = cvrEn == null ? CardVoucherType.Coupon : cvrEn.Type,
    //                        TotalCount = 1,
    //                        SubTitle = cvrEn == null ? "" : (cvrEn.Subtitle ?? "")
    //                    };
    //                    faileResultList.Add(faileResult);
    //                    optcount++; failCount++;

    //                    //失败的同时，保存到对象中，，后面进行回滚
    //                    resetCatPutManager = new ResetCatPutManagerEntity();
    //                    resetCatPutManager.MallID = param.MallID;
    //                    resetCatPutManager.PutID = optuserinfo.optCoupon.PutID;
    //                    resetCatPutManager.ResetCount = 1;//由于本处是一张一张的券发放，所以此处是1
    //                    resetList.Add(resetCatPutManager);
    //                }
    //                else
    //                {
    //                    successCount++; successRuleCount++;
    //                    successResult.CVRName = cvrEn == null ? "" : cvrEn.Name;
    //                    successResult.LogoList = CouponBusiness.GetLogos(cvrEn);
    //                    successResult.Desc = "领取成功";
    //                    successResult.DescID = 3;
    //                    successResult.TermOfValidity = cvrEn == null ? "" : CouponBusiness.GetUseSpanDsc(cvrEn.IndateType, cvrEn.FixedDateBegin, cvrEn.FixedDateEnd, cvrEn.DelayEffectiveDays, cvrEn.DelayEffectiveTime, cvrEn.EffectiveDays, cvrEn.EffectiveTime, cvrEn.DateCycleType);
    //                    successResult.Type = cvrEn == null ? CardVoucherType.Coupon : cvrEn.Type;
    //                    successResult.TotalCount = 1;
    //                    successResult.SubTitle = cvrEn == null ? "" : (cvrEn.Subtitle ?? "");
    //                    successResultList.Add(successResult);
    //                }

    //                #region 存入操作历史

    //                ReceiveOrder recieveOrder = new ReceiveOrder()
    //                {
    //                    CardVoucherRuleID = cvrEn.ID,
    //                    Desc = sendCouponResult.Message,
    //                    EffectiveDesc = CouponBusiness.GetUseSpanDsc(cvrEn.IndateType, cvrEn.FixedDateBegin, cvrEn.FixedDateEnd, cvrEn.DelayEffectiveDays, cvrEn.DelayEffectiveTime, cvrEn.EffectiveDays, cvrEn.EffectiveTime, cvrEn.DateCycleType),
    //                    FreezeID = frozenEntity.ID,
    //                    GUID = param.GUID,
    //                    IsReceive = true,
    //                    MallID = param.MallID,
    //                    Type = cvrEn.Type,
    //                    UserID = param.UserID,

    //                };
    //                await receiveOdAsync.InsertAsync(recieveOrder);

    //                if (frozenEntity.IsLongQRCode)
    //                {
    //                    var carSendItem = recordList.First(l => l.CardVoucherRuleID == cvrEn.ID && !usedCatSendID.Contains(l.ID));
    //                    var filter = CatSendCouponRecordRespository.Filter.Eq(nameof(CatSendCouponRecord.ID), carSendItem.ID);
    //                    var update = CatSendCouponRecordRespository.Update
    //                        .Set(nameof(CatSendCouponRecord.SendResult), sendResult)
    //                        .Set(nameof(CatSendCouponRecord.NickName), param.NickName)
    //                        .Set(nameof(CatSendCouponRecord.UserCard), param.CardNumber)
    //                        .Set(nameof(CatSendCouponRecord.UserPhone), param.PhoneNumber)
    //                        .Set(nameof(CatSendCouponRecord.VCode), "")
    //                        .Set(nameof(CatSendCouponRecord.GUID), param.GUID)
    //                        .Set(nameof(CatSendCouponRecord.ReceiveTime), DateTime.Now);
    //                    await catSendRecordAsync.UpdateOneAsync(filter, update);
    //                    usedCatSendID.Add(carSendItem.ID);
    //                }
    //                else
    //                {
    //                    CatSendCouponRecord record = new CatSendCouponRecord()
    //                    {
    //                        FreezeID = frozenEntity.ID,
    //                        CatSendID = optuserinfo.optCoupon.CatSendID,
    //                        CardVoucherRuleID = optuserinfo.optCoupon.CVRID,
    //                        CardVoucherRuleName = cvrEn == null ? "" : cvrEn.Name,
    //                        CardVoucherRuleNO = cvrEn == null ? "" : cvrEn.RuleNo,
    //                        MallID = param.MallID,
    //                        NickName = param.NickName,
    //                        OperateTime = DateTime.Now,
    //                        ReceiveTime = DateTime.Now,
    //                        OperatorID = frozenEntity.Operator,
    //                        OperatorName = frozenEntity.OperatName,
    //                        SendCouponGroup = groupNo,
    //                        SendCouponType = isLapp ? CatSendCouponType.QrCode : CatSendCouponType.AppointUser,
    //                        SendResult = sendResult,
    //                        UserCard = param.CardNumber,
    //                        UserPhone = param.PhoneNumber,
    //                        VCode = "",
    //                        Verification = frozenEntity.IsSPMallUser ? VerificationType.MallVerification : VerificationType.ShopVerification,
    //                        VerificationName = frozenEntity.IsSPMallUser ? "商场" : frozenEntity.ShopName,
    //                        GUID = param.GUID,
    //                        Code = ((int)item.Code).ToString(),
    //                        Msg = sendResult,
    //                        SendResultID = sendResultID,
    //                    };
    //                    await catSendRecordAsync.InsertAsync(record);
    //                }

    //                #endregion
    //            }
    //        }
    //        /*新版发券接口的写法 end */

    //        #endregion

    //        #region  回滚发券失败冻结的库存

    //        if (resetList.Count > 0)
    //        {
    //            //此处合并resetList
    //            var tempResetList = new List<ResetCatPutManagerEntity>();
    //            foreach (var item in resetList)
    //            {
    //                if (tempResetList.Any(l => l.MallID == item.MallID && l.PutID == item.PutID))
    //                {
    //                    tempResetList.Where(l => l.MallID == item.MallID && l.PutID == item.PutID).First().ResetCount++;
    //                }
    //                else
    //                {
    //                    tempResetList.Add(item);
    //                }
    //            }

    //            //发券错误 回滚
    //            foreach (var item in tempResetList)
    //            {
    //                await picmRepAsync.ReceiveCoupon(mallId: item.MallID, picmid: item.PutID, storeCount: item.ResetCount, isReset: true);
    //            }
    //        }

    //        //成功的模型做整形，合并起来
    //        var tempSuccessResultList = new List<SendCouponItemDetailEntity>();
    //        if (isLapp)//如果是lapp请求，则拆分显示
    //        {
    //            tempSuccessResultList = successResultList;
    //        }
    //        else
    //        {
    //            foreach (var item in successResultList)
    //            {
    //                if (tempSuccessResultList.Any(l => l.CVRName == item.CVRName && l.Desc == item.Desc && l.DescID == item.DescID && l.SubTitle == item.SubTitle &&
    //                 l.TermOfValidity == item.TermOfValidity && l.Type == item.Type))
    //                {
    //                    tempSuccessResultList.Where(l => l.CVRName == item.CVRName && l.Desc == item.Desc && l.DescID == item.DescID && l.SubTitle == item.SubTitle &&
    //                 l.TermOfValidity == item.TermOfValidity && l.Type == item.Type).First().TotalCount++;
    //                }
    //                else
    //                {
    //                    tempSuccessResultList.Add(item);
    //                }
    //            }
    //        }

    //        #endregion

    //        returnModel.SuccessCount = successCount;
    //        returnModel.FaileCount = failCount;
    //        returnModel.SuccessList = tempSuccessResultList;
    //        returnModel.FaileList = faileResultList;
    //        result.Data = returnModel;
    //        result.Code = ClientCode.APIClientCode.Success;
    //        return result;
    //    }

    //    /// <summary>
    //    /// 临时内部类，保存批量发券的发券信息和冻结券的规则
    //    /// </summary>
    //    public class OPTUserInfo
    //    {
    //        /// <summary>
    //        /// 发券用户实体
    //        /// </summary>
    //        public SendCoupon_UserInfo UserInfo { get; set; }

    //        /// <summary>
    //        /// 冻结券信息
    //        /// </summary>
    //        public OptCoupon optCoupon { get; set; }
    //    }

    //    #endregion

    //    #region 判断库存是否足够

    //    /// <summary>
    //    /// 判断库存是否足够
    //    /// </summary>
    //    /// <param name="entity"></param>
    //    /// <returns></returns>
    //    private async Task<CatOptCoupon> StoreIsEnough(CatOptCoupon entity)
    //    {
    //        OptCoupon optEntity = null;
    //        List<OptCoupon> list = new List<OptCoupon>();
    //        bool isAllSuccess = true;
    //        #region 冻结库存
    //        foreach (var item in entity.OptCouponList)
    //        {
    //            var upEntity = await picmRepAsync.ReceiveCoupon(mallId: item.MallID, picmid: item.PutID, storeCount: item.OptCount);
    //            if (upEntity == null)
    //            {
    //                isAllSuccess = false;
    //                break;
    //            }
    //            else
    //            {
    //                optEntity = new OptCoupon();
    //                optEntity.CVRID = upEntity.CardVoucherRuleID;
    //                optEntity.MallID = item.MallID;
    //                optEntity.PutID = item.PutID;
    //                optEntity.OptCount = item.OptCount;
    //                list.Add(item);
    //            }
    //        }
    //        #endregion 
    //        if (!isAllSuccess)
    //        {
    //            #region 冻结失败回滚数据 库存不足
    //            foreach (var item in list)
    //            {
    //                await picmRepAsync.ReceiveCoupon(mallId: item.MallID, picmid: item.PutID, storeCount: item.OptCount, isReset: true);
    //            }
    //            #endregion
    //            return new CatOptCoupon();
    //        }
    //        else
    //        {
    //            CatOptCoupon catOptCoupon = new CatOptCoupon();
    //            catOptCoupon.EffectiveEndTime = DateTime.Now.AddMinutes(UnFreezeMinute);
    //            catOptCoupon.IsLongQRCode = false;
    //            catOptCoupon.IsSend = false;
    //            catOptCoupon.IsSPMallUser = entity.IsSPMallUser;
    //            catOptCoupon.MallID = entity.MallID;
    //            catOptCoupon.OperatName = entity.OperatName;
    //            catOptCoupon.Operator = entity.Operator;
    //            catOptCoupon.OperatTime = DateTime.Now;
    //            catOptCoupon.OptCouponList = entity.OptCouponList;
    //            catOptCoupon.OptCouponTotal = entity.OptCouponTotal;
    //            catOptCoupon.ShopName = entity.ShopName;
    //            catOptCoupon.Status = GrantStatus.FrozenIn;
    //            await cocRepAsync.Insert_Async(catOptCoupon);

    //            return catOptCoupon;
    //        }
    //    }

    //    #endregion

    //    #endregion

    //    #region 释放冻结库存

    //    /// <summary>
    //    /// 释放冻结库存
    //    /// </summary>
    //    /// <param name="param"></param>
    //    /// <returns></returns>
    //    public async Task<APIResponse> ReleaseCouponQR(ReleaseCouponQRParam param)
    //    {
    //        #region 参数是否正常

    //        APIResponse result = new APIResponse();
    //        if (param.ID < 1 || param.MallID < 1)
    //        {
    //            result.Code = ClientCode.APIClientCode.ParamError;
    //            result.Message = ClientCode.APIClientCode.ParamError.Description();
    //            return result;
    //        }

    //        #endregion

    //        #region 解冻库存
    //        CatOptCoupon frozenStockEn = await cocRepAsync.ModifyStatus(param.MallID, param.ID, GrantStatus.FrozenIn, GrantStatus.Normal);
    //        #endregion

    //        #region  返还库存

    //        if (frozenStockEn != null)
    //        {
    //            #region 如果是长效二维码则更改记录状态
    //            if (param.IsLongQrCode)
    //            {
    //                await catSendRecordAsync.ModifyRecordStatus(mallID: param.MallID, freezeID: param.ID, sendResult: "放弃发券");
    //            }
    //            #endregion 

    //            #region 返还库存
    //            foreach (var item in frozenStockEn.OptCouponList)
    //            {
    //                await picmRepAsync.ReceiveCoupon(mallId: item.MallID, picmid: item.PutID, storeCount: item.OptCount, isReset: true);
    //            }
    //            #endregion
    //        }

    //        result.Code = ClientCode.APIClientCode.Success;
    //        result.Message = ClientCode.APIClientCode.Success.Description();
    //        return result;

    //        #endregion 
    //    }

    //    #endregion

    //    #region 扫一扫回调

    //    /// <summary>
    //    /// 扫一扫回调
    //    /// </summary>
    //    /// <param name="param"></param>
    //    /// <param name="article"></param>
    //    /// <param name="guid"></param>
    //    /// <returns></returns>
    //    public async Task<APIResponse<WXCallbackToSendCouponModel>> WXCallbackToCatManager(
    //        WXCallbackToCatManagerParam param, ArticleCatManagerEntity article, string guid)
    //    {
    //        var result = new APIResponse<WXCallbackToSendCouponModel>();

    //        #region 判断参数

    //        if (param.MallID < 1)
    //        {
    //            result.Code = ClientCode.APIClientCode.ParamError;
    //            result.Message = ClientCode.APIClientCode.ParamError.Description();
    //            return result;
    //        }

    //        #endregion

    //        #region 判断数据是否已经存在

    //        var frozenEntity = await cocRepAsync.GetByQrID(param.QrID);
    //        if (frozenEntity == null)
    //        {
    //            result.Code = ClientCode.APIClientCode.DataIsNull;
    //            result.Message = ClientCode.APIClientCode.DataIsNull.Description();
    //            return result;
    //        }

    //        #endregion

    //        #region 组装返回数据
    //        var wxctscm = new WXCallbackToSendCouponModel();
    //        article.Url = string.Format(article.Url, frozenEntity.ID, guid);
    //        wxctscm.ArticleList.Add(article);
    //        result.Code = ClientCode.APIClientCode.Success;
    //        result.Message = ClientCode.APIClientCode.Success.Description();
    //        result.Data = wxctscm;

    //        #endregion 

    //        return result;
    //    }
    //    #endregion

    //    #region 轻应用端获取优惠券列表

    //    /// <summary>
    //    /// 轻应用端获取优惠券列表
    //    /// </summary>
    //    /// <param name="param"></param>
    //    /// <returns></returns>
    //    public async Task<APIResponse<WXReceiveListModel>> GetRecieveCatCouponList(GetRecieveCatCouponListParam param)
    //    {
    //        var result = new APIResponse<WXReceiveListModel>();

    //        #region 判断参数
    //        if (param.MallID < 1 || param.ID < 1)
    //        {
    //            result.Code = ClientCode.APIClientCode.ParamError;
    //            result.Message = ClientCode.APIClientCode.ParamError.Description();
    //            return result;
    //        }
    //        #endregion

    //        #region 查询数据
    //        var frozenEntity = await cocRepAsync.GetByID(param.ID, param.MallID);
    //        if (frozenEntity == null || frozenEntity.OptCouponList.Count < 1)
    //        {
    //            result.Code = ClientCode.APIClientCode.DataIsNull;
    //            result.Message = ClientCode.APIClientCode.DataIsNull.Description();
    //            return result;
    //        }
    //        #endregion

    //        #region 取得模板信息数据
    //        var cvrList = new List<CardVoucherRule>();
    //        var cvridList = frozenEntity.OptCouponList.Select(o => o.CVRID).ToList();
    //        if (cvridList.Count > 0)
    //        {
    //            cvrList = await cvrRepAsync.GetCurrentUsableRule(cvridList);
    //        }
    //        #endregion

    //        #region 拼接返回数据
    //        var receiveOrderList = await receiveOdAsync.GetList_Async(mallID: param.MallID, userID: 0, freezeID: param.ID);

    //        WXReceiveListModel receiveModel = new WXReceiveListModel();
    //        receiveModel.ID = param.ID;
    //        receiveModel.MallID = param.MallID;
    //        receiveModel.UserID = param.UID;
    //        List<WXCouponRecordEntity> list = new List<WXCouponRecordEntity>();
    //        WXCouponRecordEntity model = null;
    //        foreach (var item in frozenEntity.OptCouponList)
    //        {
    //            var cvrEn = cvrList.Find(x => x.ID == item.CVRID);
    //            string userSpanDesc = CouponBusiness.GetUseSpanDsc(cvrEn.IndateType, cvrEn.FixedDateBegin, cvrEn.FixedDateEnd, cvrEn.DelayEffectiveDays, cvrEn.DelayEffectiveTime, cvrEn.EffectiveDays, cvrEn.EffectiveTime, cvrEn.DateCycleType);
    //            List<string> logoList = CouponBusiness.GetLogos(cvrEn);
    //            if (receiveOrderList != null && receiveOrderList.Count > 0)
    //            {
    //                #region 已经领取
    //                receiveModel.IsReceived = true;
    //                if (param.UID > 0)
    //                {
    //                    var receiveList = receiveOrderList.FindAll(x => x.UserID == param.UID);
    //                    foreach (var item1 in receiveList)
    //                    {
    //                        model = new WXCouponRecordEntity();
    //                        model.CouponDesc = userSpanDesc;
    //                        model.LogoList = logoList;
    //                        model.CVRID = item.CVRID;
    //                        model.CVRName = cvrEn.Name;
    //                        model.PICMID = item.PutID;
    //                        model.PutCount = 1;
    //                        model.Type = cvrEn.Type;
    //                        model.SubTitle = string.IsNullOrEmpty(cvrEn.Subtitle) ? "" : cvrEn.Subtitle;
    //                        model.WXReceiveStateDesc = item1.Desc; //领取状态描述
    //                        list.Add(model);
    //                    }
    //                }
    //                else
    //                {
    //                    for (var i = 0; i < item.OptCount; i++)
    //                    {
    //                        model = new WXCouponRecordEntity();
    //                        model.CouponDesc = userSpanDesc;
    //                        model.LogoList = logoList;
    //                        model.CVRID = item.CVRID;
    //                        model.CVRName = cvrEn.Name;
    //                        model.PICMID = item.PutID;
    //                        model.PutCount = 1;
    //                        model.Type = cvrEn.Type;
    //                        model.SubTitle = string.IsNullOrEmpty(cvrEn.Subtitle) ? "" : cvrEn.Subtitle;
    //                        model.WXReceiveStateDesc = "未领取";
    //                        list.Add(model);
    //                    }
    //                }
    //                #endregion
    //            }
    //            else
    //            {
    //                #region 未领取
    //                receiveModel.IsReceived = false;
    //                for (var i = 0; i < item.OptCount; i++)
    //                {
    //                    model = new WXCouponRecordEntity();
    //                    model.CouponDesc = userSpanDesc;
    //                    model.LogoList = logoList;
    //                    model.CVRID = item.CVRID;
    //                    model.CVRName = cvrEn.Name;
    //                    model.PICMID = item.PutID;
    //                    model.SubTitle = string.IsNullOrEmpty(cvrEn.Subtitle) ? "" : cvrEn.Subtitle;
    //                    model.PutCount = 1;
    //                    model.Type = cvrEn.Type;
    //                    model.WXReceiveStateDesc = "未领取";
    //                    list.Add(model);
    //                }
    //                #endregion 
    //            }
    //        }

    //        receiveModel.RefCouponRecordList = list;
    //        result.Data = receiveModel;
    //        result.Code = ClientCode.APIClientCode.Success;

    //        #endregion

    //        return result;
    //    }

    //    #endregion
    //}

}
