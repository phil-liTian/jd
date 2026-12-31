using Mc.OpenPlatform.Entity;
using Mc.OpenPlatform.Entity.Doc;
using Mc.OpenPlatform.MP.Repository.Doc;
using System;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace Mc.OpenPlatform.MP.Service.Doc
{
    /// <summary>
    /// 文档平台用户服务
    /// </summary>
    public class DocUserService
    {
        private DocUserRepositoryAsync docUserRep
        {
            get { return RepositoryContainer.Resolve<DocUserRepositoryAsync>(); }
        }

        private DocRealNameRepositoryAsync docRealNameRep
        {
            get { return RepositoryContainer.Resolve<DocRealNameRepositoryAsync>(); }
        }

        private DocFeedbackRepositoryAsync docFeedbackRep
        {
            get { return RepositoryContainer.Resolve<DocFeedbackRepositoryAsync>(); }
        }

        /// <summary>
        /// 登录
        /// </summary>
        public async Task<DocUser> Login(string userName, string password)
        {
            return await docUserRep.Login(userName, password);
        }

        /// <summary>
        /// 获取实名认证信息
        /// </summary>
        public async Task<DocRealName> GetRealName(long docUserID)
        {
            return await docRealNameRep.GetByDocUserID(docUserID);
        }

        /// <summary>
        /// 提交个人实名认证
        /// </summary>
        public async Task<bool> SubmitPersonAuth(long docUserID, string realName, int idCardType, string idCardNo)
        {
            var entity = new DocRealName
            {
                DocUserID = docUserID,
                AuthType = 1,
                AuthStatus = 1,
                RealName = realName,
                IdCardType = idCardType,
                IdCardNo = idCardNo,
                AuthTime = DateTime.Now
            };
            return await docRealNameRep.SaveAuth(entity);
        }

        /// <summary>
        /// 提交企业实名认证
        /// </summary>
        public async Task<bool> SubmitCompanyAuth(long docUserID, string companyName, string creditCode,
            string legalPerson, string bankName, string bankAccount, int verifyAmount)
        {
            var entity = new DocRealName
            {
                DocUserID = docUserID,
                AuthType = 2,
                AuthStatus = 1,
                CompanyName = companyName,
                CreditCode = creditCode,
                LegalPerson = legalPerson,
                BankName = bankName,
                BankAccount = bankAccount,
                VerifyAmount = verifyAmount,
                AuthTime = DateTime.Now
            };
            return await docRealNameRep.SaveAuth(entity);
        }

        /// <summary>
        /// 创建文档平台账号（管理员操作）
        /// </summary>
        public async Task<bool> CreateDocUser(string userName, string password, string nickName, string email, string createName)
        {
            var existing = await docUserRep.GetByUserName(userName);
            if (existing != null) return false;

            var user = new DocUser
            {
                UserName = userName,
                Password = DocUserRepositoryAsync.Md5(password),
                NickName = nickName,
                Email = email,
                CreateName = createName
            };
            await docUserRep.Add(user);
            return true;
        }

        /// <summary>
        /// 提交意见反馈
        /// </summary>
        public async Task<bool> SubmitFeedback(long docUserID, string userName, int category, string title, string content, string contact)
        {
            var entity = new DocFeedback
            {
                DocUserID = docUserID,
                UserName = userName,
                Category = category,
                Title = title,
                Content = content,
                Contact = contact
            };
            await docFeedbackRep.Add(entity);
            return true;
        }
    }
}