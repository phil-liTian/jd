using Mallcoo.Extensions;
using NLog;
using System;

namespace Mc.Settlement.Service.HostWeb.Util
{
    /// <summary>
    /// 日志工具类
    /// </summary>
    public class LogUtil
    {

        string _name;
        private readonly ILogger _logger = NLogFactory.Instance;
        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        public LogUtil(string name)
        {
            _name = name;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="messageFormat"></param>
        /// <param name="pars"></param>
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
        /// <summary>
        /// 
        /// </summary>
        /// <param name="ex"></param>
        public void Error(Exception ex)
        {
            _logger.Error(ex);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="ex"></param>
        /// <param name="message"></param>
        public void Error(Exception ex, string message)
        {
            _logger.Error(ex, message);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="messageFormat"></param>
        /// <param name="pars"></param>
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
        /// <summary>
        /// 
        /// </summary>
        /// <param name="messageFormat"></param>
        /// <param name="pars"></param>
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

    }
}
