using Mc.Tuan.BaseRepository;
using Mc.Tuan.Entity;
using Mc.Tuan.Repository.Abstract;
using Mc.Tuan.Util;

namespace Mc.Tuan.Repository
{
    [DependencyIoc(typeof(ITuanSettingRepository))]
    public class TuanSettingRepository : BaseSyncRepository<TuanSetting, int>, ITuanSettingRepository
    {
        public TuanSetting GetTuanSetting()
        {
            return Get(1);
        }
    }
}
