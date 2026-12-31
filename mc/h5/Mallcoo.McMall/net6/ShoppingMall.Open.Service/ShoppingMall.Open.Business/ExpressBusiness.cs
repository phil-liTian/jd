using ShoppingMall.OpenService.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Open.Business
{
    public class ExpressBusiness
    {
        public ExpressBusiness()
        {
        }


        public void ProcessKuaidi100(Kuaidi100Request request)
        {
            if (request == null)
            {
                throw new Exception("请求对象为空");
            }
            var follows = request.ToExpressFollows();
            var status = request.ToCurrentStatus();
            var msg = request.message;
            new ExpressUnitOfWork().Update(request.OrderId, follows, status, msg);
        }

        public void ProcessKuaidiOld100(Kuaidi100Request request)
        {
            if (request == null)
            {
                throw new Exception("请求对象为空");
            }
            var follows = request.ToExpressFollows();
            var status = request.ToCurrentStatus();
            var msg = request.message;
            new ExpressUnitOfWork().UpdateOld(follows, status, msg);
        }

        /// <summary>
        /// 公共方法
        /// </summary>
        /// <param name="request"></param>
        public void ProcessKuaidi100(Kuaidi100CallBackRequest request)
        {
            if (request == null)
            {
                throw new Exception("请求对象为空");
            }
            var follows = request.ToExpressFollows();
            var status = request.ToCurrentStatus();
            var msg = request.message;
            new ExpressUnitOfWork().UpdateByExpressId(request.expressId, follows, status, msg);
        }
    }
}
