using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.AppStore.MP.Repository;
using Mc.AppStore.ClientApp.Service.ContractModel;
using Mc.AppStore.Code;
using Mc.Mall.Code;
using Mc.Util;
using Mc.AppStore.Entity;

namespace Mc.AppStore.ClientApp.Service
{
    public class ContactInfoService
    {
        private static ContactInfoRepository contactInfoRepository =    MongoDB.Repository.RepositoryContainer.Resolve<ContactInfoRepository>();

        /// <summary>
        /// 新增联系人
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel<bool>> AddContactInfo(ContactInfoRequest request)
        {
            var response = new ResponseModel<bool>
            {
                Code = 1,
                Data = true
            };
            var res = await contactInfoRepository.GetAsync(t=>t.Mobile==request.Mobile && t.Name==request.Name);
            if (res!=null && res.ID > 0) {
                response.Code = 0;
                response.Data = false;
                response.Message = "已经存在您提交的信息，请勿重复提交";
                return response;
            }
            var contactInfo = new ContactInfo()
            {
                Name = request.Name,
                Mobile = request.Mobile,
                CreateTime = DateTime.Now
            };
            await contactInfoRepository.InsertAsync(contactInfo);
            return response;
        }


    }
}
