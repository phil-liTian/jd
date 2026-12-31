using Mc.Coupon.Weixin.API.Repository.WxCoupon;
using Mc.Coupon.Weixin.ContractModel.V1;
using Mc.Coupon.Weixin.ContractModel.V1.Stocks;
using Mc.Coupon.Weixin.Enum.WxCoupon;
using Mc.Coupon.Weixin.Util;
using Mc.Coupon.Weixin.WebApi.ContractModel.V1.Stocks;
using MongoDB.Repository;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace Mc.Coupon.Weixin.Service.V1
{
    /// <summary>
    /// 微信券规则服务
    /// </summary>
    public class StockService
    {
        /// <summary>
        /// 接口日志仓储
        /// </summary>
        private WxApiLogRepoAsync logRepo => RepositoryContainer.Resolve<WxApiLogRepoAsync>();

        /// <summary>
        /// 获取商场下所有券批次
        /// </summary>
        /// <param name="mallId">商场</param>
        /// <param name="certConfig">证书配置</param>
        /// <returns></returns>
        public async Task<StockListResponse> GetAllStockList(WxCertConfig certConfig, AsyncStocksParam param)
        {
            var rtn = new StockListResponse();
            rtn.data = new List<StockEntity>();
            using (var httpClient = new HttpClient(new WeixinHttpHandler(certConfig.X509, certConfig.MchId)))
            {
                int offset = 0;
                int limit = 10;
                var url = WxApiUrls.GetStockListApi;
                url += string.Format("?offset={0}&limit={1}&stock_creator_mchid={2}", offset, limit, certConfig.MchId);
                //有时间参数带上时间参数
                if (param.CreateStartTime.HasValue && param.CreateEndTime.HasValue)
                {
                    url += string.Format("&create_start_time={0}&create_end_time={1}", param.CreateStartTime.Value.ToWXDateParmString(), param.CreateEndTime.Value.ToWXDateParmString());
                }
                #region 记录请求日志
                var log = await logRepo.RequestLog(url, "Get", JsonConvert.SerializeObject(param), "查询券批次列表", Enum.WxCoupon.WxApiType.GetStockListApi);
                #endregion
                var result = new StockListResponse();
                try
                {
                    var response = await httpClient.GetAsync(url);
                    result = await response.Content.ReadAsAsync<StockListResponse>();
                    #region 记录响应日志
                    await logRepo.ResponseLog(log, response);
                    #endregion
                }
                catch (Exception ex)
                {
                    #region 记录错误日志
                    await logRepo.ErrorLog(log, ex);
                    #endregion
                }

                if (result.total_count == 0 || result.data == null || result.data.Count == 0)
                {
                    return rtn;
                }
                rtn.total_count = result.total_count;
                rtn.data.AddRange(result.data);

                var totalCount = result.total_count;
                var page = totalCount / limit;
                if (totalCount % limit > 0)
                {
                    page++;
                }
                for (int i = 1; i < page; i++)
                {
                    url = WxApiUrls.GetStockListApi + string.Format("?offset={0}&limit={1}&stock_creator_mchid={2}", i, limit, certConfig.MchId);
                    //有时间参数带上时间参数
                    if (param.CreateStartTime.HasValue && param.CreateEndTime.HasValue)
                    {
                        url += string.Format("&create_start_time={0}&create_end_time={1}", param.CreateStartTime.Value.ToWXDateParmString(), param.CreateEndTime.Value.ToWXDateParmString());
                    }
                    #region 记录请求日志
                    log = await logRepo.RequestLog(url, "Get", string.Empty, "查询券批次列表", Enum.WxCoupon.WxApiType.GetStockListApi);
                    #endregion
                    try
                    {
                        var response = await httpClient.GetAsync(url);
                        result = await response.Content.ReadAsAsync<StockListResponse>();
                        #region 记录响应日志
                        await logRepo.ResponseLog(log, response);
                        #endregion
                    }
                    catch (Exception ex)
                    {
                        #region 记录错误日志
                        await logRepo.ErrorLog(log, ex);
                        #endregion
                    }


                    rtn.data.AddRange(result.data);
                }
            }
            return rtn;
        }

        /// <summary>
        /// 查询单张微信券批次明细
        /// </summary>
        /// <param name="certConfig"></param>
        /// <param name="stock_id"></param>
        /// <returns></returns>
        public async Task<StockEntity> GetStockDetailAsync(WxCertConfig certConfig, string stock_id)
        {
            var url = WxApiUrls.GetStockDetailApi.Replace("{stock_id}", stock_id);
            url += "?stock_creator_mchid=" + certConfig.ServerMchId;
            using (var httpClient = new HttpClient(new WeixinHttpHandler(certConfig.X509, certConfig.MchId)))
            {
                #region 记录请求日志
                var log = await logRepo.RequestLog(url, "Get", string.Empty, "查询券批次明细", Enum.WxCoupon.WxApiType.GetStockDetailApi, stockId: stock_id);
                #endregion
                try
                {
                    var response = await httpClient.GetAsync(url);
                    var result = await response.Content.ReadAsAsync<StockEntity>();
                    #region 记录响应日志
                    await logRepo.ResponseLog(log, response);
                    #endregion
                    return result;
                }
                catch (Exception ex)
                {
                    #region 记录错误日志
                    await logRepo.ErrorLog(log, ex);
                    #endregion
                    return null;
                }

            }
        }

        /// <summary>
        /// 获取批次商户
        /// </summary>
        /// <param name="data"></param>
        /// <param name="stock_id"></param>
        /// <returns></returns>
        public async Task<List<string>> GetShopDetailAsync(WxCertConfig data, string stock_id)
        {
            var stockMerchants = new List<string>();
            //api返回解析实体
            StockMerchants apiResult;
            //api分页从0页开始，传给微信的时候再减一，一页获取50条数据,记录下返回的总条数，算出总页数
            int pageIndex = 1, pageSize = 50, totalCount = 0, totalPage = 1;
            try
            {
                while (pageIndex <= totalPage)
                {
                    Thread.Sleep(500);
                    var url = WxApiUrls.GetShopDetailApi.Replace("{stock_id}", stock_id);
                    url += string.Format("?offset={0}&limit={1}&stock_creator_mchid={2}", pageIndex - 1, pageSize, data.ServerMchId);
                    using (var httpClient = new HttpClient(new WeixinHttpHandler(data.X509, data.MchId)))
                    {
                        #region 记录请求日志
                        var log = await logRepo.RequestLog(url, "Get", string.Empty, "查询券批次核销商户", Enum.WxCoupon.WxApiType.GetShopDetailApi, stockId: stock_id);
                        #endregion
                        var response = await httpClient.GetAsync(url);
                        #region 记录响应日志
                        await logRepo.ResponseLog(log, response);
                        if (response.StatusCode == System.Net.HttpStatusCode.OK)
                        {
                            apiResult = await response.Content.ReadAsAsync<StockMerchants>();
                        }
                        else
                        {
                            throw new Exception("微信接口查询券批次核销商户异常返回：" + response.Content.ReadAsStringAsync());
                        }
                        #endregion
                    }

                    if (apiResult != null)
                    {
                        //将取到的商户添加到返回结果里
                        stockMerchants.AddRange(apiResult.data);

                        //第一页计算一次总数及页码
                        if (pageIndex == 1)
                        {
                            //数据总数
                            totalCount = apiResult.total_count;
                            //先取商等于页码
                            totalPage = totalCount / pageSize;
                            //余数大于0页码要加1
                            if (totalCount % pageSize > 0)
                            {
                                totalPage += 1;
                            }
                        }
                    }

                    pageIndex++;
                }
            }
            catch
            {

            }
            return stockMerchants;
        }
        /// <summary>
        /// 获取券核销明细下载地址
        /// </summary>
        /// <param name="certConfig"></param>
        /// <param name="stock_id"></param>
        /// <returns></returns>
        public async Task<StockFlowResponse> GetStockFlowUrl(WxCertConfig certConfig, string stock_id, DownloadTaskType taskType)
        {
            var baseUrl = WxApiUrls.GetUseFlow;
            if (taskType == DownloadTaskType.StockRefundFlow)
                baseUrl = WxApiUrls.GetRefundFlow;

            var url = baseUrl.Replace("{stock_id}", stock_id);
            using (var httpClient = new HttpClient(new WeixinHttpHandler(certConfig.X509, certConfig.MchId)))
            {
                #region 记录请求日志
                var log = await logRepo.RequestLog(url, "Get", string.Empty, "获取券明细下载地址", Enum.WxCoupon.WxApiType.GetStockFlowApi, stockId: stock_id);
                #endregion
                try
                {
                    var response = await httpClient.GetAsync(url);
                    var result = await response.Content.ReadAsAsync<StockFlowResponse>();
                    #region 记录响应日志
                    await logRepo.ResponseLog(log, response);
                    #endregion
                    return result;
                }
                catch (Exception ex)
                {
                    #region 记录错误日志
                    await logRepo.ErrorLog(log, ex);
                    #endregion
                    return null;
                }
            }
        }
        /// <summary>
        /// 获取券核销/退款明细
        /// </summary>
        /// <param name="data"></param>
        /// <param name="url"></param>
        /// <returns></returns>
        public async Task<string> GetStockFlow(WxCertConfig certConfig, string stock_id, string url)
        {
            using (var httpClient = new HttpClient(new WeixinHttpHandler(certConfig.X509, certConfig.MchId)))
            {
                #region 记录请求日志
                var log = await logRepo.RequestLog(url, "Get", string.Empty, "券明细下载", Enum.WxCoupon.WxApiType.GetStockFlowApi, stockId: stock_id);
                #endregion
                try
                {
                    var response = await httpClient.GetAsync(url);
                    var result = await response.Content.ReadAsStringAsync();
                    #region 记录响应日志
                    await logRepo.ResponseLog(log, response);
                    #endregion
                    return result;
                }
                catch (Exception ex)
                {
                    #region 记录错误日志
                    await logRepo.ErrorLog(log, ex);
                    #endregion
                    return string.Empty;
                }

            }
        }
    }
}