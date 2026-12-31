using Mc.Custom.Entity.Report.Seazen;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository.Report
{
    public class SeazenBIUserTagRepo<TEntity> : Mc.Custom.MySQL.DataSyncRepository_MySQL<TEntity, long>
        where TEntity : SeazenBIUserTag, new()
    {
        public async Task DeleteAsync(long id, bool isSoft = true)
        {
            string sql;
            if (isSoft)
            {
                sql = $"UPDATE `{CollectionName}` SET is_delete=1 WHERE `{Key.Name}`='{id}'";
            }
            else
            {
                sql = $"DELETE FROM `{CollectionName}` WHERE `{Key.Name}`='{id}';";
            }
            await ExecuteNonQueryAsync(sql);
        }
        public async Task DeleteAsync(Expression<Func<TEntity, bool>> expressionWhere, bool isSoft = true)
        {
            var whereSql = Mc.Custom.MySQL.LambdaExpression.ResolveWhereToSQL(expressionWhere, ElementNameDic);
            string sql;
            if (isSoft)
            {
                sql = $"UPDATE `{CollectionName}` SET is_delete=1 WHERE {whereSql}";
            }
            else
            {
                sql = $"DELETE FROM `{CollectionName}` WHERE {whereSql};";
            }
            await ExecuteNonQueryAsync(sql);
        }
    }
}
