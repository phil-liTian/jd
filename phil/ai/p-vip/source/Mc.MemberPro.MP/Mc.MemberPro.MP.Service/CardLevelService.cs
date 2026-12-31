using Mc.MemberPro.ContractModel;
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
    /// <summary>
    /// 卡级service
    /// </summary>
    public class CardLevelService
    {
        #region Init
        private readonly CardLevelRepo cardLevelRep;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="cardLevelRepo"></param>
        public CardLevelService(CardLevelRepo cardLevelRepo)
        {
            this.cardLevelRep = cardLevelRepo;
        }
        #endregion

        /// <summary>
        /// 获取指定商场的卡级名称下拉框
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<List<DDlModel>> GetListForDDL(AutoCardLevelDDlRequest request)
        {
            List<CardLevel> cardLevelList = await cardLevelRep.GetListForDDL(request.MallID, request.Keyword);
            List<DDlModel> modelList = new List<DDlModel>(cardLevelList.Count);
            foreach (CardLevel cardLevel in cardLevelList)
            {
                modelList.Add(new DDlModel()
                {
                    id = cardLevel.ID,
                    name = cardLevel.CardLevelName
                });
            }
            return modelList;
        }
    }
}
