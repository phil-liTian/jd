using Mc.DiscountCore.Repository.Qualification;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.DiscountService.HostCore.StandardService
{
    public class QualificationBasicParkService
    {
        protected BaseConfigInfoDraftRepo baseConfigInfoDraftRepo = RepositoryContainer.Resolve<BaseConfigInfoDraftRepo>();
        protected BaseConfigInfoRepo baseConfigInfoRepo = RepositoryContainer.Resolve<BaseConfigInfoRepo>();
        protected QDSettingRepo qdSettingRepo = RepositoryContainer.Resolve<QDSettingRepo>();
        protected QDSettingDicRepo qdSettingDicRepo = RepositoryContainer.Resolve<QDSettingDicRepo>();
        protected ZGDiscountUseInfoRepo zgDiscountUseInfoRepo = RepositoryContainer.Resolve<ZGDiscountUseInfoRepo>();
    }
}
