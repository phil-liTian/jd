using EmitMapper;
using Mc.Custom.ClientApp.API.HostCore.Util;
using Mc.Custom.ClientApp.CSJM;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.CSJM;
using Mc.MallCardHelper;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service
{
    /// <summary>
    /// 长沙金茂览秀城  缤纷金茂
    /// </summary>
    public class CSJMService
    {
        ShopCommentRepo shopCommentRepo => RepositoryContainer.Resolve<ShopCommentRepo>();

        public async Task<ShopListResponse> GetShopList(ShopListRequest request)
        {
            var result = new ShopListResponse();

            var mallRes = await Mc.Mall.Client.APIClient.GetInstance.GetShopPageListAsync(new Mall.Service.ContractModel.GetShopPageListRequest
            {
                MallID = request.MallID,
                PageIndex = request.PageIndex,
                PageSize = request.PageSize,
                CommercialTypeID = request.CommercialTypeID,
            });
            if (mallRes.Code != 1)
            {
                result.Code = 0;
                result.Message = mallRes.Message;
                return result;
            }
            var sList = ObjectMapperManager.DefaultInstance.GetMapper<List<Mc.Mall.Service.ContractModel.ShopInfoModel>, List<ShopInfo>>().Map(mallRes.Data);

            var shopIDs = sList.Select(x => x.ShopID).ToList();
            var commentData = await shopCommentRepo.GetListAsync(request.MallID, shopIDs);
            if (commentData != null)
            {
                foreach (var shop in sList)
                {
                    foreach (var comment in commentData)
                    {
                        if (shop.ShopID == comment.ShopID)
                        {
                            shop.CommentList = new List<Comment>()
                            {
                                  new Comment()
                                  {
                                      UserAvatar = comment.UserAvatar,
                                      Content = comment.Content,
                                  }
                            };
                        }
                    }
                }
            }

            result.Data = sList;
            return result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel<UpConditionInfoEntity>> GetUpConditionInfo(GetUpConditionInfoRequest request)
        {
            ResponseModel<UpConditionInfoEntity> response = new ResponseModel<UpConditionInfoEntity>();
            try
            {
                var cardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest
                {
                    MallID = request.MallID,
                    UserID = request.UserID
                });
                if (cardRes.Code != 1 || cardRes.Data == null)
                {
                    response.Code = cardRes.Code;
                    response.Message = cardRes.Message;
                    return response;
                }
                var result = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                {
                    MallID = request.MallID,
                    Method = "GetUpConditionInfo",
                    Args = new List<string> { request.Query }
                })).ConfigureAwait(false);
                if (result.Code != 1)
                {
                    response.Code = result.Code;
                    response.Message = result.Message;
                    return response;
                }
                var entity = result.Data.ToObject<UpConditionInfoEntity>();

                var CardConfigs = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfigAsync(new ClientUser.Service.ContractModel.MemberCardConfigRequest()
                {
                    MallID = request.MallID
                });
                if (CardConfigs.Code == 1 && CardConfigs.Data != null && CardConfigs.Data.Any())
                {
                    entity.gradeTitle = CardConfigs.Data.FirstOrDefault(s => s.Code == entity.grade)?.Title;
                    entity.nextgradeTitle = CardConfigs.Data.FirstOrDefault(s => s.Code == entity.nextgrade)?.Title;
                }

                response.Code = 1;
                response.Data = entity;
                return response;
            }
            catch (Exception ex)
            {
                response.Code = 0;
                response.Message = ex.Message;
                return response;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel<JMCleanupBonusExtModel>> getCleanupBonusExtConfig(BaseMallIdRequest request)
        {
            ResponseModel<JMCleanupBonusExtModel> response = new ResponseModel<JMCleanupBonusExtModel>()
            {
                Data = new JMCleanupBonusExtModel()
            };
            try
            {
                var mallExtention = await MallExtentionConfigService.GetMallExtentionConfig(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
                {
                    MallID = request.Mallid,
                    ConfigKey = "JM_CleanupBonusExtConfig"
                });
                if (mallExtention.Code == 1 && mallExtention.Data != null)
                {
                    var ext = mallExtention.Data.ConfigValue.ToJsonObject<JMCleanupBonusExtModel>();
                    response.Data = ext;
                }
                return response;
            }
            catch (Exception)
            {
                response.Code = 500;
                return response;

            }
        }

        /// <summary>
        /// 查询清零积分
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<CleanupBonusModel>> getCleanupBonus(CommonRequest request)
        {
            var res = new Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<CleanupBonusModel>();
            //查询猫酷会员
            var mallCardReq = new Mc.ClientUser.Service.ContractModel.MallCardGetRequest() { MallID = request.MallID, UserID = request.UID };
            var mallCardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(mallCardReq);

            if (mallCardRes.Code != 1)
            {
                res.Code = mallCardRes.Code;
                res.Message = mallCardRes.Message;
                return res;
            }
            var result = await Task.Factory.StartNew(() => MallCardOutSideHelper.QueryCleanupBonus(new MVip.Contract.Param.QueryCleanupBonusParam
            {
                MallID = request.MallID,
                QueryMode = new MVip.Contract.Param.QueryMode
                {
                    CardNo = mallCardRes.Data.RefID,
                    DisplayCardNo = mallCardRes.Data.CardNo,
                    Mobile = mallCardRes.Data.Mobile
                }
            })).ConfigureAwait(false);

            if (result.Code != 1)
            {
                res.Code = result.Code;
                res.Message = result.Message;
                return res;
            }
            CleanupBonusModel model = new CleanupBonusModel()
            {
                Bonus = result.Data.Bonus,
                ExpireDate = result.Data.ExpireDate.DateTimeToString(),
                Desc = result.Data.Desc
            };
            res.Data = model;
            return res;
        }
    }
}
