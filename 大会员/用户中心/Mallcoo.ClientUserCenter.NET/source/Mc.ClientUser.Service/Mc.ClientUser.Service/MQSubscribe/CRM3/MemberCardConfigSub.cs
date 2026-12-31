using Mc.ClientUser.Business;
using Mc.ClientUser.MQ.Model.SubModel;
using Mc.ClientUser.Repository;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Service.MQSubscribe.CRM3
{
    /// <summary>
    ///卡样变更订阅
    /// </summary>
    public class MemberCardConfigSub
    {
        #region
        private static MemberCardConfigRepo memberCardConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MemberCardConfigRepo>();
            }
        }
        private static MallRepo mallRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallRepo>();
            }
        }
        private static UserBusinessPoolRepo userBusinessPoolRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserBusinessPoolRepo>();
            }
        }
        #endregion

        public static void Sub()
        {
            Mc.ClientUser.MQ.MQClient.Instance.Subscribe<MQ_SubCRM3_MemberCardConfig>("crm3.updatemembercardtype.usercenter", "crm3.event", "crm3.updatemembercardtype", UpdateMemberCardConfig);
        }
        private static bool UpdateMemberCardConfig(MQ_SubCRM3_MemberCardConfig model)
        {
            var malllist = userBusinessPoolRepo.GetAsync(t => t.ID==model.memberPoolId && t.Status==Mall.Enum.Status.Normal,includeFieldExp: t => new { t.IDList }).Result;
            //var malllist = mallRepo.GetListAsync(t => t.SubGroupID == model.memberPoolId && t.Status == Mall.Enum.Status.Normal, includeFieldExp: t => new { t.ID }).Result;

            //防重复提交
            bool isexist = ClientUser.Business.UniqueIndexCache.Instance.Exist(14, string.Format("{0}{1}", model.memberPoolId, model.memberCardConfigId)).Result;
            if (isexist)
            {
                //触发重复提交，等待重试
                return false;
            }

            if (malllist != null && malllist.IDList!=null && malllist.IDList.Count>0)
            {
                foreach (var m in malllist.IDList)
                {
                    var memcc = memberCardConfigRepo.GetAsync(t => t.MallID == m && t.Status == Mall.Enum.Status.Normal && t.Code == model.memberCardConfigId.ToString()).Result;
                    if (memcc == null)
                    {
                        var memberCardConfig= new Entity.MemberCardConfig() { MallID = m, CardLevel = model.cardLevel, Code = model.memberCardConfigId.ToString(), CreateTime = DateTime.Now, Photo = model.photo, IsDefault = model.isDefault, Title = model.title};
                        memberCardConfig.Status = CRM3MapperBusiness.CRM3Status2MpMap(model.bizStatus);
                        memberCardConfigRepo.InsertAsync(memberCardConfig).Wait();
                    }
                    else
                    {
                        memcc.CardLevel = model.cardLevel;
                        memcc.Photo = model.photo;
                        memcc.Title = model.title;
                        memcc.Status = CRM3MapperBusiness.CRM3Status2MpMap(model.bizStatus);
                        memcc.IsDefault = model.isDefault;
                        memcc.UpdateTime = DateTime.Now;
                        memberCardConfigRepo.UpdateOneAsync(t => t.ID == memcc.ID, memcc).Wait();
                    }
                }
            }

            return true;
        }
    }
}
