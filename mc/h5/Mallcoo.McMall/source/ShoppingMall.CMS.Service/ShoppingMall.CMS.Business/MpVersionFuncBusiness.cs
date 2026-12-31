using ICSharpCode.SharpZipLib;
using NPOI.SS.UserModel;
using ShoppingMall.CMS.Repository.MongoDB;
using ShoppingMall.Entity.VersionFunc;
using ShoppingMall.Enum;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business
{
    public class MpVersionFuncBusiness
    {
        #region GetInstance

        private static Lazy<MpVersionFuncBusiness> _instance = new Lazy<MpVersionFuncBusiness>(() => new MpVersionFuncBusiness());
        public static MpVersionFuncBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        MpVersionFuncRepository mpVersionFuncRep => RepositoryContainer.Resolve<MpVersionFuncRepository>();

        /// <summary>
        /// 保存权限
        /// </summary>
        /// <param name="MallIDs"></param>
        /// <param name="mpFunc"></param>
        public void Save(List<long> MallIDs, MpFuncEnum mpFunc)
        {
            var funcList = mpVersionFuncRep.GetList(o => MallIDs.Contains(o.MallID) && o.Func == mpFunc) ?? new List<MpVersionFunc>();
            var list = new List<MpVersionFunc>();
            foreach (var item in MallIDs)
            {
                if (funcList.FirstOrDefault(o => o.MallID == item) != null)
                {
                    continue;
                }
                list.Add(new MpVersionFunc
                {
                    MallID = item,
                    Func = mpFunc
                });
            }
            if (list.Count > 0)
                mpVersionFuncRep.InsertBatch(list);
        }

        /// <summary>
        /// 根据商场ID 获取商场的mp版本权限点
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public List<MpVersionFunc> GetListByMallID(long mallId)
        {
            return mpVersionFuncRep.GetList(o => o.MallID == mallId);
        }

        /// <summary>
        /// 更新权限的配置
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="mpFuncEnum"></param>
        /// <param name="isAdd"></param>
        public void UpdateFunc(long mallID, MpFuncEnum mpFuncEnum, bool isAdd) {
            var m = mpVersionFuncRep.Get(o => o.MallID == mallID && mpFuncEnum == o.Func);

            if (m == null && isAdd)
            {
                mpVersionFuncRep.Insert(new MpVersionFunc { MallID = mallID, Func = mpFuncEnum });
            }
            else if (m != null && !isAdd) {
                mpVersionFuncRep.DeleteOne(o=>o.ID==m.ID);
            }
        }

    }
}
