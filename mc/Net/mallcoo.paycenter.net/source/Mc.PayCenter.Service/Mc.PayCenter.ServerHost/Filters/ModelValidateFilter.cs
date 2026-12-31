using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Raven.Rpc.IContractModel;
using System.Net;
using System.Text;

namespace Mc.PayCenter.ServerHost.Filters
{
    /// <summary>
    /// 模型验证过滤器
    /// </summary>
    [AttributeUsage(AttributeTargets.Method | AttributeTargets.Class)]
    public class ModelValidateAttribute : ActionFilterAttribute
    {
        /// <summary>
        /// 验证失败错误码
        /// </summary>
        const int ValidateFailedCode = 400;
        /// <summary>
        /// Action执行前进行模型验证
        /// </summary>
        /// <param name="actionContext"></param>
        public override void OnActionExecuting(ActionExecutingContext  actionContext)
        {
            if (!actionContext.ModelState.IsValid)
            {
                StringBuilder errMsg = new StringBuilder();

                foreach (var item in actionContext.ModelState.Values.Where(v => v.Errors.Count > 0))
                {
                    errMsg.AppendLine(string.Join(";", item.Errors.Select(e => e.ErrorMessage)));
                }
                object obj = null;
                try
                {
                    obj = GetReturnObj(actionContext.ActionDescriptor.GetType(), ValidateFailedCode, errMsg.ToString());
                }
                catch (System.Exception)
                {
                    obj = new ResponseExtend(ValidateFailedCode, errMsg.ToString());
                }
                actionContext.Result =  new BadRequestObjectResult(obj);
            }
        }


        object GetReturnObj(Type type, int errCode, string errMsg)
        {
            var obj = Activator.CreateInstance(type) as ResponseModel<int>;
            if (obj == null)
                obj = new ResponseExtend(ValidateFailedCode, errMsg);
            obj.Code = errCode;
            obj.Message = errMsg;
            return obj;
        }

    }
}
