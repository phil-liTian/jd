using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.ThirdPartAgentOnline
{
    public static class ThirdPartAgentOnlineContext
    {
        public static void InitObserver()
        {
            CRMSubject.Attach(new AlipayObserver());
            CRMSubject.Attach(new KouBeiObserver());
            CRMSubject.Attach(new TmallObserver());
            CRMSubject.Attach(new YunShanFuObserver());
            CRMSubject.Attach(new WeixinObserver());
            CRMSubject.Attach(new MeiTuanByMTObserver());
            CRMSubject.Attach(new MeiTuanByDPObserver());
            CRMSubject.Attach(new DouyinObserver());
        }

        public static Observer GetObserver(Mall.Enum.SNSType snstype)
        {
            switch (snstype)
            {
                case Mall.Enum.SNSType.AliPay:
                    return new AlipayObserver();
                case Mall.Enum.SNSType.WeiXin:
                    return new WeixinObserver();
                case Mall.Enum.SNSType.Yunshanfu:
                    return new YunShanFuObserver();
                case Mall.Enum.SNSType.MeiTuanByMT:
                    return new MeiTuanByMTObserver();
                case Mall.Enum.SNSType.MeiTuanByDP:
                    return new MeiTuanByDPObserver();
                case Mall.Enum.SNSType.DouyinByLaike:
                    return new DouyinObserver();
                default:
                    return null;
            }
        }
    }
}
