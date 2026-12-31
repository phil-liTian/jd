using Mc.CardVoucher.Entity.Log;
using Mc.Coupon.API.Repository;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.Service.Log
{
    /// <summary>
    /// 日志Service
    /// </summary>
    public class LogService
    {
        #region Repository Init
        /// <summary>
        /// 耗时日志 - 异步仓储
        /// </summary>
        private ElapsedTimeLogRepositoryAsync etlRepAsync => RepositoryContainer.Resolve<ElapsedTimeLogRepositoryAsync>();
        #endregion

        #region GetInstance
        private static readonly Lazy<LogService> _lazy = new Lazy<LogService>(() => { return new LogService(); });
        public static LogService GetInstance
        {
            get
            {
                return _lazy.Value;
            }
        }
        private LogService() { }
        #endregion

        #region 耗时日志（ElapsedTimeLog）

        #region 耗时日志赋值给实体
        /// <summary>
        /// 耗时日志赋值给实体
        /// </summary>
        /// <param name="refID">关联的唯一ID（券ID、券模板ID等）</param>
        /// <param name="typeName">关联类别名（接口名、表名、Job名等）</param>
        /// <param name="time">耗时（单位：毫秒）</param>
        /// <param name="operatingMsg">操作描述</param>
        /// <returns></returns>
        public ElapsedTimeLog AddToETLEntity(string refID, string typeName, long time, string operatingMsg)
        {
            ElapsedTimeLog entity = new ElapsedTimeLog()
            {
                OperatingMsg = operatingMsg,
                RefID = refID,
                Time = time,
                TypeName = typeName
            };
            return entity;
        }
        #endregion

        #region 增加单条耗时日志到数据库中
        /// <summary>
        /// 增加单条耗时日志到数据库中
        /// </summary>
        /// <param name="entity">耗时日志实体</param>
        /// <returns></returns>
        public async Task AddETL(ElapsedTimeLog entity)
        {
            await etlRepAsync.InsertAsync(entity);
        }
        #endregion

        #region 耗时日志批量新增到数据库中
        /// <summary>
        /// 耗时日志批量新增到数据库中
        /// </summary>
        /// <param name="etlList">耗时日志实体集合</param>
        /// <returns></returns>
        public async Task AddBatchETL(List<ElapsedTimeLog> etlList)
        {
            await etlRepAsync.AddBatch(etlList);
        }
        #endregion

        #endregion

    }
}
