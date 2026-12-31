using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.Mall.Repository;
using Mc.Mall.Service.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Service
{
    /// <summary>
    /// 基础数据
    /// </summary>
    public class BasicDataService
    {
        #region 基础数据仓储
        private static BasicDataRepo basicDataRepo
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<BasicDataRepo>(); }
        }
        #endregion



        #region 返回html
        /// <summary>
        /// 返回区域html
        /// </summary>
        /// <param name="code"></param>
        /// <param name="isHead">是否需要表头</param>
        /// <param name="defaultTxt">默认表头【不填为请选择】</param>
        /// <param name="selectVal">选中的数据</param>
        /// <returns></returns>
        public async static Task<BasicDataResponse> GetBasicDictOptions(BasicDataType code, bool isHead = true, string defaultTxt = null, string selectVal = null)
        {
            BasicDataResponse basicDataResponse = new BasicDataResponse();
            StringBuilder result = new StringBuilder();
            var resultCode = 1;
            var message = "";
            try
            {
                if (isHead)
                {
                    string content = defaultTxt ?? "请选择";
                    result.AppendLine(string.Format("<option value =\"{0}\">{1}</option>", "", content));
                }
                //获取列表
                var list = await basicDataRepo.GetBasicDataList(code: ((int)code).ToString());
                foreach (var it in list)
                {
                    var isSelected = string.IsNullOrEmpty(selectVal) == false && it.Code == selectVal ? "selected" : "";

                    result.AppendLine(string.Format("<option {0} value =\"{1}\" >{2}</option>", isSelected, it.Code, it.Name));
                }
            }
            catch (Exception  e) {
                resultCode = -1;
                message = e.Message;
            }

            basicDataResponse.Code = resultCode;
            basicDataResponse.Data = result.ToString();
            basicDataResponse.Message = message;

            return basicDataResponse;
        }
        #endregion

        /// <summary>
        /// 根据分类code查列表
        /// </summary>
        /// <param name="code"></param>
        /// <param name="isNormal"></param>
        /// <returns></returns>
        public async static Task<BasicDataListResponse> GetBasicDataList(string code, bool isNormal = true)
        {
            var result = new BasicDataListResponse();
            var res= await basicDataRepo.GetList(code, isNormal);
            var modelList = ModelConvertJson.ConvertModel<List<Mc.Mall.Entity.BasicData>, List<Mc.Mall.Service.ContractModel.BasicData>>(res);
            result.Code = 1;
            result.Data = modelList;
            return result;
        }

    }
}
