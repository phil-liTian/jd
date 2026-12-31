using MongoDB.Bson;
using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using System.Linq;
using System.Text.Json.Serialization;

namespace ShoppingMall.CMS.Repository.MongoDB
{
    public class OperationLogRepo : ShoppingMallBaseRepository_Mongo<OperationLog, string>
    {
        public void AddLog(long mallID, long updatorID, string updator, string tablename, int operationType, object contentBe, object contentAf)
        {
            try
            {
                string contentAfStr = "";
                string contentBeStr = "";
                if (contentAf != null)
                {
                    contentAfStr = Newtonsoft.Json.JsonConvert.SerializeObject(contentAf);
                }
                if (contentBe != null)
                {
                    contentBeStr = Newtonsoft.Json.JsonConvert.SerializeObject(contentBe);
                }
                OperationLog log = new OperationLog()
                {
                    MallID = mallID,
                    OperatingID = updatorID,
                    OperatingName = updator,
                    OperationType = operationType,
                    TableName = tablename,
                    ContentAfter = contentAfStr,
                    ContentBefore = contentBeStr
                };
                Insert(log);
            }
            catch (Exception ex)
            {

                Console.WriteLine("添加日志错误："+ex.ToString());
            }
            
        }


        public void AddLog<TEntity>(int operationType, TEntity entity, BsonDocument bsonOld)
        {
            var log = OperationLogUtil.GetLogModel(operationType, entity, bsonOld);
            Insert(log);
        }
    }

    internal class OperationLogUtil
    {
        /// <summary>
        /// 获得操作日志Model
        /// </summary>
        /// <param name="operationType">操作类型（1新增,2修改,3删除）</param>
        public static OperationLog GetLogModel<TEntity>(int operationType, TEntity entity, BsonDocument bsonOld)
        {
            string tablename = "";
            long MallID = 0;
            long UpdatorID = 0;
            string Updator = "";
            if (entity != null)
            {
                tablename = entity.GetType().Name;
            }
            System.Reflection.PropertyInfo[] properties = entity.GetType().GetProperties(System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public);
            var pinfomallid = properties.FirstOrDefault(t => t.Name == "MallID");

            if (pinfomallid != null)
            {
                var pv = pinfomallid.GetValue(entity);
                if (pv != null)
                {
                    MallID = (long)pv;
                }
            }
            var pinfoupdatorid = properties.FirstOrDefault(t => t.Name == "UpdatorID");
            if (pinfoupdatorid != null)
            {
                var pv = pinfoupdatorid.GetValue(entity);
                if (pv != null)
                {
                    UpdatorID = (long)pv;
                }
            }
            var pinfoupdator = properties.FirstOrDefault(t => t.Name == "Updator");
            if (pinfoupdator != null)
            {
                var pv = pinfoupdator.GetValue(entity);
                if (pv != null)
                {
                    Updator = (string)pv;
                }
            }

            BsonDocument bsonNew = null;
            if (operationType != 3)
            {
                bsonNew = entity.ToBsonDocument();
            }
            var log = new OperationLog()
            {
                MallID = MallID,
                OperatingID = UpdatorID,
                OperatingName = Updator,
                OperationType = operationType,
                TableName = tablename,
                ContentBefore = bsonOld,
                ContentAfter = bsonNew
            };

            return log;
        }
    }
}
