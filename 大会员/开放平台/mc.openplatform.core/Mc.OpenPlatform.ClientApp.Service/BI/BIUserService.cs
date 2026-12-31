using Mc.DataAccess.Model;
using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.ClientApp.ContractModel;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Dev.Model;
using Mc.OpenPlatform.ClientApp.Repository;
using Mc.OpenPlatform.Entity;
using Mc.OpenPlatform.Entity.Basic;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.User;
using Mc.DataAccess.Model.UserTags;
using Mc.ClientUser.Service.ContractModel;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.User.Param;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.User.Model;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.BI.Param;
using System.Linq;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.BI.Model;
using Mc.DataAccess.Model.Bookmark.BaseModel;
using Mc.DataAccess.Model.Bookmark.ImplRequest;
using Mc.DataAccess.Model.MallTags;
using Mc.DataAccess.Model.ThirdPartyUserTag;

namespace Mc.OpenPlatform.ClientApp.Service.BI
{
    /// <summary>
    /// 通过手机号或者会员卡号获取用户的标签  访问量非常高
    /// </summary>
    public class BIUserService
    {
        /// <summary>
        /// 授权登录服务
        /// </summary>
        private static OAuthService oauthService = new OAuthService(); 
        /// <summary>
        /// 用户
        /// </summary>
        private static UserService userService = new UserService();

        /// <summary>
        /// 通过手机号或者会员卡号获取用户的标签
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="eventType"></param>
        /// <param name="eventData"></param>
        /// <returns></returns>
        public async Task<APIResponse<List<UserTagModel>>> GetUserTags(UserTagsParam param, long mallID)
        {
            var result = new APIResponse<List<UserTagModel>>();

            #region 通过条件换取猫酷系统下的用户ID
            long userID = 0;
            var userParam = new MallCardGetRequest();
            userParam.MallID = mallID;
            userParam.IsCardDegree = false;
            userParam.ISRealBonus = false;
            if (!string.IsNullOrEmpty(param.Mobile))
            {
                userParam.Mobile = param.Mobile;
                userParam.CardNO = "";

                #region 通过手机号查询
                try
                {
                    var mallCardResult = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(request: userParam);
                    if (mallCardResult.Code == 1)
                    {
                        userID = mallCardResult.Data.UID;
                    }
                    else if (mallCardResult.Code == 403) {
                        result.Code = (int)ClientCode.NotMember;
                    }
                }
                catch (Exception ex)
                {
                    result.Code = (int)ClientCode.UserIsNull;
                    result.Message = ex.Message;
                    return result;
                }
                #endregion
            }

            #region 通过会员卡号查询
            if (userID < 1)
            {
                if (!string.IsNullOrEmpty(param.MallCardNo))
                {
                    userParam.Mobile = "";
                    userParam.CardNO = param.MallCardNo;
                    try
                    {
                        var mallCardResult = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(request: userParam);
                        if (mallCardResult.Code == 1)
                        {
                            userID = mallCardResult.Data.UID;
                        }
                        else
                        {
                            result.Code = (int)ClientCode.UserIsNull;
                            result.Message = mallCardResult.Message;
                            return result;
                        }
                    }
                    catch (Exception ex)
                    {
                        result.Code = (int)ClientCode.UserIsNull;
                        result.Message = ex.Message;
                        return result;
                    }
                }
                
            }
            #endregion

            #region 通过openUserID查询
            if (userID < 1) {
                if (!string.IsNullOrEmpty(param.OpenUserID))
                {
                    try
                    {
                        //查询用户是否存在
                        var ou = await oauthService.GetOpenUserByOpenUserID(param.OpenUserID);
                        if (ou == null)
                        {
                            result.Code = (int)ClientCode.DataIsNull;
                            result.Message = ClientCode.DataIsNull.Description() + "，用户数据不存在";
                            result.Data = null;
                            return result;
                        }
                        //获取用户信息
                        var resUser = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserForOpenAsync(new ClientUser.Service.ContractModel.GetUserForOpenRequest() { MallID = mallID, UID = ou.UserID });
                        if (resUser.Code == 1)
                        {
                            userID = resUser.Data.UID;
                        }
                        else
                        {
                            result.Code = resUser.Code;
                            result.Message = resUser.Message;
                            result.Data = null;
                            return result;
                        }
                    }
                    catch (Exception ex) {
                        result.Code = (int)ClientCode.UserIsNull;
                        result.Message = ex.Message;
                        return result;
                    }
                }
                else
                {
                    if (result.Code == 30016)
                    {
                        result.Code = (int)ClientCode.NotMember;
                        result.Message = ClientCode.NotMember.Description();
                    }
                    else
                    {
                        result.Code = (int)ClientCode.UserIsNull;
                        result.Message = ClientCode.UserIsNull.Description();
                    }

                    return result;
                }

            }
            #endregion

            #endregion
            try
            {
                //var response = Mc.DataAccess.Client.ApiClient.GetInstance.GetUserTags(new UserTagsRequest
                //{
                //    mallid = mallID,
                //    uid = userID,
                //    isgroup = param.IsGroup,
                //});
                var response = Mc.BIOpenApi.Client.ApiClient.GetInstance.GetUserTags(new UserTagsRequest
                {
                    mallid = mallID,
                    uid = userID,
                    isgroup = param.IsGroup,
                });
                if (response.Code != 1)
                {
                    result.Code = -1;
                    result.Message = response.Message;
                    return result;
                }

                if (response.Data == null || response.Data.Count == 0)
                {
                    return ResponseBuilder.Create<List<UserTagModel>>(ClientCode.DataIsNull);
                }

                result.Code = 1;
                result.Data = response.Data.Select(x => new UserTagModel() {
                
                    Name = x.tag_name,
                    Group=x.tag_group,
                    Type =x.tag_category

                }).ToList();
                
                result.Message = response.Message;

                return result;
            }
            catch(Exception ex)
            {
                result.Code = (int)ClientCode.Error;
                result.Message = ex.Message;
                return result;
            }
        }


        /// <summary>
        /// 给用户打标签(批量)
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<APIResponse> ImportTagsBatchAsync(TagListParam param, long mallID)
        {
            if (param == null)
            {
                return ResponseBuilder.Create(ClientCode.ParamsError, "参数异常，请正确传入必填参数");
            }

            var result = new APIResponse();
            var tagList = new List<TagRequest>();
            for (int i = 0; i < param.TagList.Count; i++)
            {
                var items = param.TagList;
                if (string.IsNullOrWhiteSpace(items[i].Mobile)&& string.IsNullOrWhiteSpace(items[i].MallCardNo) && string.IsNullOrWhiteSpace(items[i].OpenUserID))
                {
                    return ResponseBuilder.Create(ClientCode.ParamsError, "第" + (i + 1) + "条参数异常，请正确传入必填参数");
                }
                if (string.IsNullOrWhiteSpace(items[i].TagGroup) || string.IsNullOrWhiteSpace(items[i].TagName))
                {
                    return ResponseBuilder.Create(ClientCode.ParamsError, "第" + (i + 1) + "条参数异常，请正确传入必填参数");
                }
                var user = await userService.GetUserID(mallID, items[i].Mobile, items[i].MallCardNo, items[i].OpenUserID);
                if (user.Code!=1 && user.Data<=0)
                {
                    return ResponseBuilder.Create(ClientCode.UserIsNull, "第"+(i+1)+"条用户信息异常："+ user.Message);
                }
                tagList.Add(new TagRequest
                {
                    MallId = mallID,
                    UserId = user.Data,
                    TagGroup = HttpUtility.UrlDecode(param.TagList[i].TagGroup),
                    TagName = HttpUtility.UrlDecode(param.TagList[i].TagName),
                    TagValue = HttpUtility.UrlDecode(param.TagList[i].TagValue)
                });

            }
  
            var response = await Mc.DataAccess.Client.ApiClient.GetInstance.ImportTagsBatchAsync(tagList);

            if (response.Code != (int)ClientCode.Success)
            {
                result.Code = response.Code;
                result.Message = response.Message;

                return result;
            }

            result.Code = 1;
            result.Message = response.Message;


            return result;
        }

        /// <summary>
        /// 给用户删标签(批量)
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<APIResponse> DeleteTagsBatchAsync(TagListParam param, long mallID)
        {
            if (param == null)
            {
                return ResponseBuilder.Create(ClientCode.ParamsError, "参数异常，请正确传入必填参数");
            }

            var result = new APIResponse();
            var tagList = new List<TagRequest>();
            for (int i = 0; i < param.TagList.Count; i++)
            {
                var items = param.TagList;
                if (string.IsNullOrWhiteSpace(items[i].Mobile) && string.IsNullOrWhiteSpace(items[i].MallCardNo) && string.IsNullOrWhiteSpace(items[i].OpenUserID))
                {
                    return ResponseBuilder.Create(ClientCode.ParamsError, "第" + (i + 1) + "条参数异常，请正确传入必填参数");
                }
                if (string.IsNullOrWhiteSpace(items[i].TagGroup))
                {
                    return ResponseBuilder.Create(ClientCode.ParamsError, "第" + (i + 1) + "条参数异常，请正确传入必填参数");
                }
                var user = await userService.GetUserID(mallID, items[i].Mobile, items[i].MallCardNo, items[i].OpenUserID);
                if (user.Code != 1 && user.Data <= 0)
                {
                    return ResponseBuilder.Create(ClientCode.UserIsNull, "第" + (i + 1) + "条用户信息异常：" + user.Message);
                }
                tagList.Add(new TagRequest
                {
                    MallId = mallID,
                    UserId = user.Data,
                    TagGroup = HttpUtility.UrlDecode(param.TagList[i].TagGroup),
                    TagName = HttpUtility.UrlDecode(param.TagList[i].TagName)
                });

            }

            var response = await Mc.DataAccess.Client.ApiClient.GetInstance.DeleteTagsBatchAsync(tagList);

            if (response.Code != (int)ClientCode.Success)
            {
                result.Code = response.Code;
                result.Message = response.Message;

                return result;
            }

            result.Code = 1;
            result.Message = response.Message;


            return result;
        }

    }

}
