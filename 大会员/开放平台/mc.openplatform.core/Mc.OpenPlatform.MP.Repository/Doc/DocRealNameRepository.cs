using Mc.OpenPlatform.Entity.Doc;
using Mc.OpenPlatform.Repository.Mongo;
using MongoDB.Driver;
using System;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.MP.Repository.Doc
{
    /// <summary>
    /// 文档平台实名认证仓储
    /// </summary>
    public class DocRealNameRepositoryAsync : OpenPlatformBaseRepositoryAsync_Mongo<DocRealName, long>
    {
        public const string TableName = nameof(DocRealName);

        /// <summary>
        /// 按用户ID查询认证信息
        /// </summary>
        public async Task<DocRealName> GetByDocUserID(long docUserID)
        {
            var filter = Builders<DocRealName>.Filter.Eq(x => x.DocUserID, docUserID);
            return await this.GetAsync(filter);
        }

        /// <summary>
        /// 提交认证信息（已有则更新，否则新增）
        /// </summary>
        public async Task<bool> SaveAuth(DocRealName entity)
        {
            var existing = await GetByDocUserID(entity.DocUserID);
            if (existing == null)
            {
                await this.InsertAsync(entity);
            }
            else
            {
                var filter = Builders<DocRealName>.Filter.Eq(x => x.ID, existing.ID);
                var update = Builders<DocRealName>.Update
                    .Set(x => x.AuthType, entity.AuthType)
                    .Set(x => x.AuthStatus, entity.AuthStatus)
                    .Set(x => x.RealName, entity.RealName)
                    .Set(x => x.IdCardType, entity.IdCardType)
                    .Set(x => x.IdCardNo, entity.IdCardNo)
                    .Set(x => x.CompanyName, entity.CompanyName)
                    .Set(x => x.CreditCode, entity.CreditCode)
                    .Set(x => x.LegalPerson, entity.LegalPerson)
                    .Set(x => x.BankName, entity.BankName)
                    .Set(x => x.BankAccount, entity.BankAccount)
                    .Set(x => x.VerifyAmount, entity.VerifyAmount)
                    .Set(x => x.AuthTime, entity.AuthTime);
                await this.UpdateOneAsync(filter, update);
            }
            return true;
        }
    }
}