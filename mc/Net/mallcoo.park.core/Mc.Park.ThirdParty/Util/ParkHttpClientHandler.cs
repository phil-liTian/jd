using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Mc.Park.ThirdParty.Util
{
    public class ParkHttpClientHandler : HttpClientHandler
    {
        private HttpItem _item;

        public ParkHttpClientHandler() { }

        public ParkHttpClientHandler(HttpItem item)
        {
            _item = item;
        }

        /// <summary>
        /// 重写 SendAsync
        /// </summary>
        /// <param name="request"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            //设置Header参数
            if (_item.Header != null && _item.Header.Count > 0)
            {
                foreach (string key in _item.Header.AllKeys)
                {
                    request.Headers.Add(key, _item.Header[key]);
                }
            }

            return base.SendAsync(request, cancellationToken);
        } 

    }
}
