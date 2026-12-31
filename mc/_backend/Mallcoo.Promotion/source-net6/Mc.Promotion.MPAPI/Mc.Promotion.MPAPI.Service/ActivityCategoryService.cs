using Mc.Mall.Entity;
using Mc.Promotion.Code;
using Mc.Promotion.MPAPI.ContractModel;
using Mc.Promotion.MPAPI.ContractModel.Request_Model;
using Mc.Promotion.MPAPI.ContractModel.Response_Model;
using Mc.Promotion.MPAPI.ContractModel.Response_Model.Model;
using Mc.Promotion.MPAPI.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.MPAPI.Service
{
    /// <summary>
    /// 活动分类
    /// </summary>
    public class ActivityCategoryService
    {
        #region 构造
        private readonly ActivityCategoryRepo activityCategoryRepo;
        private readonly MallConfigRepo mallConfigRepo;
        public ActivityCategoryService(ActivityCategoryRepo activityCategoryRepo, MallConfigRepo mallConfigRepo)
        {
            this.activityCategoryRepo = activityCategoryRepo;
            this.mallConfigRepo = mallConfigRepo;
        }
        #endregion

        #region 查询商场下所有有效活动类型
        /// <summary>
        /// 查询所有分类列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<MPResponse<GetCategoryListResponse>> GetCategoryList(GetCategoryListRequest request)
        {
            var result = new MPResponse<GetCategoryListResponse>();
            if (request == null || request.MallID < 1)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = "参数错误";
                return result;
            }
            var modelList = new List<GetCategoryListModel>();
            var categoryModel = new GetCategoryListResponse();
            var categorylList = await activityCategoryRepo.GetAll(mallID: request.MallID, promotionUsedForType: Mall.Enum.PromotionUsedForType.Activity);
            if (categorylList != null && categorylList.Count > 0)
            {
                foreach (var item in categorylList)
                {
                    modelList.Add(ChangeCategoryToModel(item));
                }
                categoryModel.CategoryListModels = modelList;
            }
            result.Data = categoryModel;
            return result;
        }
        #endregion

        #region 获取积分兑换比例
        /// <summary>
        /// 获取积分兑换比例
        /// </summary>
        /// <param name="request">入参</param>
        /// <returns></returns>
        public async Task<MPResponse<int>> GetBonusScaler(GetCategoryListRequest request)
        {
            var result = new MPResponse<int>();
            if (request == null || request.MallID < 1)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = "参数错误";
                return result;
            }
            result.Data = await mallConfigRepo.GetBonusScaler(mallID: request.MallID);

            return result;
        }

        #endregion
        
        #region 获取商场会员卡等级
        /// <summary>
        /// 获取会员卡等级
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<MPResponse<List<UserMemberModel>>> GetCardMemberList(GetCategoryListRequest request)
        {
            var result = new MPResponse<List<UserMemberModel>>();
            if (request == null || request.MallID < 1)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = "参数错误";
                return result;
            }
            result.Data = await GetMallMemberCards(request: request);
            return result;
        }
        #endregion

        #region 数据转换 -- 私有

        private GetCategoryListModel ChangeCategoryToModel(PromotionCategory item)
        {
            return new GetCategoryListModel()
            {
                CateID = item.ID,
                ParentID = item.ParentID,
                Name = item.Name,
                Level = item.Level,
            };
        }

        #region 调用接口获取会员卡信息
        /// <summary>
        /// 调用接口获取会员卡信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private async Task<List<UserMemberModel>> GetMallMemberCards(GetCategoryListRequest request)
        {
            var list = new List<UserMemberModel>();
            try
            {
                var res = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfigAsync(new ClientUser.Service.ContractModel.MemberCardConfigRequest()
                {
                    MallID = request.MallID
                });
                if (res.Code == 1 && res.Data != null && res.Data.Count > 0)
                {
                    foreach (var item in res.Data)
                    {
                        list.Add(new UserMemberModel()
                        {
                            ID = item.ID,
                            Title = item.Title
                        });
                    }
                }
            }
            catch
            {

            }
            return list;
        }
        #endregion

        #endregion

    }
}
