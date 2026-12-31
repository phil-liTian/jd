using Mc.Custom.Entity.XYTGH;
using Mc.Custom.MySQL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository.XYTGH
{
    /// <summary>
    /// 兴业太古汇菁英会会员
    /// </summary>
    public class XYTGHMemberEliteRepo : CustomBaseRepository_MySQL<XYTGHMemberElite, uint>
    {
        public async Task UpdateAllStatus(byte status)
        {
            string sql = $"UPDATE `{CollectionName}` SET status={status} ;";
            await SQLClient.ExecuteNonQueryAsync(sql);
        }
        public override async Task InsertOrUpdateAsync(IEnumerable<XYTGHMemberElite> entitys, int insertPageSize = 1000)
        {
            int index = 0;
            int takeCount = 0;
            do
            {
                var _takeList = entitys.Skip(index).Take(insertPageSize);
                takeCount = _takeList.Count();
                index += takeCount;
                Dictionary<string, uint> existDic = new Dictionary<string, uint>();
                string mobiles = string.Join(",", _takeList.Select(o => o.Mobile.ToSQLVarchar()));
                string sql = $"SELECT id,mobile FROM `{CollectionName}` WHERE mobile in ({mobiles})";
                var dt = await SQLClient.ExecuteQueryAsync(sql);
                if (dt != null && dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        existDic.Add(dt.Rows[i]["mobile"].ToString(), uint.Parse(dt.Rows[i]["id"].ToString()));
                    }
                }
                List<XYTGHMemberElite> inserts = new List<XYTGHMemberElite>();
                foreach (var item in _takeList)
                {
                    //循环分类插入和更新
                    if (existDic.ContainsKey(item.Mobile))
                    {
                        item.Id = existDic[item.Mobile];
                        await UpdateAsync(item);
                    }
                    else
                    {
                        inserts.Add(item);
                    }
                }
                await InsertAsync(inserts);

            } while (index < entitys.Count());
        }
    }
}
