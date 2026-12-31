using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.OpenPlatform.Entity;
using Mc.OpenPlatform.Entity.ThirdParty;
using Mc.OpenPlatform.Service.Repository.ThirdParty;


namespace Mc.OpenPlatform.Service.ThirdParty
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
        public async Task<List<ThirdPartySysType>> GetThirdPartySysTypeAll()
        {
            var result = new List<ThirdPartySysType>();

            result = await tpsysRepAsync.GetAll();
            var lakala = result.FirstOrDefault(x => x.ID == "lakala");
            if (lakala != null)
            {
                result.Remove(lakala);
            }
            return result;
        }

        #endregion
    }
}
