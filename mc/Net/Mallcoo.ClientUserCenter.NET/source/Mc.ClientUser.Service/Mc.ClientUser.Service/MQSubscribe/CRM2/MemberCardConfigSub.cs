using Mc.ClientUser.MQ.Model.SubModel;
using Mc.ClientUser.Repository;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Service.MQSubscribe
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
        #endregion

        public static void Sub()
        {
            Mc.ClientUser.MQ.MQClient.Instance.Subscribe<MQ_Sub_MemberCardConfig>("crm2.updatemembercardconfig.usercenter", "crm2", "crm2.updatemembercardconfig", UpdateMemberCardConfig);
        }
        private static bool UpdateMemberCardConfig(MQ_Sub_MemberCardConfig model)
        {
            var malllist = mallRepo.GetListAsync(t => t.SubGroupID == model.SubGroupID && t.Status == Mall.Enum.Status.Normal, includeFieldExp: t => new { t.ID }).Result;
            if (malllist != null && malllist.Count > 0)
            {
                foreach (var m in malllist)
                {
                    var memcc = memberCardConfigRepo.GetAsync(t => t.MallID == m.ID && t.Status == Mall.Enum.Status.Normal && t.Code == model.ID.ToString()).Result;
                    if (memcc == null)
                    {
                        memberCardConfigRepo.InsertAsync(new Entity.MemberCardConfig() { MallID = m.ID, CardLevel = model.CardLevel, Code = model.ID.ToString(), CreateTime = model.CreateTime, Photo = model.Photo, IsDefault = model.IsDefault, Title = model.Title, Status = model.Status }).Wait();
                    }
                    else
                    {
                        memcc.CardLevel = model.CardLevel;
                        memcc.Photo = model.Photo;
                        memcc.Title = model.Title;
                        memcc.Status = model.Status;
                        memcc.IsDefault = model.IsDefault;
                        memcc.UpdateTime = DateTime.Now;
                        memberCardConfigRepo.UpdateOneAsync(t => t.ID == memcc.ID, memcc).Wait();
                    }
                }
            }

            return true;
        }
    }
}
