using Mc.Util;
using MongoDB.Driver;
using Repository.IEntity;
using ShoppingMall.ClientApp.Business;
using ShoppingMall.ClientApp.Repository.Mongo.Custom;
using ShoppingMall.ClientApp.Repository.Redis;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.ClientApp.ServiceModel.Custom.Request;
using ShoppingMall.ClientApp.ServiceModel.Custom.Response;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Enum.Custom;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Service.Custom
{
    /// <summary>
    /// 品鉴活动
    /// </summary>
    public class WineTasteActivityService
    {
        #region GetInstance

        private static Lazy<WineTasteActivityService> _instance = new Lazy<WineTasteActivityService>(() => new WineTasteActivityService());
        public static WineTasteActivityService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        #region 仓储

        /// <summary>
        /// 品鉴活动
        /// </summary>
        private WineTasteActivityRepository tasteActivityRep => RepositoryContainer.Resolve<WineTasteActivityRepository>();

        /// <summary>
        /// redis 仓储
        /// </summary>
        private OrderRepository_Redis orderRep_Redis => RepositoryContainer.Resolve<OrderRepository_Redis>();


        #endregion

        /// <summary>
        /// 保存品鉴申请活动信息
        /// </summary>
        /// <param name="request"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public async Task<ResponseModel> SaveWineTasteAct(SaveWineTasteActRequest request, long uid)
        {
            ResponseModel res = CheckData(request);
            if (res.Code != Code.CodeEnum.Success)
            {
                return res;
            }
            bool lockedForce = orderRep_Redis.LockeTake(uid, "SaveWineTasteAct");
            if (!lockedForce)
            {
                return ResponseModel.Error(Code.CodeEnum.RepeatSubmit, "正在处理中，请勿重复提交");
            }
            var result = await CustomBusiness.GetInstance.GetAgentInfo(new GetAgentInfoRequest { MallID = request.MallID, Mobile = request.Mobile });
            if (result.Code != Code.CodeEnum.Success)
            {
                orderRep_Redis.LockRelease(uid, "SaveWineTasteAct");
                return ResponseModel.Error(result.Code, result.Message);
            }

            var agent = result.Data;
            if (agent.Type != (int)DrpUserType.Agency)
            {
                orderRep_Redis.LockRelease(uid, "SaveWineTasteAct");
                return ResponseModel.Error(Code.CodeEnum.ParameterError, "经销商联系人手机号有误,请核对后重试");
            }
            var entity = new WineTasteActivity();
            DateTime.TryParse(request.ActTime, out DateTime actTime);
            var user = UserBusiness.GetInstance.GetByUID(uid, request.MallID);
            if (user == null)
            {
                orderRep_Redis.LockRelease(uid, "SaveWineTasteAct");
                return ResponseModel.Error(Code.CodeEnum.ParameterError, "获取用户信息错误");
            }
            if (!string.IsNullOrWhiteSpace(request.ActID))
            {
                entity = tasteActivityRep.Get(x => x.MallID == request.MallID && x.ApplicantID == uid && x.ID == request.ActID && x.Status == Mallcoo.Lib.Enum.Status.Normal);
                if (entity == null)
                {
                    orderRep_Redis.LockRelease(uid, "SaveWineTasteAct");
                    return ResponseModel.Error(Code.CodeEnum.ParameterError, "参数错误，未查询到指定记录");
                }
                if (entity.ActStatus != Enum.Custom.WineTasteActStatus.SetUp)
                {
                    orderRep_Redis.LockRelease(uid, "SaveWineTasteAct");
                    return ResponseModel.Error(Code.CodeEnum.Error, "当前活动不可修改，请刷新后重试");
                }
                tasteActivityRep.UpdateOne(x => x.ID == entity.ID, x => x.Set(t => t.Contacts, agent.Contacts)
                .Set(t => t.Applicant, request.Applicant).Set(t => t.Sponsor, agent.AgentName).Set(t => t.SponsorID, agent.UID)
                .Set(t => t.ParticipantsNbr, request.ParticipantsNbr).Set(t => t.DeskNbr, request.DeskNbr).Set(t => t.ActTime, actTime)
                .Set(t => t.Mobile, request.Mobile).Set(t => t.Updator, user.NickName).Set(t => t.UpdatorID, uid).Set(t => t.UpdateTime, DateTime.Now));
                orderRep_Redis.LockRelease(uid, "SaveWineTasteAct");
                return ResponseModel.Success("创建成功");
            }
            entity.Contacts = agent.Contacts;
            entity.Applicant = request.Applicant;
            entity.ApplicantID = uid;
            entity.ApplicantMobile = user.Mobile;
            entity.Sponsor = agent.AgentName;
            entity.SponsorID = agent.UID;
            entity.ParticipantsNbr = request.ParticipantsNbr;
            entity.DeskNbr = request.DeskNbr;
            entity.ActTime = actTime;
            entity.ID = CustomBusiness.GetInstance.GetWineTasteActID();
            entity.Mobile = request.Mobile;
            entity.MallID = request.MallID;
            entity.Creator = user.NickName;
            entity.Updator = user.NickName;
            entity.CreatorID = uid;
            entity.UpdatorID = uid;
            tasteActivityRep.Insert(entity);
            orderRep_Redis.LockRelease(uid, "SaveWineTasteAct");
            return ResponseModel.Success("创建成功");
        }

        /// <summary>
        /// 参数校验
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private ResponseModel CheckData(SaveWineTasteActRequest request)
        {
            if (request.MallID <= 0)
            {
                return ResponseModel.Error(Code.CodeEnum.ParameterError, "参数错误");
            }
            if (string.IsNullOrWhiteSpace(request.Mobile))
            {
                return ResponseModel.Error(Code.CodeEnum.ParameterError, "请填写经销商手机号");
            }
            if (string.IsNullOrWhiteSpace(request.Applicant))
            {
                return ResponseModel.Error(Code.CodeEnum.ParameterError, "请填写申请人");
            }
            if (request.ParticipantsNbr <= 0)
            {
                return ResponseModel.Error(Code.CodeEnum.ParameterError, "请填写品鉴会参会人数");
            }
            if (request.DeskNbr <= 0)
            {
                return ResponseModel.Error(Code.CodeEnum.ParameterError, "请填写品鉴会酒桌数");
            }
            if (string.IsNullOrWhiteSpace(request.ActTime))
            {
                return ResponseModel.Error(Code.CodeEnum.ParameterError, "请填写品鉴会开始时间");
            }
            DateTime.TryParse(request.ActTime, out DateTime actTime);
            if (actTime == default(DateTime))
            {
                return ResponseModel.Error(Code.CodeEnum.ParameterError, "请填写正确的品鉴会开始时间格式");
            }
            return ResponseModel.Success("");
        }


        /// <summary>
        /// 删除活动
        /// </summary>
        /// <param name="request"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public ResponseModel DeleteAct(DelWineTasteActRequest request, long uid)
        {
            var entity = tasteActivityRep.Get(x => x.MallID == request.MallID && x.ApplicantID == uid && x.ID == request.ActID && x.Status == Mallcoo.Lib.Enum.Status.Normal);
            if (entity == null)
            {
                return ResponseModel.Error(Code.CodeEnum.ParameterError, "参数错误，未查询到指定记录");
            }
            entity = tasteActivityRep.FindOneAndUpdate(x => x.ID == request.ActID && x.ActStatus != WineTasteActStatus.Delete, x => x.Set(t => t.ActStatus, Enum.Custom.WineTasteActStatus.Delete)
              .Set(t => t.UpdateTime, DateTime.Now));
            if (entity == null)
            {
                return ResponseModel.Error(Code.CodeEnum.Error, "当前活动不可修改，请刷新后重试");
            }
            return ResponseModel.Success("删除成功");
        }


        /// <summary>
        /// 获取活动列表
        /// </summary>
        /// <param name="request"></param>
        /// <param name="uID"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public ResponseModel<List<GetWineTasteActsModel>> GetList(GetWineTasteActsRequest request, long uid)
        {
            var data = new List<GetWineTasteActsModel>();
            var filter = WineTasteActivityRepository.Filter.Where(x => x.MallID == request.MallID && x.ApplicantID == uid && x.Status == Mallcoo.Lib.Enum.Status.Normal && x.ActStatus != Enum.Custom.WineTasteActStatus.Delete);
            var sort = WineTasteActivityRepository.Sort.Descending(x => x.CreateTime);
            var list = tasteActivityRep.GetList(filter: filter, sort: sort, limit: request.PageSzie, skip: (request.PageIndex - 1) * request.PageSzie,readPreference:ReadPreference.PrimaryPreferred);
            foreach (var item in list)
            {
                var info = ModelConverter.ConvertObject<WineTasteActivity, GetWineTasteActsModel>(item);
                info.ActTime = item.ActTime.ToString("yyyy-MM-dd HH:mm:ss");
                info.CreateTime = item.CreateTime.ToString("yyyy-MM-dd HH:mm:ss");
                info.ActID = item.ID;
                info.CanDelete = item.ActStatus == Enum.Custom.WineTasteActStatus.SetUp;
                info.CanEidt = item.ActStatus == Enum.Custom.WineTasteActStatus.SetUp;
                data.Add(info);
            }
            return ResponseModel<List<GetWineTasteActsModel>>.Success(data);
        }

        /// <summary>
        /// 获取品鉴活动申请
        /// </summary>
        /// <param name="request"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public ResponseModel<GetTasteActInfoModel> GetInfo(GetTasteActInfoRequest request, long uid)
        {
            var filter = WineTasteActivityRepository.Filter.Where(x => x.ID == request.ActID && x.MallID == request.MallID && x.ApplicantID == uid && x.Status == Mallcoo.Lib.Enum.Status.Normal && x.ActStatus != Enum.Custom.WineTasteActStatus.Delete);
            var entity = tasteActivityRep.Get(filter: filter);
            if (entity == null)
            {
                return ResponseModel<GetTasteActInfoModel>.Error(Code.CodeEnum.ParameterError, "参数错误，未查询到指定活动申请");
            }
            var info = ModelConverter.ConvertObject<WineTasteActivity, GetTasteActInfoModel>(entity);
            info.ActTime = entity.ActTime.ToString("yyyy-MM-dd HH:mm:ss");
            info.ActID = entity.ID;
            return ResponseModel<GetTasteActInfoModel>.Success(info);
        }
    }
}
