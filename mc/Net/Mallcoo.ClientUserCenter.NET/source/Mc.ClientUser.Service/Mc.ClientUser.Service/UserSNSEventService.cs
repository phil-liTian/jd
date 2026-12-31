using Mc.ClientUser.Repository;
using Mc.ClientUser.Service.ContractModel;
using Mc.Mall.Code;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.ClientUser.Entity;
using MongoDB.Repository;
using MongoDB.Driver;
using Mc.Mall.Enum;
using Mc.ClientUser.Business;
using Mc.ClientUser.MQ;
using Mc.ClientUser.Util;

namespace Mc.ClientUser.Service
{
    public class UserSNSEventService
    {
        private static UserSNSEventRepo userSNSEventRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserSNSEventRepo>();
            }
        }

        public static async Task<ResponseModel> AddUserSNSEvent(AddUserSNSEventRequest request)
        {
            ResponseModel res = new ResponseModel();
            if (request == null || request.UserSNSEvent == null)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            var model= ModelConverter.ConvertObject<UserSNSEventModel,Mc.ClientUser.Entity.WXUserSNSEvent> (request.UserSNSEvent);
            if (model != null)
            {
                await userSNSEventRepo.InsertAsync(model);
            }

            return res;
        }
    }
}
