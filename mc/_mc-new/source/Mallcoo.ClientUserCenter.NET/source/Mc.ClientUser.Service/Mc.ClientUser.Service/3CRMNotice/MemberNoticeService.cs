using Mc.ClientUser.Repository;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.ThirdPartAgent;
using Mc.Mall.Code;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Service
{
    /// <summary>
    /// 会员变更消息
    /// </summary>
    public class MemberNoticeService
    {
        #region 仓储
        private static MallRepo mallRego
        {
            get
            {
                return RepositoryContainer.Resolve<MallRepo>();
            }
        }
        private static MallCardRepo mallCardRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardRepo>();
            }
        }
        private static UserRepo userRego
        {
            get
            {
                return RepositoryContainer.Resolve<UserRepo>();
            }
        }
        private static ProjectConfigRepo projectConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ProjectConfigRepo>();
            }
        }
        private static MemberCardConfigRepo memberCardConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MemberCardConfigRepo>();
            }
        }
        #endregion
        /// <summary>
        /// 私有化crm会员变更通知接口，触发一次线上对线下的同步
        /// </summary>
        /// <param name="requst"></param>
        /// <returns></returns>
        public static async Task<ResponseModel> MemberNotice(MemberNoticeRquest requst)
        {
            ResponseModel res = new ResponseModel();
            var mall = await mallRego.GetAsync(t => t.ID == requst.MallID && t.Status == Mall.Enum.Status.Normal);
            if (mall == null)
            {
                res.Code = CodeEnum.MallNotExist.GetValue();
                res.Message = CodeEnum.MallNotExist.GetDesc();
                return res;
            }

            Mc.ClientUser.Entity.MallCard mallCard = null;

            //refid查询会员
            if (!string.IsNullOrEmpty(requst.RefID))
            {
                mallCard = await mallCardRepo.GetAsync(t => t.MallID == requst.MallID && t.RefID == requst.RefID && t.Status == Mall.Enum.Status.Normal && t.IsBindUser == true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                if (mallCard == null)
                {
                    mallCard = await mallCardRepo.GetAsync(t => t.MallID == requst.MallID && t.RefID == requst.RefID && t.Status == Mall.Enum.Status.Freezed && t.IsBindUser == true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                    if (mallCard != null)
                    {
                        res.Code = CodeEnum.MallCardIsFreezed.GetValue();
                        res.Message = CodeEnum.MallCardIsFreezed.GetDesc();
                        return res;
                    }
                }
            }

            //MallCard为空&&Mobile查询会员
            if (mallCard == null && !string.IsNullOrEmpty(requst.Mobile))
            {
                mallCard = await mallCardRepo.GetAsync(t => t.MallID == requst.MallID && t.Mobile == requst.Mobile && t.Status == Mall.Enum.Status.Normal && t.IsBindUser == true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                if (mallCard == null)
                {
                    mallCard = await mallCardRepo.GetAsync(t => t.MallID == requst.MallID && t.Mobile == requst.Mobile && t.Status == Mall.Enum.Status.Freezed && t.IsBindUser == true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                    if (mallCard != null)
                    {
                        res.Code = CodeEnum.MallCardIsFreezed.GetValue();
                        res.Message = CodeEnum.MallCardIsFreezed.GetDesc();
                        return res;
                    }
                }

                //查询不到会员直接通过Mobile开卡
                if (mallCard == null)
                {
                    var postMallCardRes = await MallCardService.PostMallCard(new MallCardPostRequestV2()
                    {
                        MallCardPostCModel = new MallCardPostCModel()
                        {
                            MallID = requst.MallID,
                            Mobile = requst.Mobile,
                        }
                    });

                    if (postMallCardRes.Code != 1)
                    {
                        res.Code = postMallCardRes.Code;
                        res.Message = postMallCardRes.Message;
                    }

                    return res;
                }
            }

            if (mallCard == null)
            {
                res.Code = CodeEnum.MallCardOnlineNotOpened.GetValue();
                res.Message = CodeEnum.MallCardOnlineNotOpened.GetDesc();
                return res;
            }

            //同步会员数据
            var result = await MallCardService.GetMallCard(new MallCardGetRequest()
            {
                MallID = mallCard.MallID,
                Mobile = mallCard.Mobile,
                UserID = mallCard.UID,
                ISRealBonus = true
            });

            if (result != null)
            {
                res.Code = result.Code;
                res.Message = result.Message;
            }

            return res;
        }
    }
}
