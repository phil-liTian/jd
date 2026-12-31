using Mc.Mall.Code;
using Mc.Mall.Repository;
using Mc.Mall.Service.ContractModel;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Service
{
    public class CmbchinaService
    {
        #region 初始化
        private static CmbchinaAppAuthRepo repo
        {
            get
            {
                return RepositoryContainer.Resolve<CmbchinaAppAuthRepo>();
            }
        }
        #endregion

        /// <summary>
        /// 获取招商银行授权信息
        /// </summary>
        public static async Task<ResponseModel<CmbchinaAuthInfoModel>> GetAuthInfo(CommonRequest request)
        {
            var res = new ResponseModel<CmbchinaAuthInfoModel>();
            try
            {
                var model = await repo.GetAsync(t => t.MallID == request.MallID & t.Status == Enum.Status.Normal);
                if (model == null)
                {
                    res.Code = (int)CodeEnum.Fail;
                    res.Message = "找不到数据";
                    return res;
                }

                res.Data = new CmbchinaAuthInfoModel
                {
                    MallID = model.MallID,
                    AppID = model.AppID,
                    AppSecrect = model.AppSecrect
                };
            }
            catch (Exception ex)
            {
                res.Code = (int)CodeEnum.Error;
                res.Message = "异常：" + ex.Message;
            }
            return res;

        }
    }
}
