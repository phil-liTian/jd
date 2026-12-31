
using Mc.Mobile.API.Util.Controllers;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Park.ThirdService.WebApi.Controllers
{
    public class TestController : BasicApiController
    {
        [HttpGet]
        /// <summary>
        /// Test
        /// </summary>
        /// <returns></returns>
        public string Invoke()
        {
            return "OK";
        }

        [HttpGet]
        /// <summary>
        /// Test
        /// </summary>
        /// <returns></returns>
        public string Invoke1()
        {
            System.Threading.Thread.Sleep(2500);
            return "OK";
        }


        /// <summary>
        /// 清除login cache
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<string> TestRemoveLogin(string key)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(key))
                {
                    var cacheObj = Cache.ParkLoginTokenCache.Instance.Get(key);
                    if (cacheObj != null)
                    {
                        await Cache.ParkLoginTokenCache.Instance.RemoveAsync(key);
                        return $"{key}_Sucess";
                    }

                    return $"{key}_value is empty";
                }
                else
                {
                    return "key is empty";
                }
               
            }
            catch (Exception ex)
            {
                return $"{ex.Message}_{ ex.InnerException.Message}";
            }
        }
    }
}
