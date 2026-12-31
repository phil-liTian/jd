using Mc.MallCardHelper;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.SyncToTrd
{
    public class SyncToTrdBaseService : ISyncToTrdService
    {
        /// <summary>
        /// 调用第三方接口，默认重试3次
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="mallId"></param>
        /// <param name="method"></param>
        /// <param name="args"></param>
        /// <param name="retryNum">重试次数</param>
        /// <param name="checkRetryFunc">额外判断是否需要重试</param>
        /// <returns></returns>
        public async Task<(MallCardHelper.Entity.HttpReturn, T)> TrdAPIAsync<T>(long mallId, string method, List<string> args, int retryNum = 3, Func<MVip.Contract.Model.ApiResult<MallCardHelper.Entity.HttpReturn>, T, bool> checkRetryFunc = null)
        {
            MVip.Contract.Model.ApiResult<MallCardHelper.Entity.HttpReturn> res;
            int tryCount = 0;
            bool isRetry = true;
            T response = default(T);
            do
            {
                try
                {
                    res = await MallCardOutSideHelper.AnyAsync(new MVip.Contract.Param.AnyParam()
                    {
                        MallID = mallId,
                        Method = method,
                        Args = args,
                    });
                    if (!string.IsNullOrWhiteSpace(res?.Data?.Response))
                    {
                        response = JsonConvert.DeserializeObject<T>(res.Data.Response);
                    }
                }
                catch (Exception ex)
                {
                    res = new MVip.Contract.Model.ApiResult<MallCardHelper.Entity.HttpReturn> { Code = 0, Message = ex.Message };
                }
                if (res.Code == 1 && res.Data.IsSuccess)
                {
                    return (res.Data, response);
                }
                else if (res.Data?.StatusCode == 404)
                {
                    return (res.Data, response);
                }
                if (checkRetryFunc != null)
                {
                    isRetry = checkRetryFunc(res, response);
                }
                tryCount++;
                if (isRetry && tryCount <= retryNum)
                {
                    await Task.Delay(3000);
                }
            }
            while (isRetry && tryCount <= retryNum);
            return (res?.Data ?? new MallCardHelper.Entity.HttpReturn()
            {
                IsSuccess = false,
                ExceptionMessage = res?.Message ?? "MallCardOutSideHelper.AnyAsync失败",
            }, response);
        }


        /// <summary>
        /// 调用第三方接口，默认重试3次，参数每次都重新构造
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="mallId"></param>
        /// <param name="method"></param>
        /// <param name="argsFunc"></param>
        /// <param name="retryNum">重试次数</param>
        /// <param name="checkRetryFunc">额外判断是否需要重试</param>
        /// <returns></returns>
        public async Task<(MallCardHelper.Entity.HttpReturn, T)> TrdAPIAsync<T>(long mallId, string method, Func<List<string>> argsFunc, int retryNum = 3, Func<MVip.Contract.Model.ApiResult<MallCardHelper.Entity.HttpReturn>, T, bool> checkRetryFunc = null)
        {
            MVip.Contract.Model.ApiResult<MallCardHelper.Entity.HttpReturn> res;
            int tryCount = 0;
            bool isRetry = true;
            T response = default(T);
            do
            {
                try
                {
                    res = await MallCardOutSideHelper.AnyAsync(new MVip.Contract.Param.AnyParam()
                    {
                        MallID = mallId,
                        Method = method,
                        Args = argsFunc(),
                    });
                    if (!string.IsNullOrWhiteSpace(res?.Data?.Response))
                    {
                        response = JsonConvert.DeserializeObject<T>(res.Data.Response);
                    }
                }
                catch (Exception ex)
                {
                    res = new MVip.Contract.Model.ApiResult<MallCardHelper.Entity.HttpReturn> { Code = 0, Message = ex.Message };
                }
                if (res.Code == 1 && res.Data.IsSuccess)
                {
                    return (res.Data, response);
                }
                else if (res.Data?.StatusCode == 404)
                {
                    return (res.Data, response);
                }
                if (checkRetryFunc != null)
                {
                    isRetry = checkRetryFunc(res, response);
                }
                tryCount++;
                await Task.Delay(3000);
            }
            while (isRetry && tryCount <= retryNum);
            return (res?.Data ?? new MallCardHelper.Entity.HttpReturn()
            {
                IsSuccess = false,
                ExceptionMessage = res?.Message ?? "MallCardOutSideHelper.AnyAsync失败",
            }, response);
        }

        ///// <summary>
        ///// 调用第三方接口
        ///// </summary>
        ///// <typeparam name="T"></typeparam>
        ///// <param name="mallId"></param>
        ///// <param name="method"></param>
        ///// <param name="args"></param>
        ///// <returns></returns>
        //private async Task<(MallCardHelper.Entity.HttpReturn, T)> TrdAPICoreAsync<T>(long mallId, string method, List<string> args, Func<MVip.Contract.Model.ApiResult<MallCardHelper.Entity.HttpReturn>, T, bool> checkRetryFunc = null)
        //{
        //    MVip.Contract.Model.ApiResult<MallCardHelper.Entity.HttpReturn> res;
        //    T response = default(T);
        //    try
        //    {
        //        res = await MallCardOutSideHelper.AnyAsync(new MVip.Contract.Param.AnyParam()
        //        {
        //            MallID = mallId,
        //            Method = method,
        //            Args = args,
        //        });
        //        if (!string.IsNullOrWhiteSpace(res?.Data?.Response))
        //        {
        //            response = JsonConvert.DeserializeObject<T>(res.Data.Response);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        res = new MVip.Contract.Model.ApiResult<MallCardHelper.Entity.HttpReturn> { Code = 0, Message = ex.Message };
        //    }
        //    if (res.Code == 1 && res.Data.IsSuccess)
        //    {
        //        return (res.Data, response);
        //    }
        //    else if (res.Data?.StatusCode == 404)
        //    {
        //        return (res.Data, response);
        //    }

        //    return (res?.Data ?? new MallCardHelper.Entity.HttpReturn()
        //    {
        //        IsSuccess = false,
        //        ExceptionMessage = res?.Message ?? "MallCardOutSideHelper.AnyAsync失败",
        //    }, response);
        //}
    }

    public abstract class SyncToTrdBaseService<T> : SyncToTrdBaseService, ISyncToTrdService<T>
    {
        public async Task<T> GetTrdApp(long mallId, string mallExconfigKey)
        {
            var res = await MallExtentionConfigService.GetMallExtentionConfigValue<T>(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
            {
                MallID = mallId,
                ConfigKey = mallExconfigKey,
            });
            if (res.Item1)
            {
                return res.Item2;
            }
            return default(T);
        }
    }
}
