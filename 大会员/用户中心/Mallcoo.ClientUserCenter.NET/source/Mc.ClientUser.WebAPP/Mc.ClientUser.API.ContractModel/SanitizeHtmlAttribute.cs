using System;

namespace Mc.ClientUser.API.ContractModel
{
    /// <summary>
    /// 标记需要对字符串做 AntiXSS 校验的属性或参数（按字段显式开启）。
    /// 由 <c>SanitizeHtmlFilter</c> 校验；未标记字段不处理。
    /// </summary>
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter, AllowMultiple = false, Inherited = true)]
    public class SanitizeHtmlAttribute : Attribute
    {
        public const string DefaultErrorMessage = "输入不能含有非法字符";

        private string _errorMessage;

        public SanitizeHtmlAttribute()
        {
        }

        public SanitizeHtmlAttribute(string errorMessage)
        {
            ErrorMessage = errorMessage;
        }

        public string ErrorMessage
        {
            get => _errorMessage;
            set => _errorMessage = value;
        }

        public string GetErrorMessage()
        {
            return string.IsNullOrWhiteSpace(_errorMessage)
                ? DefaultErrorMessage
                : _errorMessage.Trim();
        }
    }
}
