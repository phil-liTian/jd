using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Repository.Mongo;
using System;
using System.Collections.Generic;
using MongoDB.Driver;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Bson;
using Mc.CardVoucher.Repository;
using MongoDB.Bson.Serialization;

namespace Mc.CardVoucher.MP.Repository.Log
{
    /// <summary>
    /// 日志记录-异步仓储
    /// </summary>
    public class OperatingBsonLogRepositoryAsync: CardVoucherBsonContext_Mongo
    {
        public List<BsonDocument> GetData(string jsonfind, string jsonfield, string jsonsort, int skip, int limit, int page, int pageSize, out long count, out List<OperatingLog> opelist ,bool isTextView = false, bool needPager = true)
        {
            var findDoc = string.IsNullOrEmpty(jsonfind) ? new QueryDocument() : new QueryDocument(BsonDocument.Parse(jsonfind));
            var sortDoc = string.IsNullOrEmpty(jsonsort) ? new SortByDocument(BsonDocument.Parse("{\"_id\":-1}")) : new SortByDocument(BsonDocument.Parse(jsonsort));
            var query = string.IsNullOrEmpty(jsonfind) ? _db.GetCollection<BsonDocument>(collectionName).Find(new BsonDocument()) : _db.GetCollection<BsonDocument>(collectionName).Find(findDoc);
            query.Sort(sortDoc);
            count = query.Count() > limit && limit > 0 ? limit : query.Count();
            List<BsonDocument> result = new List<BsonDocument>();           
            opelist = new List<OperatingLog>();
            var queryList = needPager ? query.Skip(page * pageSize).Limit(pageSize).ToList() : query.ToList();
            foreach (var item in queryList)
            {
                ConvertBsonDocument(item);               
                result.Add(item);
                OperatingLog t=BsonSerializer.Deserialize<OperatingLog>(item);
                opelist.Add(t);
            }

            return result;
        }

        public List<BsonDocument> GetBsonData(string jsonfind)
        {           
            var findDoc = string.IsNullOrEmpty(jsonfind) ? new QueryDocument() : new QueryDocument(BsonDocument.Parse(jsonfind));       
            var query = string.IsNullOrEmpty(jsonfind) ? _db.GetCollection<BsonDocument>(collectionName).Find(new BsonDocument()) : _db.GetCollection<BsonDocument>(collectionName).Find(findDoc);
            List<BsonDocument> result = new List<BsonDocument>();           
            var queryList =  query.ToList();
            foreach (var item in queryList)
            {
                ConvertBsonDocumentDetail(item);
                result.Add(item);              
            }
            return result;
        }

        /// <summary>
        /// 转化BsonDocument格式
        /// </summary>
        /// <param name="doc"></param>
        /// <param name="fields"></param>
        public void ConvertBsonDocument(BsonDocument doc)
        {
            string[] fieldNames = doc.Names.ToArray();
            string fieldName = string.Empty;
            BsonType fieldType = BsonType.Undefined;

            foreach (var field in fieldNames)
            {
                fieldName = field.ToString();
                fieldType = doc[fieldName].BsonType;
                switch (fieldType)
                {
                    //case BsonType.String:
                    //    break;
                    //case BsonType.Array:
                    //    doc[fieldName] = string.Format("Array[{0}]", doc[fieldName].AsBsonArray.Count);
                    //    break;
                    //case BsonType.Binary:
                    //    doc[fieldName] = "<binary>";
                    //    break;
                    case BsonType.Document:
                        doc[fieldName] = string.Format("{{ {0} fields }}", doc[fieldName].AsBsonDocument.ElementCount);
                        break;
                    //case BsonType.DateTime:
                    //    doc[fieldName] = DateTime.Parse(doc[fieldName].ToString()).ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss");
                    //    break;
                    //case BsonType.Null:
                    //    doc[fieldName] = "NULL";
                    //    break;
                    //case BsonType.Undefined:
                    //    doc[fieldName] = "";
                    //    break;
                    //case BsonType.Boolean:
                    //case BsonType.Double:
                    //case BsonType.Int32:
                    //    break;
                    //case BsonType.Int64:
                    //    doc[fieldName] = doc[fieldName].ToString();// double.Parse(doc[fieldName].ToString());
                    //    break;
                    //default:
                    //    doc[fieldName] = doc[fieldName].ToString();
                    //    break;
                }               
               
            }
        }

        /// <summary>
        /// 转化BsonDocument格式
        /// </summary>
        /// <param name="doc"></param>
        /// <param name="fields"></param>
        public void ConvertBsonDocumentDetail(BsonDocument doc)
        {
            string[] fieldNames = doc.Names.ToArray();
            string fieldName = string.Empty;
            BsonArray childArray = null;

            foreach (var field in fieldNames)
            {
                fieldName = field.ToString();
                switch (doc[fieldName].BsonType)
                {
                    case BsonType.Array:
                        childArray = doc[fieldName].AsBsonArray;
                        for (int i = 0; i < childArray.Count; i++)
                        {
                            switch (childArray[i].BsonType)
                            {
                                case BsonType.Document:
                                    ConvertBsonDocumentDetail(doc[fieldName][i].AsBsonDocument);
                                    break;
                                case BsonType.Boolean:
                                case BsonType.Double:
                                case BsonType.Int32:
                                    break;
                                case BsonType.Int64:
                                    doc[fieldName][i] = string.Format("NumberLong({0})", childArray[i].ToString());
                                    break;
                                default:
                                    doc[fieldName][i] = childArray[i].ToString();
                                    break;
                            }
                        }
                        break;
                    case BsonType.Boolean:
                    case BsonType.Double:
                    case BsonType.Int32:
                        break;
                    case BsonType.Int64:
                        doc[fieldName] = string.Format("NumberLong({0})", doc[fieldName].ToString()); 
                        break;
                    case BsonType.Document:
                        ConvertBsonDocumentDetail(doc[fieldName].AsBsonDocument);
                        break;
                    case BsonType.DateTime:
                        doc[fieldName] = string.Format("ISODate({0})", DateTime.Parse(doc[fieldName].ToString()).ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss"));
                        break;
                    case BsonType.Null:
                        doc[fieldName] = "NULL";
                        break;
                    case BsonType.Undefined:
                        doc[fieldName] = "";
                        break;
                    default:
                        doc[fieldName] = doc[fieldName].ToString();
                        break;
                }
            }
        }
    }
}
