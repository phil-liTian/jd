using Mc.ClientUser.Repository;
using Mc.ClientUser.Service.ContractModel;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.ClientUser.Util;

namespace Mc.ClientUser.ThirdPartAgentOnline
{
    /// <summary>
    /// 抽象类主体
    /// </summary>
    public static class CRMSubject
    {

        private static IList<Observer> observers = new List<Observer>();
        /// <summary>
        /// 增加观察者
        /// </summary>
        /// <param name="observer"></param>
        public static void Attach(Observer observer)
        {
            observers.Add(observer);
        }

        /// <summary>
        /// 移除观察者
        /// </summary>
        /// <param name="observer"></param>
        public static void Detach(Observer observer)
        {
            observers.Remove(observer);
        }

        /// <summary>
        /// 卡样变更发布
        /// </summary>
        public static async Task memberCardConfigNotify(MemberCardConfigNotifyRequest request)
        {
            foreach (Observer o in observers)
            {
                try
                {
                    await o.MemberCardConfigUpdate(request);
                }
                catch (Exception e) { }
            }
        }
        /// <summary>
        /// 会员变更推送
        /// </summary>
        /// <param name="MallCardID"></param>
        public static async Task<ResponseModel> MallCardNotify(MallCardNotifyRequest request)
        {
            ResponseModel res = new ResponseModel();
            int isallok = 1;
            string errmsg = "";
            foreach (Observer o in observers)
            {
                // 对象引用问题修复，各方法内部会有更新字段的操作
                var observerRequest = ModelConverter.ConvertObject<MallCardNotifyRequest, MallCardNotifyRequest>(request);
                var nres = await o.MallCardUpdate(observerRequest);
                if (nres.Code != 1)
                {
                    isallok = nres.Code;
                    errmsg = nres.Message;
                }
            }
            if (isallok != 1)
            {
                res.Code = isallok;
                res.Message = errmsg;
            }
            return res;
        }
        /// <summary>
        ///开卡中
        /// </summary>
        public static async Task OpenCardinNotify(OpenCardInNotifyRequest request)
        {
            foreach (Observer o in observers)
            {
                await o.OpenCardin(request);
            }
        }

        public static async Task AliPayMemberBenefit(AliPayMemberBenefitRequest request)
        {
            foreach (Observer o in observers)
            {
                await o.MemberBenefit(request);
            }
        }
    }
}
