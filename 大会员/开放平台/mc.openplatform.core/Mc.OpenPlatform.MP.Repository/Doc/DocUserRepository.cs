using Mc.OpenPlatform.Entity.Doc;
using Mc.OpenPlatform.Repository.Mongo;
using MongoDB.Driver;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.MP.Repository.Doc
{
    /// <summary>
    /// 文档平台用户仓储
    /// </summary>
    public class DocUserRepositoryAsync : OpenPlatformBaseRepositoryAsync_Mongo<DocUser, long>
    {
        public const string TableName = nameof(DocUser);

        /// <summary>
        /// 按用户名查询
        /// </summary>
        public async Task<DocUser> GetByUserName(string userName)
        {
            var filter = Builders<DocUser>.Filter.Eq(x => x.UserName, userName);
            return await this.GetAsync(filter);
        }

        /// <summary>
        /// 登录验证
        /// </summary>
        public async Task<DocUser> Login(string userName, string password)
        {
            var md5 = Md5(password);
            var filter = Builders<DocUser>.Filter.And(
                Builders<DocUser>.Filter.Eq(x => x.UserName, userName),
                Builders<DocUser>.Filter.Eq(x => x.Password, md5),
                Builders<DocUser>.Filter.Eq(x => x.State, 1)
            );
            return await this.GetAsync(filter);
        }

        /// <summary>
        /// 新增用户
        /// </summary>
        public async Task Add(DocUser user)
        {
            await this.InsertAsync(user);
        }

        /// <summary>
        /// MD5加密
        /// </summary>
        public static string Md5(string input)
        {
            using var md5 = MD5.Create();
            var bytes = md5.ComputeHash(Encoding.UTF8.GetBytes(input));
            var sb = new StringBuilder();
            foreach (var b in bytes) sb.Append(b.ToString("x2"));
            return sb.ToString();
        }
    }
}