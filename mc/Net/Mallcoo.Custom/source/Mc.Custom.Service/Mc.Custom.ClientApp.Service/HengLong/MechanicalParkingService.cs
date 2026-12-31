using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.HL;
using Mc.Custom.Entity.GHHL;
using Mc.Custom.Entity.HL;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.HengLong
{
    /// <summary>
    /// 恒隆机械车位 会话系统
    /// </summary>
    public class MechanicalParkingService
    {
        private MLong_CustomRepostory<MechanicalParkingQA> qaRepostory => RepositoryContainer.Resolve<MLong_CustomRepostory<MechanicalParkingQA>>();
        private MLong_CustomRepostory<ParkingOrder> parkingOrderRepostory => RepositoryContainer.Resolve<MLong_CustomRepostory<ParkingOrder>>();

        private MLong_CustomRepostory<MechanicalParkingQAConfig> qaConfigRepostory => RepositoryContainer.Resolve<MLong_CustomRepostory<MechanicalParkingQAConfig>>();

        private static MLong_CustomRepostory<ParkingOperator> parkingOperatorRepository => RepositoryContainer.Resolve<MLong_CustomRepostory<ParkingOperator>>();



        #region 发消息
        /// <summary>
        /// 发消息 
        /// 校验用户信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> SendMessage(ParkingSendMessageRequest request)
        {
            #region 参数校验
            if (request.Mallid < 0 || string.IsNullOrWhiteSpace(request.OrderNo) || string.IsNullOrWhiteSpace(request.UserID)
                //|| string.IsNullOrWhiteSpace(request.NickName) || string.IsNullOrWhiteSpace(request.Avatar) 
                || string.IsNullOrWhiteSpace(request.Content))
            {
                return new ResponseModel
                {
                    Code = 2,
                    Message = "参数异常"
                };
            }
            #endregion

            #region 校验用户
            if (request.ProduceType == 0)
            {
                var mallcarddata = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new ClientUser.Service.ContractModel.UserGetRequest()
                {
                    MallID = request.Mallid,
                    UID = long.Parse(request.UserID)
                });
                if (mallcarddata.Code != 1 || mallcarddata.Data == null)
                {
                    return new ResponseModel
                    {
                        Code = mallcarddata.Code,
                        Message = mallcarddata.Message
                    };
                }
                request.NickName = string.IsNullOrWhiteSpace(mallcarddata.Data.UserName) ? mallcarddata.Data.NickName : mallcarddata.Data.UserName;
                request.Avatar = mallcarddata.Data.Avatar;
            }
            else if (request.ProduceType == 1) //获取管理员头像
            {
                var config = await qaConfigRepostory.GetAsync(x => x.MallID == request.Mallid && !x.IsDel);
                if (config != null)
                {
                    request.Avatar = config.Avatar;
                    request.NickName = config.NickName;
                }
            }
            else if (request.ProduceType == 2) //获取操作员头像
            {

                var operatorData = await parkingOperatorRepository.GetAsync(o => o.MallID == request.Mallid && o.EmployeeNo == request.UserID && !o.IsDel);
                if (operatorData != null)
                {
                    request.NickName = operatorData.NickName;
                    request.Avatar = operatorData.HeadPortrait;
                }
            }
            #endregion

            #region 校验 订单是否正常
            //  && x.OrderStatus < 4  已结单，应该不能发消息了
            var entity = await parkingOrderRepostory.GetAsync(x => x.OrderNo == request.OrderNo && x.MallID == request.Mallid);
            if (entity == null)
            {
                return new ResponseModel
                {
                    Code = 0,
                    Message = "未找到订单信息"
                };
            }
            #endregion

            #region 订单有会话
            if (entity.HasDialogue == false)
            {
                await parkingOrderRepostory.UpdateOneAsync(e => e.ID == entity.ID, e => e.Set(o => o.HasDialogue, true));
            }
            #endregion

            #region 消息记录表
            await qaRepostory.InsertAsync(new MechanicalParkingQA()
            {
                OrderNo = request.OrderNo,
                UserID = request.UserID,
                NickName = request.NickName,
                Avatar = request.Avatar,
                Content = request.Content,
                MallID = request.Mallid,
                ProduceType = request.ProduceType,
                ReadList = new List<string> { request.UserID }
            });
            #endregion 

            return new ResponseModel
            {
                Code = 1,
                Message = ""
            };
        }
        #endregion

        #region 查询工单会话列表
        /// <summary>
        /// 查询工单会话列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel<List<GetQAModel>>> GetQAList(GetQAListRequest request)
        {
            var result = new ResponseModel<List<GetQAModel>>();

            try
            {
                #region 查询 所有未结单 工单 （未完结  有会话）
                Expression<Func<ParkingOrder, bool>> filter = x => x.OrderStatus < 4 && x.MallID == request.Mallid && x.HasDialogue == true;
                if (request.ProduceType == 2)
                {
                    if (!string.IsNullOrEmpty(request.UserID))
                    {
                        filter = filter.And(x => x.Operation.EmployeeNo == request.UserID);
                    }
                }
                var orderList = await parkingOrderRepostory.GetListAsync(filter, null, x => x.ID, SortType.Descending);
                if (orderList == null || orderList.Count == 0)
                {
                    result.Code = 0;
                    result.Message = "没有待回复工单";
                    return result;
                }
                #endregion

                #region 查询工单对应 会话
                List<string> orderNoList = orderList.Select(o => o.OrderNo).ToList();
                var qaList = await qaRepostory.GetListAsync(x => orderNoList.Contains(x.OrderNo), null, x => x.ID, MongoDB.Repository.SortType.Descending);
                if (qaList == null || qaList.Count == 0)
                {
                    result.Code = 0;
                    result.Message = "没有待回复会话";
                    return result;
                }
                #endregion
                var qaData = Mc.Util.ModelConverter.ConvertObject<List<MechanicalParkingQA>, List<GetQAModel>>(qaList);
                #region 验证 已读未读 标签; 
                if (!string.IsNullOrWhiteSpace(request.UserID))
                {
                    foreach (var qaModel in qaData)
                    {
                        //本条消息，已读列表是否包含当前用户
                        if (qaModel.ReadList != null && !qaModel.ReadList.Contains(request.UserID))
                        {
                            qaModel.txtRead = "未读";
                        }
                    }
                }
                #endregion

                Dictionary<string, GetQAModel> list = qaData.GroupBy(o => o.OrderNo).ToDictionary(o => o.Key, o => o.First());
                result.Data = list.Values.ToList();

                return result;
            }
            catch (Exception ex)
            {
                result.Code = 0;
                result.Message = "获取会话列表异常";
                return result;
            }

        }
        #endregion

        #region 查询工单会话详情
        /// <summary>
        /// 查询工单会话详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel<List<GetQAModel>>> GetMessageList(GetMessageListRequest request)
        {
            var result = new ResponseModel<List<GetQAModel>>();

            #region 参数校验
            if (request.Mallid < 0 || string.IsNullOrWhiteSpace(request.OrderNo))
            {
                result.Code = 2;
                result.Message = "参数异常";
                return result;
            }
            #endregion

            try
            {
                #region 查询工单对应 会话
                var qaList = await qaRepostory.GetListAsync(x => x.OrderNo == request.OrderNo && x.MallID == request.Mallid, null, x => x.ID, MongoDB.Repository.SortType.Descending);//, request.PageSize, (request.PageIndex -1)*request.PageSize
                if (qaList == null || qaList.Count == 0)
                {
                    result.Code = 0;
                    result.Message = "没有会话内容";
                    return result;
                }
                #endregion

                var qaData = Mc.Util.ModelConverter.ConvertObject<List<MechanicalParkingQA>, List<GetQAModel>>(qaList);

                #region 验证 已读未读 标签; readlist 加入当前用户
                if (!string.IsNullOrWhiteSpace(request.UserID))
                {
                    foreach (var qaModel in qaData)
                    {
                        //当前用户发的消息，已读列表大于 1 
                        if (qaModel.UserID.Equals(request.UserID))
                        {
                            if (qaModel.ReadList.Count > 1)
                            {
                                qaModel.txtRead = "已读";
                            }
                            else
                            {
                                qaModel.txtRead = "未读";
                            }
                        }
                    }

                    Expression<Func<MechanicalParkingQA, bool>> filter = x => x.OrderNo == request.OrderNo && x.MallID == request.Mallid && !x.ReadList.Contains(request.UserID);
                    var updater = Builders<MechanicalParkingQA>.Update.Push(o => o.ReadList, request.UserID);
                    await qaRepostory.UpdateManyAsync(filter, updater, isUpsert: false);
                }

                #endregion

                result.Data = qaData;
                return result;
            }
            catch (Exception ex)
            {
                result.Code = 0;
                result.Message = "获取会话列表异常";
                return result;
            }

        }
        #endregion

        #region 查询配置管理员电话
        /// <summary>
        /// 查询配置管理员电话
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel<string>> GetAdminPhoneNumber(BaseMallIdRequest request)
        {
            var qaList = await qaConfigRepostory.GetAsync(x => x.MallID == request.Mallid && !x.IsDel);
            if (qaList != null)
            {
                return new ResponseModel<string>()
                {
                    Code = 1,
                    Data = qaList.PhoneNumber,
                    Message = ""
                };
            }
            return new ResponseModel<string>()
            {
                Code = 0,
                Message = "未配置客服手机号"
            };
        }
        #endregion 查询配置管理员电话
    }
}
