using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;

namespace Mallcoo.LiteApp.Entity.Export;

[BsonIgnoreExtraElements]
public class ExportTask: BaseEntity, IEntity<string>
{
    /// <summary>
    /// 主键ID
    /// </summary>
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string ID { get; set; }

    /// <summary>
    /// 下载url
    /// </summary>
    public String DownloadUrl { get; set; }

    /// <summary>
    /// 下载成功时间
    /// </summary>
    public DateTime SuccessTime { get; set; }
}