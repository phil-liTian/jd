using Mc.Custom.Enum.XTD;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.YXCMEGA
{
    /// <summary>
    /// 印象城 用户附属信息
    /// </summary>
    public  class YXCAncillaryInfo:LIDEntity
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }

        //
        // 摘要:
        //     卡号 （会员卡卡号）
        public string CardNo { get; set; }
        public string RefID { get; set; }
        
        /// <summary>
        /// 会员手机号
        /// </summary>
        public string MemberMobile { get; set; }

        /// <summary>
        /// 是否打标签
        /// </summary>
        public bool IsAddTag { get; set; }

        /// <summary>
        /// 标签状态 成功：1   失败：0  删除：-1
        /// </summary>
        public int MemberTagState { get; set; } = 0;
        public int CRMTagState { get; set; } = 0;

        /// <summary>
        /// 标签ID
        /// </summary>
        public long? MemberTagID { get; set; }
        public string MemberTagName { get; set; }


        /// <summary>
        /// 标签ID
        /// </summary>
        public long? CRMTagID { get; set; }

        /// <summary>
        /// 配置ID
        /// </summary>
        public long SettingID { get; set; }

        /// <summary>
        /// 页面标题
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 姓名
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 性别
        /// </summary>
        public string Gender { get; set; }
        /// <summary>
        /// 生日
        /// </summary>
        public string Birthday { get; set; }
        /// <summary>
        /// 年龄
        /// </summary>
        public string Age { get; set; }

        /// <summary>
        /// 身份证
        /// </summary>
        public string IDNum { get; set; }
        /// <summary>
        ///邮箱
        /// </summary>
        public string Email { get; set; }
        /// <summary>
        /// 学历
        /// </summary>
        public string Education { get; set; }
        /// <summary>
        ///职业
        /// </summary>
        public string Occupation { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 公司名称
        /// </summary>
        public string CorporateName { get; set; }
        /// <summary>
        /// 备用字段1
        /// </summary>
        public string Remark1 { get; set; }
        /// <summary>
        /// 备用字段2
        /// </summary>
        public string Remark2 { get; set; }
        /// <summary>
        /// 备用字段3
        /// </summary>
        public string Remark3 { get; set; }
        /// <summary>
        /// 备用字段4
        /// </summary>
        public string Remark4 { get; set; }
        /// <summary>
        /// 备用字段5
        /// </summary>
        public string Remark5 { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 更改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        ///修改人ID
        /// </summary>
        public long? UpdatorID { get; set; }
        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }

        /// <summary>
        /// 管理员操作时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? OperatorTime { get; set; }

        /// <summary>
        /// 是否删除
        /// </summary>
        public bool IsDel { get; set; } = false;

        /// <summary>
        /// 操作日志
        /// </summary>
        public List<AncillaryInfoRecordLog> Logs { get; set; }

    }

    public class AncillaryInfoRecordLog
    {
        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID { get; set; }
        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }
        /// <summary>
        /// 操作内容
        /// </summary>
        public string Operation { get; set; }
        /// <summary>
        /// 修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? UpdateTime { get; set; }
    }



    /// <summary>
    /// 选项
    /// </summary>

    public class OptionsModel
    {
        /// <summary>
        /// key
        /// </summary>
        public string ID { get; set; }
        /// <summary>
        /// name
        /// </summary>
        public string Name { get; set; }

    }
}
