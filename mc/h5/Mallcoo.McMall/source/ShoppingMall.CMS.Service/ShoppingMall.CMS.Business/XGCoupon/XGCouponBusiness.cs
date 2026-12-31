using Mc.MPUserIdentity.ContractModel;
using MongoDB.Driver;
using ShoppingMall.CMS.Business.DownLoad;
using ShoppingMall.CMS.Business.Export.ExcelHelper;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Api.Pgae;
using ShoppingMall.CMS.BusinessModel.ExcelModel;
using ShoppingMall.CMS.BusinessModel.XGCoupon;
using ShoppingMall.CMS.Repository;
using ShoppingMall.CMS.Repository.MongoDB;
using ShoppingMall.Entity.XGCoupon;
using ShoppingMall.Enum;
using ShoppingMall.General.Kuaidi100.SDK.Request;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business.XGCoupon
{
    /// <summary>
    /// 西瓜券相关
    /// </summary>
    public class XGCouponBusiness
    {
        #region GetInstance

        private static Lazy<XGCouponBusiness> _instance = new Lazy<XGCouponBusiness>(() => new XGCouponBusiness());
        public static XGCouponBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        #region 仓储
        private XGCouponPutInRepository xgCouponPutInRepo => RepositoryContainer.Resolve<XGCouponPutInRepository>();

        private XGCouponDetailRepository xgCouponDetailRepo => RepositoryContainer.Resolve<XGCouponDetailRepository>();

        /// <summary>
        /// 积分商城下载中心 导出任务表
        /// </summary>
        private static DownLoadTaskRepositoryAsync DownLoadTaskRep => RepositoryContainer.Resolve<DownLoadTaskRepositoryAsync>();

        #endregion

        /// <summary>
        /// 获取列表
        /// </summary>
        /// <param name="page"></param>
        /// <returns></returns>
        public Page<XGCouponPutIn> GetList(GetXGCouponPutInRequest request)
        {
            var pageData = new Page<XGCouponPutIn>();
            var data = xgCouponPutInRepo.GetDataList(request.CouponCode, request.CouponName, request.PutInCode, request.Brand, request.PageIndex, request.PageSize);
            pageData.Data = data.Item1;
            pageData.Count = data.Item2;
            return pageData;
        }

        /// <summary>
        /// 导出
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public async Task<Result> Export(long id, string uploadUrl, string uploadBaseKey, CMSUserSModel user)
        {
            var xgCouponPutIn = xgCouponPutInRepo.Get(x => x.ID == id && x.Status == Mallcoo.Lib.Enum.Status.Normal);
            if (xgCouponPutIn == null)
            {
                return Result.Error(CodeEnum.ParamError, "参数错误，未查询到投放记录");
            }
            var couponDetailList = xgCouponDetailRepo.GetList(x => x.XGPutInID == xgCouponPutIn.ID && x.Status == Mallcoo.Lib.Enum.Status.Normal);
            List<XGCouponDetailExcelModel> excelData = new List<XGCouponDetailExcelModel>();
            
            var downloadType = DownLoadType.XGCoupon;
            var exportExcel = await DownLoadBusiness.GetInstance.CreateDownLoadTask(0, 0, user.ID, user.Name, downloadType, DownLoadStatus.ExportIn);
            var excelUtils = new ExcelUtils<XGCouponDetailExcelModel>();
            excelUtils.SetHeaderForAuto();
            int rowIndex = 1;
            foreach (var item in couponDetailList)
            {
                var entity = new XGCouponDetailExcelModel
                {
                    CouponCode = xgCouponPutIn.CouponCode,
                    CouponName = xgCouponPutIn.CouponName,
                    PutInCode = xgCouponPutIn.PutInCode,
                    VCode = item.VCode
                };
                excelUtils.SetRowForAuto(rowIndex, entity);
                rowIndex++;
            }
            var nowTime = DateTime.Now;
            
            string tempFilePath = AppDomain.CurrentDomain.BaseDirectory + nowTime.ToString("yyyyMMdd") + "/XGCoupon/" + user.ID + "/" + Guid.NewGuid().ToString("N") + "/";
            string fileName = xgCouponPutIn.PutInCode+ ".xlsx";
            excelUtils.WriteToFile(tempFilePath, fileName);
            //将生成的多个文件打包成一个压缩包并上传到文件服务器上
            var downloadUrl = DownLoadBusiness.GetInstance.ZipAndUploadNew(uploadUrl, user.ID, tempFilePath, uploadBaseKey, nowTime, "order");

            //将导出任务置为成功
            await DownLoadTaskRep.ExportSuccess(exportExcel.ID, downloadUrl, downloadType);
            try
            {
                //删除临时目录
                System.IO.Directory.Delete(tempFilePath, true);
            }
            catch (Exception)
            {

            }
            return Result.Success();

        }

        /// <summary>
        /// 确认投放
        /// </summary>
        /// <param name="id"></param>
        /// <param name="currentCMSUser"></param>
        /// <returns></returns>
        public Result Confirm(long id, CMSUserSModel currentCMSUser)
        {
            xgCouponPutInRepo.UpdateOne(x => x.ID == id && x.PutInStatus == 1, x => x.Set(t => t.PutInStatus, 2)
            .Set(t => t.UpdateTime, DateTime.Now).Set(t=>t.UpdateID,currentCMSUser.ID).Set(t=>t.Updator, currentCMSUser.Name));
            return Result.Success();
        }
    }
}
