using ShoppingMall.CMS.Repository.MongoDB.Custom;
using ShoppingMall.CMS.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ShoppingMall.Repository;
using System.IO;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.Entity.Custom.WeChat;
using ShoppingMall.CMS.BusinessModel.Custom.Response;
using ShoppingMall.CMS.BusinessModel.Custom.Request;
using ShoppingMall.Web.Util;
using ShoppingMall.Entity.Custom.JDAct;

namespace ShoppingMall.CMS.Business.Custom
{
    /// <summary>
    /// 加企业微信活动规则
    /// </summary>
    public class WeChatActRuleBusiness
    {
        #region GetInstance

        private static Lazy<WeChatActRuleBusiness> _instance = new Lazy<WeChatActRuleBusiness>(() => new WeChatActRuleBusiness());
        public static WeChatActRuleBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion


        #region 仓储

        /// <summary>
        /// 加企业微信活动规则仓储
        /// </summary>
        private WeChatActRuleRepository weChatActRuleRep => RepositoryContainer.Resolve<WeChatActRuleRepository>();
        
        private JDActRuleRepository jDActRuleRep => RepositoryContainer.Resolve<JDActRuleRepository>();

        #endregion

        /// <summary>
        /// 保存excel 数据
        /// </summary>
        /// <param name="fs"></param>
        /// <param name="fileExt"></param>
        /// <param name="mallID"></param>
        /// <param name="operatorID"></param>
        /// <param name="operatorName"></param>
        /// <returns></returns>
        public Result ImportExcelData(Stream fs, string fileExt, long mallID, long operatorID, string operatorName)
        {
            var result = new Result();
            IWorkbook workbook;
            if (fileExt == ".xlsx") { workbook = new XSSFWorkbook(fs); }
            else if (fileExt == ".xls") { workbook = new HSSFWorkbook(fs); }
            else { workbook = null; }
            if (workbook == null)
            {
                return result;
            }
            ISheet sheet = workbook.GetSheetAt(0);
            try
            {
                for (int i = sheet.FirstRowNum + 1; i <= sheet.LastRowNum; i++)
                {

                    string cell_uid = sheet.GetRow(i).GetCell(0) == null ? "" : sheet.GetRow(i).GetCell(0).ToString();
                    long.TryParse(cell_uid, out long uid);
                    string mobile = sheet.GetRow(i).GetCell(1) == null ? "" : sheet.GetRow(i).GetCell(1).ToString();
                    string nickName = sheet.GetRow(i).GetCell(2) == null ? "" : sheet.GetRow(i).GetCell(2).ToString();
                    if (uid <= 0 || string.IsNullOrWhiteSpace(mobile) || string.IsNullOrWhiteSpace(nickName))
                    {
                        continue;
                    }
                    weChatActRuleRep.Add(mallID, uid, mobile, nickName, operatorID, operatorName);
                }
            }
            catch (Exception ex)
            {
                result.Code = CodeEnum.Error;
                result.Message = "表数据解析错误："+ex.ToString();
            }
            return result;
        }


        /// <summary>
        /// 获取加企微参与用户列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public PageResult<List<GetWeChatActModel>> GetList(GetWeChatActRequest request)
        {
            var filter = WeChatActRuleRepository.Filter.Where(x => x.MallID == request.MallID && x.Status == Mallcoo.Lib.Enum.Status.Normal);
            if (!string.IsNullOrWhiteSpace(request.Mobile)) {
                filter &= WeChatActRuleRepository.Filter.Where(x => x.Mobile == request.Mobile);
            }
            var count = weChatActRuleRep.Count(filter);
            var sort = WeChatActRuleRepository.Sort.Descending(x => x.ID);
            var list = weChatActRuleRep.GetList(filter: filter, sort: sort, limit: request.PageSize, skip: (request.PageIndex - 1) * request.PageSize);
            var result = new PageResult<List<GetWeChatActModel>>();
            result.Count = (int)count;
            result.Data = ModelConverter.ConvertObject<List<WeChatActRule>, List<GetWeChatActModel>>(list);
            return result;
        }


        /// <summary>
        /// 删除数据
        /// </summary>
        /// <param name="mallid"></param>
        public void DelRecord(long mallid) {

            weChatActRuleRep.DeleteMany(x => x.MallID == mallid);
        }


        /// <summary>
        /// 京东外呼 保存excel 数据
        /// </summary>
        /// <param name="fs"></param>
        /// <param name="fileExt"></param>
        /// <param name="mallID"></param>
        /// <param name="operatorID"></param>
        /// <param name="operatorName"></param>
        /// <returns></returns>
        public Result ImportJDExcelData(Stream fs, string fileExt, long mallID, long operatorID, string operatorName)
        {
            var result = new Result();
            IWorkbook workbook;
            if (fileExt == ".xlsx") { workbook = new XSSFWorkbook(fs); }
            else if (fileExt == ".xls") { workbook = new HSSFWorkbook(fs); }
            else { workbook = null; }
            if (workbook == null)
            {
                return result;
            }
            ISheet sheet = workbook.GetSheetAt(0);
            try
            {
                for (int i = sheet.FirstRowNum + 1; i <= sheet.LastRowNum; i++)
                {

                    string mobile = sheet.GetRow(i).GetCell(0) == null ? "" : sheet.GetRow(i).GetCell(0).ToString();
                    if ( string.IsNullOrWhiteSpace(mobile))
                    {
                        continue;
                    }
                    jDActRuleRep.Insert(new JDActRule(mallID, mobile, operatorID,operatorName));
                }
            }
            catch (Exception ex)
            {
                result.Code = CodeEnum.Error;
                result.Message = "表数据解析错误：" + ex.ToString();
            }
            return result;
        }

    }
}
