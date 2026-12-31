using Mc.Content.BaseRepository.Mongo;
using Mc.Content.ClientApp.Service.ContractModel;
using Mc.Content.Entity.Sales;
using MongoDB.Driver.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;
using MongoDB.Bson;
using Mc.Mall.Enum;
using Mc.Content.Enum;


namespace Mc.Content.ClientApp.Repository
{
    public class SalesDataRecordRepo : ContentBaseRepository_Mongo<SalesDataRecord, string>
    {



    }
}
