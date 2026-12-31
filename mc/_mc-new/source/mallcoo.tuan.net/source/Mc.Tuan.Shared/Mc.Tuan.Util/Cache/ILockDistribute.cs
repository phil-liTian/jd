namespace Mc.Tuan.Util.Cache
{
    public interface ILockDistribute : IDisposable
    {
        bool GetLockResult();
    }
}
