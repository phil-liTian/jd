using ShoppingMall.Mobile.WebSite.Controllers;
using ShoppingMall.Mobile.WebSite.Core;
using ShoppingMall.Mobile.WebSite.Core.APIClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ShoppingMall.Mobile.WebSite.Filters
{
    /// <summary>
    /// 中粮-良食局自动开通会员卡
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true, AllowMultiple = false)]
    public class PostMallCardAttribute : ActionFilterAttribute, IActionFilter
    {
        public PostMallCardAttribute() { }

        public PostMallCardAttribute(int order = 1)
        {
            Order = order;
        }

        public override void OnActionExecuted(ActionExecutedContext filterContext)
        {
            /*
             * 如果有来源商场，则做会员操作：
             * 1. 来源商场未开卡，良食局未开卡，则跳转到来源商场的会员开卡页面，去开来源商场的会员卡
             * 2. 来源商场已开卡，良食局未开卡，则直接代码开掉良食局的会员卡
             * 3. 良食局已开卡，不做任何操作
             * 
             * 如果没有来源商场则不做任何处理，有跟会员相关的操作时直接跳转到良食局的开卡页面即可
             */
            if (filterContext.Controller is BaseController)
            {
                try
                {
                    var controller = filterContext.Controller as BaseController;
                    if (controller.IsLogin())
                    {
                        if (HttpContextData.SourceMallID.HasValue)
                        {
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
                                    filterContext.Result = controller.RedirectOBC_Source();
                                }
                                else
                                {
                                    /*
                                     * 代码自动开通会员，流程为：
                                     * 1. 查看是否在线下已经有会员
                                     * 2. 如果线下有会员，则直接绑卡
                                     * 3. 如果线下没有会员，则直接开卡
                                     */
                                    var cardCodeResponse = UserClient.GetUserCardCode(sourceResponse.Data.Mobile);
                                    //开卡/绑卡（cardCodeResponse.Data有值是绑卡，否则是开卡）
                                    UserClient.PostMallCard(sourceResponse.Data.Mobile, cardCodeResponse.Data);
                                }
                            }
                        }
                    }
                }
                catch (Exception ex) { }
            }
            base.OnActionExecuted(filterContext);
        }

        //public override void OnActionExecuting(ActionExecutingContext filterContext)
        //{
        //    /*
        //     * 如果有来源商场，则做会员操作：
        //     * 1. 来源商场未开卡，良食局未开卡，则跳转到来源商场的会员开卡页面，去开来源商场的会员卡
        //     * 2. 来源商场已开卡，良食局未开卡，则直接代码开掉良食局的会员卡
        //     * 3. 良食局已开卡，不做任何操作
        //     * 
        //     * 如果没有来源商场则不做任何处理，有跟会员相关的操作时直接跳转到良食局的开卡页面即可
        //     */
        //    if (filterContext.Controller is BaseController)
        //    {
        //        try
        //        {
        //            var controller = filterContext.Controller as BaseController;
        //            if (controller.IsLogin())
        //            {
        //                if (HttpContextData.SourceMallID.HasValue)
        //                {
        //                    //判断该用户当前是否已经开通会员，若已经开通则不做任何处理
        //                    var nowResponse = UserClient.GetMallCard();
        //                    if (nowResponse.Code == ClientApp.Code.CodeEnum.Success && nowResponse.Data == null)
        //                    {
        //                        //若该用户没有开通会员，则看该用户有没有在来源商场中开通会员，如果没有开通，则跳转到来源商场去开通会员，否则代码自动开通会员
        //                        var sourceResponse = UserClient.GetMallCard(HttpContextData.SourceMallID);
        //                        if (sourceResponse.Code != ClientApp.Code.CodeEnum.Success || sourceResponse.Data == null)
        //                        {
        //                            //跳转到来源商场去开通会员
        //                            filterContext.Result = controller.RedirectOBC();
        //                        }
        //                        else
        //                        {
        //                            /*
        //                             * 代码自动开通会员，流程为：
        //                             * 1. 查看是否在线下已经有会员
        //                             * 2. 如果线下有会员，则直接绑卡
        //                             * 3. 如果线下没有会员，则直接开卡
        //                             */
        //                            var cardCodeResponse = UserClient.GetUserCardCode(sourceResponse.Data.Mobile);
        //                            //开卡/绑卡（cardCodeResponse.Data有值是绑卡，否则是开卡）
        //                            UserClient.PostMallCard(sourceResponse.Data.Mobile, cardCodeResponse.Data);
        //                        }
        //                    }
        //                }
        //            }
        //        }
        //        catch (Exception ex) { }
        //    }

        //    base.OnActionExecuting(filterContext);
        //}
    }
}