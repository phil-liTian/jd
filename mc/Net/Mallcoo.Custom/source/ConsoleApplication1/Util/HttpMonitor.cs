using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace CustomConsole.Util
{
    public class HttpMonitor
    {

        private static HttpWebRequest BuildRequest(string url, string method = "POST", int timeout = 3)
        {
            var webReq = (HttpWebRequest)WebRequest.Create(url);
            webReq.Method = method;
            webReq.ServicePoint.ConnectionLimit = 1024;
            //System.Net.ServicePointManager.DefaultConnectionLimit = 1023;
            webReq.ServicePoint.Expect100Continue = false;
            webReq.KeepAlive = false;
            //webReq.Proxy = null;
            webReq.Timeout = timeout * 1000;
            //webReq.ReadWriteTimeout = timeout * 1000;
            return webReq;
        }


        public static  string InvokeSync(string url, string body, string contentType = "application/json")
        {
            //GC.Collect();
            Stopwatch sw = new Stopwatch();
            sw.Start();
            var request = BuildRequest(url);
            try
            {
                if (request.Method != "GET")
                {
                    request.ContentType = contentType;
                    var bodyByte = Encoding.UTF8.GetBytes(body);
                    request.ContentLength = bodyByte.Length;
                    using (var stream = request.GetRequestStream())
                    //using (var stream = await GetRequestStreamTask(request))
                    {
                        stream.Write(bodyByte, 0, bodyByte.Length);
                    }
                }
                using (var response = request.GetResponse())
                //using (var response = (HttpWebResponse)await GetResponseAsyncTask(request, CancellationToken.None))
                using (var stream = response.GetResponseStream())
                using (var streamReader = new StreamReader(stream, Encoding.UTF8))
                {
                    sw.Stop();
                    Console.WriteLine(sw.ElapsedMilliseconds);
                    return streamReader.ReadToEnd();
                }

            }
            catch (WebException ex)
            {
                sw.Stop();
                ThreadPool.GetAvailableThreads(out int works, out int coms);
                Console.WriteLine("剩余可用线程数：" + works + ";剩余可用线程IO数：" + coms);
                return ex.Status + "-失败：" + ex.Message + "-" + request.ServicePoint.CurrentConnections+"-"+ sw.ElapsedMilliseconds;
            }
            finally
            {
                request.Abort();
            }
        }

        public static async Task<string> Invoke(string url, string body, string contentType="application/json")
        {
            //GC.Collect();
            var request = BuildRequest(url);
            try
            {
                if (request.Method != "GET")
                {
                    request.ContentType = contentType;
                    var bodyByte = Encoding.UTF8.GetBytes(body);
                    request.ContentLength = bodyByte.Length;
                    using (var stream =  request.GetRequestStream())
                    //using (var stream = await GetRequestStreamTask(request))
                    {
                        stream.Write(bodyByte, 0, bodyByte.Length);
                    }
                }
                using (var response =  request.GetResponse())
                //using (var response = (HttpWebResponse)await GetResponseAsyncTask(request, CancellationToken.None))
                using (var stream = response.GetResponseStream())
                using (var streamReader = new StreamReader(stream, Encoding.UTF8))
                {
                    return await streamReader.ReadToEndAsync();
                }
                
            }
            catch (WebException ex)
            {
                int works;
                int coms;
                ThreadPool.GetAvailableThreads(out works, out coms);
                Console.WriteLine("剩余可用线程数："+works+ ";剩余可用线程IO数：" + coms);
                return ex.Status + "-失败：" + ex.Message+ "-"+ request.ServicePoint.CurrentConnections;
            }
            finally
            {
                request.Abort();
            }
        }


        /// <summary>
        /// GetRequestStreamAsync的超时版本；
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static Task<Stream> GetRequestStreamTask(WebRequest request)
        {
            if (request == null)
            {
                throw new ArgumentNullException(nameof(request));
            }
            bool timeout = false;
            TaskCompletionSource<Stream> completionSource = new TaskCompletionSource<Stream>();
            RegisteredWaitHandle timerRegisteredWaitHandle = null;
            AsyncCallback completedCallback =
                result =>
                {
                    try
                    {
                        timerRegisteredWaitHandle?.Unregister(null);
                        completionSource.TrySetResult(request.EndGetRequestStream(result));
                    }
                    catch (WebException ex)
                    {
                        if (timeout)
                        {
                            completionSource.TrySetException(new WebException("GetRequestStream请求超时", WebExceptionStatus.Timeout));
                        }
                        else
                        {
                            completionSource.TrySetException(ex);
                        }
                    }
                    catch (Exception ex)
                    {
                        completionSource.TrySetException(ex);
                    }
                };
            IAsyncResult asyncResult = request.BeginGetRequestStream(completedCallback, null);
            if (!asyncResult.IsCompleted)
            {
                WaitOrTimerCallback timeoutCallback = (o, t) =>
                {
                    if (t)
                    {
                        timeout = true;
                        request?.Abort();
                    }
                };
                if (request.Timeout != Timeout.Infinite)
                {
                    timerRegisteredWaitHandle = ThreadPool.RegisterWaitForSingleObject(asyncResult.AsyncWaitHandle, timeoutCallback, null, request.Timeout, true);
                }
            }
            return completionSource.Task;
        }


        /// <summary>
        /// GetResponseAsync的超时版本；
        /// 参考 https://github.com/openstacknetsdk/openstack.net/blob/a79c5a0e03a3648ea020e79a2120b1cb98f60df5/src/corelib/Core/WebRequestExtensions.cs#L34-L122
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static Task<WebResponse> GetResponseAsyncTask(WebRequest request, CancellationToken cancellationToken)
        {
            if (request == null)
            {
                throw new ArgumentNullException(nameof(request));
            }
            bool timeout = false;
            TaskCompletionSource<WebResponse> completionSource = new TaskCompletionSource<WebResponse>();

            RegisteredWaitHandle timerRegisteredWaitHandle = null;
            RegisteredWaitHandle cancellationRegisteredWaitHandle = null;

            AsyncCallback completedCallback =
                result =>
                {
                    try
                    {
                        if (cancellationRegisteredWaitHandle != null)
                        {
                            cancellationRegisteredWaitHandle.Unregister(null);
                        }

                        if (timerRegisteredWaitHandle != null)
                        {
                            timerRegisteredWaitHandle.Unregister(null);
                        }

                        completionSource.TrySetResult(request.EndGetResponse(result));
                    }
                    catch (WebException ex)
                    {
                        if (timeout)
                        {
                            completionSource.TrySetException(new WebException("GetResponse请求超时", WebExceptionStatus.Timeout));
                        }
                        else
                        {
                            completionSource.TrySetException(ex);
                        }
                    }
                    catch (Exception ex)
                    {
                        completionSource.TrySetException(ex);
                    }
                };

            IAsyncResult asyncResult = request.BeginGetResponse(completedCallback, null);
            if (!asyncResult.IsCompleted)
            {
                if (request.Timeout != Timeout.Infinite)
                {
                    WaitOrTimerCallback timedOutCallback =
                        (object state, bool timedOut) =>
                        {
                            if (timedOut)
                            {
                                timeout = true;
                                request.Abort();
                            }
                        };

                    timerRegisteredWaitHandle = ThreadPool.RegisterWaitForSingleObject(asyncResult.AsyncWaitHandle, timedOutCallback, null, request.Timeout, true);
                }

                if (cancellationToken.CanBeCanceled)
                {
                    WaitOrTimerCallback cancelledCallback =
                        (object state, bool timedOut) =>
                        {
                            if (cancellationToken.IsCancellationRequested)
                            {
                                request.Abort();
                            }
                        };

                    cancellationRegisteredWaitHandle = ThreadPool.RegisterWaitForSingleObject(cancellationToken.WaitHandle, cancelledCallback, null, Timeout.Infinite, true);
                }
            }
            return completionSource.Task;
        }
    }
}
