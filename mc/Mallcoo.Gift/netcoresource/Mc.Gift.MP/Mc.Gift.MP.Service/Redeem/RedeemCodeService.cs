using EmitMapper;
using Mc.Gift.MP.ContractModel.Base;
using Mc.Gift.MP.ContractModel.Redeem.Model;
using Mc.Gift.MP.ContractModel.Redeem.Request;
using Mc.Redeem.Entity;
using Mc.Redeem.Enum;
using Mc.Redeem.MP.Repository;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Gift.MP.Service.Redeem
{
    public class RedeemCodeService : BaseService
    {

        RedeemCodeRepo redeemCodeRepo;
        RedeemCodeConfigRepo redeemCodeConfigRepo;
        VoucherCodeRepo voucherCodeRepo;
        public RedeemCodeService(RedeemCodeRepo _redeemCodeRepo, RedeemCodeConfigRepo _redeemCodeConfigRepo, VoucherCodeRepo _voucherCodeRepo)
        {
            redeemCodeRepo = _redeemCodeRepo;
            redeemCodeConfigRepo = _redeemCodeConfigRepo;
            voucherCodeRepo = _voucherCodeRepo;
        }
        #region 兑换码列表

        public async Task<BasePageResponse<RedeemCodeModel>> GetRedeemCodePageList(RedeemCodePageRequest request)
        {
            var listRes = redeemCodeRepo.GetList(request.MallID, request.Title, request.Provider, request.ExportCodeStatus, request.PageIndex, request.PageSize);
           var countRes = redeemCodeRepo.GetListCount(request.MallID, request.Title, request.Provider, request.ExportCodeStatus);
            await Task.WhenAll(listRes, countRes);
            return new BasePageResponse<RedeemCodeModel>()
            {
                Data = ObjectMapperManager.DefaultInstance.GetMapper<List<RedeemCode>, List<RedeemCodeModel>>().Map(listRes.Result),
                Count = countRes.Result
            };
        }
        #endregion

        #region 新增或编辑
        /// <summary>
        /// 新增或编辑
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="ID"></param>
        /// <returns></returns>
        public async Task<BaseResponse<RedeemCodeModel>> GetRedeemCodeInfo(BaseIDRequest request)
        {
            RedeemCode model = new RedeemCode();
            model.MallID = request.MallID;
            if (request.ID>0)
            {
                model = await redeemCodeRepo.GetRedeemCodeDetail(request.ID);
            }
            return new BaseResponse<RedeemCodeModel>()
            {
                Data = ObjectMapperManager.DefaultInstance.GetMapper<RedeemCode, RedeemCodeModel>().Map(model),
            };
        }

        /// <summary>
        /// 保存
        /// </summary>
        /// <param name="postData"></param>
        /// <returns></returns>
        public async Task<BaseResponse<RedeemCodeModel>> UpdateRedeemCode(UpdateRedeemCodeRequest request)
        {
            try
            {
                var model = ObjectMapperManager.DefaultInstance.GetMapper<UpdateRedeemCodeRequest, RedeemCode>().Map(request);
                var IsInputCoupon = true;
                if (request.RedeemType != RedeemType.Coupon)
                {
                    IsInputCoupon = false;
                }
                if (request.ID > 0)// 编辑
                {
                    var redeemCode = await redeemCodeRepo.GetRedeemCodeDetail(request.ID);
                    if (redeemCode == null)
                    {
                        return new BaseResponse<RedeemCodeModel>()
                        {
                            Code=0,
                            Message= "参数错误，不存在该数据"
                        };
                    }
                    if (redeemCode.ExportCodeStatus == Mc.Redeem.Enum.ExportCodeStatus.Exported)
                    {
                        return new BaseResponse<RedeemCodeModel>()
                        {
                            Code = 0,
                            Message = "兑换码已导出，不可编辑"
                        };
                    }
                    if (request.RedeemType == RedeemType.Coupon && redeemCode.RedeemType == RedeemType.Coupon)
                    {//如果之前是券，现在也是券
                        if (request.RedeemVoucher.VoucherRuleID == redeemCode.RedeemVoucher.VoucherRuleID)
                        {
                            IsInputCoupon = false;
                        }
                        if (request.Count - redeemCode.Count != 0)// 修改数量
                        {
                            var voucherRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.PutInCouponBatch(new Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponsParam
                            {
                                UpdatePutInCoupon = new List<Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponEntity> {
                                new Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponEntity {
                                    CardVoucherRuleID = redeemCode.RedeemVoucher.VoucherRuleID,
                                    IsEDMaxGetInfinite = true,
                                    IsEPMaxGetInfinite = true,
                                    ID =redeemCode.RedeemVoucher.PutInVoucherID,
                                    StoreCount = request.Count - redeemCode.Count,
                                    ThirdPartyID = request.ID,
                                    ThirdPartyName=request.Title,
                                    ThirdPartyItemID=""
                                }
                            },
                                MallID = request.MallID,
                                UserID = CurrentUser.UserId,
                                UserName = CurrentUser.UserName
                            });
                            if (voucherRes.Code != Coupon.API.ClientCode.APIClientCode.Success)
                            {
                                return new BaseResponse<RedeemCodeModel>()
                                {
                                    Code = 0,
                                    Message = "投放库存修改失败"
                                };
                            }
                        }
                    }
                    redeemCode.Title = request.Title;
                    redeemCode.Provider = request.Provider;
                    redeemCode.RedeemType = request.RedeemType;
                    redeemCode.Count = request.Count;
                    redeemCode.RedeemVoucher = ObjectMapperManager.DefaultInstance.GetMapper<RedeemVoucherModel, RedeemVoucher>().Map(request.RedeemVoucher);
                    redeemCode.RedeemLink = ObjectMapperManager.DefaultInstance.GetMapper<RedeemLinkModel, RedeemLink>().Map(request.RedeemLink);
                    redeemCode.UpdatorID = CurrentUser.UserId;
                    redeemCode.Updator = CurrentUser.UserName;
                    redeemCode.UpdateTime = DateTime.Now;
                    redeemCodeRepo.UpdateRedeemCode(redeemCode);
                    model = redeemCode;
                }
                else
                {
                    request.Status = Mall.Enum.Status.Normal;
                    model.Creator = CurrentUser.UserName;
                    model.CreatorID = CurrentUser.UserId;
                    model.CreateTime = DateTime.Now;
                    model.UpdateTime = DateTime.Now;
                    model.ExportCodeStatus = ExportCodeStatus.NotGenerat;
                    await redeemCodeRepo.InsertAsync(model);
                }
                if (IsInputCoupon)
                {
                    // 初始化投放券
                    var CardVoucherRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.PutInCouponBatch(new Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponsParam
                    {
                        AddPutInCoupon = new List<Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponEntity> {
                                new Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponEntity {
                                    CardVoucherRuleID = model.RedeemVoucher.VoucherRuleID,
                                    IsEPMaxGetInfinite = true,
                                    IsEDMaxGetInfinite = true,
                                    PutInChannelID = 13,
                                    StoreCount = model.Count,
                                    Type = Mc.CouponCenter.Enum.CardVoucherType.ExchangeVoucher,
                                    ThirdPartyID = model.ID,
                                    ThirdPartyName=model.Title,
                                    ThirdPartyItemID=""
                                }
                            },
                        MallID = model.MallID,
                        UserID = CurrentUser.UserId,
                        UserName = CurrentUser.UserName
                    });

                    string error = "";
                    if (CardVoucherRes.Code == Coupon.API.ClientCode.APIClientCode.Success)
                    {
                        var voucher = CardVoucherRes.Data.ItemResult[model.ID.ToString()];
                        model.RedeemVoucher.PutInVoucherID = voucher.PutInID;
                        model.RedeemVoucher.PutInCount = model.Count;// 投放券数量
                        model.RedeemVoucher.RemainCount = model.RedeemVoucher.AvailableCount - model.Count;
                    }
                    else
                    {
                        model.Status = Mall.Enum.Status.Deleted;
                        error = CardVoucherRes.Message;
                        await redeemCodeRepo.UpdateRedeemCode(model);
                        return new BaseResponse<RedeemCodeModel>()
                        {
                            Code = 0,
                            Message = CardVoucherRes.Message
                        };
                    }
                    await redeemCodeRepo.UpdateRedeemCode(model);
                }
                return new BaseResponse<RedeemCodeModel>()
                {
                    Code = 1,
                    Data= ObjectMapperManager.DefaultInstance.GetMapper<RedeemCode, RedeemCodeModel>().Map(model)
                };
            }
            catch (Exception ex)
            {
                return new BaseResponse<RedeemCodeModel>()
                {
                    Code = 0,
                    Message = ex.Message
                };
            }
        }
        #endregion


        #region 兑换码导出
        ///// <summary>
        ///// 兑换码导出
        ///// </summary>
        ///// <param name="mallID"></param>
        ///// <param name="ID"></param>
        ///// <returns></returns>
        //public async Task<FileResult> Export(long mallID, long ID)
        //{
        //    try
        //    {
        //        #region 异步生成券码
        //        await VoucherCodeBusiness.GenerateCode(ID);
        //        #endregion

        //        DataTable dt = new DataTable();
        //        dt.Columns.Add("兑换码", typeof(string));
        //        var model = await RedeemCodeBusiness.GetRedeemCodeDetail(ID);

        //        var codeListCount = await VoucherCodeBusiness.VoucherCodeListCount(mallID, model.ID);
        //        if (codeListCount > 0)
        //        {
        //            int count = (int)codeListCount / 100 + 1;// 分页
        //            for (var index = 1; index < (count + 1); index++)
        //            {
        //                var codeList = await VoucherCodeBusiness.GetVoucherCodeList(mallID, model.ID, index, 100);
        //                if (codeList != null && codeList.Count > 0)
        //                {
        //                    // 已生成券码
        //                    var hasCodeList = codeList.Where(e => !string.IsNullOrEmpty(e.Code)).Select(e => e.Code).ToList();
        //                    // 未生成券码
        //                    var noCodeList = codeList.Where(e => string.IsNullOrEmpty(e.Code)).ToList();
        //                    if (noCodeList != null && noCodeList.Count() > 0)
        //                    {
        //                        // 生成券码
        //                        var word8CodeResponse = await Mc.UniqueCode.Client.UniqueCodeAPIClient.GetInstance.GetManayWord8ByIDsAsync(UniqueCode.Client.UCodeType.RedeemCode, noCodeList.Select(e => e.ID).ToList<long>());
        //                        if (word8CodeResponse.Code == UniqueCode.Code.CodeEnum.Success)
        //                        {
        //                            hasCodeList.AddRange(word8CodeResponse.Data.Values);
        //                            foreach (var word8Code in word8CodeResponse.Data)
        //                            {
        //                                await VoucherCodeBusiness.UpdateVoucherCodeVCode(word8Code.Key, word8Code.Value);
        //                            }
        //                        }
        //                        else
        //                        {
        //                            return null;
        //                        }
        //                    }
        //                    foreach (var vCode in hasCodeList)
        //                    {
        //                        DataRow dr = dt.NewRow();
        //                        dr["兑换码"] = vCode;
        //                        dt.Rows.Add(dr);
        //                    }
        //                }
        //            }
        //        }
        //        // 数量校验
        //        if (dt.Rows.Count < model.Count)
        //        {
        //            return null;
        //        }
        //        var sheet = ExcelUtil.ExportWorkbook(dt/* model.Title+"_"+ DateTime.Now.ToString("yyyyMMdd")*/);
        //        // 修改兑换码导出状态
        //        await RedeemCodeBusiness.UpdateRedeemCodeExportStatus(ID, ExportCodeStatus.Exported);
        //        // 写入到客户端 
        //        System.IO.MemoryStream ms = new System.IO.MemoryStream();
        //        sheet.Write(ms);
        //        ms.Seek(0, SeekOrigin.Begin);
        //        return File(ms, "applicationnd.ms-excel", string.Format("{0}_{1}.xls", model.Title, DateTime.Now.ToString("yyyyMMdd")));
        //    }
        //    catch { }
        //    return null;
        //}
        #endregion

        #region 兑换码全局配置
        // [CheckPermission(PermissionList.RedeemCodeConfig)]
        public async Task<BaseResponse<RedeemConfigModel>> GetConfig(BaseMallIDRequest request)
        {
            var model = await redeemCodeConfigRepo.GetRedeemCodeConfig(request.MallID);
            if (model == null)
            {
                model = new RedeemConfig()
                {
                    MallID = request.MallID,
                };
            }
            return new BaseResponse<RedeemConfigModel>()
            {
                Data= ObjectMapperManager.DefaultInstance.GetMapper<RedeemConfig, RedeemConfigModel>().Map(model)
            };
        }
        /// <summary>
        ///保存兑换码全局配置
        /// </summary>
        /// <returns></returns>
        public async Task<BaseResponse> UpdateConfig(UpdateRedeemConfigRequest  request)
        {
            var config = ObjectMapperManager.DefaultInstance.GetMapper<UpdateRedeemConfigRequest, RedeemConfig>().Map(request);
            config.UpdateTime = config.CreateTime = DateTime.Now;
            config.Creator = config.Updator = CurrentUser.UserName;
            config.CreatorID = config.UpdatorID = CurrentUser.UserId;

            var oldConfig = await redeemCodeConfigRepo.GetRedeemCodeConfig(request.MallID);
            try
            {
                if (oldConfig!=null)
                { //编辑
                    var update = Builders<RedeemConfig>.Update.Set(x => x.UpdateTime, config.UpdateTime).Set(x => x.Updator, config.Updator).Set(x => x.UpdatorID, config.UpdatorID).Set(x => x.Photo, config.Photo).Set(x => x.ExchangeNotes, config.ExchangeNotes);
                    var result = await redeemCodeConfigRepo.UpdateConfig(oldConfig.ID, update);
                    if (result)
                    {
                        return new BaseResponse();
                    }
                    else
                    {
                        return new BaseResponse()
                        {
                            Code = 0,
                            Message = "编辑失败"
                        };
                    }

                }
                await redeemCodeConfigRepo.InsertAsync(config);
                return new BaseResponse();
            }
            catch (Exception ex)
            {
                return new BaseResponse()
                {
                    Code = 0,
                    Message = $"操作失败：{ex?.Message ?? ""}"
                };
            }
        }
        #endregion
        /// <summary>
        /// 根据ID 查询兑换码信息
        /// </summary>
        /// <param name="ID"></param>
        /// <returns></returns>
        public  async Task<RedeemCode> GetRedeemCodeDetail(long ID)
        {
            return await redeemCodeRepo.GetRedeemCodeDetail(ID);
        }

        /// <summary>
        /// 获取兑换码数量
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="rCID"></param>
        /// <returns></returns>
        public  async Task<long> VoucherCodeListCount(long mallID, long rCID)
        {
            return await voucherCodeRepo.VoucherCodeListCount(mallID, rCID);
        }
        /// <summary>
        /// 添加兑换码
        /// </summary>
        /// <param name="key"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public  async Task UpdateVoucherCodeVCode(long ID, string Code)
        {
            await voucherCodeRepo.UpdateVCodeAsync(ID, Code);
        }
        /// <summary>
        /// 获取兑换码列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="rCID"></param>
        /// <returns></returns>
        public async Task<List<VoucherCode>> GetVoucherCodeList(long mallID, long rCID, int? pageIndex = null, int? pageSize = null)
        {
            return await voucherCodeRepo.GetVoucherCodeList(mallID, rCID, pageIndex, pageSize);
        }

        public async Task UpdateRedeemCodeExportStatus(long iD, ExportCodeStatus exportCodeStatus)
        {
            await redeemCodeRepo.UpdateRedeemCodeExportStatus(iD, exportCodeStatus);
        }
        /// <summary>
        /// 生成兑换码
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public  async Task GenerateCode(long ID)
        {
            var model = await redeemCodeRepo.GetRedeemCodeDetail(ID);
            if (model != null && model.ExportCodeStatus == ExportCodeStatus.NotGenerat)
            {
                var voucherCodeListCount = await voucherCodeRepo.VoucherCodeListCount(model.MallID
                    , model.ID);
                if (voucherCodeListCount == 0)
                {
                    var voucherCodeList = new List<VoucherCode>();
                    for (var i = 0; i < model.Count; i++)
                    {
                        // 生成码
                        VoucherCode voucherCode = new VoucherCode();
                        voucherCode.Count = model.Count;
                        voucherCode.CodeStatus = Mc.Redeem.Enum.CodeStatus.Normal;
                        voucherCode.MallID = model.MallID;
                        voucherCode.RCID = model.ID;
                        voucherCode.RedeemType = model.RedeemType;
                        voucherCode.Creator = model.Creator;
                        voucherCode.CreatorID = model.CreatorID;
                        voucherCode.CreateTime = DateTime.Now;
                        voucherCodeList.Add(voucherCode);
                    }

                    await voucherCodeRepo.InsertBatchAsync(voucherCodeList);
                    await redeemCodeRepo.UpdateRedeemCodeExportStatus(model.ID, ExportCodeStatus.NotExport);
                }
            }
        }
    }
}
