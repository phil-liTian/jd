using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.Mall.MP.Repository;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.MP.Business
{
    /// <summary>
    /// 基础数据业务
    /// </summary>
    public static class BasicDataDict
    {
        #region 基础数据仓储
        private static BasicDataRepo basicDataRepo
        {
            get
            {
                return RepositoryContainer.Resolve<BasicDataRepo>();
            }
        }
        #endregion

        #region 查询区域下所有子项数据
        /// <summary>
        /// 返回区域下所有子项数据
        /// </summary>
        /// <returns></returns>
        public static async Task<List<BasicData>> GetBasicDataList(string code)
        {
            return await basicDataRepo.GetBasicDataList(code:code);
        }
        #endregion

        #region 返回html
        /// <summary>
        /// 返回区域html
        /// </summary>
        /// <param name="isHead">是否需要表头</param>
        /// <param name="defaultTxt">默认表头【不填为请选择】</param>
        /// <param name="selectVal">选中的数据</param>
        /// <returns></returns>
        public async static Task<string> GetBasicDictOptions(string code, bool isHead = true, string defaultTxt = null, string selectVal = null)
        {
            StringBuilder result = new StringBuilder();
            if (isHead)
            {
                string content = defaultTxt ?? "请选择";
                result.AppendLine(string.Format("<option value =\"{0}\">{1}</option>", "", content));
            }
            //获取列表
            var list = await basicDataRepo.GetBasicDataList(code: code);
            foreach (var it in list)
            {
                var isSelected =string.IsNullOrEmpty(selectVal)==false && it.Code == selectVal ? "selected" : "";

                result.AppendLine(string.Format("<option {0} value =\"{1}\" >{2}</option>", isSelected, it.Code, it.Name));
            }

            return result.ToString();
        }
        #endregion

    }
}
