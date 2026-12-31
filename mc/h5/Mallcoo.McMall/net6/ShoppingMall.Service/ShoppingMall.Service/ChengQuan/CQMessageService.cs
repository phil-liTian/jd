using Mc.Mall.Enum;
using ShoppingMall.ContractModel;
using ShoppingMall.ContractModel.ThirdPlatform.ChengQuan.Request;
using ShoppingMall.ContractModel.ThirdPlatform.ChengQuan.Response;
using ShoppingMall.ContractModel.ThirdPlatform.Request;
using ShoppingMall.Entity.ThirdPlatform;
using ShoppingMall.General.GeneralRepository.MsgPool;
using ShoppingMall.General.GeneralService;
using ShoppingMall.Repository;
using ShoppingMall.Service.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Service.ChengQuan
{
    /// <summary>
    /// 消息池
    /// </summary>
    public class CQMessageService
    {
        #region GetInstance
        private static Lazy<CQMessageService> _lazy = new Lazy<CQMessageService>(() => { return new CQMessageService(); });
        public static CQMessageService GetInstance
        {
            get { return _lazy.Value; }
        }
        private CQMessageService() { }

        #endregion

        #region 仓储
        private MessageRepository messageRep => RepositoryContainer.Resolve<MessageRepository>();
        private MessagePoolRepository messagePoolRep => RepositoryContainer.Resolve<MessagePoolRepository>();
        #endregion

        /// <summary>
        /// 消息查询
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<List<GetMsgBatchForCQModel>> QueryMessage(GetMsgBatchForCQRequest request)
        {
            var list = messageRep.GetList(request.MallID, request.TypeList, 100);
            if (list.Count == 0)
            {
                return ResponseModel<List<GetMsgBatchForCQModel>>.Success(new List<GetMsgBatchForCQModel>());
            }
            var poolIds = list.Select(x => x.MsgPoolID).ToList();
            var data = new List<GetMsgBatchForCQModel>();
            var msgPoolList = messagePoolRep.GetList(x => poolIds.Contains(x.ID));
            foreach (var msg in list)
            {
                var pool = msgPoolList.FirstOrDefault(x => x.ID == msg.MsgPoolID);
                data.Add(new GetMsgBatchForCQModel(msg.ID, (int)msg.Type, pool?.Content ?? "", msg.CreateTime));
            }
            messageRep.UpdateRequestCount(list.Select(x => x.ID).ToList());
            return ResponseModel<List<GetMsgBatchForCQModel>>.Success(data);
        }


        /// <summary>
        /// 删除消息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> DeletMsg(DeletMsgBatchForCQRequest request)
        {
            if (request.MsgIdList == null || request.MsgIdList.Count == 0)
            {
                return ResponseModel.Fail((int)DownstreamApiCode.ParamError, "参数错误,消息id集合必传");
            }
            var list =await messageRep.GetListAsync(x => x.MallID == request.MallID && request.MsgIdList.Contains(x.ID));
            if (list.Count == 0)
            {
                return ResponseModel.Fail((int)DownstreamApiCode.ParamError, "参数错误,未查询到指定消息");
            }
            var poolIds = list.Select(x => x.MsgPoolID).ToList();
            var msgPoolList =await messagePoolRep.GetListAsync(x => poolIds.Contains(x.ID));
            await MsgPoolService.GetInstance.AddMsgHisory(list, msgPoolList);
            var msgIdList= list.Select(x => x.ID).ToList();
            await messageRep.DeleteManyAsync(x => msgIdList.Contains(x.ID));
            return ResponseModel.Success();
        }
    }
}
