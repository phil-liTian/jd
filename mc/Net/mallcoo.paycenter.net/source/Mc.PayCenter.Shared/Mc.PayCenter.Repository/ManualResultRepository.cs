using Mc.PayCenter.Entity;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Repository
{
    [DependencyIoc(typeof(ManualResultRepository))]
    public class ManualResultRepository: BaseRepositoryAsync<ManualResult,long>
    {
        static ManualResultRepository _instance;
        public new static ManualResultRepository Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (typeof(ManualResultRepository))
                        _instance = new ManualResultRepository();
                }
                return _instance;
            }
        }
    }
}
