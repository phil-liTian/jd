using Mc.Custom.Enum.Deposit;
using Mc.Mall.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;

namespace Mc.Custom.ClientApp.Service.ContractModel.Deposit
{

    public class CreateDepositMemberModel
    {
        /// <summary>
        /// 
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 会员卡号
        /// </summary>
        public string CardNo { get; set; }//

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }//  

        /// <summary>
        /// 储值卡密码
        /// </summary>
        public string CardPwd { get; set; }//   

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
        /// 证件类型
        /// </summary>
        public string CertificateType { get; set; }//  

        /// <summary>
        /// 证件号码
        /// </summary>
        public string CertificateID { get; set; }//  

        /// <summary>
        /// 姓名
        /// </summary>
        public string Name { get; set; }//  UserName

        /// <summary>
        /// 身份证号码
        /// </summary>
        public string IdentificationNumber { get; set; }//  IDNumc

        /// <summary>
        /// 推荐人编号
        /// </summary>
        public string RecommenderNo { get; set; }//Reference

        /// <summary>
        /// 是否有子女 0：无，1：一个，2：两个
        /// </summary>
        public int HadChild { get; set; } = 0;//HasChildren

        /// <summary>
        /// 子女数量
        /// </summary>
        //public string ChildrenCount { get; set; }// ChildrenCount

        /// <summary>
        /// 子女信息
        /// </summary>
        public List<ChildModel> Children { get; set; }

    }


    public class ChildModel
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


}
