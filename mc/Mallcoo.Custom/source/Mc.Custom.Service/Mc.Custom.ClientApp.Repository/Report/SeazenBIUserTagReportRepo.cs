using Mc.Custom.Entity.MySQL;
using Mc.Custom.Entity.Report.Seazen;
using Mc.Custom.MySQL;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository.Report
{
    public class SeazenBIUserTagReportRepo : Mc.Custom.MySQL.DataSyncRepository_MySQL<SeazenBIUserTagReport, long>
    {
        /// <summary>
        /// 清除全部报表数据
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task ClearAllAsync(SeazenBIUserTagReport entity)
        {
            string sql;
            string setSql = string.Join(",", entity.Propertys.Select(o => $"{o.Key}=NULL"));
            sql = $"UPDATE `{CollectionName}` SET {setSql} WHERE `projectid`={entity.projectid};";
            await ExecuteNonQueryAsync(sql);
        }

        public async Task DeleteAllAsync(long projectId)
        {
            //var whereSql = LambdaExpression.ResolveWhereToSQL<SeazenBIUserTagReport>(o => o.projectid == projectId, ElementNameDic);
            var sql = $"DELETE FROM {CollectionName} WHERE `projectid`={projectId};";
            await ExecuteNonQueryAsync(sql);
        }

        /// <summary>
        /// 新增或更新记录 id=0时使用projectid+mobile+cardid匹配
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public override async Task InsertOrUpdateAsync(SeazenBIUserTagReport entity)
        {
            if (entity.Id == 0)
            {
                //检查记录是否存在
                var _entity = await FindAsync(o => o.projectid == entity.projectid && o.mobile == entity.mobile && o.cardid == entity.cardid);
                if (_entity == null)
                {
                    await InsertAsync(entity);
                    return;
                }
                entity.Id = _entity.Id;
            }

            //使用Update
            await UpdateAsync(entity, entity.Propertys.Select(o => new KeyValuePair<string, string>(o.Key, o.Value.ToSQLVarchar())).ToList());
        }


        public override async Task<SeazenBIUserTagReport> InsertAsync(SeazenBIUserTagReport entity, bool isTracing = false)
        {
            if (entity == null)
            {
                return entity;
            }
            var insertElements = PropertyInfos.GetPropertyInfos(typeof(KeyAttribute), typeof(NotMappedAttribute), typeof(ReadOnlyAttribute)).ToList();
            var elements = new List<string>();
            var values = new List<string>();
            insertElements.ForEach((o) =>
            {
                elements.Add($"`{o.Name}`");
                values.Add(o.GetValue(entity));
            });

            //动态统计字段
            foreach (var item in entity.Propertys)
            {
                elements.Add($"`{item.Key}`");
                values.Add(item.Value.ToSQLVarchar());
            }

            var sql = $"INSERT INTO `{CollectionName}` ({string.Join(",", elements)}) VALUES ({string.Join(",", values)});";
            await ExecuteNonQueryAsync(sql);
            if (isTracing)
            {
                //获取自增ID
                var dt = await SQLClient.ExecuteQueryAsync("SELECT LAST_INSERT_ID();");
                if (dt != null && dt.Rows.Count > 0)
                {
                    Key.PropertyInfo.SetValue(entity, Convert.ChangeType(dt.Rows[0][0], Key.PropertyInfo.PropertyType));
                }
            }
            return entity;
        }
    }
}
