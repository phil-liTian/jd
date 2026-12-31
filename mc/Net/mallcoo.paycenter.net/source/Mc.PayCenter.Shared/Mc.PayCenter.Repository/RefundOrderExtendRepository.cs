using Mc.PayCenter.Entity;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Repository
{

    [DependencyIoc(typeof(RefundOrderExtendRepository))]
    public class RefundOrderExtendRepository : BaseRepositoryAsync<RefundOrderExtend, long>
    {
        static RefundOrderExtendRepository _instance;
        public new static RefundOrderExtendRepository Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (typeof(RefundOrderExtendRepository))
                        _instance = new RefundOrderExtendRepository();
                }
                return _instance;
            }
        }
    }
}
