using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.DiscountService.HostCore.ThirdService
{
    public class ServiceManager
    {
        private ServiceManager()
        { }

        private static ServiceManager _instance = null;

        private static readonly object syncRoot = new object();

        public static ServiceManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (syncRoot)
                    {
                        if (_instance == null)
                        {
                            _instance = new ServiceManager();
                        }
                    }
                }
                return _instance;
            }
        }

        private static readonly ConcurrentDictionary<long, IDiscountService> services = new ConcurrentDictionary<long, IDiscountService>();

        public IDiscountService CreateService(long mallID)
        {
            if (services.ContainsKey(mallID))
                return services[mallID];

            IDiscountService service = ServiceFactory.CreateService<IDiscountService>(mallID);
            services[mallID] = service;
            return service;
        }
    }
}
