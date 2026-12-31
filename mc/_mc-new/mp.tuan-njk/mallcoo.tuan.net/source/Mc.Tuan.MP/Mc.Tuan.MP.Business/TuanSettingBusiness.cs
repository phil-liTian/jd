using Mc.Tuan.Entity;
using Mc.Tuan.MP.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.MP.Business
{
    public class TuanSettingBusiness
    {
        static TuanSettingRepository _repository = new TuanSettingRepository();

        public static TuanSetting Get()
        {
            return _repository.Get(1) ?? new TuanSetting();
            throw new NotImplementedException();
        }

        public static void Update(TuanSetting tuanSetting)
        {
            _repository.UpdateOne(t => t.ID == 1, tuanSetting, isUpsert: true);
        }
    }
}
