using Mc.Gift.MP.API.HostWeb.Filters;
using Mc.Gift.MP.API.HostWeb.Util;
using Mc.Gift.MP.ContractModel.Base;
using Mc.Gift.MP.ContractModel.Redeem.Model;
using Mc.Gift.MP.ContractModel.Redeem.Request;
using Mc.Gift.MP.Service.Redeem;
using Mc.Redeem.Enum;
using Mc.UniqueCode.Code;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Data;

namespace Mc.Gift.MP.API.HostWeb.Controller.Redeem
{
    public class RedeemCodeController : BaseController
    {
        RedeemCodeService redeemCodeService;
        public RedeemCodeController(RedeemCodeService _redeemCodeService)
        {
            redeemCodeService = _redeemCodeService;
        }


        [HttpPost]
        [CheckPermission(PermissionList.RedeemCodeList)]
        public async Task<BasePageResponse<RedeemCodeModel>> GetRedeemCodePageList(RedeemCodePageRequest request)
        {
            return await redeemCodeService.GetRedeemCodePageList(request);
        }

        /// <summary>
        /// 新增或编辑
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="ID"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.RedeemCodeView, PermissionList.RedeemCodeEdit)]
        public async Task<BaseResponse<RedeemCodeModel>> GetRedeemCodeInfo(BaseIDRequest request)
        {
            return await redeemCodeService.GetRedeemCodeInfo(request);
        }

        /// <summary>
        /// 保存
        /// </summary>
        /// <param name="postData"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.RedeemCodeEdit)]
        public async Task<BaseResponse<RedeemCodeModel>> UpdateRedeemCode(UpdateRedeemCodeRequest request)
        {
            return await redeemCodeService.UpdateRedeemCode(request);
        }

        /// <summary>
        /// 获取配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.RedeemCodeConfig)]
        [HttpPost]
        public async Task<BaseResponse<RedeemConfigModel>> GetConfig(BaseMallIDRequest request)
        {
            return await redeemCodeService.GetConfig(request);
        }

        /// <summary>
        ///保存兑换码全局配置
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.RedeemCodeConfig)]
        [HttpPost]
        public async Task<BaseResponse> UpdateConfig(UpdateRedeemConfigRequest request)
        {
            return await redeemCodeService.UpdateConfig(request);
        }

        #region 兑换码导出
        /// <summary>
        /// 兑换码导出
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="ID"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.RedeemCodeExport)]
        [HttpGet]
        public async Task<IActionResult> ExportRedeemCode(long MallID, long ID)
        {
            try
            {
                #region 异步生成券码
                await redeemCodeService.GenerateCode(ID);
                #endregion

                DataTable dt = new DataTable();
                dt.Columns.Add("兑换码", typeof(string));
                var model = await redeemCodeService.GetRedeemCodeDetail(ID);

                var codeListCount = await redeemCodeService.VoucherCodeListCount(MallID, model.ID);
                if (codeListCount > 0)
                {
                    int count = (int)codeListCount / 100 + 1;// 分页
                    for (var index = 1; index < (count + 1); index++)
                    {
                        var codeList = await redeemCodeService.GetVoucherCodeList(MallID, model.ID, index, 100);
                        if (codeList != null && codeList.Count > 0)
                        {
                            // 已生成券码
                            var hasCodeList = codeList.Where(e => !string.IsNullOrEmpty(e.Code)).Select(e => e.Code).ToList();
                            // 未生成券码
                            var noCodeList = codeList.Where(e => string.IsNullOrEmpty(e.Code)).ToList();
                            if (noCodeList != null && noCodeList.Count() > 0)
                            {
                                // 生成券码
                                var word8CodeResponse = await Mc.UniqueCode.Client.UniqueCodeAPIClient.GetInstance.GetManayWord8ByIDsAsync(UniqueCode.Client.UCodeType.RedeemCode, noCodeList.Select(e => e.ID).ToList<long>());
                                if (word8CodeResponse.Code ==CodeEnum.Success)
                                {
                                    hasCodeList.AddRange(word8CodeResponse.Data.Values);
                                    foreach (var word8Code in word8CodeResponse.Data)
                                    {
                                        await redeemCodeService.UpdateVoucherCodeVCode(word8Code.Key, word8Code.Value);
                                    }
                                }
                                else
                                {
                                    return NotFound(); // 或者其他适当的响应
                                }
                            }
                            foreach (var vCode in hasCodeList)
                            {
                                DataRow dr = dt.NewRow();
                                dr["兑换码"] = vCode;
                                dt.Rows.Add(dr);
                            }
                        }
                    }
                }
                // 数量校验
                if (dt.Rows.Count < model.Count)
                {
                    return NotFound(); // 或者其他适当的响应
                }
                var sheet = ExcelUtil.ExportWorkbook(dt/* model.Title+"_"+ DateTime.Now.ToString("yyyyMMdd")*/);
                // 修改兑换码导出状态
                await redeemCodeService.UpdateRedeemCodeExportStatus(ID, ExportCodeStatus.Exported);
                // 写入到客户端 
                System.IO.MemoryStream ms = new System.IO.MemoryStream();
                sheet.Write(ms);
                ms.Seek(0, SeekOrigin.Begin);
                // 返回Excel文件流
                return File(ms, "application/vnd.ms-excel", string.Format("{0}_{1}.xls", model.Title, DateTime.Now.ToString("yyyyMMdd")));
            }
            catch (Exception ex)
            {
                // 返回错误信息
                return BadRequest(new { IsSuccess = false, err = ex.Message });
            }
        }
        #endregion
    }
}
