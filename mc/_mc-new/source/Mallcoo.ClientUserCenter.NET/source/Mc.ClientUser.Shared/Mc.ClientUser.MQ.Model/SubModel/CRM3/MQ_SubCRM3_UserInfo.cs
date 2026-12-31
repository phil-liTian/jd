using Mc.ClientUser.Enum;
using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;

namespace Mc.ClientUser.MQ.Model.SubModel.CRM3
{
    /// <summary>
    /// 用户资料更新事件（新）
    /// USERINFO_UPDATE_EVENT
    /// </summary>
    public class MQ_SubCRM3_UserInfo
    {
        /// <summary>
        /// 集团ID
        /// </summary>
        public long groupId { get; set; }

        /// <summary>
        /// 项目ID
        /// </summary>
        public long projectId { get; set; }

        /// <summary>
        /// 用户UID[为0表示未绑定猫酷用户]
        /// </summary>
        public long userId { get; set; }
        /// <summary>
        /// 用户外部编号
        /// </summary>
        public string userRefId { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string mobile { get; set; }
        public MQ_SubRM3_UserInfoModel userInfo { get; set; }
    }
    public class MQ_SubRM3_UserInfoModel
    {
        /// <summary>
        /// 姓名
        /// </summary>
        public string userName { get; set; }
        /// <summary>
        /// 性别
        /// </summary>
        public int gender { get; set; }
        /// <summary>
        /// 年龄
        /// </summary> 
        public int? age { get; set; }

        /// <summary>
        /// 生日
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? birthday { get; set; }

        /// <summary>
        /// 邮箱
        /// </summary>
        public string email { get; set; }
        /// <summary>
        /// 学历
        /// </summary>
        public int education { get; set; }
        /// <summary>
        /// 婚姻状况
        /// </summary>
        public int marital { get; set; }
        /// <summary>
        /// 是否有子女
        /// </summary>
        public int hasChildren { get; set; }

        /// <summary>
        /// 省ID
        /// </summary>
        public long provinceId { get; set; }

        /// <summary>
        /// 省
        /// </summary>
        public string province { get; set; }

        /// <summary>
        /// 市ID
        /// </summary>
        public long cityId { get; set; }

        /// <summary>
        /// 市
        /// </summary>
        public string city { get; set; }

        /// <summary>
        /// 区ID
        /// </summary>
        public long districtsId { get; set; }

        /// <summary>
        /// 区
        /// </summary>
        public string districts { get; set; }

        /// <summary>
        /// 详细地址
        /// </summary>
        public string address { get; set; }
        /// <summary>
        /// 职业
        /// </summary>
        public string business { get; set; }
        /// <summary>
        /// 收入
        /// </summary>
        public int income { get; set; }
        /// <summary>
        /// 交通工具
        /// </summary>
        public int conveyance { get; set; }
        /// <summary>
        /// 微信号
        /// </summary>
        public string wechat { get; set; }
        /// <summary>
        /// 推荐人
        /// </summary>
        public string reference { get; set; }
        /// <summary>
        /// 授权码
        /// </summary>
        public string inviteCode { get; set; }
        /// <summary>
        /// 业余爱好
        /// </summary>
        public List<int> hobbyList { get; set; }
        /// <summary>
        /// 第三方卡号
        /// </summary>
        public string thirdCardNo { get; set; }
        /// <summary>
        /// 是否接受邮递(0:未配置|1:否|2:是)
        /// </summary>
        public int isPostal { get; set; }

        /// <summary>
        /// 车牌号
        /// </summary>
        public string carNo { get; set; }

        /// <summary>
        /// 证件类型
        /// </summary>
        public int credentialsType { get; set; }

        /// <summary>
        /// 证件号
        /// </summary>

        public string credentials { get; set; }

        /// <summary>
        /// 身份证号
        /// </summary>
        public string idNum { get; set; }

        /// <summary>
        /// 子女生日1
        /// </summary>
        public string childBirthday1 { get; set; }

        /// <summary>
        /// 子女生日2
        /// </summary>
        public string childBirthday2 { get; set; }

        /// <summary>
        /// 子女生日3
        /// </summary>
        public string childBirthday3 { get; set; }

        /// <summary>
        /// 子女个数
        /// </summary>
        public int? childrenCount { get; set; }
        /// <summary>
        /// 关注信息
        /// </summary>
        public List<int> focusInfoList { get; set; }
        /// <summary>
        /// 接收信息方式
        /// </summary>
        public List<int> acceptInfoTypeList { get; set; }
        /// <summary>
        /// 购物喜好
        /// </summary>
        public List<int> shoppingInterestList { get; set; }
        /// <summary>
        /// 活动喜好
        /// </summary>
        public List<int> activeInterestList { get; set; }

        public string remark1 { get; set; }
        public string remark2 { get; set; }
        public string remark3 { get; set; }
        public string remark4 { get; set; }
        public string remark5 { get; set; }
        public string remark6 { get; set; }
        public string remark7 { get; set; }
        public string remark8 { get; set; }
        public string remark9 { get; set; }
        public string remark10 { get; set; }
        public string remark11 { get; set; }
        public string remark12 { get; set; }
        public string remark13 { get; set; }
        public string remark14 { get; set; }
        public string remark15 { get; set; }
        public string remark16 { get; set; }
        public string remark17 { get; set; }
        public string remark18 { get; set; }
        public string remark19 { get; set; }
        public string remark20 { get; set; }
    }
}