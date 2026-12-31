using Mc.Gift.Entity;
using Mc.Gift.Enum;
using Mc.Gift.MP.API.HostWeb.Filters;
using Mc.Gift.MP.API.HostWeb.Util;
using Mc.Gift.MP.ContractModel.Base;
using Mc.Gift.MP.ContractModel.Gift.Model.Info;
using Mc.Gift.MP.ContractModel.Gift.Request;
using Mc.Gift.MP.ContractModel.Util;
using Mc.Gift.MP.Service.Gift;
using Mc.Mall.Enum;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Data;

namespace Mc.Gift.MP.API.HostWeb.Controller.Gift
{
    public class GiftController : BaseController
    {
        GiftService giftService;

        public GiftController(GiftService _giftService)
        {
            giftService = _giftService;
        }

        /// <summary>
        /// 获取礼品列表
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.GiftList)]
        public async Task<BasePageResponse<GiftInfoModel>> GetGiftPageList(GiftPageListRequest request)
        {
            return await giftService.GetGiftPageList(request);
        }

        /// <summary>
        /// 变更权重
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<BaseResponse> UpdateGiftRank(UpdateGiftStockRequest request)
        {
            return await giftService.UpdateGiftRank(request);
        }

        /// <summary>
        /// 变更库存
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.GiftEdit)]
        public async Task<BaseResponse> UpdateGiftStock(UpdateGiftStockRequest request)
        {
            return await giftService.UpdateGiftStock(request);
        }

        /// <summary>
        /// 变更积分
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.GiftEdit)]
        public async Task<BaseResponse> UpdateGiftBonus(UpdateGiftBonusRequest request)
        {
            return await giftService.UpdateGiftBonus(request);
        }

        /// <summary>
        /// 变更金额
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.GiftEdit)]
        public async Task<BaseResponse> UpdateGiftMoney(UpdateGiftMoneyRequest request)
        {
            return await giftService.UpdateGiftMoney(request);
        }

        /// <summary>
        ///变更状态
        /// </summary>
        /// <param name="MallID"></param>
        /// <param name="ID"></param>
        /// <param name="status"></param>
        /// <returns></returns>

        [HttpPost]
        [CheckPermission(PermissionList.GiftEdit)]
        public async Task<BaseResponse> UpdateStatus(UpdateStatusRequest request)
        {
            return await giftService.UpdateStatus(request);
        }

        /// <summary>
        /// 获取礼品详情
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<BaseResponse<GiftInfoModel>> GetGiftInfo(GiftInfoRequest request)
        {
            return await giftService.GetGiftInfo(request);
        }

        /// <summary>
        /// 查询礼品编辑记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<BaseResponse<List<GiftInfoOpLogModel>>> GetGiftInfoOpLogList(BaseIDRequest request)
        {
            return await giftService.GetGiftInfoOpLogList(request);
        }


        [HttpGet]
        [CheckPermission(PermissionList.GiftList)]
        public async Task<IActionResult> ExportList(long MallID, string Keyword, string CateName, DateTime? StartTime, DateTime? EndTime, GiftStatus? Status, GiftPayType? PayType, int IsSupportExpress = 0, bool? IsMPGift = null, GiftType? GiftType = null)
        {
            #region 直接下载
            try
            {
                if (EndTime.HasValue)
                {
                    EndTime = EndTime.Value.AddDays(1);
                }
                GiftPageListRequest request = new GiftPageListRequest()
                {
                    MallID = MallID,
                    Keyword = Keyword,
                    CateName = CateName,
                    StartTime = StartTime,
                    EndTime = EndTime,
                    Status = Status,
                    PayType = PayType,
                    IsSupportExpress = IsSupportExpress,
                    IsMPGift = IsMPGift,
                    GiftType = GiftType
                };
                var list = await giftService.GetGiftInfoExportList(request);
                var dt = GetGiftsTable(list);
                // 数量校验
                if (dt.Rows.Count < list.Count)
                {
                    return NotFound(); // 或者其他适当的响应
                }
                var sheet = ExcelUtil.ExportWorkbookByHeaderRowBold(dt);
                // 写入到客户端 
                System.IO.MemoryStream ms = new System.IO.MemoryStream();
                sheet.Write(ms);
                ms.Seek(0, SeekOrigin.Begin);
                // 设置下载文件的名称
                var fileName = $"礼品列表_{DateTime.Now.ToString("yyyyMMddHHmmss")}.xls";

                // 返回Excel文件流
                return File(ms, "application/vnd.ms-excel", fileName);
            }
            catch (Exception ex)
            {
                // 返回错误信息
                return BadRequest(new { IsSuccess = false, err = ex.Message });
            }
            #endregion
        }

        /// <summary>
        /// 导出商品列表信息
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        public static DataTable GetGiftsTable(List<GiftInfo> list)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("礼品编号", typeof(string));
            dt.Columns.Add("礼品名称", typeof(string));
            dt.Columns.Add("归属分类", typeof(string));
            dt.Columns.Add("列表展示", typeof(string));
            dt.Columns.Add("已兑换数量", typeof(string));
            dt.Columns.Add("剩余库存数", typeof(string));
            dt.Columns.Add("库存来源", typeof(string));
            dt.Columns.Add("支付方式", typeof(string));
            dt.Columns.Add("所需积分", typeof(string));
            dt.Columns.Add("需支付金额", typeof(string));
            dt.Columns.Add("物流方式", typeof(string));
            dt.Columns.Add("状态", typeof(string));
            dt.Columns.Add("上架时间", typeof(string));
            dt.Columns.Add("下架时间", typeof(string));
            dt.Columns.Add("兑换开始时间", typeof(string));
            dt.Columns.Add("兑换结束时间", typeof(string));
            dt.Columns.Add("限购数量", typeof(string));
            dt.Columns.Add("会员等级限制", typeof(string));
            dt.Columns.Add("初次上架时间", typeof(string));
            if (list != null)
            {
                foreach (var gift in list)
                {

                    DataRow dr = dt.NewRow();
                    dr["礼品编号"] = gift.ID;
                    dr["礼品名称"] = gift.Name;
                    dr["归属分类"] = gift.GiftCategoryName;
                    dr["列表展示"] = gift.IsNotShowInGiftList ? "隐藏" : "展示";
                    dr["已兑换数量"] = gift.ExchangedCount;
                    dr["剩余库存数"] = gift.CouponCount;
                    dr["库存来源"] = DataDict.GiftTypeDict[gift.GiftType];
                    dr["支付方式"] = gift.PayType.Description();
                    dr["所需积分"] = gift.Bonus;
                    dr["需支付金额"] = gift.PayType == GiftPayType.BonusPayment ? "0" : gift.PayMoney.ToString("F2");
                    dr["物流方式"] = gift.ExpressType == ExpressType.Express ? "快递" : "自提";
                    dr["状态"] = (gift.OfflineTime.Value < DateTime.Now && gift.Status == GiftStatus.Normal) ? "已过期" : DataDict.GiftStatusVDict[gift.Status];
                    dr["上架时间"] = gift.OnlineTime?.ToString("yyyy-MM-dd HH:mm:ss");
                    dr["下架时间"] = gift.OfflineTime?.ToString("yyyy-MM-dd HH:mm:ss"); ;
                    dr["兑换开始时间"] = gift.ExchangeStartTime?.ToString("yyyy-MM-dd HH:mm:ss");
                    dr["兑换结束时间"] = gift.ExchangeEndTime?.ToString("yyyy-MM-dd HH:mm:ss"); ;
                    dr["限购数量"] = gift.MaxChangeCount;
                    dr["会员等级限制"] = gift.MallCardTypeList == null || gift.MallCardTypeList.Count() <= 0 ? "无" : string.Join(",", gift.MallCardTypeList.Select(x => x.Name));
                    dr["初次上架时间"] = gift.FirstOnlineTime?.ToString("yyyy-MM-dd HH:mm:ss") ?? "";
                    dt.Rows.Add(dr);
                }
            }
            return dt;
        }


        [HttpPost]
        [CheckPermission(PermissionList.GiftEdit)]
        public async Task<BaseResponse> UpdateGift(UpdateGiftRequest request)
        {
            return await giftService.UpdateGift(request);
        }

        /// <summary>
        /// 获取第三方礼品
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<BaseResponse<object>> GetThirdGiftList(ThirdGiftListRequest request) {
            return await giftService.GetThirdGiftList(request);
        }

        /// <summary>
        ///变更状态
        /// </summary>
        /// <param name="MallID"></param>
        /// <param name="ID"></param>
        /// <param name="status"></param>
        /// <returns></returns>

        [HttpPost]
        [CheckPermission(PermissionList.GiftEdit)]
        public async Task<BaseResponse> BatchUpdateStatus(BatchUpdateStatusRequest request)
        {
            return await giftService.BatchUpdateStatus(request);
        }

        /// <summary>
        /// 下拉框
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<BaseResponse<List<SelectGiftInfoModel>>> GetSelectGiftList(SelectGiftListRequest request) 
        {
            return await giftService.GetSelectGiftList(request);
        }
    }
}
