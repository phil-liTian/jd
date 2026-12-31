using Mallcoo.Extensions;
using NLog;

namespace Mallcoo.LiteApp.Business
{
    public class Log
    {
        string _name;
        private readonly ILogger _logger = NLogFactory.Instance;

        public Log(string name)
        {
            _name = name;
        }

        public void Info(string messageFormat, params object[] pars)
        {
            if (pars != null && pars.Length > 0)
            {
                _logger.Info(messageFormat, pars);
            }
            else
            {
                _logger.Info(messageFormat);
            }
        }

        public void Error(Exception ex)
        {
            _logger.Error(ex);
        }

        public void Error(Exception ex, string message)
        {
            _logger.Error(ex);
        }

        public void Error(string messageFormat, params object[] pars)
        {
            if (pars != null && pars.Length > 0)
            {
                _logger.Error(messageFormat, pars);
            }
            else
            {
                _logger.Error(messageFormat);
            }
        }

        public void Debug(string messageFormat, params object[] pars)
        {
            if (pars != null && pars.Length > 0)
            {
                _logger.Debug(messageFormat, pars);
            }
            else
            {
                _logger.Debug(messageFormat);
            }
        }

        public void Info(Exception ex,string message)
        {
            _logger.Info(ex,message);
        }
    }
}
