using Mc.OpenPlatform.MP.ContractModel;
using Mc.OpenPlatform.MP.Code;
using Mc.OpenPlatform.MP.ContractModel.DTO.ThirdParty;
using Mc.OpenPlatform.MP.Repository;
using Mc.OpenPlatform.MP.Repository.ThirdParty;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.OpenPlatform.Entity;
using Mc.OpenPlatform.MP.Repository.Shared;

namespace Mc.OpenPlatform.MP.Service.ThirdParty
{
    /// <summary>
    /// 第三方商户编号服务
    /// </summary>
    public class ThirdPartyShopCodeService
    {
        #region 初始化

        /// <summary>
        /// 第三方商户编号
        /// </summary>
        private ThirdPartyShopCodeRepositoryAsync tpscrAsync
        {
            get { return RepositoryContainer.Resolve<ThirdPartyShopCodeRepositoryAsync>(); }
        }

        /// <summary>
        /// 商户信息-异步仓储
        /// </summary>
        private ShopRepositoryAsync shopRepAsync
        {
            get { return RepositoryContainer.Resolve<ShopRepositoryAsync>(); }
        }

        /// <summary>
        /// 第三方系统类型-异步仓储
        /// </summary>
        private ThirdPartySysTypeRepositoryAsync tpRepAsync
        {
            get { return RepositoryContainer.Resolve<ThirdPartySysTypeRepositoryAsync>(); }
        }

        /// <summary>
        /// 开发者-异步仓储
        /// </summary>
        private DeveloperInfoRepositoryAsync drRepAsync
        {
            get { return RepositoryContainer.Resolve<DeveloperInfoRepositoryAsync>(); }
        }

        /// <summary>
        /// 后台日志记录-异步仓储
        /// </summary>
        private MPOperatingLogRepositoryAsync mplogRepAsync
        {
            get { return RepositoryContainer.Resolve<MPOperatingLogRepositoryAsync>(); }
        }

        #endregion

        #region 后台分页查询

        /// <summary>
        /// 开发者信息后台分页查询
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<MPResponse<List<GetThirdPartyShopCodeListModel>>> GetPageList_MP(GetThirdPartyShopCodeListParam param)
        {
            var result = new MPResponse<List<GetThirdPartyShopCodeListModel>>();
            result.Code = MPCode.Success;
            result.Message = result.Code.Description();

            var data = await tpscrAsync.GetList_MP(param, param.PageSize, param.PageIndex);

            //获取商户集合
            var shopList = await shopRepAsync.GetAll(param.MallID);

            //获取第三方系统类型
            var tpList = await tpRepAsync.GetAll();

            //获取开发者
            var drerpList = await drRepAsync.GetDeveloperInfoList();

            result.Data = Mc.Util.ModelConverter.ConvertObject<List<ThirdPartyShopCode>, List<GetThirdPartyShopCodeListModel>>(data.Item1);

            //循环补全商户名称 
            foreach (var item in result.Data)
            {
                foreach (var shop in shopList)
                {
                    if (item.ShopID == shop.ID)
                    {
                        item.ShopName = shop.Name;
                    }
                }
            }

            //循环补全开发者名称
            foreach (var item in result.Data)
            {
                foreach (var dev in drerpList)
                {
                    if (item.DevID == dev.ID)
                    {
                        item.DevName = dev.Name;
                    }
                }
            }

            //循环补全外部名称
            foreach (var item in result.Data)
            {
                foreach (var type in tpList)
                {
                    if (item.TPSTID == type.ID)
                    {
                        item.TPSTName = type.Name;
                    }
                }
            }

            result.Count = data.Item2;
            return result;
        }
        #endregion

        #region 查询库中是否存在

        /// <summary>
        /// 查询库中是否存在
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<List<GetThirdPartyShopCodeListModel>> GetListExist(GetThirdPartyShopCodeListParam param)
        {
            var result = new MPResponse<List<GetThirdPartyShopCodeListModel>>();
            result.Code = MPCode.Success;
            result.Message = result.Code.Description();

            var list = await tpscrAsync.GetListExist(param);

            var resList = Mc.Util.ModelConverter.ConvertObject<List<ThirdPartyShopCode>, List<GetThirdPartyShopCodeListModel>>(list);

            //获取商户集合
            var shopList = await shopRepAsync.GetAll(param.MallID);

            // 循环补全商户名称
            foreach (var item in resList)
            {
                foreach (var shop in shopList)
                {
                    if (item.ShopID == shop.ID)
                    {
                        item.ShopName = shop.Name;
                    }
                }
            }

            return resList;
        }
        #endregion

        #region 新增

        /// <summary>
        /// 新增
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<MPResponse> AddThirdPartyShopCode(ThirdPartyShopCode entity)
        {
            #region 入参验证

            var result = new MPResponse();

            if (entity.MallID < 1)
            {
                result.Code = MPCode.ParamsError;
                result.Message = result.Code.Description();
                return result;
            }
            if (string.IsNullOrWhiteSpace(entity.ThirdPartyCode))
            {
                result.Code = MPCode.ParamsError;
                result.Message = "第三方商户代码为空!";
                return result;
            }

            #endregion

            #region 数据处理

            await tpscrAsync.Add(entity);

            if (entity.ID < 1)
            {
                result.Code = MPCode.Fail;
                result.Message = "新增失败" + result.Code.Description();
                return result;
            }

            result.Code = MPCode.Success;
            result.Message = "新增" + result.Code.Description();
            return result;

            #endregion
        }

        #endregion

        #region 修改
        public async Task<MPResponse> UpdateThirdPartyShopCode(GetThirdPartyShopCodeListParam param)
        {
            #region 入参验证

            var result = new MPResponse();

            if (param.ID < 1 || param.MallID < 1 || param.ShopID < 1)
            {
                result.Code = MPCode.ParamsError;
                result.Message = result.Code.Description();
                return result;
            }
            if (string.IsNullOrWhiteSpace(param.ThirdPartyCode))
            {
                result.Code = MPCode.ParamsError;
                result.Message = "第三方商户代码为空!";
                return result;
            }

            #endregion

            #region 数据处理

            var entity = new ThirdPartyShopCode();
            entity.ID = param.ID;
            entity.MallID = param.MallID;
            entity.ShopID = param.ShopID;
            entity.ThirdPartyCode = param.ThirdPartyCode.Trim();
            entity.DevID = param.DevID;
            entity.UpdateID = param.UpdateID;
            entity.UpdateName = param.UpdateName;
            entity.UpdateTime = param.UpdateTime;

            await tpscrAsync.Modify(entity.ID,entity);

            result.Code = MPCode.Success;
            result.Message = "修改" + result.Code.Description();
            return result;

            #endregion
        }

        #endregion

        #region 修改--给定制提供
        public async Task<MPResponse> UpdateThirdParty(GetThirdPartyShopCodeListParam param)
        {
            #region 入参验证

            var result = new MPResponse();

            if (param.MallID < 1 || param.ShopID < 1 || param.DevID <1)
            {
                result.Code = MPCode.ParamsError;
                result.Message = result.Code.Description();
                return result;
            }
            if (string.IsNullOrWhiteSpace(param.ThirdPartyCode))
            {
                result.Code = MPCode.ParamsError;
                result.Message = "第三方商户代码为空!";
                return result;
            }

            #endregion

            var list = await tpscrAsync.GetListExist(new GetThirdPartyShopCodeListParam() { MallID = param.MallID, ShopID = param.ShopID, DevID = param.DevID, IsInline = param.IsInline });
            if (list == null || list.Count <= 0)
            {
                result.Code = MPCode.ParamsError;
                result.Message = "没找到相关记录!";
                return result;
            }

            #region 数据处理

            var entity = list[0];
            entity.ThirdPartyCode = param.ThirdPartyCode.Trim();
            entity.UpdateID = param.UpdateID;
            entity.UpdateName = param.UpdateName;
            entity.UpdateTime = param.UpdateTime;

            await tpscrAsync.Modify(entity.ID, entity);

            result.Code = MPCode.Success;
            result.Message = "修改" + result.Code.Description();
            return result;

            #endregion
        }

        #endregion

        #region 批量修改
        public async Task<MPResponse> UpdateAllThirdPartyShopCode(GetThirdPartyShopCodeListParam param)
        {
            #region 入参验证

            var result = new MPResponse();

            if (param.MallID < 1)
            {
                result.Code = MPCode.ParamsError;
                result.Message = result.Code.Description();
                return result;
            }
            if (string.IsNullOrWhiteSpace(param.ThirdPartyCode))
            {
                result.Code = MPCode.ParamsError;
                result.Message = "第三方商户代码为空!";
                return result;
            }

            #endregion

            #region 数据处理

            var entity = new ThirdPartyShopCode();
            entity.ID = param.ID;
            entity.MallID = param.MallID;
            entity.ShopID = param.ShopID;
            entity.IsInline = param.IsInline == "1" ? true : false;
            entity.ThirdPartyCode = param.ThirdPartyCode;
            entity.DevID = param.DevID;
            entity.TPSTID = param.TPSTID;
            entity.UpdateID = param.UpdateID;
            entity.UpdateName = param.UpdateName;
            entity.UpdateTime = DateTime.Now;

            await tpscrAsync.UpdateByQueryCondition(entity);

            result.Code = MPCode.Success;
            result.Message = "修改" + result.Code.Description();
            return result;

            #endregion
        }

        #endregion

        #region 删除

        public async Task<MPResponse> DeleteThirdPartyShopCode(GetThirdPartyShopCodeListParam param)
        {
            var result = new MPResponse();

            if (param.ID < 1 || param.MallID < 1)
            {
                result.Code = MPCode.ParamsError;
                result.Message = result.Code.Description();
                return result;
            }

            var entity = new ThirdPartyShopCode();
            entity.ID = param.ID;
            entity.MallID = param.MallID;
            entity.UpdateID = param.UpdateID;
            entity.UpdateName = param.UpdateName;
            entity.UpdateTime = DateTime.Now;

            var res = await tpscrAsync.Delete(entity.ID,entity);
            if (res)
            {
                result.Code = MPCode.Success;
                result.Message = "删除" + result.Code.Description();
            }
            else {
                result.Code = MPCode.Fail;
                result.Message = "删除" + result.Code.Description();
            }
            
            return result;
        }

        #endregion

        #region 批量删除

        public async Task<MPResponse> DeleteAllThirdPartyShopCode(GetThirdPartyShopCodeListParam param)
        {
            var result = new MPResponse();

            if (param.MallID < 1)
            {
                result.Code = MPCode.ParamsError;
                result.Message = result.Code.Description();
                return result;
            }
            //先查询
            var data = await tpscrAsync.GetList_MP(param, 999999, 1);
            //后遍历删除
            foreach (var item in data.Item1)
            {
                item.UpdateID = param.UpdateID;
                item.UpdateName = param.UpdateName;
                item.UpdateTime = DateTime.Now;
                var res = await tpscrAsync.Delete(item.ID,item);
            }
            result.Code = MPCode.Success;
            result.Message = "批量删除" + result.Code.Description();

            return result;
        }

        #endregion
    }
}
