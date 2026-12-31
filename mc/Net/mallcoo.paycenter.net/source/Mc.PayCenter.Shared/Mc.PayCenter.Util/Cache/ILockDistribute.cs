namespace Mc.PayCenter.Util.Cache
{
    public interface ILockDistribute : IDisposable
    {
        bool GetLockResult();
    }
}
