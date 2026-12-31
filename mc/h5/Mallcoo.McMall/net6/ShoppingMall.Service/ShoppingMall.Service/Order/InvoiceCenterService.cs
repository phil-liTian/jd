using MongoDB.Driver;
using ShoppingMall.ContractModel;
using ShoppingMall.ContractModel.Request;
using ShoppingMall.General.Respository;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Service
{
    /// <summary>
    /// 开票相关
    /// </summary>
    public class InvoiceCenterService
    {
        #region GetInstance
        private static Lazy<InvoiceCenterService> _lazy = new Lazy<InvoiceCenterService>(() => { return new InvoiceCenterService(); });
        public static InvoiceCenterService GetInstance
        {
            get { return _lazy.Value; }
        }
        private InvoiceCenterService() { }

        #endregion

        #region 仓储

        private OrderExpandRepository orderExpandRep => RepositoryContainer.Resolve<OrderExpandRepository>();

        #endregion

        /// <summary>
        /// 开票状态通知
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel StatusChangeNotify(InvoiceStatusChangeRequest request)
        {
            var result = new ResponseModel();
            if (request == null)
            {
                result.Code = -1;
                result.Message = "未获取到参数";
                return result;
            }
            var orderExpand = orderExpandRep.Get(x => x.MallID == request.MallID && x.InvoiceNo == request.OrderNo, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
            if (orderExpand == null)
            {
                result.Code = 1;
                result.Message = "未获取到数据";
                return result;
            }
            //开票成功
            if (request.InvoiceStatus == 3)
            {
                orderExpandRep.UpdateOne(x => x.ID == orderExpand.ID && x.InvoiceStatus != Enum.InvoiceStatusEnum.Success, x => x.Set(t => t.InvoiceStatus, Enum.InvoiceStatusEnum.Success).Set(t => t.UpdateTime, DateTime.Now).Set(x=>x.WaitInvoiceNotify,false));
                return result;
            }
            //开票失败
            else if (request.InvoiceStatus == -1 || request.InvoiceStatus == -4 || request.InvoiceStatus == -2 || request.InvoiceStatus == -3)
            {
                string failMsg = "";
                if (request.InvoiceStatus == -1)
                {
                    failMsg = "预下单超时";
                }
                else if (request.InvoiceStatus == -4)
                {
                    failMsg = "申请失败";
                }
                else if (request.InvoiceStatus == -2)
                {
                    failMsg = "开票超时";
                }
                else
                {
                    failMsg = "请认真核对填写的发票信息是否准确，确认后可点击页面底部请按钮再次提交开票申请，如有疑惑可咨询商场客服人员";
                }
                orderExpandRep.UpdateOne(x => x.ID == orderExpand.ID && x.InvoiceStatus != Enum.InvoiceStatusEnum.Fail, x => x.Set(t => t.InvoiceStatus, Enum.InvoiceStatusEnum.Fail).Set(t => t.InvoiceFailMsg, failMsg).Set(t => t.UpdateTime, DateTime.Now).Set(x => x.WaitInvoiceNotify, false));
                return result;
            }
            else if (request.InvoiceStatus == 1 || request.InvoiceStatus == 2)
            {
                return result;
            }
            return result;
        }
    }
}
