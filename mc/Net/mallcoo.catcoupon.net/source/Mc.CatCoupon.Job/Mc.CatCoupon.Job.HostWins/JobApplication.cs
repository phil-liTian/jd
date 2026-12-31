namespace Mc.CatCoupon.Job.HostWins
{
    public class JobApplication
    {
        bool _isRunning = false;

        public bool IsRunning => _isRunning;


        public async Task Start()
        {
            if (!_isRunning)
            {
                _isRunning = true;
                try
                {
                    if (ConfigHelper.EnvironmentType == 1)
                    {
                        return;
                    }
                    //统一导出服务
                    ExportUnificationHandle.GetInstance.Run();
                    UnFreezeHandle.GetInstance.Run();
                    MallNewsMessageSendHandle.GetInstance.Run();
                }
                catch (Exception ex)
                {
                }
            }

        }


        public void Stop()
        {
            if (_isRunning)
            {
                _isRunning = false;
                try
                {
                    if (ConfigHelper.EnvironmentType == 1)
                    {
                        return;
                    }
                    //统一导出服务
                    ExportUnificationHandle.GetInstance.Stop();
                    UnFreezeHandle.GetInstance.Stop();
                    MallNewsMessageSendHandle.GetInstance.Stop();
                }
                catch
                { }
            }
        }
    }
}
