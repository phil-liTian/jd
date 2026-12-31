using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Mc.Gift.Entity;
using Mc.Gift.Enum;
using Mc.Gift.MP.ContractModel.Base;
using Mc.Gift.MP.ContractModel.Gift.Model.Risk;
using Mc.Gift.MP.ContractModel.Gift.Request;
using Mc.Gift.MP.ContractModel.Util;
using Mc.Gift.Repository;
using MongoDB.Driver;
using NLog;

namespace Mc.Gift.MP.Service.Gift
{
    public class GiftRiskRuleService : BaseService
    {
        private static readonly Logger Log = LogManager.GetCurrentClassLogger();
        private readonly GiftRiskRuleRepo rules;
        private readonly GiftInfoRepo gifts;
        private readonly GiftRiskRuleWriteLock writeLock;
        public GiftRiskRuleService(GiftRiskRuleRepo rules, GiftInfoRepo gifts, GiftRiskRuleWriteLock writeLock)
        {
            this.rules = rules;
            this.gifts = gifts;
            this.writeLock = writeLock;
        }

        public async Task<BasePageResponse<GiftRiskRuleModel>> GetPageList(GiftRiskRulePageRequest request)
        {
            if (!CheckMallPermission(request.MallID))
            {
                return new BasePageResponse<GiftRiskRuleModel>
                {
                    Code = 0,
                    Message = "没有此商场权限"
                };
            }

            var page = await rules.GetPageAsync(request.MallID, request.IsEnabled, Math.Max(1, request.PageIndex), request.PageSize > 0 ? request.PageSize : 20);
            return new BasePageResponse<GiftRiskRuleModel>
            {
                Data = page.Items.Select(ToModel).ToList(),
                Count = page.Count
            };
        }

        public async Task<BaseResponse<GiftRiskRuleModel>> GetInfo(BaseIDRequest request)
        {
            if (!CheckMallPermission(request.MallID))
            {
                return new BaseResponse<GiftRiskRuleModel>
                {
                    Code = 0,
                    Message = "没有此商场权限"
                };
            }

            var rule = await rules.GetRuleAsync(request.MallID, request.ID);
            if (rule == null)
            {
                return new BaseResponse<GiftRiskRuleModel> { Code = 0, Message = "规则不存在" };
            }

            var model = ToModel(rule);
            var giftIDs = rule.Gifts.Select(x => x.GiftID).ToList();
            var currentGifts = await gifts.GetListAsync(GiftInfoRepo.Filter.Where(x => x.MallID == request.MallID && giftIDs.Contains(x.ID)));
            model.Gifts = rule.Gifts.Select(item =>
            {
                var current = currentGifts.FirstOrDefault(x => x.ID == item.GiftID);
                var gift = current == null
                    ? new GiftRiskGiftModel { GiftID = item.GiftID, GiftName = item.GiftName }
                    : ToGiftModel(current);
                gift.LossAmount = item.LossAmount;
                return gift;
            }).ToList();
            return new BaseResponse<GiftRiskRuleModel> { Data = model };
        }

        public Task<BaseResponse<long>> Save(GiftRiskRuleSaveRequest request)
        {
            return WriteAsync(request.MallID, "保存", async () =>
            {
                var error = Validate(request);
                if (error != null)
                {
                    return Failure(error);
                }

                var rule = request.ID.HasValue ? await rules.GetRuleAsync(request.MallID, request.ID.Value) : null;
                if (request.ID.HasValue && rule == null)
                {
                    return Failure("规则不存在");
                }

                var selectedIDs = request.Gifts.Select(x => x.GiftID).ToList();
                var selectedGifts = await gifts.GetListAsync(GiftInfoRepo.Filter.Where(x => x.MallID == request.MallID && x.Status != GiftStatus.Deleted && selectedIDs.Contains(x.ID)));
                if (selectedGifts.Count != selectedIDs.Count)
                {
                    return Failure("所选礼品不存在或已删除");
                }

                if (await HasConflictAsync(request.MallID, request.ID, request.StartTime, request.EndTime, selectedIDs))
                {
                    return Failure("所选礼品在该时段已有风控规则");
                }

                var now = DateTime.Now;
                var isNew = rule == null;
                if (isNew)
                {
                    rule = new GiftRiskRule
                    {
                        MallID = request.MallID,
                        CreateTime = now,
                        CreatorID = CurrentUser.UserId,
                        Creator = CurrentUser.UserName
                    };
                }

                rule.IsEnabled = request.IsEnabled;
                rule.StartTime = request.StartTime;
                rule.EndTime = request.EndTime;
                rule.Gifts = request.Gifts.Select(x => new GiftRiskRuleGift { GiftID = x.GiftID, GiftName = selectedGifts.First(g => g.ID == x.GiftID).Name, LossAmount = x.LossAmount ?? 0 }).ToList();
                rule.Levels = request.Levels.Select(x => new GiftRiskRuleLevel { RiskLevel = x.RiskLevel, DisposalType = x.DisposalType, BlockMessage = x.BlockMessage }).ToList();
                rule.UpdateTime = now;
                rule.UpdatorID = CurrentUser.UserId;
                rule.Updator = CurrentUser.UserName;
                if (isNew)
                {
                    await rules.InsertAsync(rule);
                }
                else if (!await rules.UpdateRuleAsync(rule))
                {
                    return Failure("规则不存在");
                }

                Log.Info("风控规则保存 mallID={0} ruleID={1} operatorID={2}", request.MallID, rule.ID, CurrentUser.UserId);
                return new BaseResponse<long>
                {
                    Data = rule.ID
                };
            });
        }

        public Task<BaseResponse<long>> UpdateStatus(GiftRiskRuleStatusRequest request)
        {
            return WriteAsync(request.MallID, "启停", async () =>
            {
                var rule = await rules.GetRuleAsync(request.MallID, request.ID);
                if (rule == null)
                {
                    return Failure("规则不存在");
                }

                var error = Validate(ToModel(rule));
                if (error != null)
                {
                    return Failure(error);
                }

                if (await HasConflictAsync(rule.MallID, rule.ID, rule.StartTime, rule.EndTime, rule.Gifts.Select(x => x.GiftID).ToList()))
                {
                    return Failure("所选礼品在该时段已有风控规则");
                }

                rule.IsEnabled = request.IsEnabled;
                rule.UpdateTime = DateTime.Now;
                rule.UpdatorID = CurrentUser.UserId;
                rule.Updator = CurrentUser.UserName;
                if (!await rules.UpdateRuleAsync(rule))
                {
                    return Failure("规则不存在");
                }

                Log.Info("风控规则启停 mallID={0} ruleID={1} enabled={2} operatorID={3}", rule.MallID, rule.ID, rule.IsEnabled, CurrentUser.UserId);
                return new BaseResponse<long>
                {
                    Data = 1
                };
            });
        }

        public Task<BaseResponse<long>> Delete(BaseIDRequest request)
        {
            return WriteAsync(request.MallID, "删除", async () =>
            {
                var rule = await rules.GetRuleAsync(request.MallID, request.ID);
                if (rule == null)
                {
                    return Failure("规则不存在");
                }

                rule.IsDeleted = true;
                rule.UpdateTime = DateTime.Now;
                rule.UpdatorID = CurrentUser.UserId;
                rule.Updator = CurrentUser.UserName;
                if (!await rules.UpdateRuleAsync(rule))
                {
                    return Failure("规则不存在");
                }

                Log.Info("风控规则逻辑删除 mallID={0} ruleID={1} operatorID={2}", rule.MallID, rule.ID, CurrentUser.UserId);
                return new BaseResponse<long>
                {
                    Data = 1
                };
            });
        }

        public async Task<BasePageResponse<GiftRiskGiftModel>> GetGiftPageList(GiftRiskGiftPageRequest request)
        {
            if (!CheckMallPermission(request.MallID))
            {
                return new BasePageResponse<GiftRiskGiftModel>
                {
                    Code = 0,
                    Message = "没有此商场权限"
                };
            }

            var filter = GiftInfoRepo.Filter.Where(x => x.MallID == request.MallID && x.Status != GiftStatus.Deleted);
            if (!string.IsNullOrWhiteSpace(request.Keyword))
            {
                var keyword = request.Keyword.Trim();
                if (long.TryParse(keyword, out var id))
                {
                    filter &= GiftInfoRepo.Filter.Where(x => x.ID == id || x.Name.Contains(keyword));
                }
                else
                {
                    filter &= GiftInfoRepo.Filter.Where(x => x.Name.Contains(keyword));
                }
            }

            // 时间只决定可选状态，不改变礼品查询范围或分页总数。
            var occupiedGiftIDs = new HashSet<long>();
            if (request.StartTime.HasValue && request.EndTime.HasValue && request.StartTime.Value < request.EndTime.Value)
            {
                var overlapping = await rules.GetOverlappingAsync(request.MallID, request.ID, request.StartTime.Value, request.EndTime.Value);
                occupiedGiftIDs.UnionWith(overlapping.SelectMany(x => x.Gifts).Select(x => x.GiftID));
            }

            var size = request.PageSize > 0 ? request.PageSize : 20;
            var count = await gifts.CountAsync(filter);
            var items = await gifts.GetListAsync(filter, sort: GiftInfoRepo.Sort.Descending(x => x.ID), skip: (Math.Max(1, request.PageIndex) - 1) * size, limit: size);
            return new BasePageResponse<GiftRiskGiftModel>
            {
                Count = count,
                Data = items.Select(x =>
                {
                    var model = ToGiftModel(x);
                    model.CanSelect = !occupiedGiftIDs.Contains(x.ID);
                    return model;
                }).ToList()
            };
        }

        private async Task<BaseResponse<long>> WriteAsync(long mallID, string operation, Func<Task<BaseResponse<long>>> action)
        {
            if (!CheckMallPermission(mallID))
            {
                return Failure("没有此商场权限");
            }

            try
            {
                await using (var handle = await writeLock.TryAcquireAsync(mallID))
                {
                    if (handle == null)
                    {
                        Log.Warn("风控规则写锁占用 mallID={0} operation={1}", mallID, operation);
                        return Failure("当前商场的风控规则正在更新，请稍后重试");
                    }

                    return await action();
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex, "风控规则写入失败 mallID={0} operation={1}", mallID, operation);
                return Failure("系统繁忙，请稍后重试");
            }
        }

        private async Task<bool> HasConflictAsync(long mallID, long? id, DateTime start, DateTime end, List<long> giftIDs)
        {
            var overlapping = await rules.GetOverlappingAsync(mallID, id, start, end);
            var conflict = overlapping.Any(x => x.Gifts.Any(g => giftIDs.Contains(g.GiftID)));
            if (conflict)
            {
                Log.Warn("风控规则礼品时段冲突 mallID={0} ruleID={1}", mallID, id);
            }

            return conflict;
        }

        internal static string Validate(GiftRiskRuleModel request)
        {
            if (request.StartTime >= request.EndTime)
            {
                return "结束时间必须晚于开始时间";
            }

            if (request.Gifts == null || request.Gifts.Count == 0 || request.Gifts.Any(x => x == null) || request.Gifts.Select(x => x.GiftID).Distinct().Count() != request.Gifts.Count)
            {
                return "请选择礼品且不能重复";
            }

            if (request.Gifts.Any(x => x.LossAmount < 0 || (x.LossAmount.HasValue && decimal.Round(x.LossAmount.Value, 2) != x.LossAmount.Value)))
            {
                return "资损金额不能为负数且最多两位小数";
            }

            if (request.Levels == null || request.Levels.Count != 5 || request.Levels.Any(x => x == null) || request.Levels.Select(x => x.RiskLevel).Distinct().Count() != 5 || request.Levels.Any(x => x.RiskLevel < 1 || x.RiskLevel > 5))
            {
                return "请完整配置风险等级1至5";
            }

            if (request.Levels.Any(x => x.DisposalType != "ALLOWED" && x.DisposalType != "VERIFY" && x.DisposalType != "BLOCKED"))
            {
                return "处置类别无效";
            }

            if (request.Levels.Any(x => x.DisposalType == "BLOCKED" && string.IsNullOrWhiteSpace(x.BlockMessage)))
            {
                return "请输入拦截提示文案";
            }

            if (request.Levels.Any(x => x.DisposalType == "BLOCKED" && x.BlockMessage.Length > 100))
            {
                return "拦截提示文案最多100个字符";
            }

            return null;
        }

        private static GiftRiskGiftModel ToGiftModel(GiftInfo gift)
        {
            var expired = gift.Status == GiftStatus.Normal && gift.OfflineTime.HasValue && gift.OfflineTime.Value < DateTime.Now;
            return new GiftRiskGiftModel
            {
                GiftID = gift.ID,
                GiftName = gift.Name,
                GiftCategoryName = gift.GiftCategoryName,
                CouponCount = gift.CouponCount,
                PayType = (int)gift.PayType,
                PayTypeName = DataDict.GiftPayTypeDict.TryGetValue(gift.PayType, out var payTypeName) ? payTypeName : "--",
                Bonus = gift.Bonus,
                PayMoney = gift.PayMoney,
                Status = (int)gift.Status,
                StatusName = expired ? "已过期" : DataDict.GiftStatusVDict.TryGetValue(gift.Status, out var statusName) ? statusName : "--",
                CanSelect = true
            };
        }

        private static BaseResponse<long> Failure(string message) => new BaseResponse<long>
        {
            Code = 0,
            Message = message
        };
        private static GiftRiskRuleModel ToModel(GiftRiskRule rule)
        {
            return new GiftRiskRuleModel
            {
                ID = rule.ID,
                MallID = rule.MallID,
                CreateTime = rule.CreateTime,
                CreatorID = rule.CreatorID,
                Creator = rule.Creator,
                UpdateTime = rule.UpdateTime,
                UpdatorID = rule.UpdatorID,
                Updator = rule.Updator,
                IsEnabled = rule.IsEnabled,
                StartTime = rule.StartTime,
                EndTime = rule.EndTime,
                Gifts = rule.Gifts.Select(x => new GiftRiskGiftModel { GiftID = x.GiftID, GiftName = x.GiftName, LossAmount = x.LossAmount }).ToList(),
                Levels = rule.Levels.Select(x => new GiftRiskLevelModel { RiskLevel = x.RiskLevel, DisposalType = x.DisposalType, BlockMessage = x.BlockMessage }).ToList()
            };
        }
    }
}
