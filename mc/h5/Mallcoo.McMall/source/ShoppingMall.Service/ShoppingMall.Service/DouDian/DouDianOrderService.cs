using MongoDB.Repository;
using ShoppingMall.Code;
using ShoppingMall.ContractModel;
using ShoppingMall.ContractModel.DouDian;
using ShoppingMall.Entity.DouDian;
using ShoppingMall.Service.Repository.Mongo.DouDian;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Service.DouDian
{
    /// <summary>
    /// 抖店订单相关service
    /// </summary>
    public class DouDianOrderService
    {
        #region GetInstance
        private static Lazy<DouDianOrderService> _lazy = new Lazy<DouDianOrderService>(() => { return new DouDianOrderService(); });
        public static DouDianOrderService GetInstance => _lazy.Value;
        private DouDianOrderService() { }
        #endregion

        #region Init

        /// <summary>
        /// 抖店订单解密任务表 仓储
        /// </summary>
        private DouDianOrderDecryptTaskRepository douDianOrderDecryptTaskRep => RepositoryContainer.Resolve<DouDianOrderDecryptTaskRepository>();
        #endregion


        /// <summary>
        /// 订单数据解密任务 最大执行次数
        /// </summary>
        private const int DECRYPT_TASK_MAX_COUNT = 5;


        #region 获取待处理的订单数据解密任务接口
        /// <summary>
        /// 获取待处理的订单数据解密任务接口
        /// </summary>
        /// <returns></returns>
        public ResponseModel<GetDecryptTaskWaitModel> GetDecryptTaskWait()
        {
            #region 获取待处理任务
            DouDianOrderDecryptTask task = douDianOrderDecryptTaskRep.GetByWait(DECRYPT_TASK_MAX_COUNT);
            if (task == null)
            {
                return new ResponseModel<GetDecryptTaskWaitModel>() { Code = CodeEnum.DataIsNull.GetValue(), Message = CodeEnum.DataIsNull.GetDesc() };
            }
            #endregion

            //拼接结果集
            GetDecryptTaskWaitModel model = new GetDecryptTaskWaitModel()
            {
                ID = task.ID,
                MsgID = task.MsgID,
                RequestJson = task.RequestJson
            };

            return new ResponseModel<GetDecryptTaskWaitModel>() { Data = model };
        }
        #endregion

        #region 待处理的订单数据解密任务执行结束接口
        /// <summary>
        /// 待处理的订单数据解密任务执行结束接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel DecryptTaskFinish(DecryptTaskFinishRequest request)
        {
            #region 基础入参校验
            if (request == null || string.IsNullOrWhiteSpace(request.ID) || string.IsNullOrWhiteSpace(request.ResponseJson))
            {
                return new ResponseModel() { Code = CodeEnum.ParamsError.GetValue(), Message = CodeEnum.ParamsError.GetDesc() };
            }
            #endregion

            //基础数据校验
            DouDianOrderDecryptTask task = douDianOrderDecryptTaskRep.GetByID(request.ID);
            if (task == null)
            {
                return new ResponseModel() { Code = CodeEnum.ParamsError.GetValue(), Message = "未获取到对应任务" };
            }
            if (task.TaskStatus == Enum.Task.TaskStatus.Success)
            {
                return new ResponseModel() { Code = CodeEnum.RepeatSubmit.GetValue(), Message = "任务已完成，无法再次完成" };
            }

            //完成任务
            douDianOrderDecryptTaskRep.Finish(request.ID, request.IsSuccess, request.ResponseJson, request.Desc);

            return new ResponseModel();
        }
        #endregion
    }
}
