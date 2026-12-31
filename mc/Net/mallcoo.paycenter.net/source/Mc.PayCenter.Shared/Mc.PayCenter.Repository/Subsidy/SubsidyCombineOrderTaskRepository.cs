using Mc.PayCenter.Entity;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Repository
{
    [DependencyIoc(typeof(SubsidyCombineOrderTaskRepository))]
    public class SubsidyCombineOrderTaskRepository : BaseRepositoryAsync<SubsidyCombineOrderTask, String>
    {

    }
}
