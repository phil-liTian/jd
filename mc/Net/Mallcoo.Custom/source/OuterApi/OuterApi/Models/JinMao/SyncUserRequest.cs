using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace OuterApi.Models.JinMao
{
    public class SyncUserRequest : RequestModel
    {
        public esbInfo_request esbInfo { get; set; }

        public requestUser requestInfo { get; set; }
    }

    public class SyncUserResponse : ResponseModel
    {
        public esbInfo_response esbInfo { get; set; }
        public override string GetCode()
        {
            if (esbInfo.returnStatus == "S")
            {
                Code = 1;
            }
            return base.GetCode();
        }
    }


    public class esbInfo_request
    {
        /// <summary>
        /// 接口调用的流水号，每次调用接口时都会有一个instId产生
        /// </summary>
        public string instId { get; set; }
        /// <summary>
        /// yyyy-MM-dd HH24:mm:ss.SS
        /// </summary>
        public string requestTime { get; set; }
        /// <summary>
        /// 调用方不用填写该字段
        /// </summary>
        public string attr1 { get; set; }
        /// <summary>
        /// 调用方不用填写该字段
        /// </summary>
        public string attr2 { get; set; }
        /// <summary>
        /// 调用方不用填写该字段
        /// </summary>
        public string attr3 { get; set; }
    }

    public class esbInfo_response : esbInfo_request
    {
        /// <summary>
        /// 接口返回状态，该字段值为S成功或W成功或E接口报错
        /// </summary>
        public string returnStatus { get; set; }

        /// <summary>
        /// 状态码 
        /// returnStatus 是S时，returnCode 要返回A0001-A0999中的一个状态码（如：A0001），并在returnMsg字段中返回状态信息（如单据核销成功）
        /// returnStatus 是E时，returnCode 要返回E0001-E0999中的一个状态码（如：E0001），并在returnMsg字段中返回状态信息（如单据号不匹配）
        /// </summary>
        public string returnCode { get; set; }

        /// <summary>
        /// 接口返回状态信息，与returnCode成对出
        /// </summary>
        public string returnMsg { get; set; }

        /// <summary>
        /// yyyy-MM-dd HH24:mm:ss.SS
        /// </summary>
        public string responseTime { get; set; }
    }


    public class requestUser
    {
        /// <summary>
        /// 用户信息
        /// </summary>
        public Userinfo userInfo { get; set; }
        /// <summary>
        /// 账户信息
        /// </summary>
        public Accountinfo accountInfo { get; set; }
        /// <summary>
        /// 组织信息
        /// </summary>
        public Orginfo orgInfo { get; set; }
        /// <summary>
        /// 基础信息
        /// </summary>
        public Baseinfo baseInfo { get; set; }
    }

    public class Userinfo
    {
        /// <summary>
        /// 工号
        /// </summary>
        public string userCode { get; set; }
        /// <summary>
        /// 用户类型 
        /// 内部用户：员工EMPLOYEES
        /// 外部用户：供应商SUPPLIER/服务商SP/合作方PARTNER/客户CUSTOMER/外包人员OUTWORKER
        /// </summary>
        public string userType { get; set; }
        /// <summary>
        /// 姓名
        /// </summary>
        public string userName { get; set; }
        /// <summary>
        /// 性别  M：男  F：女
        /// </summary>
        public string sex { get; set; }
        /// <summary>
        /// 移动电话  可能存在多个 ，含顿号或者分号等。
        /// </summary>
        public string mobile { get; set; }
        public string telephone { get; set; }
        public string email { get; set; }
        /// <summary>
        /// 身份证号码
        /// </summary>
        public string cardId { get; set; }
        public string company { get; set; }
        /// <summary>
        /// 用户状态  状态  eg:正式、试用等   0：试用，1：正式2：临时，3：试用延期，4：解聘，5：离职，6：退休，7：无效
        /// </summary>
        public string empStatus { get; set; }

        public string attr1 { get; set; }
        public string attr2 { get; set; }
        public string attr3 { get; set; }
        public string attr4 { get; set; }
        public string attr5 { get; set; }
    }

    public class Accountinfo
    {
        /// <summary>
        /// 登录名
        /// </summary>
        public string loginId { get; set; }
        public string password { get; set; }
        /// <summary>
        /// 身份状态  ENABLE：生效 DISABLE：失效
        /// </summary>
        public string status { get; set; }
        public string attr1 { get; set; }
        public string attr2 { get; set; }
        public string attr3 { get; set; }
        public string attr4 { get; set; }
        public string attr5 { get; set; }
    }

    public class Orginfo
    {
        public string managerEmpNo { get; set; }
        public string subCompanyCode { get; set; }
        public string departmentCode { get; set; }
        public string positionCode { get; set; }
        public string attr1 { get; set; }
        public string attr2 { get; set; }
        public string attr3 { get; set; }
        public string attr4 { get; set; }
        public string attr5 { get; set; }
    }

    public class Baseinfo
    {
        /// <summary>
        /// 排序号
        /// </summary>
        public string showOrder { get; set; }
    }
}