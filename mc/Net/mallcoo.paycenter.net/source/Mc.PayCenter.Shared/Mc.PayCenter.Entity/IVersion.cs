namespace Mc.PayCenter.Entity
{
    /// <summary>
    /// 版本对象
    /// </summary>
    public interface IVersion
    {
        /// <summary>
        /// 版本号（数据库乐观锁）
        /// </summary>
        int Version { get; set; }
    }
}
