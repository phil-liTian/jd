using Mc.Tuan.Entity;
using Mc.Tuan.Util;

namespace Mc.Tuan.MP.Repository
{
    [DependencyIoc(typeof(TuanSettingRepository))]
    public class TuanSettingRepository : BaseRepository.BaseSyncRepository<TuanSetting, int>
    {
    }
}
