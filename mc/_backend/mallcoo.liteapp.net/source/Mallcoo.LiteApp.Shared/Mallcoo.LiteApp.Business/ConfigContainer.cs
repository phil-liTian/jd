using System.Configuration;

namespace Mallcoo.LiteApp.Business
{
    public class ConfigContainer
    {
        Log _log = new Log("ConfigContainer");
        static GlobalConfigContainer _instance;
        public static GlobalConfigContainer Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (typeof(GlobalConfigContainer))
                    {
                        if (_instance == null)
                        {
                            _instance = new GlobalConfigContainer();
                        }
                    }
                }
                return _instance;
            }
        }

       
        private Dictionary<string, string> _cache = new Dictionary<string, string>();

        private ConfigContainer()
        {
           
        }

        public string Get(string name)
        {
            if (!_cache.ContainsKey(name))
            {
                lock (_cache)
                {
                    if (!_cache.ContainsKey(name))
                    {
                        string v = null;
                        v = GetConfigInFile(name);
                        _cache.Add(name, v);
                    }
                }
            }
            return _cache[name];
        }

        private string GetConfigInFile(string name)
        {
            return ConfigurationManager.AppSettings[name];
        }
    }
}
