using Elasticsearch.Net;
using MongoDB.Driver;
using Nest;
using NEST.Repository;
using NEST.Repository.Serialization;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.Repository.ElasticSearch
{
    #region 卡券基础仓储ES 异步
    /// <summary>
    /// 卡券基础仓储-异步
    /// </summary>
    /// <typeparam name="TEntity">实体</typeparam>
    /// <typeparam name="TKey">实体主键</typeparam>
    public class OpenPlatformBaseRepository_ES<TEntity, TKey> : NESTReaderRepositoryAsync<TEntity, TKey> where TEntity : class, IEntity<TKey>, new()
    {
        /// <summary>
        /// Es连接
        /// </summary>

        public static string connection = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["ES_BizLog:Connection"];
        //public OpenPlatformBaseRepository_ES(string _index, string _type)
        //    : base(ES_BizLog, _index, _type)
        //{

        //}
        protected ElasticClient client;

        protected virtual string Index { get; private set; }

        protected virtual string Type { get; private set; }

        public OpenPlatformBaseRepository_ES(string index = null, string type = null) : base(connString: connection)
        {
            string EsAccount = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["ES_BizLog:EsAccount"];
            string EsPassword = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["ES_BizLog:EsPassword"];
            if (string.IsNullOrWhiteSpace(connection))
            {
                throw new Exception("ElasticSearch ConnnectString could not be empty.");
            }
            List<Uri> uris = connection.Split(',').ToList().ConvertAll((string x) => new Uri(x));
            StaticConnectionPool connectionPool = new StaticConnectionPool(uris);
            ConnectionSettings connectionSettings = new ConnectionSettings(connectionPool, (IElasticsearchSerializer builtin, IConnectionSettingsValues serializerSettings) => new CustomJsonNetSerializer(builtin, serializerSettings));
            connectionSettings.BasicAuthentication(EsAccount, EsPassword);
            Index = index ?? typeof(TEntity).Name.ToLower();
            //Type = type ?? typeof(TEntity).Name.ToLower();
            connectionSettings = connectionSettings.DefaultIndex(Index).DefaultFieldNameInferrer((string s) => s);
            client = new ElasticClient(connectionSettings);
        }

        public async Task<Tuple<long, List<TEntity>>> GetListAsync_new(Func<QueryContainerDescriptor<TEntity>, QueryContainer> filterFunc = null, Func<SourceFilterDescriptor<TEntity>, ISourceFilter> includeFieldFunc = null, Expression<Func<TEntity, object>> sortExp = null, SortOrder sortType = SortOrder.Ascending, int limit = 10, int skip = 0)
        {
            Func<SearchDescriptor<TEntity>, ISearchRequest> selector = ((sortExp == null) ? ((Func<SearchDescriptor<TEntity>, ISearchRequest>)((SearchDescriptor<TEntity> s) => s.Query(filterFunc ?? ((Func<QueryContainerDescriptor<TEntity>, QueryContainer>)((QueryContainerDescriptor<TEntity> q) => q.MatchAll()))).Source(includeFieldFunc ?? ((Func<SourceFilterDescriptor<TEntity>, ISourceFilter>)((SourceFilterDescriptor<TEntity> i) => i.IncludeAll()))).From(skip)
                .Size(limit))) : ((Func<SearchDescriptor<TEntity>, ISearchRequest>)((SearchDescriptor<TEntity> s) => s.Query(filterFunc ?? ((Func<QueryContainerDescriptor<TEntity>, QueryContainer>)((QueryContainerDescriptor<TEntity> q) => q.MatchAll()))).Sort((SortDescriptor<TEntity> st) => st.Field(sortExp, sortType)).Source(includeFieldFunc ?? ((Func<SourceFilterDescriptor<TEntity>, ISourceFilter>)((SourceFilterDescriptor<TEntity> i) => i.IncludeAll())))
                .From(skip)
                .Size(limit))));
            ISearchResponse<TEntity> result = await client.SearchAsync(selector);
            return new Tuple<long, List<TEntity>>(result.Total, result.Documents.ToList());
        }
    }
    #endregion
}
