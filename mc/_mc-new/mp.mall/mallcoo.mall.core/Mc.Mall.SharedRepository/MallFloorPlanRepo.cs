using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.SharedRepository
{
    public class MallFloorPlanRepo : MallBaseRepository_Mongo<GeneralEntity.MallFloorPlan, string>
    {

    }
    public class MallFloorPlanRepoAsync : MallBaseRepositoryAsync_Mongo<GeneralEntity.MallFloorPlan, string>
    {

    }
}
