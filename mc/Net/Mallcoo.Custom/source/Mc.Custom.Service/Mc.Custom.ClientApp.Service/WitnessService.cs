using EmitMapper;
using Mc.Custom.ClientApp.Repository;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.Entity;
using Mc.Custom.Entity.Witness;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service
{
    public class WitnessService
    {
        public WitnessRepo witnessRepo => RepositoryContainer.Resolve<WitnessRepo>();

        public SequenceRepo sequenceRepo =>  RepositoryContainer.Resolve<SequenceRepo>(); 

        public async Task<long> Next(long mallID, long uid)
        {
            var findResult = await witnessRepo.FindOne(mallID, uid);
            if (findResult != null)
            {
                return findResult.ID;
            }

            var next = await sequenceRepo.Next(mallID, nameof(Witness));

            await witnessRepo.Add(mallID, uid, next);

            return next;
        }
    }
}
