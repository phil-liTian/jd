using Mc.OpenPlatform.Entity;
using Mc.OpenPlatform.Entity.ThirdParty;
using Mc.OpenPlatform.MP.Code;
using Mc.OpenPlatform.MP.ContractModel;
using Mc.OpenPlatform.MP.Repository.ThirdParty;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.MP.Service.ThirdParty
{
    public class ThirdPartySysTypeService
    {
        #region 初始化

        /// <summary>
        /// 商场信息-异步仓储
        /// </summary>
        private ThirdPartySysTypeRepositoryAsync tpsysRepAsync
        {
            get { return RepositoryContainer.Resolve<ThirdPartySysTypeRepositoryAsync>(); }
        }

        #endregion

        #region 获取所有第三方系统类型

        /// <summary>
        /// 获取所有第三方系统类型
        /// </summary>
        /// <returns></returns>
        public async Task<MPResponse<List<ThirdPartySysType>>> GetThirdPartySysTypeAll()
        {
            var result = new MPResponse<List<ThirdPartySysType>>();
            result.Code = MPCode.Success;
            result.Message = result.Code.Description();
            result.Data = await tpsysRepAsync.GetAll();
            var lakala = result.Data.FirstOrDefault(x => x.ID == "lakala");
            if (lakala != null)
            {
                result.Data.Remove(lakala);
            }
            return result;
        }

        #endregion

        #region 判断第三方系统类型是否已经存在
        /// <summary>
        /// 判断id是否存在
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<bool> IsExists(string id)
        {
            return await tpsysRepAsync.IsExists(id: id.ToLower());
        }
        #endregion

        #region 通过ID查询
        /// <summary>
        /// 通过ID查询
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<ThirdPartySysType> GetByID(string id)
        {
            return await tpsysRepAsync.GetAsync(id: id.ToLower());
        }

        #endregion 

        #region 新增
        /// <summary>
        /// 新增第三方商户类型
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task Insert_Async(string id, string name)
        {
            var entity = new ThirdPartySysType();
            entity.ID = id.ToLower();
            entity.Name = name;
            await tpsysRepAsync.Insert_Async(entity: entity);
        }

        /// <summary>
        /// 修改
        /// </summary>
        /// <param name="id"></param>
        /// <param name="name"></param>
        /// <returns></returns>
        public async Task Modify_Async(string id, string name)
        {
            var entity = new ThirdPartySysType();
            entity.ID = id.ToLower();
            entity.Name = name;
            await tpsysRepAsync.Modify_Async(entity: entity);
        }

        #endregion 

    }
}
