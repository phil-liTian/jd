using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.MP.Repository
{
    public class RandomReductionRepo : BaseRepository.Mongo.ParkBaseRepository_Mongo<Mc.Park.Entity.ParkRandomReduction, long>
    {

    }

    public class RandomItemRepo : BaseRepository.Mongo.ParkBaseRepository_Mongo<Mc.Park.Entity.RandomItem, string>
    {

    }

    public class RandomItemBudgetDataRepo : BaseRepository.Mongo.ParkBaseRepository_Mongo<Mc.Park.Entity.RandomItemBudgetData, string>
    {

    }
}
