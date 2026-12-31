using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.Deposit
{
    [Serializable]
    [BsonIgnoreExtraElements]
    public class DepositMember : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        public long MallID { get; set; }

        /// <summary>
        /// 用户id
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 会员卡号
        /// </summary>
        public string CardNo { get; set; }//

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }//  

        /// <summary>
        /// 储值卡卡号
        /// </summary>
        //public string DepositNo { get; set; }//      

        /// <summary>
        /// 储值卡开通时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? OpenCardTime { get; set; }
        /// <summary>
        ///储值卡更新时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? UpdateTime { get; set; }

        /// <summary>
        /// 储值卡余额
        /// </summary>
        public double Balance { get; set; }//   

        /// <summary>
        /// 储值卡密码
        /// </summary>
        public string CardPwd { get; set; }//   

        /// <summary>
        /// 姓名
        /// </summary>
        public string Name { get; set; }//      

        /// <summary>
        /// 性别
        /// </summary>
        public GenderType Gender { get; set; }//     

        /// <summary>
        /// 生日
        /// </summary>
        public string Birthday { get; set; }//  

        /// <summary>
        /// 城市地区
        /// </summary>
        public string City { get; set; }
        /// <summary>
        /// 城市代码
        /// </summary>
        public string CityCodes { get; set; }
        /// <summary>
        /// 详细地址
        /// </summary>
        public string Address { get; set; }//     

        /// <summary>
        /// 推荐人姓名
        /// </summary>
        //public string Referrer { get; set; }//    

        /// <summary>
        /// 推荐人手机号
        /// </summary>
       //public string ReferrerNumber { get; set; }//

        /// <summary>
        /// 状态
        /// </summary>
        public int? Status { get; set; } = 1;//  

        /// <summary>
        /// 证件类型
        /// </summary>
        public string CertificateType { get; set; }//  

        /// <summary>
        /// 证件号码
        /// </summary>
        public string CertificateID { get; set; }//  

        /// <summary>
        /// 身份证号码
        /// </summary>
        public string IdentificationNumber { get; set; }// 

        /// <summary>
        /// 推荐人编号
        /// </summary>
        public string RecommenderNo { get; set; }//

        /// <summary>
        /// 是否有子女 0：无，1：一个，2：两个
        /// </summary>
        public int HadChild { get; set; } = 0;

        /// <summary>
        /// 子女数量
        /// </summary>
       // public string ChildrenNumber { get; set; }//     

        /// <summary>
        /// 子女信息
        /// </summary>
        public List<Child> Children { get; set; }

    }

    public class Child
    {
        /// <summary>
        /// 宝宝姓名
        /// </summary>
        public string CName { get; set; }//   

        /// <summary>
        /// 宝宝性别
        /// </summary>
        public GenderType CGender { get; set; }//   

        /// <summary>
        /// 宝宝生日
        /// </summary>
        public string CBirthday { get; set; }//   

        /// <summary>
        /// 宝宝就读学校
        /// </summary>
        public string CSchool { get; set; }//   
    }



    public class ExpenseListModel
    {
        public string code { get; set; }
        public string msg { get; set; }
        public List<ExpenseModel> data { get; set; }
    }

    public class ExpenseModel
    {
        public string LEDGER_DATE { get; set; }
        public decimal AMOUNT { get; set; }
    }



}
