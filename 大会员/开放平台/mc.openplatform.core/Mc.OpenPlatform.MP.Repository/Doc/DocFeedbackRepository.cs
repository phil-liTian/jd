using Mc.OpenPlatform.Entity.Doc;
using Mc.OpenPlatform.Repository.Mongo;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.MP.Repository.Doc
{
    /// <summary>
    /// 文档平台意见反馈仓储
    /// </summary>
    public class DocFeedbackRepositoryAsync : OpenPlatformBaseRepositoryAsync_Mongo<DocFeedback, long>
    {
        public const string TableName = nameof(DocFeedback);

        /// <summary>
        /// 新增反馈
        /// </summary>
        public async Task Add(DocFeedback entity)
        {
            await this.InsertAsync(entity);
        }
    }
}