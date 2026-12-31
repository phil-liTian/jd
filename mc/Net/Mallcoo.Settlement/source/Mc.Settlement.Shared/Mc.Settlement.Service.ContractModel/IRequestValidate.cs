namespace Mc.Settlement.Service.ContractModel
{
    /// <summary>
    /// 验证请求参数
    /// </summary>
    public interface IRequestValidate
    {
        /// <summary>
        /// 验证
        /// </summary>
        /// <returns></returns>
        bool Validate();
    }
}
