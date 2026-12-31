using Mc.ClientUser.Entity;
using Mc.ClientUser.MP.Service.Util;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.Service.ContractModel.MPAPI;
using CMSUserSModel = Mc.MPUserIdentity.ContractModel.CMSUserSModel;
using Mc.Mall.Code;
using MongoDB.Bson;
using MongoDB.Repository;
using System;
using System.Threading.Tasks;

namespace Mc.ClientUser.MP.Service
{
    /// <summary>
    /// 拍照积分快捷回复接口
    /// </summary>
    public static class QuickReplyService
    {
        #region 仓储
        private static QuickReplyRepo quickReplyRepo
        {
            get
            {
                return RepositoryContainer.Resolve<QuickReplyRepo>();
            }
        }
        #endregion

        /// <summary>
        /// 快捷回复列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<QuickReplyListResponse> List(QuickReplyListRequest request)
        {
            QuickReplyListResponse res = new QuickReplyListResponse() { Data = new QuickReplyListCModel() };
            if (request == null || request.MallID == 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            int pageIndex = request.PageIndex <= 0 ? 1 : request.PageIndex;
            int pageSize = request.PageSize <= 0 ? 10 : request.PageSize;

            var list = await quickReplyRepo.GetList(request.MallID, pageIndex, pageSize);
            long count = await quickReplyRepo.GetCount(request.MallID);

            res.Data.List = list;
            res.Data.PageIndex = pageIndex;
            res.Data.PageSize = pageSize;
            res.Data.TotalCount = count;
            return res;
        }

        /// <summary>
        /// 保存快捷回复（新增/修改）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel<string>> Save(QuickReplySaveRequest request, CMSUserSModel currentCMSUser)
        {
            ResponseModel<string> res = new ResponseModel<string>();
            if (request == null || request.MallID == 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            try
            {
                if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(request.MallID))
                {
                    res.Code = -1;
                    res.Message = "没有权限";
                    return res;
                }

                var model = new QuickReply
                {
                    ID = request.ID,
                    MallID = request.MallID,
                    ReplyType = request.ReplyType,
                    ReplyContent = request.ReplyContent,
                    UpdatorID = currentCMSUser.ID,
                    Updator = currentCMSUser.Name,
                    UpdateTime = DateTime.Now
                };
                if (model.ID == 0)
                {
                    var temp = await quickReplyRepo.GetListAsync(x => x.MallID == model.MallID && x.ReplyType == model.ReplyType && x.IsDel == false);
                    if (temp != null && temp.Count > 0)
                    {
                        res.Code = -1;
                        res.Message = "回复类型已存在！";
                        return res;
                    }

                    model.CreatorID = currentCMSUser.ID;
                    model.Creator = currentCMSUser.Name;
                    model.CreateTime = DateTime.Now;
                    await quickReplyRepo.InsertAsync(model);
                }
                else
                {
                    var temp = await quickReplyRepo.GetListAsync(x => x.MallID == model.MallID && x.ReplyType == model.ReplyType && x.IsDel == false && x.ID != model.ID);
                    if (temp != null && temp.Count > 0)
                    {
                        res.Code = -1;
                        res.Message = "回复类型已存在！";
                        return res;
                    }

                    var orginModel = await quickReplyRepo.GetAsync(model.ID);
                    if (orginModel == null)
                    {
                        res.Code = CodeEnum.ParamsError.GetValue();
                        res.Message = CodeEnum.ParamsError.GetDesc();
                        return res;
                    }
                    if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(orginModel.MallID))
                    {
                        res.Code = -1;
                        res.Message = "没有权限";
                        return res;
                    }
                    model.CreatorID = orginModel.CreatorID;
                    model.Creator = orginModel.Creator;
                    model.CreateTime = orginModel.CreateTime;
                    model.IsDel = orginModel.IsDel;
                    var oldomcc = orginModel.ToBsonDocument();
                    await quickReplyRepo.UpdateAsync(t => t.ID == model.ID, model, oldomcc);
                }

                return res;
            }
            catch (Exception ex)
            {
                res.Code = -1;
                res.Message = ex.Message;
                return res;
            }
        }

        /// <summary>
        /// 删除快捷回复（软删除）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel<string>> Del(QuickReplyDelRequest request, CMSUserSModel currentCMSUser)
        {
            ResponseModel<string> res = new ResponseModel<string>();
            if (request == null || request.MallID == 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            var flag = false;
            try
            {
                if (request.ID > 0)
                {
                    var model = await quickReplyRepo.GetAsync(t => t.ID == request.ID && t.MallID == request.MallID);
                    if (model != null)
                    {
                        var oldmcc = model.ToBsonDocument();

                        model.IsDel = true;
                        model.UpdatorID = currentCMSUser.ID;
                        model.Updator = currentCMSUser.Name;
                        model.UpdateTime = DateTime.Now;

                        await quickReplyRepo.UpdateAsync(t => t.ID == request.ID, model, oldmcc);

                        flag = true;
                    }
                }
            }
            catch (Exception ex)
            {
                res.Code = -1;
                res.Message = ex.Message;
                return res;
            }
            if (!flag)
            {
                res.Code = -1;
            }
            return res;
        }

        /// <summary>
        /// 回复类型判重（存在返回 Code=-1，不存在 Data=true）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel<bool>> CheckExist(QuickReplyCheckExistRequest request)
        {
            ResponseModel<bool> res = new ResponseModel<bool>();
            if (request == null || request.MallID == 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            try
            {
                if (!string.IsNullOrEmpty(request.ReplyType))
                {
                    var model = await quickReplyRepo.GetAsync(t => t.MallID == request.MallID && t.ReplyType == request.ReplyType && t.ID != request.ID && t.IsDel == false);
                    if (model != null)
                    {
                        res.Code = -1;
                        res.Message = "回复类型已存在";
                        return res;
                    }
                }
            }
            catch (Exception ex)
            {
                res.Code = -1;
                res.Message = ex.Message;
                return res;
            }

            res.Data = true;
            return res;
        }
    }
}
