using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;
using ShoppingMall.Mobile.WebSite.Core.Exceptions;

namespace ShoppingMall.Mobile.WebSite.Filters
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true, AllowMultiple = false)]
    public class ExceptionProcessAttribute : HandleErrorAttribute
    {
        /// <summary>
        /// 构造函数
        /// </summary>
        public ExceptionProcessAttribute()
            : base()
        {
        }

        /// <summary>
        /// OnException
        /// </summary>
        /// <param name="actionExecutedContext"></param>
        public override void OnException(ExceptionContext filterContext)
        {
            if (filterContext.Exception is MustLoginException)
            {
 
            }

            base.OnException(filterContext);
        }

    }
}
