using Mc.CatCoupon.Entity;
//using Mc.CatCoupon.Enum;
using Mc.CatCoupon.Job.Repository;
using Mc.CatCoupon.Job.Service;
using Mc.CatCoupon.Util;
using Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon;
using Mc.Coupon.API.ContractModel.DTO.V1.QueryCVR;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Driver;
using System.Data;

namespace Mc.CatCoupon.Job
{
    public class CatSendVoucherListService : IExportService
    {
        #region 初始化
        /// <summary>
        /// 猫管家发券列表
        /// </summary>
        private CatSendCouponRespositoryAsync cscrAsync
        {
            get { return GlobalAppContext.ServiceProvider.GetRequiredService<CatSendCouponRespositoryAsync>(); }
        }

        private CardVoucherRuleService cvrService = new CardVoucherRuleService();
        private PutInCouponManageService putInCouponService = new PutInCouponManageService();

        /// <summary>
        /// 导出文件存放目录（临时目录）
        /// </summary>
        private static string TempPath = ConfigHelper.ExportPath;

        /// <summary>
        /// 存储目录(相对路径)
        /// </summary>
        private static string SaveRelativePath = string.Empty;

        /// <summary>
        /// 存储目录(绝对路径)
        /// </summary>
        private static string SaveAbsolutePath = string.Empty;

        private static string YaSuoFileName = string.Empty;

        #endregion

        #region 导出
        /// <summary>
        /// 猫管家发券列表导出
        /// </summary>
        /// <returns></returns>
        async Task IExportService.Export(ExportExcel item)
        {
            if (item.ExportExcelType != ExportExcelType.CatSendVoucherList) { return; }

            //判断查询条件是否存在
            if (string.IsNullOrEmpty(item.FilterExp))
            {
                item.Desc = "未检测到查询条件";
                await ExportCore.GetInstance.Failure(item).ConfigureAwait(false);
                return;
            }

            //检查此任务是否已经执行过
            if (await ExportCore.GetInstance.CheckExportIn(item.ID))
            {
                return;
            }

            //把当前任务状态改为导出中
            await ExportCore.GetInstance.ExportIn(item).ConfigureAwait(false);

            DateTime dt = DateTime.Now;
            SaveRelativePath = string.Empty;
            SaveAbsolutePath = ConfigHelper.ExportPath;
            SaveRelativePath = dt.Year + "/" + dt.Month + "/" + dt.Day + "/" + item.UID + "/CatSendVoucher/";
            TempPath = SaveRelativePath;

            #region 猫管家发券列表导出
            YaSuoFileName = "";
            //压缩文件名称
            YaSuoFileName = Mc.Util.GUDIHelper.GetBy16();
            //获取存储目录的相对路径
            SaveRelativePath += "Release/" + YaSuoFileName + "/";
            //获取存储目录的绝对路径
            SaveAbsolutePath += SaveRelativePath;
            //获取导出文件临时存放路径
            TempPath += YaSuoFileName + "/";
            //取得查询条件                        
            var filter1 = new BsonDocumentFilterDefinition<CatSendCoupon>(QueryDocument.Parse(item.FilterExp));
            //通过查询条件取得数据的总数量
            long count1 = await cscrAsync.CountAsync(filter: filter1).ConfigureAwait(false);
            //判断是否存在数据
            if (count1 == 0)
            {
                item.Desc = "当前查询条件下无任何数据";
                await ExportCore.GetInstance.Failure(item).ConfigureAwait(false);
                return;
            }
            //判断数据是否超过啦上限
            if (count1 > ConfigHelper.MaxExportCount)
            {
                item.Desc = "当前查询条件下得到的数据数量为：[" + count1 + "],已经超出导出数据最大值上限!";
                await ExportCore.GetInstance.Failure(item).ConfigureAwait(false);
                return;
            }
            //取得获取数据的次数
            int PageSize1 = Convert.ToInt32(Math.Ceiling(Convert.ToDouble(count1) / Convert.ToDouble(ConfigHelper.SingleQueryCount)));

            string fileName = string.Empty;

            try
            {
                #region 循环获取并生成Excel
                for (int i = 0; i < PageSize1; i++)
                {
                    //获取奖券记录
                    List<CatSendCoupon> cscList = await cscrAsync.GetListAsync(filter: filter1, limit: ConfigHelper.SingleQueryCount, skip: i * ConfigHelper.SingleQueryCount, sort: CatSendCouponRespositoryAsync.Sort.Descending(nameof(Mc.CatCoupon.Entity.Util._id))).ConfigureAwait(false);
                    //判断是否存在奖券记录
                    if (cscList == null || cscList.Count == 0)
                    {
                        item.Desc = "当前查询条件下无任何数据";
                        await ExportCore.GetInstance.Failure(item).ConfigureAwait(false);
                        break;
                    }

                    var ruleIDlist = cscList.Select(x => x.CardVoucherRuleID).ToList();//规则编号
                    var picIDList = cscList.Select(x => x.PICMID).ToList();//投放编号
                    var cardRuleList = new List<CVRByMallIDAndIDs>();
                    var picList = new List<GetCouponRuleList_Out>();
                    //规则
                    if (ruleIDlist != null && ruleIDlist.Count > 0)
                    {
                        var mallId = cscList.First().MallID;
                        cardRuleList = cvrService.GetListByMallIDAndIDs(mallId, ruleIDlist);
                    }
                    //投放
                    if (picIDList != null && picIDList.Count > 0)
                    {
                        picList = await putInCouponService.GetListWithPage(cscList);
                    }

                    //Excel文件名称
                    fileName = DateTime.Now.ToString("yyyyMMddHHmmss") + "-[" + i + "].xls";
                    var mallMemberCardDic = await GetMemberCardList(item.MallID);
                    //生成DataTable
                    var dataTable = CardInfoDataTable(cscList, cardRuleList, picList, mallMemberCardDic);
                    //导出Excel
                    Mc.CatCoupon.Entity.Util.ExportExcel(dataTable, TempPath, fileName);
                    fileName = string.Empty;
                }
                #endregion

                if (!ExportCore.GetInstance.IsFileExits(TempPath))
                {
                    item.Desc = "生成失败，异常原因：【服务器异常】";
                    await ExportCore.GetInstance.Failure(item).ConfigureAwait(false);
                    return;
                }
                //对生成的Excel进行压缩，并取得压缩后的文件名称
                fileName = YaSuoJieYa.YaSuoFiles(SaveAbsolutePath, TempPath);
                if (File.Exists(SaveAbsolutePath + fileName))
                {
                    item.Desc = ".";
                    //删除临时导出目录
                    Mc.CatCoupon.Entity.Util.DeleteFolder(TempPath);
                }
                else
                {
                    item.Desc = "..";
                    fileName = YaSuoJieYa.YaSuoFiles(SaveAbsolutePath, TempPath);
                }
                var uploadFilePath = SaveAbsolutePath + fileName;
                //上传文件至Upload3站点
                var uploadResult = Mc.MultiMedia.Upload.Client.Core.PubUtil.UpLoadFile(ConfigHelper.Site_Upload, "CatCoupon", uploadFilePath);
                if (string.IsNullOrEmpty(uploadResult.Item1))
                {
                    var ossFileName = "猫管家发券列表_" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".zip";
                    //修改导出状态
                    item.Desc = "导出成功" + item.Desc;
                    item.DownloadUrl = uploadResult.Item2 + "?alias=" + System.Web.HttpUtility.UrlEncode(ossFileName);
                    await ExportCore.GetInstance.Success(item);
                }
                else
                {
                    item.Desc = "生成失败，异常原因：【" + uploadResult.Item1 + "】";
                    await ExportCore.GetInstance.Failure(item).ConfigureAwait(false);
                }
            }
            catch (Exception ex)
            {
                item.Desc = "生成失败，异常原因：【" + ex.ToString() + "】";
                await ExportCore.GetInstance.Failure(item).ConfigureAwait(false);
            }

            #endregion

            TempPath = ConfigHelper.ExportPath;
        }

        #region 生成猫管家发券列表DataTable

        /// <summary>
        /// 生成猫管家发券列表DataTable
        /// </summary>
        /// <param name="lrList">导出任务类型</param>
        /// <returns></returns>
        private DataTable CardInfoDataTable(List<CatSendCoupon> infoList, List<CVRByMallIDAndIDs> ruleList, List<GetCouponRuleList_Out> picList,Dictionary<long, string> memberCardDic)
        {
            DataTable table = new DataTable();

            table.Columns.Add("编号", typeof(string));
            table.Columns.Add("券编号", typeof(string));
            table.Columns.Add("券名称", typeof(string));
            table.Columns.Add("有效期", typeof(string));
            table.Columns.Add("发券方", typeof(string));
            table.Columns.Add("发券方名称", typeof(string));
            table.Columns.Add("属性", typeof(string));
            table.Columns.Add("投放量", typeof(string));
            table.Columns.Add("剩余库存", typeof(string));
            table.Columns.Add("每人最多领取", typeof(string));
            table.Columns.Add("券领取限制", typeof(string));
            table.Columns.Add("最后修改", typeof(string));

            foreach (var item in infoList)
            {
                var ruleItem = new CVRByMallIDAndIDs();
                if (item.CardVoucherRuleID > 0)
                {
                    ruleItem = ruleList.Find(x => x.CVRID == item.CardVoucherRuleID);
                }
                var picItem = new GetCouponRuleList_Out();
                if (item.PICMID > 0)
                {
                    picItem = picList.Find(x => x.PutInID == item.PICMID);
                }

                var storeOverCount = 0;
                var storeCount = 0;
                var ePMaxGet = 0;
                var totalOverCount = 0;//当前券剩余
                if (picItem != null)
                {
                    storeCount = picItem.PutInStoreCount;
                    storeOverCount = picItem.PutInStoreOverGount;
                    ePMaxGet = picItem.EPMaxGet;
                }

                #region 有效期
                var strrule = string.Empty;
                if (ruleItem != null)
                {
                    totalOverCount = ruleItem.StoreOverCount;
                    if (ruleItem.IndateType== CouponCenter.Enum.IndateType.Fixed)
                    {
                        strrule = ruleItem.FixedDateBegin.ToString("yyyy-MM-dd") + "至" + ruleItem.FixedDateEnd.ToString("yyyy-MM-dd");
                        if (ruleItem.FixedDateEnd < DateTime.Now.Date)
                        {
                            strrule += "(已过期)";
                        }
                    }
                    else
                    {
                        if (ruleItem.DelayEffectiveDays == 0)
                        {
                            strrule = "领券后" + ruleItem.EffectiveDays + "天内有效";
                        }
                        else
                        {
                            strrule = "领取" + ruleItem.DelayEffectiveDays + "后起效，" + ruleItem.EffectiveDays + "天内有效";
                        }
                    }
                }
                #endregion

                #region 商场账号名称

                var mallUserOrShopName = string.Empty;
                if (item.Verification == Mc.CatCoupon.Enum.VerificationType.MallVerification && item.JoinMallUserIDList != null && item.JoinMallUserIDList.Count > 0)
                {
                    var nameList = item.JoinMallUserIDList.Select(o => o.UName).ToList();
                    mallUserOrShopName = string.Join(",", nameList);
                }
                else if (item.Verification == Mc.CatCoupon.Enum.VerificationType.ShopVerification && item.JoinShop != null)
                {
                    mallUserOrShopName = item.JoinShop.Name;
                }

                #endregion


                //获取券领取限制
                string limitWarnStr = "";
                if (item.IsOpenCouponReceiveLimit == true && item.CouponReceiveLimit != null)
                {
                    if (item.CouponReceiveLimit.LimitType == Enum.CouponReceiveLimitType.Member)
                    {

                        limitWarnStr = item.CouponReceiveLimit.LimitType.Description();
                    }
                    else
                    {
                        foreach (var memberCard in memberCardDic)
                        {
                            if (item.CouponReceiveLimit.MermberCardLevelIds.Contains(memberCard.Key))
                            {
                                limitWarnStr += memberCard.Value + "、";
                            }
                        }

                        if (!string.IsNullOrEmpty(limitWarnStr) && limitWarnStr.Length > 1)
                        {
                            limitWarnStr = "限" + limitWarnStr.Remove(limitWarnStr.Length - 1, 1) + "领取";
                        }
                    }
                }

                DataRow row = table.NewRow();
                row["编号"] = item.ID;
                row["券编号"] = item.CardVoucherRuleNO;
                row["券名称"] = item.CardVoucherRuleName;
                row["有效期"] = strrule;
                row["发券方"] = item.Verification == Mc.CatCoupon.Enum.VerificationType.ShopVerification ? "商户" : "商场";
                row["发券方名称"] = mallUserOrShopName;
                row["属性"] = item.Verification == Mc.CatCoupon.Enum.VerificationType.ShopVerification ? item.AttributeType.Description() : "";
                row["投放量"] = storeCount;
                row["剩余库存"] = storeOverCount;
                row["每人最多领取"] = ePMaxGet; 
                row["券领取限制"] = limitWarnStr;
                row["最后修改"] = item.OperatorName;

                table.Rows.Add(row);
            }

            return table;
        }

        #endregion

        #endregion



        #region 获取会员卡等级

        /// <summary>
        /// 获取会员卡等级
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<Dictionary<long, string>> GetMemberCardList(long mallID)
        {
            Dictionary<long, string> mallCards = new Dictionary<long, string>();

            if (mallID > 0)
            {
                var request = new ClientUser.Service.ContractModel.MemberCardConfigRequest { MallID = mallID };
                var res = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfigAsync(request);
                if (res.Code == 1)
                {
                    if (res.Data != null)
                    {
                        foreach (var mcc in res.Data)
                        {
                            if (!mallCards.ContainsKey(mcc.ID))
                            {
                                mallCards.Add(mcc.ID, mcc.Title);
                            }
                        }
                    }
                }
            }
            return mallCards;
        }
        #endregion
    }
}
