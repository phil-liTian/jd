using Mc.ClientUser.Entity.Consumes;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Repository;
using Mc.Mall.Code;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;
using Mc.ClientUser.Code;
using MongoDB.Bson;

namespace Mc.ClientUser.EBService
{
    using ResponseModel = ClientUser.Service.ContractModel.ResponseModel;
    public class RegisterPUserCallBackManager
    {
        #region
        private static ConsumeRepo consumeRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ConsumeRepo>();
            }
        }
        private static EventBusTaskRepo eventBusTaskRepo
        {
            get
            {
                return RepositoryContainer.Resolve<EventBusTaskRepo>();
            }
        }
        private static ConsumeBusinessRepo consumeBusinessRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ConsumeBusinessRepo>();
            }
        }
        private static EventBusTaskLogRepo eventBusTaskLogRepo
        {
            get
            {
                return RepositoryContainer.Resolve<EventBusTaskLogRepo>();
            }
        }
        #endregion
        public static async Task<ResponseModel> Exec(Mc.ClientUser.Entity.Task.EventBusTask ebTask)
        {
            var res = new ResponseModel();
            if (ebTask == null)
            {
                return res;
            }

            try
            {
                var rpuModel = MongoDB.Bson.Serialization.BsonSerializer.Deserialize<Mc.ClientUser.EBService.Model.RegisterPotentialUserModel>(ebTask.BusData.ToBsonDocument());
                MallCardHelper.MallCardOutSideHelper.CreateUser(new MVip.Contract.Param.CreateMemberParam()
                {
                    MallID = rpuModel.MallID,
                    Other = "{\"WeiXinOpenID\":\"" + rpuModel.OpenID + "\",\"NickName\":\"" + rpuModel.NickName + "\"}",
                });
            }
            catch (Exception ex)
            {
                res.Code = -1;
                res.Message = "系统异常：" + ex.Message;
            }

            return res;
        }
    }
}
