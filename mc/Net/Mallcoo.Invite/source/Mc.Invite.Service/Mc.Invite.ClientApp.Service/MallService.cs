using Mc.Custom.ClientApp.Repository.WeiXin;
using Mc.Custom.ClientApp.Service.ContractModel.WeiXin;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service
{
    public class MallService
    {
        private MallRepo mallRepo => RepositoryContainer.Resolve<MallRepo>();

        public string GetName(long mallID)
        {
            string mallName = "";
            var mall = mallRepo.Get(mallID);
            if (mall != null)
            {
                mallName = mall.Name;
            }
            return mallName;
        }
    }
}
