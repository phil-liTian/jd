using Mc.Incentive.Entity.Relation;
using Mc.Incentive.Service.Code;
using Mc.Incentive.Service.ContractModel.DTO.V1;
using Mc.Incentive.Service.ContractModel.DTO.V1.Consume;
using Mc.Incentive.Service.Repository.Record;
using Mc.Incentive.Service.Repository.Relation;
using Mc.Incentive.Service.Repository.SP_Mall;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.Service.Consume
{
    /// <summary>
    /// 消费单与满赠关系处理service
    /// </summary>
    public class ConsumeRelationService
    {
        #region GetInstance
        private static readonly Lazy<ConsumeRelationService> _lazy = new Lazy<ConsumeRelationService>(() => { return new ConsumeRelationService(); });
        public static ConsumeRelationService GetInstance
        {
            get
            {
                return _lazy.Value;
            }
        }
        private ConsumeRelationService() { }
        #endregion

        #region Repository Init

        /// <summary>
        /// 线下消费单对应表 异步仓储
        /// </summary>
        private static ConsumeRelationRepositoryAsync crRepAsync = RepositoryContainer.Resolve<ConsumeRelationRepositoryAsync>();

        /// <summary>
        /// 满赠订单表 异步仓储
        /// </summary>
        private static IncentiveOrderRepositoryAsync ioRepAsync = RepositoryContainer.Resolve<IncentiveOrderRepositoryAsync>();

        /// <summary>
        /// 标准版商户表 异步仓储
        /// </summary>
        private static ShopRepositoryAsync shopRepAsync = RepositoryContainer.Resolve<ShopRepositoryAsync>();

        #endregion

        #region 上传消费单及对应关系保存（表示已参与满赠）
        /// <summary>
        /// 上传消费单及对应关系保存（表示已参与满赠）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> SaveForRelation(SaveForRelationParam request)
        {
            ResponseModel response = new ResponseModel();

            #region 基础参数校验
            if (request == null || request.TradeAmount <= 0 || request.MallID <= 0)
            {
                response.Code = Code.ServiceCode.ParamsError;
                response.Message = response.Code.Desc();
                return response;
            }
            #endregion

            #region 获取对应的ShopID和ShopCode
            var shopTup = await GetShopIDAndCode(request.MallID, request.ShopID, request.ShopCode);
            request.ShopID = shopTup.Item1;
            request.ShopCode = shopTup.Item2;
            #endregion

            #region 调用用户中心接口保存消费单
            /**
             * 先弱参查询，再保存
             * 1. 如果查询到了，则直接用返回的TradeID保存消费单与满赠对应关系
             * 2. 如果没查询到，则新增（带TradeNo的）
             */
            ResponseModel<string> consumeResponse = await GetTradeIDByNoTradeNo(request);
            if (consumeResponse.Code != ServiceCode.Success || string.IsNullOrWhiteSpace(consumeResponse.Data))
            {
                consumeResponse = await GetTradeIDByTradeNo(request);
            }
            if (consumeResponse.Code != ServiceCode.Success || string.IsNullOrWhiteSpace(consumeResponse.Data))
            {
                response.Code = (ServiceCode)consumeResponse.Code;
                response.Message = consumeResponse.Message;
                return response;
            }
            #endregion

            #region 保存消费单与满赠对应关系
            ConsumeRelation crModel = new ConsumeRelation()
            {
                MallID = request.MallID,
                TradeID = consumeResponse.Data
            };
            await crRepAsync.Add(crModel);
            #endregion

            return response;
        }

        #region 调用用户中心接口保存消费单
        /// <summary>
        /// 调用用户中心接口保存消费单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private async Task<ResponseModel<string>> GetTradeIDByTradeNo(SaveForRelationParam request)
        {
            var response = new ResponseModel<string>();
            var consumeRequest = new Mc.Consume.Service.ContractModel.ConsumeRequest()
            {
                Amount = request.TradeAmount,
                BonusChannel = ClientUser.Enum.ConsBonusOrigin.CRM,
                Channel = 6, //满赠上传消费单
                DeviceID = request.PosID,
                MallID = request.MallID,
                ShopID = request.ShopID,
                ShopCode = request.ShopCode,
                TradeNO = request.TradeNo, 
                TradeSerialNo = request.TradeSerialNo,
                TradeTime = request.TradeTime,
            };
            var consumeResponse = await Mc.Consume.Service.Client.APIClient.GetInstance.ConsumeAsync(consumeRequest);
            if (consumeResponse.Code != (int)ServiceCode.Success || consumeResponse.Data == null)
            {
                response.Code = (ServiceCode)consumeResponse.Code;
                response.Message = consumeResponse.Message;
                return response;
            }
            response.Data = consumeResponse.Data.TradeID;
            return response;
        }
        #endregion

        #region 调用用户中心接口查询消费单
        /// <summary>
        /// 调用用户中心接口查询消费单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private async Task<ResponseModel<string>> GetTradeIDByNoTradeNo(SaveForRelationParam request)
        {
            var response = new ResponseModel<string>();
            var consumeRequest = new Mc.Consume.Service.ContractModel.GetConsumeRequest()
            {
                SerialNumberWeak = new Mc.Consume.Service.ContractModel.SerialNumberWeak()
                {
                    Amount = request.TradeAmount,
                    DeviceID = request.PosID,
                    MallID = request.MallID,
                    ShopCode = request.ShopCode,
                    ShopID = request.ShopID,
                    TradeSerialNo = request.TradeSerialNo,
                    TradeTime = request.TradeTime
                }
            };
            var consumeResponse = await Mc.Consume.Service.Client.APIClient.GetInstance.GetConsumeAsync(consumeRequest);
            if (consumeResponse.Code != (int)ServiceCode.Success || consumeResponse.Data == null)
            {
                response.Code = (ServiceCode)consumeResponse.Code;
                response.Message = consumeResponse.Message;
                return response;
            }
            response.Data = consumeResponse.Data.TradeID;
            return response;
        }
        #endregion

        #endregion

        #region 查询消费单是否在线上、线下已参与满赠
        /// <summary>
        /// 查询消费单是否在线上、线下已参与满赠
        /// </summary>
        /// <param name="request"></param>
        /// <returns>true:已参与过线上或线下满赠，false：没有参与过满赠</returns>
        public async Task<ResponseModel<bool>> GetForRelation(GetForRelationParam request)
        {
            ResponseModel<bool> response = new ResponseModel<bool>() { Data = false };

            #region 基础参数校验
            if (request == null || request.TradeAmount <= 0 || request.MallID <= 0)
            {
                response.Code = Code.ServiceCode.ParamsError;
                response.Message = response.Code.Desc();
                return response;
            }
            #endregion

            #region 获取对应的ShopID和ShopCode
            var shopTup = await GetShopIDAndCode(request.MallID, request.ShopID, request.ShopCode);
            request.ShopID = shopTup.Item1;
            request.ShopCode = shopTup.Item2;
            #endregion

            #region 调用用户中心确定对应猫酷中的哪张消费单
            var checkRequest = new Mc.Consume.Service.ContractModel.GetConsumeRequest()
            {
                SerialNumberWeak = new Mc.Consume.Service.ContractModel.SerialNumberWeak()
                {
                    Amount = request.TradeAmount,
                    DeviceID = request.PosID,
                    MallID = request.MallID,
                    ShopID = request.ShopID,
                    ShopCode = request.ShopCode,
                    TradeTime = request.TradeTime,
                    TradeSerialNo = request.TradeSerialNo
                }
            };
            var checkResponse = await Mc.Consume.Service.Client.APIClient.GetInstance.GetConsumeAsync(checkRequest);

            #region 暂无数据表示该单子没有在线下参与过满赠（猫酷中不存在此消费单）
            if (checkResponse.Code == (int)ServiceCode.DataIsNull)
            {
                //所以肯定没有参与过线下和线上的满赠
                return response;
            }
            #endregion

            if (checkResponse.Code != (int)ServiceCode.Success)
            {
                response.Code = (ServiceCode)checkResponse.Code;
                response.Message = checkResponse.Message;
                return response;
            }
            #endregion

            #region 查询是否在线下已参与过满赠
            if (checkResponse.Data != null)
            {
                var crEntity = await crRepAsync.GetByTradeID(request.MallID,checkResponse.Data.TradeID);
                if (crEntity != null && crEntity.IsJoin)
                {
                    response.Data = true;
                    return response;
                }
            }
            else
            {
                response.Data = true;
                return response;
            }
            #endregion

            #region 查询是否在线上已参与过满赠
            response.Data = await ioRepAsync.IsJoinForTradeID(request.MallID, checkResponse.Data.TradeID);
            #endregion

            return response;
        }
        #endregion

        #region 根据ShopID或ShopCode获取其对应没有的ShopID或ShopCode
        /// <summary>
        /// 根据ShopID或ShopCode获取其对应没有的ShopID或ShopCode
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <param name="shopCode"></param>
        /// <returns></returns>
        private async Task<Tuple<long, string>> GetShopIDAndCode(long mallID, long shopID, string shopCode)
        {
            Tuple<long, string> tupResult = null;
            if (shopID > 0 && !string.IsNullOrWhiteSpace(shopCode))
            {
                tupResult = new Tuple<long, string>(shopID, shopCode);
                return tupResult;
            }
            if (shopID > 0)
            {
                shopCode = await shopRepAsync.GetShopCodeByID(mallID, shopID);
            }
            else if (!string.IsNullOrWhiteSpace(shopCode))
            {
                shopID = await shopRepAsync.GetIDByShopCode(mallID, shopCode);
            }
            tupResult = new Tuple<long, string>(shopID, shopCode);
            return tupResult;
        }

        #endregion
    }
}
