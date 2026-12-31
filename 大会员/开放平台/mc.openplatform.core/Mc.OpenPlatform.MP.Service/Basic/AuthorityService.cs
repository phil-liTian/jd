using Mc.OpenPlatform.Entity;
using Mc.OpenPlatform.MP.Code;
using Mc.OpenPlatform.MP.ContractModel;
using Mc.OpenPlatform.MP.ContractModel.DTO.Basic;
using Mc.OpenPlatform.MP.Repository;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.MP.Service.Basic
{
    /// <summary>
    /// 权限管理服务
    /// </summary>
    public class AuthorityService
    {
        #region 初始化

        /// <summary>
        /// 权限表--异步仓储
        /// </summary>
        private AuthorityRepositoryAsync aRepAsync
        {
            get { return RepositoryContainer.Resolve<AuthorityRepositoryAsync>(); }
        }

        /// <summary>
        /// 权限分类--异步仓储
        /// </summary>
        private AuthorityClassifyRepositoryAsync acRepAsync
        {
            get { return RepositoryContainer.Resolve<AuthorityClassifyRepositoryAsync>(); }
        }

        /// <summary>
        /// 开发者权限-异步仓储
        /// </summary>
        private DeveloperAuthorityRepositoryAsync daRepAsync
        {
            get { return RepositoryContainer.Resolve<DeveloperAuthorityRepositoryAsync>(); }
        }

        #endregion

        #region 新增权限分类

        /// <summary>
        /// 新增权限分类
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<MPResponse<long>> AddAuthorityClassify(AddAuthorityClassifyParam param)
        {
            #region 入参验证

            var result = new MPResponse<long>();
            if (string.IsNullOrWhiteSpace(param.ACName))
            {
                result.Code = MPCode.NotEmptyAuthorityClassifyName;
                result.Message = result.Code.Description();
                return result;
            }

            if (await acRepAsync.GetByName(param.ACName.Trim()) > 0)
            {
                result.Code = MPCode.AuthorityClassifyNameExist;
                result.Message = result.Code.Description();
                return result;
            }

            #endregion

            #region 数据处理

            var ac = new AuthorityClassify();
            ac.CreateID = param.OperatingID;
            ac.CreateName = param.OperatingName;
            ac.CreateTime = DateTime.Now;
            ac.Level = 0;
            ac.Name = param.ACName;
            await acRepAsync.Add(ac);

            result.Code = MPCode.Success;
            result.Message = "新增" + result.Code.Description();
            result.Data = ac.ID;

            #endregion

            return result;
        }

        #endregion

        #region 修改权限分类

        /// <summary>
        /// 修改权限分类
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<MPResponse> UpdateAuthorityClassify(UpdateAuthorityClassifyParam param)
        {
            #region 入参验证

            var result = new MPResponse();

            if (param.ACID < 1)
            {
                result.Code = MPCode.ParamsError;
                result.Message = result.Code.Description();
                return result;
            }

            if (string.IsNullOrWhiteSpace(param.ACName))
            {
                result.Code = MPCode.NotEmptyAuthorityClassifyName;
                result.Message = result.Code.Description();
                return result;
            }

            if (await acRepAsync.GetByName(param.ACName.Trim()) > 0)
            {
                result.Code = MPCode.AuthorityClassifyNameExist;
                result.Message = result.Code.Description();
                return result;
            }

            #endregion

            #region 数据处理

            var ac = new AuthorityClassify();
            ac.ID = param.ACID;
            ac.UpdateID = param.OperatingID;
            ac.UpdateName = param.OperatingName;
            ac.UpdateTime = DateTime.Now;
            ac.Name = param.ACName;
            await acRepAsync.Modify(ac);

            result.Code = MPCode.Success;
            result.Message = "修改" + result.Code.Description();

            #endregion

            return result;
        }

        #endregion

        #region 删除权限分类

        /// <summary>
        /// 删除权限分类
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<MPResponse> DeleteAuthorityClassify(DeleteAuthorityClassifyParam param)
        {
            #region 入参验证

            var result = new MPResponse();

            if (param.ACID < 1)
            {
                result.Code = MPCode.ParamsError;
                result.Message = result.Code.Description();
                return result;
            }

            //获取此权限分类下的所有权限数据
            var AuthorityList = await aRepAsync.GetAll(param.ACID);
            //判断权限分类下是否存在权限数据
            if (AuthorityList != null && AuthorityList.Count > 0)
            {
                result.Code = MPCode.Fail;
                result.Message = string.Format("删除{0}，请先删除此权限分类下的权限再删除权限分类！", result.Code.Description()); ;
                return result;
            }

            #endregion

            //删除权限分类
            await acRepAsync.Delete(param.ACID, param.OperatingID, param.OperatingName);
            result.Code = MPCode.Success;
            result.Message = "删除" + result.Code.Description();
            return result;
        }

        #endregion

        #region 获取所有权限分类

        /// <summary>
        /// 获取所有权限分类
        /// </summary>
        /// <returns></returns>
        public async Task<MPResponse<List<GetAuthorityClassifyAllModel>>> GetAuthorityClassifyAll()
        {
            var result = new MPResponse<List<GetAuthorityClassifyAllModel>>();
            result.Code = MPCode.Success;
            result.Message = result.Code.Description();

            result.Data = new List<GetAuthorityClassifyAllModel>();
            GetAuthorityClassifyAllModel entity;
            //获得所有权限分类数据
            var AuthorityClassifyList = await acRepAsync.GetAll();
            foreach (var item in AuthorityClassifyList)
            {
                entity = new GetAuthorityClassifyAllModel();
                entity.ACID = item.ID;
                entity.ACName = item.Name;
                result.Data.Add(entity);
            }

            return result;
        } 

        #endregion

        #region 获取所有权限分类与权限

        /// <summary>
        /// 获取所有权限分类与权限
        /// </summary>
        /// <returns></returns>
        public async Task<MPResponse<List<GetAuthorityClassifyAndAuthorityModel>>> GetAuthorityClassifyAndAuthority()
        {
            var result = new MPResponse<List<GetAuthorityClassifyAndAuthorityModel>>();
            result.Code = MPCode.Success;
            result.Message = result.Code.Description();

            //获得所有权限分类数据
            var AuthorityClassifyList = await acRepAsync.GetAll();
            //判断是否存在权限分类数据
            if (AuthorityClassifyList == null || AuthorityClassifyList.Count == 0)
            {
                return result;
            }

            result.Data = new List<GetAuthorityClassifyAndAuthorityModel>();
            GetAuthorityClassifyAndAuthorityModel model;
            Authority_GetAuthorityClassifyAndAuthority entity;
            foreach (var item0 in AuthorityClassifyList)
            {
                model = new GetAuthorityClassifyAndAuthorityModel();
                model.ACID = item0.ID;
                model.ACName = item0.Name;
                //获取权限分类下所有的权限
                var AuthorityList = await aRepAsync.GetAll(item0.ID);
                foreach (var item1 in AuthorityList)
                {
                    entity = new Authority_GetAuthorityClassifyAndAuthority();
                    entity.AuthID = item1.ID;
                    entity.AuthName = item1.Name;
                    entity.APIName = item1.APIName;
                    entity.APIDesc = item1.APIDesc;
                    entity.IsRedirect = item1.IsRedirect;

                    model.AuthorityList.Add(entity);
                }

                result.Data.Add(model);
            }

            return result;
        }

        #endregion

        #region 新增权限

        /// <summary>
        /// 新增权限
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<MPResponse<long>> AddAuthority(AddAuthorityParam param)
        {
            #region 入参验证

            var result = new MPResponse<long>();

            if (param.ACID < 1)
            {
                result.Code = MPCode.ParamsError;
                result.Message = result.Code.Description();
                return result;
            }

            if (string.IsNullOrWhiteSpace(param.AuthName))
            {
                result.Code = MPCode.NotEmptyAuthorityName;
                result.Message = result.Code.Description();
                return result;
            }

            if (string.IsNullOrWhiteSpace(param.APIName))
            {
                result.Code = MPCode.NotEmptyAPIName;
                result.Message = result.Code.Description();
                return result;
            }

            if (await aRepAsync.GetByAPIName(param.APIName.Trim()) != null)
            {
                result.Code = MPCode.APINameExist;
                result.Message = result.Code.Description();
                return result;
            }

            #endregion

            #region 数据处理

            var auth = new Authority();
            auth.AuthorityClassifyID = param.ACID;
            auth.Name = param.AuthName;
            auth.APIDesc = param.APIDesc;
            auth.APIName = param.APIName.ToLower();
            auth.IsRedirect = param.IsRedirect;
            auth.UpdateID = param.OperatingID;
            auth.UpdateName = param.OperatingName;
            auth.UpdateTime = DateTime.Now;            
            await aRepAsync.Add(auth);

            result.Code = MPCode.Success;
            result.Message = "新增" + result.Code.Description();
            result.Data = auth.ID;

            #endregion

            return result;
        }

        #endregion

        #region 修改权限

        /// <summary>
        /// 修改权限
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<MPResponse> UpdateAuthority(UpdateAuthorityParam param)
        {
            #region 入参验证

            var result = new MPResponse();

            if (param.AuthID < 1)
            {
                result.Code = MPCode.ParamsError;
                result.Message = result.Code.Description();
                return result;
            }

            if (param.ACID < 1)
            {
                result.Code = MPCode.NotEmptyAuthorityClassifyName;
                result.Message = result.Code.Description();
                return result;
            }

            if (string.IsNullOrWhiteSpace(param.AuthName))
            {
                result.Code = MPCode.NotEmptyAuthorityName;
                result.Message = result.Code.Description();
                return result;
            }

            if (string.IsNullOrWhiteSpace(param.APIName))
            {
                result.Code = MPCode.NotEmptyAPIName;
                result.Message = result.Code.Description();
                return result;
            }

            var authority = await aRepAsync.GetByAPIName(param.APIName.Trim());
            if (authority != null && authority.ID != param.AuthID)
            {
                result.Code = MPCode.APINameExist;
                result.Message = result.Code.Description();
                return result;
            }

            #endregion

            #region 数据处理

            var auth = new Authority();
            auth.ID = param.AuthID;
            auth.AuthorityClassifyID = param.ACID;
            auth.APIDesc = param.APIDesc;
            auth.Name = param.AuthName;
            auth.APIName = param.APIName.ToLower();
            auth.IsRedirect = param.IsRedirect;
            auth.UpdateID = param.OperatingID;
            auth.UpdateName = param.OperatingName;
            auth.UpdateTime = DateTime.Now;
            await aRepAsync.Modify(auth);

            result.Code = MPCode.Success;
            result.Message = "修改" + result.Code.Description();

            #endregion

            return result;
        }

        #endregion

        #region 删除权限

        /// <summary>
        /// 删除权限
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<MPResponse> DeleteAuthority(DeleteAuthorityParam param)
        {
            #region 入参验证

            var result = new MPResponse();

            if (param.AuthID < 1)
            {
                result.Code = MPCode.ParamsError;
                result.Message = result.Code.Description();
                return result;
            }
            //查询开发者权限数据
            var DIfoList = await daRepAsync.GetAllByAuthID(param.AuthID);
            if (DIfoList != null && DIfoList.Count > 0)
            {
                result.Code = MPCode.Fail;
                result.Message = string.Format("删除{0}，请先删除开发者对此权限的关联！", result.Code.Description());
                return result;
            }

            #endregion

            //删除权限
            await aRepAsync.Delete(param.AuthID, param.OperatingID, param.OperatingName);
            result.Code = MPCode.Success;
            result.Message = "删除" + result.Code.Description();
            return result;
        } 

        #endregion
    }
}
