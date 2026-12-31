using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Text.RegularExpressions;
using MongoDB.Bson;
using Mc.Gift.Entity;
using Mc.Gift.MP.ContractModel.Base;
using Mc.Gift.MP.ContractModel.Gift.Model.Risk;
using Mc.Gift.MP.ContractModel.Gift.Request;
using Mc.Gift.Repository;
using MongoDB.Driver;

namespace Mc.Gift.MP.Service.Gift
{
    public class GiftRiskRecordService : BaseService
    {
        private readonly GiftRiskRecordRepo records;
        public GiftRiskRecordService(GiftRiskRecordRepo records)
        {
            this.records = records;
        }

        public async Task<BasePageResponse<GiftRiskRecordModel>> GetPageList(GiftRiskRecordPageRequest request)
        {
            if (!CheckMallPermission(request.MallID))
            {
                return new BasePageResponse<GiftRiskRecordModel>
                {
                    Code = 0,
                    Message = "没有此商场权限"
                };
            }

            var filter = CreateFilter(request);
            var count = await records.CountRecordsAsync(filter);
            var size = request.PageSize > 0 ? request.PageSize : 20;
            var items = await records.QueryAsync(filter, (Math.Max(1, request.PageIndex) - 1) * size, size);
            return new BasePageResponse<GiftRiskRecordModel>
            {
                Data = items.Select(ToModel).ToList(),
                Count = count
            };
        }

        public async Task<List<GiftRiskRecordModel>> ExportList(GiftRiskRecordPageRequest request)
        {
            if (!CheckMallPermission(request.MallID))
            {
                throw new UnauthorizedAccessException("没有此商场权限");
            }

            var items = await records.QueryAsync(CreateFilter(request));
            return items.Select(ToModel).ToList();
        }

        internal static FilterDefinition<GiftRiskRecord> CreateFilter(GiftRiskRecordPageRequest request)
        {
            var filter = GiftRiskRecordRepo.Filter.Eq(x => x.MallID, request.MallID);
            if (!string.IsNullOrWhiteSpace(request.EventID))
            {
                filter &= GiftRiskRecordRepo.Filter.Eq(x => x.ID, request.EventID);
            }

            if (!string.IsNullOrWhiteSpace(request.QueryID))
            {
                filter &= GiftRiskRecordRepo.Filter.Eq(x => x.QueryID, request.QueryID);
            }

            if (!string.IsNullOrWhiteSpace(request.GiftName))
            {
                filter &= GiftRiskRecordRepo.Filter.Regex(x => x.GiftName, new BsonRegularExpression(Regex.Escape(request.GiftName)));
            }

            if (!string.IsNullOrWhiteSpace(request.OrderNo))
            {
                filter &= GiftRiskRecordRepo.Filter.Eq(x => x.OrderNo, request.OrderNo);
            }

            if (request.UID.HasValue)
            {
                filter &= GiftRiskRecordRepo.Filter.Eq(x => x.UID, request.UID.Value);
            }

            if (!string.IsNullOrWhiteSpace(request.Mobile))
            {
                filter &= GiftRiskRecordRepo.Filter.Eq(x => x.Mobile, request.Mobile);
            }

            if (request.GiftID.HasValue)
            {
                filter &= GiftRiskRecordRepo.Filter.Eq(x => x.GiftID, request.GiftID.Value);
            }

            if (request.RiskLevel.HasValue)
            {
                filter &= GiftRiskRecordRepo.Filter.Eq(x => x.RiskLevel, request.RiskLevel.Value);
            }

            if (!string.IsNullOrWhiteSpace(request.DisposalType))
            {
                filter &= GiftRiskRecordRepo.Filter.Eq(x => x.DisposalType, request.DisposalType);
            }

            if (!string.IsNullOrWhiteSpace(request.VerifyResult))
            {
                filter &= GiftRiskRecordRepo.Filter.Eq(x => x.VerifyResult, request.VerifyResult);
            }

            if (request.HasResponse.HasValue)
            {
                filter &= GiftRiskRecordRepo.Filter.Eq(x => x.HasResponse, request.HasResponse.Value);
            }

            if (request.QueryStartTime.HasValue)
            {
                filter &= GiftRiskRecordRepo.Filter.Gte(x => x.QueryTime, request.QueryStartTime.Value);
            }

            if (request.QueryEndTime.HasValue)
            {
                filter &= GiftRiskRecordRepo.Filter.Lt(x => x.QueryTime, request.QueryEndTime.Value);
            }

            return filter;
        }

        private static GiftRiskRecordModel ToModel(GiftRiskRecord record)
        {
            return new GiftRiskRecordModel
            {
                EventID = record.ID,
                OrderNo = record.OrderNo,
                UID = record.UID,
                Mobile = record.Mobile,
                GiftID = record.GiftID,
                GiftName = record.GiftName,
                Count = record.Count,
                FirstRequestTime = record.FirstRequestTime,
                GiftPayType = record.GiftPayType,
                QueryTime = record.QueryTime,
                HasResponse = record.HasResponse,
                QueryID = record.QueryID,
                ResponseTime = record.ResponseTime,
                RiskLevel = record.RiskLevel,
                DisposalType = record.DisposalType,
                DisposalMethod = record.DisposalMethod,
                DisposalTime = record.DisposalTime,
                VerifyResult = record.VerifyResult,
                BlockMessage = record.DisposalType == "BLOCKED" ? record.BlockMessage : null,
                PaidBonus = record.PaidBonus,
                PaidMoney = record.PaidMoney,
                BlockedLossAmount = record.BlockedLossAmount
            };
        }
    }
}
