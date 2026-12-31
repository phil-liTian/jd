using Mc.MemberPro.ContractModel.MP.Config;
using Mc.MemberPro.Entity;
using Mc.MemberPro.MP.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.MP.Service
{
    public class PriceSpecService
    {
        #region Init

        private readonly PriceSpecRepo priceSpecRep;

        public PriceSpecService(PriceSpecRepo priceSpecRepo)
        {
            this.priceSpecRep = priceSpecRepo;
        }
        #endregion

        /// <summary>
        /// 获取指定商场的规格名称下拉框
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<List<DDlModel>> GetListForDDL(AutoSkuDDlRequest request)
        {
            List<PriceSpec> cardLevelList = await priceSpecRep.GetListForDDL(request.MallID, request.Keyword);
            List<DDlModel> modelList = new List<DDlModel>(cardLevelList.Count);
            foreach (PriceSpec priceSpec in cardLevelList)
            {
                modelList.Add(new DDlModel()
                {
                    id = priceSpec.ID,
                    name = priceSpec.PriceSpecName
                });
            }
            return modelList;
        }

        /// <summary>
        /// 获取卡级对应的所有价格规格ID
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="cardLevelID">卡级ID</param>
        /// <returns></returns>
        public async Task<List<long>> GetIDsByCardLevel(long mallID, long cardLevelID)
        {
            if (cardLevelID == 0)
            {
                return new List<long>();
            }
            if (cardLevelID == -1)
            {
                return new List<long>() { -1 };
            }

            List<PriceSpec> specList = await priceSpecRep.GetListByCardLevel(mallID, cardLevelID);
            if (specList.Count == 0)
            {
                return new List<long>() { -1 };
            }

            return specList.Select(x => x.ID).ToList();
        }
    }
}
