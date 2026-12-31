using Mc.Custom.ClientApp.API.HostCore.Util;
using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.Util;
using Mc.Mall.Code;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostCore.Controllers
{
    public class BaseApiController : ApiController
    {
        protected async Task<Mc.ClientUser.Service.ContractModel.ResponseModel> DoService(Func<Task> func)
        {
            new Task(async ()=> {
                await func.Invoke();
            }).Start();
            return new Mc.ClientUser.Service.ContractModel.ResponseModel() { Code = 1 };
        }

        protected static Dictionary<string, object> cache = new Dictionary<string, object>();

        /// <summary>
        /// 获取缓存
        /// </summary>
        /// <param name="key">缓存key</param>
        /// <param name="action">如果没有缓存时能否获取到数据的函数</param>
        /// <param name="timeSpace">缓存保留时长</param>
        /// <returns></returns>
        protected async Task<object> getCache(string key, Func<Task<object>> action=null, int timeSpace = 10 * 60 * 1000)
        {
            if (cache.ContainsKey(key))
            {
                return cache[key];
            }
            else
            {
                Task<object> To = action?.Invoke();
                if (To != null)
                {
                    object o = await To;
                    if (o != null)
                    {
                        cache.Add(key, o);
                        Task.Run(() =>
                        {
                            Thread.Sleep(timeSpace);
                            cache.Remove(key);
                        });
                        return o;
                    }
                }
                return null;
            }
        }

        public BaseBusiness ControllBasebusiness { get; protected set; }
        /// <summary>
        /// 用户Token
        /// </summary>
        public string UserToken { get; set; }

        /// <summary>
        /// 项目类型
        /// </summary>
        /// 
        //[DataMember(Name = "PT")]
        public long ProjectType { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID
        {
            get
            {
                return HttpContextData.GetUID(Request);
            }
        }

        /// <summary>
        /// 需要用户登录
        /// </summary>
        /// <returns></returns>
        public static ResponseModel UserTokenError()
        {
            ResponseModel result = new ResponseModel();
            result.Code = CodeEnum.UserTokenError.GetValue();
            result.Message = CodeEnum.UserTokenError.GetDesc();

            return result;
        }

        #region 未知异常
        /// <summary>
        /// 未知异常
        /// </summary>
        /// <returns></returns>
        public static ResponseModel Error(Exception ex = null,string msg = "未知异常")
        {
            ResponseModel result = new ResponseModel();
            result.Code = CodeEnum.Error.GetValue();
            result.Message = ex != null ? ex.Message : msg;
            return result;
        }
        #endregion

        private string validate<TRequest>(ref TRequest req) where TRequest : BaseRequest
        {
            SetDefaultVal(req);
            if (req == null)
            {
                return "请求参数不能为空";
            }
            string msg = req.verify();
            if (!string.IsNullOrEmpty(msg))
            {
                return msg;
            }
            return null;
        }
        private void SetDefaultVal<TRequest>(TRequest req) where TRequest : BaseRequest
        {
            var temp = req as IUserinfoRequest;
            if (temp != null && UID > 0)
            {
                temp.UID = UID;
                if (ControllBasebusiness != null)
                {
                    ControllBasebusiness.UID = temp.UID;
                }
            }
            var temp2 = req as IMallIdRequest;
            if (temp2 != null)
            {
                if (ControllBasebusiness != null)
                {
                    ControllBasebusiness.Mallid = temp2.Mallid;
                }
            }

        }

        protected async Task<ResponseModel<TResult>> GetResult<TRequest, TResult>(Func<TRequest, Task<ResponseModel<TResult>>> func, TRequest req) where TRequest : BaseRequest
        {
            string message = validate(ref req);
            if (string.IsNullOrEmpty(message))
            {
                try
                {
                    return await func(req);
                }
                catch (UserAuthException_Ext ex)
                {
                    return new ResponseModel<TResult>()
                    {
                        Code = ex.Code,
                        Message = ex.Message
                    };
                }
                catch (MenberAuthException_Ext ex)
                {
                    return new ResponseModel<TResult>()
                    {
                        Code = ex.Code,
                        Message = ex.Message
                    };
                }
                catch (Exception ex)
                {
                    message = ex.Message;
                }
            }
            return new ResponseModel<TResult>()
            {
                Code = 0,
                Message = message
            };
        }


        protected async Task<ResponseModel<TResult>> GetResult2<TRequest, TResult>(Func<TRequest, Task<TResult>> func, TRequest req) where TRequest : BaseRequest
        {
            string message = validate(ref req);
            if (string.IsNullOrEmpty(message))
            {
                try
                {
                    return new ResponseModel<TResult>() { Data = await func(req) };
                }
                catch(UserAuthException_Ext ex)
                {
                    return new ResponseModel<TResult>()
                    {
                        Code = ex.Code,
                        Message = ex.Message
                    };
                }
                catch (MenberAuthException_Ext ex)
                {
                    return new ResponseModel<TResult>()
                    {
                        Code = ex.Code,
                        Message = ex.Message
                    };
                }
                catch (BaseCustomException ex)
                {
                    return new ResponseModel<TResult>()
                    {
                        Code = ex.Code,
                        Message = ex.Message
                    };
                }
                catch (Exception ex) when(true)
                {
                    message = ex.Message;
                }
            }
            return new ResponseModel<TResult>()
            {
                Code = 0,
                Message = message
            };
        }

        protected async Task<TResult> GetResult<TRequest, TResult>(Func<TRequest, Task<TResult>> func, TRequest req) where TRequest : BaseRequest where TResult : ResponseModel, new()
        {
            string message = validate(ref req);
            if (string.IsNullOrEmpty(message))
            {
                try
                {
                    return await func(req);
                }
                catch (BaseCustomException ex)
                {
                    return new TResult()
                    {
                        Code = ex.Code,
                        Message = ex.Message
                    };
                }
                catch (Exception ex)
                {
                    message = ex.Message;
                }
            }
            return new TResult()
            {
                Code = 0,
                Message = message
            };
        }
    }

    public class BaseController<T> : BaseApiController where T : BaseBusiness, new()
    {

        protected T baseBusiness { get; private set; }
        public BaseController()
        {
            ControllBasebusiness = new T();
            baseBusiness = ControllBasebusiness as T;
        }


    }
}
