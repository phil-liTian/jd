// Test-only stand-ins for private packages and the surrounding application.
// Do not copy to production or infer private API compatibility from this harness.
using Mc.Gift.Entity;
using MongoDB.Driver;
using System.Linq.Expressions;

namespace Repository.IEntity
{
    public interface IEntity<T>
    {
        T ID { get; set; }
    }

    public interface IAutoIncr<T> : IEntity<T>
    {
    }
}

namespace MallCoo.Framework.MongoDB
{
    public class MongoClientOptions
    {
    }
}

namespace Mc.Gift.BaseRepository
{
    public class GiftDataAccess
    {
    }
}

namespace Mc.Gift.BaseRepository.Mongo
{
    public class GiftBaseRepository_Mongo<T, TKey>
        where T : class
    {
        protected IMongoDatabase Database => throw new InvalidOperationException("Real Mongo access forbidden in isolated tests");
        public static FilterDefinitionBuilder<T> Filter => Builders<T>.Filter;
        public static UpdateDefinitionBuilder<T> Update => Builders<T>.Update;
        public static SortDefinitionBuilder<T> Sort => Builders<T>.Sort;

        public GiftBaseRepository_Mongo(GiftDataAccess data, MallCoo.Framework.MongoDB.MongoClientOptions options)
        {
        }

        public Task InsertAsync(T value) => throw new InvalidOperationException("Real Mongo access forbidden");
    }
}

// External private enum used by the real contract dictionary; gift/redeem enums are source-linked.
namespace Mc.Mall.Enum
{
    public enum Status { Normal = 1, Freezed = 0, Deleted = -1 }
}

namespace Mc.Gift.Entity
{
    public class GiftInfo
    {
        public long ID { get; set; }
        public long? MallID { get; set; }
        public string Name { get; set; }
        public double? MarketPrice { get; set; }
        public Mc.Gift.Enum.GiftPayType PayType { get; set; }
        public string GiftCategoryName { get; set; }
        public int CouponCount { get; set; }
        public double Bonus { get; set; }
        public double PayMoney { get; set; }
        public DateTime? OfflineTime { get; set; }
        public Mc.Gift.Enum.GiftStatus Status { get; set; }
    }

    public class GiftOrder
    {
        public long ID { get; set; }
        public string OrderNo { get; set; }
        public string RiskEventID { get; set; }
        public double RealFee { get; set; }
    }
}

namespace Mc.Gift.Repository
{
    public class GiftInfoRepo
    {
        public static FilterDefinitionBuilder<GiftInfo> Filter => Builders<GiftInfo>.Filter;
        public static SortDefinitionBuilder<GiftInfo> Sort => Builders<GiftInfo>.Sort;

        public virtual Task<List<GiftInfo>> GetListAsync(FilterDefinition<GiftInfo> filter, SortDefinition<GiftInfo> sort = null, int? skip = null, int? limit = null) => throw new InvalidOperationException("Real gift lookup forbidden");
        public virtual Task<long> CountAsync(FilterDefinition<GiftInfo> filter) => throw new InvalidOperationException("Real gift lookup forbidden");
    }
}

namespace Mc.Gift.MP.ContractModel.Base
{
    public class BaseIDRequest
    {
        public long MallID { get; set; }
        public long ID { get; set; }
    }

    public class BasePageRequest
    {
        public long MallID { get; set; }
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
    }

    public class BaseResponse<T>
    {
        public int Code { get; set; } = 1;
        public string Message { get; set; }
        public T Data { get; set; }
    }

    public class BasePageResponse<T> : BaseResponse<List<T>>
    {
        public long Count { get; set; }
    }
}

namespace Mc.Gift.ClientApp.ContractModel
{
    public class ExchangeRequest
    {
        public long MallID { get; set; }
        public long UID { get; set; }
        public long GID { get; set; }
        public int Count { get; set; }
        public string IP { get; set; }
        public string BlackBox { get; set; }
        public string BehaviorToken { get; set; }
        public string RiskEventID { get; set; }
        public VerifySlideTokenCRequest VerifySlideTokenCRequest { get; set; }
    }

    public class ExchangeResponse
    {
        public int Code { get; set; }
        public string Message { get; set; }
        public string RiskEventID { get; set; }
        public string RiskDisposalType { get; set; }
        public string RiskVerifyResult { get; set; }
    }
}

namespace Mc.Gift.ClientApp.Service
{
    public class GiftMangerService
    {
        public static TestRabbitClient mqclient { get; } = new TestRabbitClient();
    }

    public class TestRabbitClient
    {
        public string Message, Route, Exchange;
        public bool Fail;
        public bool PublishResult = true;
        public bool Publish<T>(T message, string routeKey, string exchange)
        {
            if (Fail)
            {
                throw new IOException("simulated publish failure");
            }

            Message = message?.ToString();
            Route = routeKey;
            Exchange = exchange;
            return PublishResult;
        }
    }
}
