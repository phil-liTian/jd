using Dop.Api.OrderBatchDecrypt.Data;
using Dop.Api.OrderBatchDecrypt.Param;
using Dop.Api.OrderOrderDetail.Data;
using Mc.HF.ContractModels;
using ShoppingMall.Entity.DouDian;
using ShoppingMall.ThirdParty.Service.Impl.DouDian;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.DouDian
{
    /// <summary>
    /// 抖店通用逻辑 service
    /// </summary>
    public class DouDianService
    {
        #region GetInstance
        private static Lazy<DouDianService> lazy => new Lazy<DouDianService>(() => { return new DouDianService(); });
        public static DouDianService GetInstance => lazy.Value;
        private DouDianService() { }
        #endregion

        #region Init

        #endregion

        /// <summary>
        /// 订单数据解密
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="task"></param>
        /// <param name="order"></param>
        /// <returns></returns>
        public async Task<JobResponse<OrderBatchDecryptData>> OrderBatchDecrypt(long mallID, DouDianMsgPoolTask task, ShopOrderDetail order)
        {
            //#region 查看是否已经有对应的解密任务了（一条消息只需要一条解密任务即可）
            //DouDianOrderDecryptTask ddoDecryptTask = douDianOrderDecryptTaskRep.GetByMsgID(task.MsgID);
            //if (ddoDecryptTask != null)
            //{
            //    if (ddoDecryptTask.TaskStatus != Enum.Task.TaskStatus.Success)
            //    {
            //        return JobResponse<OrderBatchDecryptData>.Bad(null, $"对应解密任务还未执行成功，解密任务当前执行状态：{task.TaskStatus}");
            //    }

            //    //如果解密任务已经执行成功了，则直接从解密任务上拿取对应解密后的数据就行
            //    OrderBatchDecryptData obDecryptData = Newtonsoft.Json.JsonConvert.DeserializeObject<OrderBatchDecryptData>(ddoDecryptTask.ResponseJson);
            //    return JobResponse<OrderBatchDecryptData>.Ok(obDecryptData, "成功");
            //}
            //#endregion



            #region 拼接解密接口入参（如果还没有对应解密任务时，则需要添加一条）
            List<CipherInfosItem> cipherInfoList = new List<CipherInfosItem>();
            //收件人电话
            cipherInfoList.Add(new CipherInfosItem() { AuthId = order.OrderId, CipherText = order.EncryptPostTel });
            //收件人姓名
            cipherInfoList.Add(new CipherInfosItem() { AuthId = order.OrderId, CipherText = order.EncryptPostReceiver });
            if (order.PostAddr != null)
            {
                //收件人详细地址
                cipherInfoList.Add(new CipherInfosItem() { AuthId = order.OrderId, CipherText = order.PostAddr.EncryptDetail });
            }
            //OrderBatchDecryptParam param = new OrderBatchDecryptParam();
            //param.CipherInfos = cipherInfoList;
            #endregion

            //string requestJson = Newtonsoft.Json.JsonConvert.SerializeObject(param);
            //douDianOrderDecryptTaskRep.Add(task.MsgID, requestJson);

            //return JobResponse<OrderBatchDecryptData>.Bad(null, "已添加对应解密任务，请等待解密任务执行");



            //数据解密接口必须要放到抖店云容器中才能调用
            BaseDouYinResponse<OrderBatchDecryptData> decryptResponse = await DouDianHttpService.GetInstance.OrderBatchDecrypt(mallID, cipherInfoList);
            if (!decryptResponse.IsSuccess)
            {
                return JobResponse<OrderBatchDecryptData>.Bad(null, "订单数据解密异常：" + decryptResponse.msg);
            }
            if (decryptResponse.data == null || decryptResponse.data.DecryptInfos == null || decryptResponse.data.DecryptInfos.Count == 0)
            {
                return JobResponse<OrderBatchDecryptData>.Bad(null, "订单解密接口返回的 data 或 DecryptInfos 为null");
            }

            return JobResponse<OrderBatchDecryptData>.Ok(decryptResponse.data, "成功");
        }
    }
}
