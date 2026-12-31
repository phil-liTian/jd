using Mc.Mall.Entity;
using Mc.MPUserIdentity.ContractModel;
using Mc.MPUserIdentity.Repository;
using Mc.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MPUserIdentity.Business
{
    /// <summary>
    /// 数据字段服务
    /// </summary>
    public class BasicDataBiz
    {
        BasicDataRepo basicDataRepo
        {
            get { return RepositoryContainer.Resolve<BasicDataRepo>(); }
        }
        /// <summary>
        /// 获取隐私字段配置
        /// </summary>
        /// <returns></returns>
        public List<BasicDataModel> GetSensitiveFieldList(List<int> checkedList = null)
        {
            var basicData = basicDataRepo.GetSensitiveFieldList();
            var result = ModelConverter.ConvertObject<List<BasicData>, List<BasicDataModel>>(basicData);
            if (checkedList != null && checkedList.Count > 0)
            {
                result.ForEach(item =>
                {
                    item.Checked = checkedList.Contains(Convert.ToInt32(item.Code));
                });
            }

            return result;
        }

        /// <summary>
        /// 获取数据控制配置
        /// </summary>
        /// <returns></returns>
        public List<BasicDataModel> GetDataControleList(List<int> checkedList = null)
        {
            var basicData = basicDataRepo.GetDataControleList();
            var baqsicIds = basicData.Select(x => x.ID).ToList();
            if (baqsicIds.Count == 0)
            {
                return new List<BasicDataModel>();
            }
            var childData = basicDataRepo.GetChildren(baqsicIds);
            var result = ModelConverter.ConvertObject<List<BasicData>, List<BasicDataModel>>(basicData);
            foreach (var model in result)
            {
                model.ChildList = ModelConverter.ConvertObject<List<BasicData>, List<BasicDataModel>>(childData.Where(x => x.ParentID == model.ID).ToList());
            }
            if (checkedList != null && checkedList.Count > 0)
            {
                result.ForEach(item =>
                {
                    item.Checked = checkedList.Contains(Convert.ToInt32(item.Code));
                    if (item.ChildList != null && item.ChildList.Count > 0)
                    {
                        item.ChildList.ForEach(child =>
                        {
                            child.Checked = checkedList.Contains(Convert.ToInt32(child.Code));
                        });
                    }
                });
            }
            return result;
        }

        /// <summary>
        /// 通过code查询
        /// </summary>
        /// <param name="code"></param>
        /// <returns></returns>
        public List<BasicDataModel> GetBasicDataByCode(string code)
        {

            var list = basicDataRepo.GetListByCode(code);
            var result = ModelConverter.ConvertObject<List<BasicData>, List<BasicDataModel>>(list);
            return result;
        }
    }
}
