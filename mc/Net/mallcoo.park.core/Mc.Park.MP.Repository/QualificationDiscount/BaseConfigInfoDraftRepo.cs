using Mc.Park.BaseRepository.Mongo;
using Mc.Park.Entity.QualificationDiscount;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.MP.Repository.QualificationDiscount
{
    public class BaseConfigInfoDraftRepo: DiscountCoreBaseRepository_Mongo<BaseConfigInfoDraft, string>
    {

    }

    public class BaseConfigInfoRepo : DiscountCoreBaseRepository_Mongo<BaseConfigInfo, string>
    {

    }

    public class TGBaseConfigInfoDraftRepo : DiscountCoreBaseRepository_Mongo<TGBaseConfigInfoDraft, string>
    {

    }

    public class TGBaseConfigInfoRepo : DiscountCoreBaseRepository_Mongo<TGBaseConfigInfo, string>
    {

    }
}
