using Mc.OpenPlatform.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.Service.ContractModel.DTO.Service.V1.User.Model
{
    public class GetOpenUserByCreateModel
    {
        /// <summary>
        /// 主建
        /// </summary>
        public string ID { get; set; }

        /// <summary>
        /// 用户在当前【开发者账号+项目（集团）】下的唯一标识(相当于用户ID)
        /// </summary>
        public string OpenUserID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 用户类型
        /// </summary>
        public UserType Type { get; set; }

        /// <summary>
        /// 集团ID（项目ID）SP_Mall.ProjectConfig.ID
        /// </summary>
        public long ProjectID { get; set; }

        /// <summary>
        /// 开发者ID
        /// </summary>
        public long DeveloperInfoID { get; set; }

        /// <summary>
        /// 第三方系统类型ID
        /// </summary>
        public string ThirdPartySysTypeID { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }
    }

    public class GetOpenUserByCreateResponse : ResponseModel<GetOpenUserByCreateModel>
    {

    }
}
