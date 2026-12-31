using Mc.DiscountCore.Repository.Qualification;
using Mc.Park.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.DiscountService.WebApi.StandardService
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
