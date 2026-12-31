using MongoDB.Driver;
using MongoDB.Repository;
using Repository.IEntity;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mc.Invite.BaseRepository.Mongo
{

    #region Custom
    public class MLong_CustomRepostory<TEntity> : MongoRepositoryAsync<TEntity, long> where TEntity : class, IEntity<long>, new()
    {
        private static readonly MongoSequence sequence = new MongoSequence();
        public MLong_CustomRepostory() : base(StatusRepostoryMateData.SP_Custom.ConnectionString, StatusRepostoryMateData.SP_Custom.DBName, null, null, null, sequence)
        {


        }
        public MLong_CustomRepostory(string collectionName) : base(StatusRepostoryMateData.SP_Custom.ConnectionString, StatusRepostoryMateData.SP_Custom.DBName, collectionName, null, null, sequence)
        {


        }

        public async Task<Tuple<List<TEntity>, long>> TupleList(FilterDefinition<TEntity> filter, SortDefinition<TEntity> sort = null, int pageIndex = 1, int pageSize = 10)
        {
            long count = await CountAsync(filter);
            var result = await GetListAsync(filter, null, sort, pageSize, (pageIndex - 1) * pageSize);
            return new Tuple<List<TEntity>, long>(result, count);
        }
    }
    public class MString_CustomRepostory<TEntity> : MongoRepositoryAsync<TEntity, string> where TEntity : class, IEntity<string>, new()
    {
        private static readonly MongoSequence sequence = new MongoSequence();
        public MString_CustomRepostory() : base(StatusRepostoryMateData.SP_Custom.ConnectionString, StatusRepostoryMateData.SP_Custom.DBName, null, null, null, sequence)
        {

        }
        public MString_CustomRepostory(string collectionName) : base(StatusRepostoryMateData.SP_Custom.ConnectionString, StatusRepostoryMateData.SP_Custom.DBName, collectionName, null, null, sequence)
        {

        }
        public async Task<Tuple<List<TEntity>, long>> TupleList(FilterDefinition<TEntity> filter, SortDefinition<TEntity> sort = null, int pageIndex = 1, int pageSize = 10)
        {
            long count = await CountAsync(filter);
            var result = await GetListAsync(filter, null, sort, pageSize, (pageIndex - 1) * pageSize);
            return new Tuple<List<TEntity>, long>(result, count);
        }
    }
    #endregion

    #region Content
    public class MLong_ContentRepostory<TEntity> : MongoRepositoryAsync<TEntity, long> where TEntity : class, IEntity<long>, new()
    {
        private static readonly MongoSequence sequence = new MongoSequence();
        public MLong_ContentRepostory() : base(StatusRepostoryMateData.SP_Content.ConnectionString, StatusRepostoryMateData.SP_Content.DBName, null, null, null, sequence)
        {


        }
        public async Task<Tuple<List<TEntity>, long>> TupleList(FilterDefinition<TEntity> filter, SortDefinition<TEntity> sort = null, int pageIndex = 1, int pageSize = 10)
        {
            long count = await CountAsync(filter);
            var result = await GetListAsync(filter, null, sort, pageSize, (pageIndex - 1) * pageSize);
            return new Tuple<List<TEntity>, long>(result, count);
        }
    }
    public class MString_ContentRepostory<TEntity> : MongoRepositoryAsync<TEntity, string> where TEntity : class, IEntity<string>, new()
    {
        private static readonly MongoSequence sequence = new MongoSequence();
        public MString_ContentRepostory() : base(StatusRepostoryMateData.SP_Content.ConnectionString, StatusRepostoryMateData.SP_Content.DBName, null, null, null, sequence)
        {

        }
        public async Task<Tuple<List<TEntity>, long>> TupleList(FilterDefinition<TEntity> filter, SortDefinition<TEntity> sort = null, int pageIndex = 1, int pageSize = 10)
        {
            long count = await CountAsync(filter);
            var result = await GetListAsync(filter, null, sort, pageSize, (pageIndex - 1) * pageSize);
            return new Tuple<List<TEntity>, long>(result, count);
        }
    }
    #endregion

    #region CustomReport
    public class MLong_CustomReportRepostory<TEntity> : MongoRepositoryAsync<TEntity, long> where TEntity : class, IEntity<long>, new()
    {
        private static readonly MongoSequence sequence = new MongoSequence();
        public MLong_CustomReportRepostory() : base(StatusRepostoryMateData.CustomReport.ConnectionString, StatusRepostoryMateData.CustomReport.DBName, null, null, null, sequence)
        {


        }
        public async Task<Tuple<List<TEntity>, long>> TupleList(FilterDefinition<TEntity> filter, SortDefinition<TEntity> sort = null, int pageIndex = 1, int pageSize = 10)
        {
            long count = await CountAsync(filter);
            var result = await GetListAsync(filter, null, sort, pageSize, (pageIndex - 1) * pageSize);
            return new Tuple<List<TEntity>, long>(result, count);
        }
    }
    public class MString_CustomReportRepostory<TEntity> : MongoRepositoryAsync<TEntity, string> where TEntity : class, IEntity<string>, new()
    {
        private static readonly MongoSequence sequence = new MongoSequence();
        public MString_CustomReportRepostory() : base(StatusRepostoryMateData.CustomReport.ConnectionString, StatusRepostoryMateData.CustomReport.DBName, null, null, null, sequence)
        {

        }
        public async Task<Tuple<List<TEntity>, long>> TupleList(FilterDefinition<TEntity> filter, SortDefinition<TEntity> sort = null, int pageIndex = 1, int pageSize = 10)
        {
            long count = await CountAsync(filter);
            var result = await GetListAsync(filter, null, sort, pageSize, (pageIndex - 1) * pageSize);
            return new Tuple<List<TEntity>, long>(result, count);
        }
    }
    #endregion

    #region MemberPro
    public class MLong_MemberProRepostory<TEntity> : MongoRepositoryAsync<TEntity, long> where TEntity : class, IEntity<long>, new()
    {
        private static readonly MongoSequence sequence = new MongoSequence();
        public MLong_MemberProRepostory() : base(StatusRepostoryMateData.MemberPro.ConnectionString, StatusRepostoryMateData.MemberPro.DBName, null, null, null, sequence)
        {


        }
        public async Task<Tuple<List<TEntity>, long>> TupleList(FilterDefinition<TEntity> filter, SortDefinition<TEntity> sort = null, int pageIndex = 1, int pageSize = 10)
        {
            long count = await CountAsync(filter);
            var result = await GetListAsync(filter, null, sort, pageSize, (pageIndex - 1) * pageSize);
            return new Tuple<List<TEntity>, long>(result, count);
        }
    }
    public class MString_MemberProRepostory<TEntity> : MongoRepositoryAsync<TEntity, string> where TEntity : class, IEntity<string>, new()
    {
        private static readonly MongoSequence sequence = new MongoSequence();
        public MString_MemberProRepostory() : base(StatusRepostoryMateData.MemberPro.ConnectionString, StatusRepostoryMateData.MemberPro.DBName, null, null, null, sequence)
        {

        }
        public async Task<Tuple<List<TEntity>, long>> TupleList(FilterDefinition<TEntity> filter, SortDefinition<TEntity> sort = null, int pageIndex = 1, int pageSize = 10)
        {
            long count = await CountAsync(filter);
            var result = await GetListAsync(filter, null, sort, pageSize, (pageIndex - 1) * pageSize);
            return new Tuple<List<TEntity>, long>(result, count);
        }
    }
    #endregion

    public static class StatusRepostoryMateData
    {
        public static DbMateData SP_Custom = new DbMateData() { ConnectionString = System.Configuration.ConfigurationManager.ConnectionStrings["MongoDB_SP_Mall"].ConnectionString, DBName = "SP_Custom" };
        public static DbMateData SP_Content = new DbMateData() { ConnectionString = System.Configuration.ConfigurationManager.ConnectionStrings["MongoDB_SP_Mall_SP_Content"].ConnectionString, DBName = "SP_Content" };
        public static DbMateData CustomReport = new DbMateData() { ConnectionString = System.Configuration.ConfigurationManager.ConnectionStrings["MongoDB_SP_Mall_CustomReport"].ConnectionString, DBName = "CustomReport" };
        public static DbMateData MemberPro = new DbMateData() { ConnectionString = System.Configuration.ConfigurationManager.ConnectionStrings["MongoDB_SP_Mall_MemberPro"].ConnectionString, DBName = "MemberPro" };
    }

    public class DbMateData
    {
        public string DBName { get; set; }
        public string ConnectionString { get; set; }
    }
}
