using Mc.Mobile.WebSite.Util;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Mobile.WebSite.Core.APIClient
{
    public static class PostMallCardClient
    {
        //未开通线上会员卡
        private static ClientApp.Code.CodeEnum noMallCard = (ClientApp.Code.CodeEnum)403;
        
        /// <summary>
        /// 自动开卡处理
        /// </summary>
        /// <param name="ar">当前Action的处理结果</param>
        /// <param name="rr">来源商场未开卡时跳转的地址</param>
        /// <param name="needSourceCard">是否需要来源商场也开卡</param>
        public static void PostMallCard(ref ActionResult ar, RedirectResult rr, bool needSourceCard = false)
        {
            /*
             * 如果有来源商场，则做会员开卡操作：
             * 1. 来源商场未开卡，良食局未开卡，则跳转到来源商场的会员开卡页面，去开来源商场的会员卡
             * 2. 来源商场已开卡，良食局未开卡，则直接代码开掉良食局的会员卡
             * 3. 良食局已开卡，不做任何操作（对应分支4）
             * 4. 良食局已开卡，来源商场未开卡，则根据needSourceCard的值来判断是否要跳转到来源商场去开卡
             * 
             * 如果没有来源商场则不做任何处理，有跟会员相关的操作时直接跳转到良食局的开卡页面即可
             */
            try
            {
                if (HttpContextData.SourceMallID.HasValue && HttpContextData.SourceMallID > 0)
                {
                    if (needSourceCard)
                    {
                        //必须要来源商场和当前商场都开通会员卡才行
                        PostMallCard_SourceCard(ref ar, rr);
                    }
                    else
                    {
                        //当前商场开通了会员卡就行
                        PostMallCard_NowCard(ref ar, rr);
                    }
                }
            }
            catch (Exception ex)
            {

            }
        }

        /// <summary>
        /// 需要来源商场和良食局都开卡
        /// </summary>
        /// <param name="ar"></param>
        /// <param name="rr"></param>
        private static void PostMallCard_SourceCard(ref ActionResult ar, RedirectResult rr)
        {
            //看该用户有没有在来源商场中开通会员，如果没有开通，则跳转到来源商场去开通会员，否则代码自动开通会员
            var sourceResponse = UserClient.GetMallCard(HttpContextData.SourceMallID);
            if (sourceResponse.Code == noMallCard)
            {
                //跳转到来源商场去开通会员
                ar = rr;
            }
            else
            {
                //来源商场已开卡，则看良食局是否开卡， 若没有开卡，则代码自动开掉良食局的卡
                var nowResponse = UserClient.GetMallCard();
                if (nowResponse.Code == noMallCard)
                {
                    AutoCard(sourceResponse.Data.Mobile);
                }
            }
        }

        private static void PostMallCard_NowCard(ref ActionResult ar, RedirectResult rr)
        {
            //未开通线上会员卡
            var noMallCard = (ClientApp.Code.CodeEnum)403;
            //判断该用户当前是否已经开通会员，若已经开通则不做任何处理
            var nowResponse = UserClient.GetMallCard();
            if (nowResponse.Code == noMallCard)
            {
                //若该用户没有开通会员，则看该用户有没有在来源商场中开通会员，如果没有开通，则跳转到来源商场去开通会员，否则代码自动开通会员
                var sourceResponse = UserClient.GetMallCard(HttpContextData.SourceMallID);
                if (sourceResponse.Code == noMallCard)
                {
                    //跳转到来源商场去开通会员
                    ar = rr;
                }
                else
                {
                    AutoCard(sourceResponse.Data.Mobile);
                }
            }
        }

        /// <summary>
        /// 自动开卡
        /// </summary>
        /// <param name="mobile">手机号</param>
        private static void AutoCard(string mobile)
        {
            /*
             * 代码自动开通会员，流程为：
             * 1. 查看是否在线下已经有会员
             * 2. 如果线下有会员，则直接绑卡
             * 3. 如果线下没有会员，则直接开卡
             */
            var cardCodeResponse = UserClient.GetUserCardCode(mobile);
            //开卡/绑卡（cardCodeResponse.Data有值是绑卡，否则是开卡）
            UserClient.PostMallCard(mobile, cardCodeResponse.Data);
        }
    }
}
