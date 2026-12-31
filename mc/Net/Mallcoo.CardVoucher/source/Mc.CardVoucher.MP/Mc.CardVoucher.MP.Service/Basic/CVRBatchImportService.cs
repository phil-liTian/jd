using Mc.CardVoucher.ContractModel;
using Mc.CardVoucher.ContractModel.DTO.MP.Rule;
using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.AspNetCore.Http;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using Org.BouncyCastle.Asn1.Ocsp;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using mallServiceModel = Mc.Mall.Service.ContractModel;

namespace Mc.CardVoucher.MP.Service
{

    /// <summary>
    /// 券模板批量导入功能
    /// </summary>
    public class CVRBatchImportService
    {
        /// <summary>
        /// 卡券模板信息服务
        /// </summary>
        private static CardVoucherRuleService cvrService = new CardVoucherRuleService();

        /// <summary>
        /// CMS相关服务
        /// </summary>
        private static CMSService cmsService = new CMSService();

        /// <summary>
        /// 券模板批量导入
        /// </summary>
        /// <param name="request"></param>
        /// <param name="currentUser"></param>
        /// <returns></returns>
        public async Task<Result> BatchImport(HttpRequest request, MPUserIdentity.ContractModel.CMSUserSModel currentUser)
        {
            // 手动读取表单，此时文件流会被缓冲到内存或磁盘
            var form = await request.ReadFormAsync();
            var file = request.Form.Files["FileData"];

            // 从表单中读取 mallID
            long mallID = 0;
            if (form.TryGetValue("mallID", out var mallIDVal))
                long.TryParse(mallIDVal, out mallID);

            if (mallID <= 0)
            {
                return new Result() { Code = Code.Failure, Message = "商场ID异常，无法导入" };
            }

            if (mallID <= 0)
            {
                return new Result() { Code = Code.Failure, Message = "商场ID异常，无法导入" };
            }

            if (file == null || file.Length == 0)
            {
                return new Result() { Code = Code.Failure, Message = "请选择要导入的Excel文件" };
            }

            var ext = Path.GetExtension(file.FileName).ToLower();
            if (ext != ".xls" && ext != ".xlsx")
            {
                return new Result() { Code = Code.Failure, Message = "仅支持 .xls 或 .xlsx 格式文件" };
            }
            // 直接从上传流读取，不保存本地文件
            // 直接操作 NPOI ISheet，不经 DataTable 中转
            ISheet sheet;
            try
            {
                using var stream = file.OpenReadStream();
                IWorkbook workbook = ext == ".xlsx"
                    ? (IWorkbook)new XSSFWorkbook(stream)
                    : new HSSFWorkbook(stream);
                sheet = workbook.GetSheetAt(0);
            }
            catch (Exception ex)
            {
                return new Result() { Code = Code.Failure, Message = "文件读取失败：" + ex.GetType().Name + " - " + ex.Message };
            }

            // Excel模板：第0行大标题、第1行列头、第2行说明、第3行起为数据
            if (sheet == null || sheet.LastRowNum < 3)
            {
                return new Result() { Code = Code.Failure, Message = "Excel中无数据行，请检查文件内容" };
            }

            // 数据行数限制：不能超过50条（含空行，第3行起为数据）
            if (sheet.LastRowNum - 2 > 50)
            {
                return new Result() { Code = Code.Failure, Message = $"导入数据不能超过50条，当前共 {sheet.LastRowNum - 2} 条，请减少导入数量后重试" };
            }

            int successCount = 0;
            int failCount = 0;
            var errorMessages = new List<string>();
            var pendingCvrList = new List<CardVoucherRule>();

            // 商户核销时才查询商场全量商户，懒加载，首次遇到商户核销行时请求，后续复用
            List<Mc.Mall.Entity.Shop> shopListForVerify = null;
            var mallList = await cmsService.GetMallBaseInfoList(0, mallID);
            var malConfig = mallList.First();
            // 从 dt 第1行起（跳过列头说明行），对应 Excel 第4行起
            for (int ri = 3; ri <= sheet.LastRowNum; ri++)
            {
                IRow row = sheet.GetRow(ri);

                // 跳过全空行或空NPOI行
                bool isEmptyRow = true;
                if (row != null)
                {
                    for (int c = row.FirstCellNum; c < row.LastCellNum; c++)
                    {
                        if (!string.IsNullOrWhiteSpace(row.GetCell(c)?.ToString()))
                        {
                            isEmptyRow = false;
                            break;
                        }
                    }
                }
                if (row == null || isEmptyRow) continue;

                // Excel 行号 = ri + 1（NPOI索引从0计）
                string rowLabel = $"第{ri + 1}行";

                // 核销方列（col 26）为"商户核销"时，懒加载商户列表（只请求一次）
                if (row.GetCell(26)?.ToString()?.Trim() == "商户核销" && shopListForVerify == null)
                    shopListForVerify = await cmsService.GetShopsByNames(mallID, null);

                try
                {
                    var parseResult = ParseCVRuleFromRow(row, mallID, shopListForVerify, malConfig);
                    if (parseResult.ErrorMsg != null)
                    {
                        errorMessages.Add($"{rowLabel}：{parseResult.ErrorMsg}");
                        failCount++;
                        continue;
                    }

                    pendingCvrList.Add(parseResult.Rule);
                }
                catch (Exception ex)
                {
                    errorMessages.Add($"{rowLabel}：处理异常 - {ex.Message}");
                    failCount++;
                }
            }

            // 第一阶段：如有任何校验错误，整体返回，不插库
            if (errorMessages.Count > 0)
            {
                return new Result()
                {
                    Code = Code.Failure,
                    Message = $"<br>共 {failCount} 行有误，请修正后重新导入<br/>具体原因：" + string.Join("<br>", errorMessages)
                };
            }

            // 第二阶段：全部校验通过，批量插库
            foreach (var pendingCvr in pendingCvrList)
            {
                // 停车券需传入默认 SysfunctionResModel
                mallServiceModel.SysfunctionResModel sysResParam = new mallServiceModel.SysfunctionResModel();
                if (pendingCvr.Type == CardVoucherType.ParkingTicket)
                {
                    sysResParam = new mallServiceModel.SysfunctionResModel
                    {
                        OptionType = Mall.Enum.SysfuncOptionType.Url,
                        OptionLevel1 = Mall.Enum.MSysfunctionList.Park,
                        OptionLevel2 = Mall.Enum.MSysfunctionList.ParkList,
                        CmsType = Mall.Enum.CmsType.Sysfunc,
                        MallID = pendingCvr.MallID,
                    };
                }
                Result addResult = await cvrService.Add(pendingCvr, 1, currentUser.ID, currentUser.Name, sysResParam);
                if (addResult.Code == Code.Success)
                {
                    successCount++;
                }
                else
                {
                    errorMessages.Add($"插入失败：{addResult.Message}");
                    failCount++;
                }
            }

            string resultMessage = $"<br>成功 {successCount} 条，失败 {failCount} 条";
            if (errorMessages.Count > 0)
            {
                resultMessage += "<br>具体原因：" + string.Join("<br>", errorMessages.Take(20));
            }
            return new Result()
            {
                Code = failCount == 0 ? Code.Success : Code.Failure,
                Message = resultMessage
            };
        }



        #region 批量导入-行解析与组装

        /// <summary>
        /// 将 Excel 行的字符串列数组解析并组装为 CardVoucherRule 实体，并完成字段校验。
        /// Controller 负责 NPOI 读取并传入列数组，Service 与 NPOI 完全解耦。
        /// </summary>
        /// <param name="cols">长度 >= 30 的字符串数组（已 Trim，空单元格为空字符串）</param>
        /// <param name="mallID">商场ID</param>
        /// <param name="shopList">该商场全量店铺列表（用于商户名称匹配）</param>
        /// <returns>(Rule, ErrorMsg)：ErrorMsg 为 null 表示解析成功；Rule 为 null 表示解析失败</returns>
        public (CardVoucherRule Rule, string ErrorMsg) ParseCVRuleFromRow(
            IRow row, long mallID, List<Mc.Mall.Entity.Shop> shopList, MallBaseInfoModel mallConfig)
        {
            // ===== 列映射（依据导入模板：第3行为列头，数据从第4行起）=====
            string GetColStr(int col)
            {
                ICell cell = row.GetCell(col);
                if (cell == null) return "";
                if (cell.CellType == CellType.Numeric)
                {
                    if (DateUtil.IsCellDateFormatted(cell))
                    {
                        var dtVal = cell.DateCellValue;
                        // 判断是否为纯时间（日期部分为1899-12-31，即 OADate < 1）
                        if (cell.NumericCellValue < 1)
                            return new TimeSpan(dtVal.Hour, dtVal.Minute, dtVal.Second).ToString(@"hh\:mm\:ss");
                        return dtVal.ToString("yyyy/MM/dd HH:mm:ss");
                    }
                }
                return cell.ToString()?.Trim() ?? "";
            }

            string name = GetColStr(0);              // 券名称
            string subtitle = GetColStr(1);          // 副标题
            string typeStr = GetColStr(2);           // 券类型[中文]
            string singleCostsStr = GetColStr(3);    // 单张成本(元)
            string singleSubsidyStr = GetColStr(4);  // 单张补贴(元)
            string storeCountStr = GetColStr(5);     // 库存

            string reduceMoneyStr = GetColStr(6);    // 减免金额(代金券)
            string deductibleStr = GetColStr(7);     // 抵扣条件金额(代金券)

            string deductibleTextStr = GetColStr(8); // 抵扣条件文字(折扣券)
            string discountAmountStr = GetColStr(9); // 折扣额度(折扣券)

            string exchangeInfo = GetColStr(10);     // 兑换内容(兑换券)

            string insteadMoneyStr = GetColStr(11);  // 抵消停车费(停车券)
            string insteadTimeStr = GetColStr(12);   // 抵消停车时长(停车券，分钟)

            string youHuiInfo = GetColStr(13);       // 优惠说明(优惠券)

            string entranceInfo = GetColStr(14);     // 入场说明(入场券)

            string indateTypeStr = GetColStr(15);    // 有效期类型[中文]
            string fixedBeginStr = GetColStr(16);    // 开始时间
            string fixedEndStr = GetColStr(17);      // 结束时间
            string delayEffectiveDaysStr = GetColStr(18); // 发放后第几天生效
            string effectiveDateStr = GetColStr(19);     // 何时生效
            string effectiveDaysStr = GetColStr(20);     // 生效后第几天失效
            string expireDateStr = GetColStr(21);        // 何时失效
            string afterEffectiveStr = GetColStr(22);    // 生效后
            string usableTimeStr = GetColStr(23);        // 可用时段
            string dailyBeginStr = GetColStr(24);        // 每日可用时段开始时间
            string dailyEndStr = GetColStr(25);          // 每日可用时段结束时间
            string verificationStr = GetColStr(26);      // 核销方（AA列）
            string shopVerifyStr = GetColStr(27);        // 商户核销
            string useDesc = GetColStr(28);              // 使用须知（AC列）
            string servicePhoneStr = GetColStr(29);      // 客服电话
            // 券类型（中文映射）
            CardVoucherType cvrType;
            switch (typeStr)
            {
                case "代金券": cvrType = CardVoucherType.Vouchers; break;
                case "折扣券": cvrType = CardVoucherType.DiscountCoupon; break;
                case "兑换券": cvrType = CardVoucherType.ExchangeVoucher; break;
                case "优惠券": cvrType = CardVoucherType.Coupon; break;
                case "停车券": cvrType = CardVoucherType.ParkingTicket; break;
                case "入场券": cvrType = CardVoucherType.EntranceVoucher; break;
                default:
                    return (null, "券类型格式错误，请填写：代金券/折扣券/兑换券/优惠券/停车券/入场券");
            }

            // 单张成本（解析，失败保留0，业务校验由Service完成）
            double singleCosts = 0;
            if (!string.IsNullOrEmpty(singleCostsStr))
                double.TryParse(singleCostsStr, out singleCosts);

            // 单张成本（解析，失败保留0，业务校验由Service完成）
            double singleSubsidy = 0;
            if (!string.IsNullOrEmpty(singleSubsidyStr))
                double.TryParse(singleSubsidyStr, out singleSubsidy);

            // 减免金额 / 抵扣条件（代金券）
            double? reduceMoney = null;
            double? deductible = null;
            if (cvrType == CardVoucherType.Vouchers)
            {
                if (!string.IsNullOrEmpty(reduceMoneyStr) && double.TryParse(reduceMoneyStr, out double rmVal))
                    reduceMoney = rmVal;
                if (!string.IsNullOrEmpty(deductibleStr) && double.TryParse(deductibleStr, out double ddVal))
                    deductible = ddVal;
            }

            // 折扣额度（折扣券）
            double? discountAmount = null;
            double? deductibleTextAmount = null;
            if (cvrType == CardVoucherType.DiscountCoupon)
            {
                if (!string.IsNullOrEmpty(discountAmountStr) && double.TryParse(discountAmountStr, out double daVal))
                    discountAmount = daVal;
                if (!string.IsNullOrEmpty(deductibleTextStr) && double.TryParse(deductibleTextStr, out double ddVal))
                    deductibleTextAmount = ddVal;
            }

            // 停车券：抵消停车费与抵消停车时长互斥校验
            if (cvrType == CardVoucherType.ParkingTicket)
            {
                bool hasInsteadMoney = !string.IsNullOrWhiteSpace(insteadMoneyStr);
                bool hasInsteadTime = !string.IsNullOrWhiteSpace(insteadTimeStr);
                if (hasInsteadMoney == hasInsteadTime) // 同时有值或同时无值
                {
                    return (null, "停车券的抵消停车费与抵消停车时长必须且只能填写一项");
                }
            }

            // 库存（所有券类型均需填写，且必须大于0）
            int storeCount = 0;
            int.TryParse(storeCountStr, out storeCount);
            if (storeCount <= 0)
            {
                return (null, "库存必须大于0");
            }

            // 有效期（非入场券）
            IndateType indateType = IndateType.Empty;
            DateTime fixedBegin = DateTime.MinValue;
            DateTime fixedEnd = DateTime.MinValue;
            int delayEffectiveDays = 0;
            int effectiveDays = 0;
            if (cvrType != CardVoucherType.EntranceVoucher)
            {
                switch (indateTypeStr)
                {
                    case "固定时间": indateType = IndateType.Fixed; break;
                    case "发放后立即生效": indateType = IndateType.RelativeCycle; delayEffectiveDays = 0; break;
                    case "发放后": indateType = IndateType.RelativeDays; break;
                    default:
                        return (null, $"有效期类型\"{indateTypeStr}\"无效，有效值：固定时间/发放后立即生效/发放后");
                }
                DateTime.TryParse(fixedBeginStr, out fixedBegin);
                DateTime.TryParse(fixedEndStr, out fixedEnd);
                int.TryParse(delayEffectiveDaysStr, out delayEffectiveDays);
                int.TryParse(effectiveDaysStr, out effectiveDays);
            }

            // afterEffectiveStr → DateCycleType（当周/当月/当年）
            DateCycleType dateCycleType = DateCycleType.ThisWeek;
            if (!string.IsNullOrWhiteSpace(afterEffectiveStr))
            {
                switch (afterEffectiveStr.Trim())
                {
                    case "当周": dateCycleType = DateCycleType.ThisWeek; break;
                    case "当月": dateCycleType = DateCycleType.ThisMonth; break;
                    case "当年": dateCycleType = DateCycleType.ThisYear; break;
                    default:
                        return (null, $"生效后\"{afterEffectiveStr}\"无效，有效值：当周/当月/当年");
                }
            }

            // effectiveDateStr → DelayEffectiveTime（TimeSpan，格式如 09:00）
            TimeSpan delayEffectiveTime = TimeSpan.Zero;
            if (!string.IsNullOrWhiteSpace(effectiveDateStr))
            {
                if (!TimeSpan.TryParse(effectiveDateStr, out delayEffectiveTime))
                {
                    return (null, $"何时生效\"{effectiveDateStr}\"格式无效，请填写如 09:00 格式");
                }
            }

            // expireDateStr → EffectiveTime（TimeSpan，格式如 23:59）
            TimeSpan effectiveTime = TimeSpan.Zero;
            if (!string.IsNullOrWhiteSpace(expireDateStr))
            {
                if (!TimeSpan.TryParse(expireDateStr, out effectiveTime))
                {
                    return (null, $"何时失效\"{expireDateStr}\"格式无效，请填写如 23:59 格式");
                }
            }

            // 核销方：停车券默认商场核销，忽略 Excel 填写
            VerificationType verification;
            if (cvrType == CardVoucherType.ParkingTicket)
            {
                verification = VerificationType.MallVerification;
            }
            else
            {
                verification = VerificationType.None;
                switch (verificationStr)
                {
                    case "商场核销": verification = VerificationType.MallVerification; break;
                    case "商户核销": verification = VerificationType.ShopVerification; break;
                    default:
                        return (null, $"核销方\"{verificationStr}\"无效，有效值：商场核销/商户核销");
                }
            }

            // ===== 商户核销：按名称匹配 JoinShopList =====
            var joinShopList = new List<Mc.CardVoucher.Entity.JoinShop>();
            if (verification == VerificationType.ShopVerification)
            {
                if (string.IsNullOrWhiteSpace(shopVerifyStr))
                {
                    return (null, "核销方为商户核销时，商户名称不能为空");
                }
                var shopNames = shopVerifyStr.Split(new[] { ',', '，' }, StringSplitOptions.RemoveEmptyEntries)
                                             .Select(s => s.Trim())
                                             .Where(s => s.Length > 0)
                                             .ToList();
                var notFoundNames = shopNames.Where(n => !shopList.Any(s => s.Name == n)).ToList();
                if (notFoundNames.Count > 0)
                {
                    return (null, $"以下商户名称未找到：{string.Join("、", notFoundNames)}");
                }
                joinShopList = shopList
                    .Where(s => shopNames.Contains(s.Name))
                    .Select(s => new Mc.CardVoucher.Entity.JoinShop { ID = s.ID, MallID = mallID, Name = s.Name, Logo = s.Logo ?? "" })
                    .ToList();
            }

            // ===== 组装实体 =====
            // 解析可用时段 DPTList
            var dptList = new List<Mc.CardVoucher.Entity.DailyPartTime>();
            var partTimeList = new List<int>();
            if (cvrType != CardVoucherType.EntranceVoucher)
            {
                var weekMap = new Dictionary<string, int>
                {
                    { "周一", 1 }, { "周二", 2 }, { "周三", 3 }, { "周四", 4 },
                    { "周五", 5 }, { "周六", 6 }, { "周日", 7 }
                };
                bool hasBegin = !string.IsNullOrWhiteSpace(dailyBeginStr);
                bool hasEnd = !string.IsNullOrWhiteSpace(dailyEndStr);

                // 开始时间与结束时间必须同时填写或同时不填
                if (hasBegin != hasEnd)
                {
                    return (null, "每日可用时段开始时间与结束时间必须同时填写或同时不填");
                }

                TimeSpan tBegin = TimeSpan.Zero;
                TimeSpan tEnd = TimeSpan.Zero;
                if (hasBegin)
                {
                    if (!TimeSpan.TryParse(dailyBeginStr, out tBegin))
                    {
                        return (null, $"每日开始时间\"{dailyBeginStr}\"格式无效，请填写如 09:00 格式");
                    }
                    if (!TimeSpan.TryParse(dailyEndStr, out tEnd))
                    {
                        return (null, $"每日结束时间\"{dailyEndStr}\"格式无效，请填写如 21:00 格式");
                    }
                }
                foreach (var part in usableTimeStr.Split(new[] { '、', ',', '，' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    var key = part.Trim();
                    if (weekMap.TryGetValue(key, out int week))
                    {
                        partTimeList.Add(week);
                        if (hasBegin)
                            dptList.Add(new Mc.CardVoucher.Entity.DailyPartTime { Week = week, TimeBegin = tBegin, TimeEnd = tEnd });
                    }
                    else
                    {
                        return (null, $"可用时段\"{key}\"无效，有效値：周一/周二/周三/周四/周五/周六/周日");
                    }
                }
            }

            // 可用时段必须至少填写一个
            if (cvrType != CardVoucherType.EntranceVoucher && (partTimeList == null || partTimeList.Count == 0))
            {
                return (null, "可用时段不能为空，至少需填写一个");
            }

            var cvr = new CardVoucherRule
            {
                MallID = mallID,
                Name = name,
                Subtitle = subtitle,
                Color = "#63b359",
                Type = cvrType,
                SingleCosts = singleCosts,
                ReduceMoney = reduceMoney,
                Subsidy = singleSubsidy,
                MallLogo = mallConfig.Logo,
                MallName = mallConfig.Name,

                Deductible = cvrType == CardVoucherType.Vouchers ? deductible : cvrType == CardVoucherType.DiscountCoupon ? deductibleTextAmount : null,
                DiscountAmount = discountAmount,
                ExchangeInfo = cvrType == CardVoucherType.ExchangeVoucher ? exchangeInfo :
                               cvrType == CardVoucherType.EntranceVoucher ? entranceInfo : null,
                YouHuiInfo = cvrType == CardVoucherType.Coupon ? youHuiInfo : null,
                StoreCount = storeCount,
                IndateType = indateType,
                FixedDateBegin = fixedBegin,
                FixedDateEnd = fixedEnd,
                DelayEffectiveDays = delayEffectiveDays,
                EffectiveDays = effectiveDays,
                Verification = verification,
                UseDesc = FormatUseDesc(useDesc),
                InsteadMoney = cvrType == CardVoucherType.ParkingTicket
                    ? (double.TryParse(insteadMoneyStr, out double im) ? im : 0) : 0,
                InsteadTime = cvrType == CardVoucherType.ParkingTicket
                    ? (long.TryParse(insteadTimeStr, out long it) ? it : 0) : 0,
                LevelType = LevelType.Mall,
                CreateLevelType = CreateLevelType.OneSelf,
                DPTList = dptList,
                PartTimeList = partTimeList,
                IsAllApplyBusiness = true,  // 导入时默认支持全部核销渠道
                JoinMallList = new System.Collections.Generic.List<Mc.CardVoucher.Entity.JoinMall> { new Mc.CardVoucher.Entity.JoinMall { ID = mallID, Name = mallConfig.Name, Logo = mallConfig.Logo } },
                State = State.Normal,
                DateCycleType = dateCycleType,
                DelayEffectiveTime = delayEffectiveTime,
                EffectiveTime = effectiveTime,
                ShowType = cvrType == CardVoucherType.ParkingTicket ? CouponShowType.DoNotShowCode : CouponShowType.QRCode,
                JoinShopList = joinShopList,
                JumpButton = cvrType == CardVoucherType.ParkingTicket
                    ? new Mc.CardVoucher.Entity.JumpButton { Show = true, Name = "去缴停车费", SysResID = 0 }
                    : new Mc.CardVoucher.Entity.JumpButton { Show = false, Name = "", SysResID = 0 },
                ConsumerHotline = servicePhoneStr,
                ExpireMsgTime = new MsgTime()
                {
                    Ahead = 1,
                    NoticeTime = new TimeSpan(10, 0, 0)
                }
            };

            // ===== 调用 Service 统一校验 =====
            var validateResult = ValidateCVRuleForImport(cvr);
            if (!validateResult.IsValid)
            {
                return (null, validateResult.ErrorMsg);
            }

            return (cvr, null);
        }

        #endregion

        #region 批量导入-单条数据校验

        /// <summary>
        /// 批量导入券模板时，对单条数据进行字段校验
        /// </summary>
        /// <param name="cvr">已组装好的券模板实体</param>
        /// <returns>(IsValid, ErrorMsg)</returns>
        public (bool IsValid, string ErrorMsg) ValidateCVRuleForImport(CardVoucherRule cvr)
        {
            // 券名称：必填，<=20个汉字（40字节）
            if (string.IsNullOrWhiteSpace(cvr.Name))
                return (false, "券名称不能为空");
            if (ImportBytesLengthCorrect(cvr.Name) > 40)
                return (false, "券名称不能超过20个汉字");

            // 副标题：<=18个汉字（36字节）
            if (!string.IsNullOrEmpty(cvr.Subtitle) && ImportBytesLength(cvr.Subtitle) > 36)
                return (false, "副标题不能超过18个汉字");

            // 单张成本：若有值必须是合法价格格式（最多2位小数）
            if (cvr.SingleCosts != 0 && !ImportIsPrice(cvr.SingleCosts))
                return (false, "单张成本格式错误，最多保留2位小数");

            // 按券类型校验特定字段
            switch (cvr.Type)
            {
                case CardVoucherType.Vouchers:
                    // 代金券：减免金额必填，>=1，最多2位小数
                    if (!cvr.ReduceMoney.HasValue || cvr.ReduceMoney.Value < 1)
                        return (false, "代金券的减免金额必填且不能小于1");
                    if (!ImportIsPrice((double)cvr.ReduceMoney.Value))
                        return (false, "代金券的减免金额格式错误，最多保留2位小数");
                    // 抵扣条件：若有值需合法价格格式
                    if (cvr.Deductible.HasValue && !ImportIsPrice((double)cvr.Deductible.Value))
                        return (false, "代金券的抵扣条件格式错误，最多保留2位小数");
                    break;

                case CardVoucherType.DiscountCoupon:
                    // 折扣券：折扣额度必填，1~9.9，且最多1位小数
                    if (!cvr.DiscountAmount.HasValue || cvr.DiscountAmount.Value < 1 || cvr.DiscountAmount.Value > 9.9)
                        return (false, "折扣券的折扣额度必填且范围为1~9.9");
                    if (!ImportIsOneDecimal((double)cvr.DiscountAmount.Value))
                        return (false, "折扣券的折扣额度最多保留1位小数");
                    break;

                case CardVoucherType.ExchangeVoucher:
                    // 兑换券：兑换/优惠说明必填，<=300个汉字（600字节）
                    if (string.IsNullOrEmpty(cvr.ExchangeInfo))
                        return (false, "兑换券的兑换说明不能为空");
                    if (ImportBytesLength(cvr.ExchangeInfo) > 600)
                        return (false, "兑换券的兑换说明不能超过300个汉字");
                    break;

                case CardVoucherType.EntranceVoucher:
                    // 入场券：兑换/优惠说明必填，<=400个汉字（800字节）
                    if (string.IsNullOrEmpty(cvr.ExchangeInfo))
                        return (false, "入场券的说明不能为空");
                    if (ImportBytesLength(cvr.ExchangeInfo) > 800)
                        return (false, "入场券的说明不能超过400个汉字");
                    break;

                case CardVoucherType.Coupon:
                    // 优惠券：YouHuiInfo必填，<=300个汉字（600字节）
                    if (string.IsNullOrEmpty(cvr.YouHuiInfo))
                        return (false, "优惠券的优惠说明不能为空");
                    if (ImportBytesLength(cvr.YouHuiInfo) > 600)
                        return (false, "优惠券的优惠说明不能超过300个汉字");
                    break;
            }

            // 简介：若有值，<=30个汉字（60字节）
            if (!string.IsNullOrEmpty(cvr.Desc) && ImportBytesLength(cvr.Desc) > 60)
                return (false, "简介不能超过30个汉字");

            // 库存：非入场券时必填，正整数，>=1，最多9位数字
            if (cvr.Type != CardVoucherType.EntranceVoucher)
            {
                if (cvr.StoreCount <= 0)
                    return (false, "库存必须大于0");
                if (cvr.StoreCount.ToString().Length > 9)
                    return (false, "库存最多9位数字");
            }

            //��效期类型：非入场券时必须为Fixed(2)或RelativeDays(3)
            if (cvr.Type != CardVoucherType.EntranceVoucher)
            {
                if (cvr.IndateType == IndateType.Fixed)
                {
                    if (cvr.FixedDateBegin == DateTime.MinValue || cvr.FixedDateEnd == DateTime.MinValue)
                        return (false, "固定有效期的开始和结束日期不能为空");
                    if (cvr.FixedDateBegin.Date < DateTime.Today)
                        return (false, "固定有效期开始时间不能早于今天");
                    if (cvr.FixedDateEnd <= cvr.FixedDateBegin)
                        return (false, "固定有效期的结束日期必须大于开始日期");
                }
                else if (cvr.IndateType == IndateType.RelativeDays)
                {
                    if (cvr.DelayEffectiveDays < 0 || cvr.DelayEffectiveDays > 365)
                        return (false, "相对生效天数范围为0~365");
                    if (cvr.EffectiveDays < 1 || cvr.EffectiveDays > 1300)
                        return (false, "相对失效天数范围为1~1300");
                }
            }

            // 核销方：1=商场核销，2=商户核销，3=全部核销
            if (cvr.Verification == VerificationType.None)
                return (false, "核销方不能为空，有效值：1(商场)、2(商户)、3(全部)");

            // 使用须知：必填，1~8000字节
            if (string.IsNullOrWhiteSpace(cvr.UseDesc))
                return (false, "使用须知不能为空");
            if (ImportBytesLength(cvr.UseDesc) < 1 || ImportBytesLength(cvr.UseDesc) > 8000)
                return (false, "使用须知长度必须在1~8000字符之间");

            // 客服电话：非空时必须为合法数字
            if (!string.IsNullOrWhiteSpace(cvr.ConsumerHotline) && !double.TryParse(cvr.ConsumerHotline, out _))
                return (false, "【客服电话】输入错误");

            // XSS校验
            if (!Mc.CardVoucher.MP.Service.Common.RuleHandle.XSSValidate(cvr))
                return (false, "内容含有非法字符，请勿输入html标签或JS脚本");

            // 每日可用时段校验（对齐前端 verificationDailyPartTime）
            if (cvr.DPTList != null && cvr.DPTList.Count > 0)
            {
                for (int i = 0; i < cvr.DPTList.Count; i++)
                {
                    var dpt = cvr.DPTList[i];
                    if (dpt.TimeEnd <= dpt.TimeBegin)
                        return (false, $"每日可用时段第{i + 1}条：结束时间必须大于开始时间");
                    if ((dpt.TimeEnd - dpt.TimeBegin).TotalMinutes < 30)
                        return (false, $"每日可用时段第{i + 1}条：开始与结束时间间隔不能小于30分钟");
                }
            }

            // 核销渠道限制校验：未勾选"全部渠道"时，至少需指定一个渠道
            if (!cvr.IsAllApplyBusiness)
            {
                if (cvr.ApplyChannelList == null || cvr.ApplyChannelList.Count == 0)
                    return (false, "未选择全部核销渠道时，至少需要选择一个核销渠道");
            }

            // 核销商户校验：商家核销时 JoinShopList 不能为空
            if (cvr.Verification == VerificationType.ShopVerification)
            {
                if (cvr.JoinShopList == null || cvr.JoinShopList.Count == 0)
                    return (false, "商家核销时必须选择至少一个核销商户");
            }

            return (true, null);
        }

        /// <summary>计算字符串字节数（与前端 getBytesLength 一致，含前端 substring(ii,1) 逻辑）</summary>
        private static int ImportBytesLength(string str)
        {
            if (string.IsNullOrEmpty(str)) return 0;
            int l = 0;
            for (int ii = 0; ii < str.Length; ii++)
            {
                // 复刻前端 str.substring(ii, 1) 行为：
                // ii=0 → str[0..1) 即第1个字符
                // ii=1 → str[1..1) 即空串
                // ii>1 → JS substring 交换参数 → str[1..ii) 即第2到第ii个字符
                bool hasNonAscii;
                if (ii == 0)
                {
                    hasNonAscii = str[0] > 0xFF;
                }
                else if (ii == 1)
                {
                    hasNonAscii = false; // 空串
                }
                else
                {
                    hasNonAscii = false;
                    for (int j = 1; j < ii; j++)
                    {
                        if (str[j] > 0xFF) { hasNonAscii = true; break; }
                    }
                }
                l += hasNonAscii ? 2 : 1;
            }
            return l;
        }

        /// <summary>计算字符串字节数（与前端 replace(/([^x00-xff])/g,"$1a").length 一致）</summary>
        /// <remarks>前端正则 [^x00-xff] 无反斜杠，字符类实际为 0x30~0x78 范围，空格/!/. /y/z 等不在其中，算2字节</remarks>
        private static int ImportBytesLengthCorrect(string str)
        {
            if (string.IsNullOrEmpty(str)) return 0;
            int len = 0;
            for (int i = 0; i < str.Length; i++)
                len += IsInX00XffClass(str[i]) ? 1 : 2;
            return len;
        }

        /// <summary>判断字符是否在前端 [x00-xff] 字符类内（即 0x30~0x78 范围）</summary>
        private static bool IsInX00XffClass(char c)
        {
            // JS regex [x00-xff] 解析为: x, 0, 0-x (range 0x30~0x78), f, f
            // 实际等于范围 0x30~0x78（数字、大写字母、部分符号、小写 a~x）
            return c >= 0x30 && c <= 0x78;
        }

        /// <summary>是否合法价格（最多2位小数）</summary>
        private static bool ImportIsPrice(double value)
            => Math.Round(value, 2) == value;

        /// <summary>是否最多1位小数</summary>
        private static bool ImportIsOneDecimal(double value)
            => Math.Round(value, 1) == value;

        /// <summary>
        /// 格式化使用须知文本：将空格替换为 &amp;nbsp;，将换行分段用 &lt;p&gt; 标签包裹
        /// </summary>
        /// <param name="useDesc">原始使用须知文本</param>
        /// <returns>格式化后的 HTML 片段</returns>
        private static string FormatUseDesc(string useDesc)
        {
            if (string.IsNullOrEmpty(useDesc))
                return useDesc;

            // 统一换行符为 \n，按换行分割成段落
            var lines = useDesc.Replace("\r\n", "\n").Replace("\r", "\n").Split('\n');
            var sb = new System.Text.StringBuilder();
            foreach (var line in lines)
            {
                // 空格替换为 &nbsp;
                string formatted = line.Replace(" ", "&nbsp;");
                sb.Append("<p>").Append(formatted).Append("</p>");
            }
            return sb.ToString();
        }

        #endregion
    }
}
