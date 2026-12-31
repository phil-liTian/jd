using Mc.Mall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MPUserIdentity.Repository
{
    /// <summary>
    /// 数据字典仓储服务
    /// </summary>
    public class BasicDataRepo : BaseRepo_SP_Mall_Mongo<BasicData, long>
    {
        /// <summary>
        /// 隐私字段父级Code
        /// </summary>
        private const string SENSITIVEFIELDPARENTCODE = "17";
        /// <summary>
        /// 数据控制父级Code
        /// </summary>
        private const string DATACONTROLESYSTEMDPARENTCODE = "18";
        /// <summary>
        /// 查询隐私字段列表
        /// </summary>
        /// <returns></returns>
        public List<BasicData> GetSensitiveFieldList()
        {
            var parent = Get(x => x.Code == SENSITIVEFIELDPARENTCODE && x.ParentID == 0 && x.Status == Mall.Enum.Status.Normal);
            if (parent == null)
            {
                return new List<BasicData>();
            }
            else
            {
                return GetList(x => x.ParentID == parent.ID && x.Status == Mall.Enum.Status.Normal);
            }
        }

        /// <summary>
        /// 查询数据控制系统列表
        /// </summary>
        /// <returns></returns>
        public List<BasicData> GetDataControleList()
        {
            var parent = Get(x => x.Code == DATACONTROLESYSTEMDPARENTCODE && x.ParentID == 0 && x.Status == Mall.Enum.Status.Normal);
            if (parent == null)
            {
                return new List<BasicData>();
            }
            else
            {
                return GetList(x => x.ParentID == parent.ID && x.Status == Mall.Enum.Status.Normal);
            }
        }

        /// <summary>
        /// 根据id查询子集
        /// </summary>
        /// <returns></returns>
        public List<BasicData> GetChildren(long parentId)
        {
            return GetList(x => x.ParentID == parentId && x.Status == Mall.Enum.Status.Normal);
        }
        /// <summary>
        /// 根据id查询子集
        /// </summary>
        /// <returns></returns>
        public List<BasicData> GetChildren(List<long> parentId)
        {
            return GetList(x => parentId.Contains(x.ParentID) && x.Status == Mall.Enum.Status.Normal);
        }

        /// <summary>
        /// 通过Code查询
        /// </summary>
        /// <param name="code"></param>
        /// <returns></returns>
        public List<BasicData> GetListByCode(string code)
        {

            var parent = Get(x => x.Code == code && x.ParentID == 0 && x.Status == Mall.Enum.Status.Normal);
            if (parent == null)
            {
                return new List<BasicData>();
            }
            var result = GetList(x => x.ParentID == parent.ID && x.Status == Mall.Enum.Status.Normal);

            return result;
        }
    }
}
