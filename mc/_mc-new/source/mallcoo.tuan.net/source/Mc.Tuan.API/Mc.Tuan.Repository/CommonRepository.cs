using Mc.Tuan.BaseRepository.Ado;
using Mc.Tuan.Entity;
using Mc.Tuan.Repository.Abstract;

namespace Mc.Tuan.Repository
{
    using Dapper;
    using Mc.Tuan.Util;

    [DependencyIoc(typeof(ICommonRepository))]
    public class CommonRepository : ICommonRepository
    {
        public bool Insert(params object[] objs)
        {
            if (objs == null || objs.Length == 0)
                return false;

            Dictionary<string, object> sqlAndPar = InsertSqlAndPars(objs);
            int inserted = 0;
            using (var con = ConnectionFactory.CreateConnection())
            {
                con.Open();
                var tran = con.BeginTransaction();
                foreach (string sql in sqlAndPar.Keys)
                {
                    inserted += con.Execute(sql, sqlAndPar[sql], tran);
                }
                if (inserted == objs.Length)
                    tran.Commit();
            }
            return inserted == objs.Length;

            //using (var context = new EFCommonContext())
            //{
            //    int i = 0;
            //    foreach (object obj in objs)
            //    {
            //        context.Entry(obj).State = System.Data.Entity.EntityState.Added;
            //        i++;
            //    }
            //    return i == context.SaveChanges();
            //}
        }

        public async Task<bool> InsertAsync(params object[] objs)
        {
            if (objs == null || objs.Length == 0)
                return false;

            Dictionary<string, object> sqlAndPar = InsertSqlAndPars(objs);
            int inserted = 0;
            using (var con = ConnectionFactory.CreateConnection())
            {
                await con.OpenAsync().ConfigureAwait(false);
                var tran = con.BeginTransaction();
                foreach (string sql in sqlAndPar.Keys)
                {
                    inserted += await con.ExecuteAsync(sql, sqlAndPar[sql], tran);
                }
                if (inserted == objs.Length)
                    tran.Commit();
            }
            return inserted == objs.Length;
        }

        public bool InsertAndUpdates(object[] toInserts, object[] toUpdates)
        {
            Dictionary<string, object> sqlAndPar = null;
            Dictionary<string, object> updateSqlAndPar = null;
            bool inserted = false;
            bool updated = false;
            if (toInserts == null || toInserts.Length == 0)
                inserted = true;
            else
                sqlAndPar = InsertSqlAndPars(toInserts);
            if (toUpdates == null || toUpdates.Length == 0)
                updated = true;
            else
                updateSqlAndPar = UpdateSqlAndPars(toUpdates);
            if (inserted && updated)
                return false;

            using (var con = ConnectionFactory.CreateConnection())
            {
                con.Open();
                var tran = con.BeginTransaction();
                if (sqlAndPar != null)
                {
                    foreach (string sql in sqlAndPar.Keys)
                    {
                        con.Execute(sql, sqlAndPar[sql], tran);
                    }
                }
                if (updateSqlAndPar != null)
                {
                    foreach (string sql in updateSqlAndPar.Keys)
                    {
                        con.Execute(sql, updateSqlAndPar[sql], tran);
                    }
                }
                tran.Commit();
                con.Close();
            }
            return true;

            //using (var context = new EFCommonContext())
            //{
            //    int i = 0;
            //    foreach (object obj in toInserts)
            //    {
            //        context.Entry(obj).State = System.Data.Entity.EntityState.Added;
            //        i++;
            //    }
            //    foreach (object obj in toUpdates)
            //    {
            //        Update(obj);
            //        context.Entry(obj).State = System.Data.Entity.EntityState.Modified;
            //        i++;
            //    }
            //    return i == context.SaveChanges();
            //}
        }

        public async Task<bool> InsertAndUpdatesAsync(object[] toInserts, object[] toUpdates)
        {
            Dictionary<string, object> sqlAndPar = null;
            Dictionary<string, object> updateSqlAndPar = null;
            bool inserted = false;
            bool updated = false;
            if (toInserts == null || toInserts.Length == 0)
                inserted = true;
            else
                sqlAndPar = InsertSqlAndPars(toInserts);
            if (toUpdates == null || toUpdates.Length == 0)
                updated = true;
            else
                updateSqlAndPar = UpdateSqlAndPars(toUpdates);
            if (inserted && updated)
                return false;

            using (var con = ConnectionFactory.CreateConnection())
            {
                int insertRow = 0;
                int updateRow = 0;
                await con.OpenAsync().ConfigureAwait(false);
                var tran = con.BeginTransaction();
                if (sqlAndPar != null)
                {
                    foreach (string sql in sqlAndPar.Keys)
                    {
                        insertRow += await con.ExecuteAsync(sql, sqlAndPar[sql], tran);
                    }
                    //inserted = insertRow == toInserts.Length;
                }
                if (updateSqlAndPar != null)
                {
                    foreach (string sql in updateSqlAndPar.Keys)
                    {
                        updateRow += await con.ExecuteAsync(sql, updateSqlAndPar[sql], tran);
                    }
                    //updated = updateRow == toUpdates.Length;
                }
                //if (inserted && updated)
                tran.Commit();
            }
            return true;
        }

        public bool InsertAndUpdate(object toInsert, object toUpdate)
        {
            string insertSql = AdoTypeHelper.InsertSql(toInsert.GetType());
            string updateSql = AdoTypeHelper.UpdateSql(toUpdate.GetType());
            bool inserted = false;
            bool updated = false;
            using (var con = ConnectionFactory.CreateConnection())
            {
                con.Open();
                var tran = con.BeginTransaction();
                inserted = con.Execute(insertSql, toInsert, tran) == 1;
                if (inserted)
                {
                    UpdateVersion(toUpdate);
                    updated = con.Execute(updateSql, toUpdate, tran) == 1;
                }
                if (inserted && updated)
                    tran.Commit();
            }
            return inserted && updated;

            //using (var context = new EFCommonContext())
            //{
            //    context.Entry(toInsert).State = System.Data.Entity.EntityState.Added;
            //    UpdateVersion(toUpdate);
            //    context.Entry(toUpdate).State = System.Data.Entity.EntityState.Modified;
            //    return 2 == context.SaveChanges();
            //}
        }

        public async Task<bool> InsertAndUpdateAsync(object toInsert, object toUpdate)
        {
            string insertSql = AdoTypeHelper.InsertSql(toInsert.GetType());
            string updateSql = AdoTypeHelper.UpdateSql(toUpdate.GetType());
            bool inserted = false;
            bool updated = false;
            using (var con = ConnectionFactory.CreateConnection())
            {
                con.Open();
                var tran = con.BeginTransaction();
                inserted = await con.ExecuteAsync(insertSql, toInsert, tran) == 1;
                if (inserted)
                {
                    UpdateVersion(toUpdate);
                    updated = await con.ExecuteAsync(updateSql, toUpdate, tran) == 1;
                }
                if (inserted && updated)
                    tran.Commit();
            }
            return inserted && updated;
        }

        public bool Update(params object[] objs)
        {
            if (objs == null || objs.Length == 0)
                return false;
            var sqlAndPar = UpdateSqlAndPars(objs);
            int updated = 0;
            using (var con = ConnectionFactory.CreateConnection())
            {
                con.Open();
                var tran = con.BeginTransaction();
                foreach (string sql in sqlAndPar.Keys)
                {
                    updated += con.Execute(sql, sqlAndPar[sql], tran);
                }
                if (updated == objs.Length)
                    tran.Commit();
            }
            return updated == objs.Length;

            //using (var context = new EFCommonContext())
            //{
            //    int i = 0;
            //    foreach (var obj in objs)
            //    {
            //        UpdateVersion(obj);
            //        context.Entry(obj).State = System.Data.Entity.EntityState.Modified;
            //        i++;
            //    }
            //    return i == context.SaveChanges();
            //}
        }

        public async Task<bool> UpdateAsync(params object[] objs)
        {
            if (objs == null || objs.Length == 0)
                return false;
            var sqlAndPar = UpdateSqlAndPars(objs);
            int updated = 0;
            using (var con = ConnectionFactory.CreateConnection())
            {
                await con.OpenAsync().ConfigureAwait(false);
                var tran = con.BeginTransaction();
                foreach (string sql in sqlAndPar.Keys)
                {
                    updated += await con.ExecuteAsync(sql, sqlAndPar[sql], tran);
                }
                if (updated == objs.Length)
                    tran.Commit();
            }
            return updated == objs.Length;
        }

        Dictionary<string, object> InsertSqlAndPars(object[] objs)
        {
            var typeGroup = objs.GroupBy(o => o.GetType());
            Dictionary<string, object> sqlAndPar = new Dictionary<string, object>();
            foreach (var typeObject in typeGroup)
            {
                sqlAndPar.Add(AdoTypeHelper.InsertSql(typeObject.Key), typeObject.ToArray());
            }
            return sqlAndPar;
        }

        Dictionary<string, object> UpdateSqlAndPars(object[] objs)
        {
            var typeGroup = objs.GroupBy(o => o.GetType());
            Dictionary<string, object> sqlAndPar = new Dictionary<string, object>();
            foreach (var typeObject in typeGroup)
            {
                foreach (var obj in typeObject)
                {
                    UpdateVersion(obj);
                }
                sqlAndPar.Add(AdoTypeHelper.UpdateSql(typeObject.Key), typeObject.ToArray());
            }
            return sqlAndPar;
        }

        void UpdateVersion(object obj)
        {
            IVersionObject versionObj = obj as IVersionObject;
            if (versionObj != null)
                versionObj.Version++;
        }
    }
}
