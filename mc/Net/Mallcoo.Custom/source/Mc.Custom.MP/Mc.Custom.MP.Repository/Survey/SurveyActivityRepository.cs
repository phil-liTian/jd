using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.Survey;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Repository.Survey
{
   public class SurveyActivityRepository : CustomBaseRepository_Mongo<SurveyActivity, long>
    {
        #region 构造函数
        /// <summary>
        /// 构造函数 使用标准版
        /// </summary>
        public SurveyActivityRepository() : base()
        {

        }
        #endregion
    }

    public class SurveyRecordRepository : CustomBaseRepository_Mongo<SurveyRecord, long>
    {
        #region 构造函数
        /// <summary>
        /// 构造函数 使用标准版
        /// </summary>
        public SurveyRecordRepository() : base()
        {

        }
        #endregion

    }
    /// <summary>
    /// 组合问卷
    /// </summary>
    public class SurveyGroupActivityRepository : CustomBaseRepository_Mongo<SurveyGroupActivity, long>
    {
        #region 构造函数
        /// <summary>
        /// 构造函数 使用标准版
        /// </summary>
        public SurveyGroupActivityRepository() : base()
        {

        }
        #endregion

    }
}
