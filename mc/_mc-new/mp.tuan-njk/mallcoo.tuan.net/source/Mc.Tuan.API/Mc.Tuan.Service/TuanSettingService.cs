using Mc.Tuan.Entity;
using Mc.Tuan.Repository.Abstract;
using Mc.Tuan.Service.Abstract;
using Mc.Tuan.Util;
using Microsoft.Extensions.DependencyInjection;

namespace Mc.Tuan.Service
{
    [DependencyIoc(typeof(ITuanSettingService))]
    public class TuanSettingService : ITuanSettingService
    {
        static TuanSetting _tuanSetting = null;
        static Timer _timer = null;
        static ITuanSettingRepository _repository = null;
        static Log _log = new Log(nameof(TuanSettingService));

        static ITuanSettingRepository Repository
        {
            get
            {
                if (_repository == null)
                    _repository = GlobalAppContext.ServiceProvider.GetRequiredService<ITuanSettingRepository>();
                return _repository;
            }
        }

        static TuanSettingService()
        {
            //5秒去数据库拉取一次配置
            _timer = new Timer(SearchTuanSetting, null, 0, 5000);
        }

        static void SearchTuanSetting(object o)
        {
            try
            {
                if (Repository == null)
                    return;
                var tuanSetting = Repository.GetTuanSetting();
                if (tuanSetting == null)
                    tuanSetting = new TuanSetting();
                _tuanSetting = tuanSetting;
            }
            catch (Exception ex)
            {
                _log.Error(ex);
            }
        }

        public TuanSetting GetTuanSetting()
        {
            return _tuanSetting ?? new TuanSetting();
        }

        public bool UseNewPay(long mallId)
        {
            var tuanSetting = GetTuanSetting();
            return tuanSetting.UsePayCenter && (tuanSetting.UseOldPayMalls == null || !tuanSetting.UseOldPayMalls.Contains(mallId));
        }
    }
}
