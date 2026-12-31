using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using ShoppingMall.ContractModel;
using ShoppingMall.Entity.ThirdPlatform;
using ShoppingMall.Open.Business.Model;
using ShoppingMall.Open.Business.Model.ChengQuan;
using ShoppingMall.Open.Business.Third;
using ShoppingMall.OpenService.Repository.ChengQuan;
using ShoppingMall.ThirdParty.Service.Impl.ChengQuan;
using ShoppingMall.ThirdParty.Service.Impl.ChengQuan.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Open.Business
{
    /// <summary>
    /// 橙券相关
    /// </summary>
    public class ChengQuanBusiness
    {
        private readonly ILogger<ChengQuanBusiness> _logger;



        private CQOrderNotifyTaskRepository cqOrderNotifyTaskRep;

        public ChengQuanBusiness(ILogger<ChengQuanBusiness> logger, CQOrderNotifyTaskRepository cqOrderNotifyTaskRep)
        {
            _logger = logger;
            this.cqOrderNotifyTaskRep = cqOrderNotifyTaskRep;
        }

        /// <summary>
        /// 订单通知
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public string Notify(CQNotifyParam request)
        {
            _logger.LogInformation("橙券订单结果通知："+JsonConvert.SerializeObject(request??new CQNotifyParam()));
            var sign = ChengQuanBaseConfig.GetSign(request!);
            if (!string.IsNullOrWhiteSpace(request?.sign??"")) {
                request!.sign = request.sign.Trim();
            }
            if (sign != request.sign)
            {
                _logger.LogError($"橙券订单结果通知验签失败:{request.order_no}");
                return "SIGN ERROR";
            }
            var task = new ChengQuanOrderNotifyTask();
            task.AppID = request.app_id;
            task.OrderNo = request.order_no;
            task.OrderStatus = request.state;
            cqOrderNotifyTaskRep.Insert(task);
            return "OK";
        }
    }
}
