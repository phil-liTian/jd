using Mc.MPUserIdentity.Entity;
using Mc.MPUserIdentity.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MPUserIdentity.Business
{
    /// <summary>
    /// 二维码信息
    /// </summary>
    public class OpenUserQrCodeBiz
    {
        /// <summary>
        /// 二维码
        /// </summary>
        OpenUserQrCodeRepo codeRep
        {
            get { return RepositoryContainer.Resolve<OpenUserQrCodeRepo>(); }
        }


        /// <summary>
        /// 生成二维码信息
        /// </summary>
        /// <param name="entity"></param>
        public bool CodeInsert(OpenUserQrCode entity)
        {
           return codeRep.CodeInsert(entity: entity);
        }

        /// <summary>
        /// 查询
        /// </summary>
        /// 
        public OpenUserQrCode Get()
        {
            return codeRep.Get();
        }


        /// <summary>
        /// 修改二维码参数数据
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public bool ModifyQrCode(OpenUserQrCode entity)
        {
            return codeRep.ModifyQrCode(entity: entity);
        }

    }
}
