namespace Mallcoo.Aliyun.OnsMq.Core.Server
{
    /// <summary>
    /// 可控制接口
    /// </summary>
    public interface IControllable
    {
        /**
        * 启动服务
        */
        void Start();

        /**
         * 关闭服务
         */
        void Shutdown();
    }
}