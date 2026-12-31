using Dapper;
using Mc.PayCenter.Util;
using MySqlConnector;
using System.Configuration;
using System.Data;

namespace Mc.PayCenter.BaseRepository.EntityFramework
{
    public class PayCenterConnection : IDisposable
    {
        static readonly string PayCenterConStr = GlobalConfigContainerUtil.Instance().PayCenterMySqlDB;

        readonly IDbConnection _connection;
        static readonly Log _log = new Log(nameof(PayCenterConnection));

        /// <summary>
        /// 构造函数
        /// </summary>
        public PayCenterConnection()
        {
            try
            {
                _connection = new MySqlConnection(PayCenterConStr);
            }
            catch (Exception ex)
            {
                _log.Error(PayCenterConStr);
                _log.Error(ex);
                throw;
            }
        }
        /// <summary>
        /// 开始事务
        /// </summary>
        /// <returns></returns>
        public IDbTransaction BeginTransaction()
        {
            try
            {
                if (_connection.State != ConnectionState.Open)
                    _connection.Open();
                return _connection.BeginTransaction();
            }
            catch (Exception ex)
            {

                throw;
            }

        }

        /// <summary>
        /// 插入数据
        /// </summary>
        /// <param name="entity">需要插入的实体</param>
        /// <param name="tran">事务</param>
        /// <param name="timeout">超时时间</param>
        /// <param name="cmdType">命令类型</param>
        /// <returns></returns>
        public async Task<bool> InsertAsync<TEntity>(TEntity entity, IDbTransaction tran = null, int? timeout = null, CommandType? cmdType = null)
        {
            var sql = entity.GetType().GetInsertSql();
            var result = await _connection.ExecuteAsync(sql, entity, tran, timeout, cmdType);
            return result > 0;
        }
        /// <summary>
        /// 更新数据
        /// </summary>
        /// <param name="entity">需要更新的实体</param>
        /// <param name="tran">事务</param>
        /// <param name="timeout">超时时间</param>
        /// <param name="cmdType">命令类型</param>
        /// <returns></returns>
        public async Task<bool> UpdateAsync<TEntity>(TEntity entity, IDbTransaction tran = null, int? timeout = null, CommandType? cmdType = null)
        {
            var sql = entity.GetType().GetUpdateSql();
            var result = await _connection.ExecuteAsync(sql, entity, tran, timeout, cmdType);
            return result > 0;
        }

        /// <summary>
        /// 执行sql语句
        /// </summary>
        /// <param name="sql"></param>
        /// <param name="tran"></param>
        /// <param name="timeout"></param>
        /// <param name="cmdType"></param>
        /// <returns></returns>
        public async Task<bool> ExcuteAsync(string sql, IDbTransaction tran = null, int? timeout = null, CommandType? cmdType = null)
        {
            var result = await _connection.ExecuteAsync(sql, null, tran, timeout, cmdType);
            return result > 0;

        }

        /// <summary>
        /// 根据ID取单个
        /// </summary>
        /// <typeparam name="TEntity"></typeparam>
        /// <typeparam name="TKey"></typeparam>
        /// <param name="id"></param>
        /// <param name="tran"></param>
        /// <param name="timeout"></param>
        /// <param name="cmdType"></param>
        /// <returns></returns>
        public async Task<TEntity> GetAsync<TEntity, TKey>(TKey id, IDbTransaction tran = null, int? timeout = null, CommandType? cmdType = null) where TEntity : class
        {
            var sql = $"select * from {typeof(TEntity).GetTableName()} where id = @Id";
            return await _connection.QueryFirstOrDefaultAsync<TEntity>(sql, new { Id = id }, tran, timeout, cmdType).ConfigureAwait(false);
        }
        public async Task<TEntity> GetOne<TEntity>(string fields, string whereSql, string sort, object paramers, IDbTransaction tran = null, int? timeout = null, CommandType? cmdType = null) where TEntity : class
        {
            var sql = $"select {fields} from {typeof(TEntity).GetTableName()} where {whereSql} order by {sort} limit 1 ";
            return await _connection.QueryFirstOrDefaultAsync<TEntity>(sql, paramers, tran, timeout, cmdType);
        }
        public async Task<bool> UpdateMany<TEntity>(string setSql, string whereSql, object paramers, IDbTransaction tran = null, int? timeout = null, CommandType? cmdType = null)
        {
            var sql = $"update {typeof(TEntity).GetTableName()} set {setSql} where {whereSql}";
            var result = await _connection.ExecuteAsync(sql, paramers, tran, timeout, cmdType);
            return result > 0;
        }

        public async Task<long> CountAsync<TEntity>(string whereSql, object paramers)
        {
            var sql = $"select count(1) from {typeof(TEntity).GetTableName()} where {whereSql}";
            return await _connection.ExecuteScalarAsync<long>(sql, paramers);
        }

        public async Task<IEnumerable<TEntity>> GetList<TEntity>(string fields, string whereSql, string sort, object paramer,
            int pageIndex, int pageSize)
        {
            var fieldStr = string.Join(",", fields);
            var sql =
                $"select  {fieldStr} from {typeof(TEntity).GetTableName()} where {whereSql}  order by {sort} limit {pageSize * (pageIndex - 1)},{pageSize}";
            return await _connection.QueryAsync<TEntity>(sql, paramer);
        }
        public async Task<IEnumerable<TEntity>> GetList<TEntity>(string fields, string whereSql, string sort, object paramer)
        {
            var fieldStr = string.Join(",", fields);
            var sql =
                $"select  {fieldStr} from {typeof(TEntity).GetTableName()} where {whereSql}  order by {sort}";
            return await _connection.QueryAsync<TEntity>(sql, paramer);
        }

        public async Task<IEnumerable<TEntity>> GetList<TEntity>(string fields, string whereSql, string sort, object paramer, int limit)
        {
            var fieldStr = string.Join(",", fields);
            var sql =
                $"select  {fieldStr} from {typeof(TEntity).GetTableName()}  {whereSql}  order by {sort} limit {limit}";
            return await _connection.QueryAsync<TEntity>(sql, paramer);
        }

        public async Task<List<TEntity>> Query<TEntity>(string sql, object paramer)
        {
            return (await _connection.QueryAsync<TEntity>(sql, paramer)).ToList();
        }

        public async Task<bool> Exists<TEntity>(string whereSql, object paramer)
        {
            var sql = $"SELECT EXISTS(SELECT * FROM {typeof(TEntity).GetTableName()} WHERE {whereSql})";
            return await _connection.ExecuteScalarAsync<bool>(sql, paramer);
        }

        public void Dispose()
        {
            _connection.Close();
        }
    }
}
