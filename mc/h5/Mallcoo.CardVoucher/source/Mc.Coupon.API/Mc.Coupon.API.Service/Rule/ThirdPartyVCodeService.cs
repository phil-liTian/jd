using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
using Mc.Coupon.API.ContractModel;
using Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon;
using Mc.Coupon.API.ContractModel.DTO.V1.Rule;
using Mc.Coupon.API.Repository;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Mc.Coupon.API.Service.Rule
{
    /// <summary>
    /// 第三方券码 Service
    /// </summary>
    public class ThirdPartyVCodeService
    {
        #region GetInstance
        private static Lazy<ThirdPartyVCodeService> _lazy = new Lazy<ThirdPartyVCodeService>(() => { return new ThirdPartyVCodeService(); });
        public static ThirdPartyVCodeService GetInstance
        {
            get
            {
                return _lazy.Value;
            }
        }
        private ThirdPartyVCodeService() { }
        #endregion

        #region 初始化
        /// <summary>
        /// 券模板信息-异步仓储
        /// </summary>
        private CardVoucherRuleRepositoryAsync cvrRepAsync = RepositoryContainer.Resolve<CardVoucherRuleRepositoryAsync>();
        /// <summary>
        /// 第三方券码-异步仓储
        /// </summary>
        private ThirdPartyVCodeRepositoryAsync tpVCodeRepAsync = RepositoryContainer.Resolve<ThirdPartyVCodeRepositoryAsync>();
        #endregion

        #region 批量导入第三方券码到数据库中
        /// <summary>
        /// 批量新增第三方券码到数据库中
        /// </summary>
        /// <param name="request">请求参数</param>
        /// <param name="ThirdPartyVCodeAddMaxCount">一次最多支持导入的券码数量</param>
        /// <returns></returns>
        public async Task<APIResponse<ThirdVCodeBatchAddModel>> ThirdVCodeBatchAdd(ThirdVCodeBatchAddParam request, int ThirdPartyVCodeAddMaxCount)
        {
            #region 入参校验
            APIResponse<ThirdVCodeBatchAddModel> response = CheckRequestByThirdVCodeAdd(request, ThirdPartyVCodeAddMaxCount);
            if (response.Code != ClientCode.APIClientCode.Success)
            {
                return response;
            }
            #endregion
            
            #region 获取对应券模板实体 并 验证数据有效性
            CardVoucherRule cvr = await CardVoucherRuleService.GetInstance.GetByRuleNoOrID(request.MallID, request.CardVoucherRuleID, request.CardVoucherRuleNo);
            if (cvr == null || cvr.ID <= 0)
            {
                response.Code = ClientCode.APIClientCode.DataError;
                response.Message = response.Code.Description();
                return response;
            }
            //非使用第三方券码的券模板，无法导入第三方券码
            if (!cvr.IsThirdVCode)
            {
                response.Code = ClientCode.APIClientCode.NotThirdPartyCouponCanNotImportThirdVCode;
                response.Message = response.Code.Description();
                return response;
            }
            #endregion

            response.Data = new ThirdVCodeBatchAddModel
            {
                //失败的券码集合
                FailureList = new List<FailVCode>(),
                //原始的总数据数量
                SumCount = request.VCodeList.Count
            };

            #region 去重处理
            request.VCodeList = RemoveVCodeRepetition(request.VCodeList, response.Data.FailureList);
            #endregion

            //存储重复数据的集合
            List<VCode> repeatList = new List<VCode>();
            DateTime InsertTime = DateTime.Now;

            #region 生成批次编号
            Random random = new Random(unchecked((int)DateTime.Now.Ticks));
            string batchNumber = string.Format("{0}{1}{2}{3}", request.OperateID, cvr.ID, InsertTime.ToString("yyyyMMdd"), random.Next());
            #endregion

            #region 将第三方券码新增到数据库中
            foreach (var item in request.VCodeList)
            {
                if (string.IsNullOrEmpty(item.Code))
                {
                    response.Data.FailureList.Add(new FailVCode() { VCode = item, Message = "券码为空" });
                    continue;
                }
                if (!CardVoucher.API.Business.CouponBusiness.VCodeFormatCheck(item.Code))
                {
                    response.Data.FailureList.Add(new FailVCode() { VCode = item, Message = "券码格式不符合要求" });
                    continue;
                }
                try
                {
                    #region 将券码保存到第三方券码表中
                    ThirdPartyVCode tpcv = new ThirdPartyVCode
                    {
                        BatchNumber = batchNumber,
                        CardVoucherRuleID = cvr.ID,
                        ImportID = request.OperateID,
                        ImportName = request.OperateName,
                        ImportTime = InsertTime,
                        MallID = request.MallID,
                        RuleNo = cvr.RuleNo,
                        UseState = UseCouponState.Normal,
                        VCode = item.Code,
                        State = State.Normal,
                        Type = cvr.Type
                    };
                    bool result = await tpVCodeRepAsync.Add(tpcv);
                    if (!result)
                    {
                        response.Data.FailureList.Add(new FailVCode() { VCode = item, Message = string.Format("抱歉，该券码已存在") });
                        continue;
                    }
                    #endregion
                    //新增成功，成功数量 +1
                    response.Data.SuccessCount++;
                }
                catch (Exception ex)
                {
                    //如果新增报错了，则基本上是因为数据库中已经有该VCode，从而触发了主键索引
                    repeatList.Add(item);
                    response.Data.FailureList.Add(new FailVCode() { VCode = item, Message = string.Format("抱歉，该券码已存在[{0}]", ex.Message) });
                }
            }
            #endregion

            #region 循环判断已经存在的数据是否为已删除的，如果是则进行恢复
            foreach (var item in repeatList)
            {
                var tpvc = await tpVCodeRepAsync.RecoveryDeleteVCode(cvr.ID, request.MallID, item.Code, request.OperateID, request.OperateName);
                if (tpvc != null && !string.IsNullOrWhiteSpace(tpvc.ID))
                {
                    response.Data.SuccessCount++;
                    //如果有值，则表示该VCode恢复成功，可以当作成功新增的VCode,也将其从错误的VCode集合中剔除掉
                    //因为 catch 中是同一个对象，所以此处用 x.VCode == item 来将该对象删除
                    var failCode = response.Data.FailureList.FirstOrDefault(x => x.VCode == item);
                    if (failCode != null)
                    {
                        response.Data.FailureList.Remove(failCode);
                    }
                }
            }
            #endregion

            //导入失败数量 = 错误数量
            response.Data.FailureCount = response.Data.FailureList.Count;

            //判断是否需要进行库存操作（最终成功新增到数据库中的数量，同时也是对应券模板需要增加的库存）
            if (response.Data.SuccessCount > 0)
            {
                var data = await cvrRepAsync.OperatingStoreCount(cvr.ID, response.Data.SuccessCount, request.MallID, request.OperateID, request.OperateName);
                //判断库存是否操作失败
                if (data == null || data.ID <= 0)
                {
                    response.Code = ClientCode.APIClientCode.ImportSuccessStoreCountUpdateFailure;
                    response.Message = response.Code.Description();
                    return response;
                }
            }

            return response;
        }

        #region 第三方券码导入接口 - 入参校验
        /// <summary>
        /// 第三方券码导入接口 - 入参校验
        /// </summary>
        /// <param name="request">请求参数</param>
        /// <param name="ThirdPartyVCodeAddMaxCount">一次最多支持导入的券码数量</param>
        /// <returns></returns>
        private APIResponse<ThirdVCodeBatchAddModel> CheckRequestByThirdVCodeAdd(ThirdVCodeBatchAddParam request, int ThirdPartyVCodeAddMaxCount)
        {
            APIResponse<ThirdVCodeBatchAddModel> response = new APIResponse<ThirdVCodeBatchAddModel>();

            if (request == null || request.MallID <= 0 || request.OperateID <= 0 || string.IsNullOrWhiteSpace(request.OperateName)
                || request.VCodeList == null || request.VCodeList.Count == 0 || (request.CardVoucherRuleID <= 0 && string.IsNullOrWhiteSpace(request.CardVoucherRuleNo)))
            {
                response.Code = ClientCode.APIClientCode.ParamError;
                response.Message = response.Code.Description();
                return response;
            }
            request.VCodeList = request.VCodeList.Where(x => x != null && !string.IsNullOrWhiteSpace(x.Code)).ToList();
            if (request.VCodeList.Count == 0)
            {
                response.Code = ClientCode.APIClientCode.ParamError;
                response.Message = response.Code.Description();
                return response;
            }
            //限制数量验证
            if (request.VCodeList.Count > ThirdPartyVCodeAddMaxCount)
            {
                response.Code = ClientCode.APIClientCode.DataOverflow;
                response.Message = string.Format("{0}[限制数量：{1}]", response.Code.Description(), ThirdPartyVCodeAddMaxCount);
                return response;
            }

            return response;
        }
        #endregion

        #region 第三方券码导入接口 - 去除重复券码
        /// <summary>
        /// 第三方券码导入接口 - 去除重复券码
        /// </summary>
        /// <param name="vcodeList">接口入参券码</param>
        /// <param name="failureList">异常券码集合</param>
        /// <returns></returns>
        private List<VCode> RemoveVCodeRepetition(List<VCode> vcodeList, List<FailVCode> failureList)
        {
            Dictionary<string, VCode> vCodeDic = new Dictionary<string, VCode>();
            List<VCode> newVCodeList = new List<VCode>();
            foreach (var vCodeItem in vcodeList)
            {
                if (vCodeDic.ContainsKey(vCodeItem.Code))
                {
                    failureList.Add(new FailVCode() { VCode = vCodeItem, Message = "券码重复" });
                    continue;
                }
                vCodeDic.Add(vCodeItem.Code, vCodeItem);
                newVCodeList.Add(vCodeItem);
            }
            vCodeDic = null;
            return newVCodeList;


            ////去重
            //request.VCodeList = request.VCodeList.Where((x, i) => request.VCodeList.FindIndex(z => z.Code == x.Code) == i).ToList();
        }
        #endregion

        #endregion

        #region 根据第三方券码，批量获取其对应的券ID信息
        /// <summary>
        /// 根据第三方券码，批量获取其对应的券ID信息
        /// </summary>
        /// <param name="request">接口入参</param>
        /// <returns></returns>
        public async Task<APIResponse<List<GetTPVCodeInfoListModel>>> GetTPVCodeInfoList(GetTPVCodeInfoListParam request)
        {
            APIResponse<List<GetTPVCodeInfoListModel>> response = new APIResponse<List<GetTPVCodeInfoListModel>>();

            #region 基础参数校验
            if (request == null || request.MallID <= 0 || request.VCodeList == null || request.VCodeList.Count == 0)
            {
                response.Code = ClientCode.APIClientCode.ParamError;
                response.Message = response.Code.Description();
                return response;
            }
            #endregion

            List<ThirdPartyVCode> tpVCodeList = await tpVCodeRepAsync.GetListVCodes(request.MallID, request.VCodeList);
            if (tpVCodeList == null || tpVCodeList.Count == 0)
            {
                response.Code = ClientCode.APIClientCode.DataIsNull;
                response.Message = response.Code.Description();
                return response;
            }

            #region 结果集拼接
            response.Data = Mc.Util.ModelConverter.ConvertObject<List<ThirdPartyVCode>, List<GetTPVCodeInfoListModel>>(tpVCodeList);
            #endregion

            return response;
        }
        #endregion

    }
}
