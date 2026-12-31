using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.ClientApp.ContractModel;
using Mc.OpenPlatform.ClientApp.WebApi.Filters;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Routing;
using Newtonsoft.Json;
using Raven.Rpc.HttpProtocol.Exceptions;
using System;
using System.Net.Http;
using System.Threading;
using Xunit;

namespace Mc.OpenPlatform.ClientApp.WebApi.Tests
{
    public class ExceptionAttributeTests
    {
        private readonly ExceptionAttribute _filter = new ExceptionAttribute();

        /// <summary>
        /// 构造 ExceptionContext 的辅助方法
        /// </summary>
        private ExceptionContext CreateContext(Exception exception)
        {
            var httpContext = new DefaultHttpContext();
            var actionContext = new ActionContext(httpContext, new RouteData(), new ActionDescriptor());
            return new ExceptionContext(actionContext, new List<IFilterMetadata>())
            {
                Exception = exception
            };
        }

        /// <summary>
        /// 从 JsonResult 中提取 APIResponse
        /// </summary>
        private APIResponse ExtractResponse(JsonResult jsonResult)
        {
            return (APIResponse)jsonResult.Value!;
        }

        #region 超时异常 - 应返回 Overtime(-2)

        [Fact]
        public void OnException_InvokeTimeoutException_ReturnsOvertime()
        {
            var context = CreateContext(new InvokeTimeoutException("rpc timeout"));

            _filter.OnException(context);

            Assert.True(context.ExceptionHandled);
            var response = ExtractResponse((JsonResult)context.Result!);
            Assert.Equal((int)ClientCode.Overtime, response.Code);
        }

        [Fact]
        public void OnException_TaskCanceledException_ReturnsOvertime()
        {
            var context = CreateContext(new TaskCanceledException("task canceled"));

            _filter.OnException(context);

            Assert.True(context.ExceptionHandled);
            var response = ExtractResponse((JsonResult)context.Result!);
            Assert.Equal((int)ClientCode.Overtime, response.Code);
        }

        [Fact]
        public void OnException_OperationCanceledException_ReturnsOvertime()
        {
            var context = CreateContext(new OperationCanceledException("operation canceled"));

            _filter.OnException(context);

            Assert.True(context.ExceptionHandled);
            var response = ExtractResponse((JsonResult)context.Result!);
            Assert.Equal((int)ClientCode.Overtime, response.Code);
        }

        [Fact]
        public void OnException_HttpRequestException_ReturnsOvertime()
        {
            var context = CreateContext(new HttpRequestException("network error"));

            _filter.OnException(context);

            Assert.True(context.ExceptionHandled);
            var response = ExtractResponse((JsonResult)context.Result!);
            Assert.Equal((int)ClientCode.Overtime, response.Code);
        }

        #endregion

        #region 参数异常 - 应返回 ParamsError(2)

        [Fact]
        public void OnException_JsonException_ReturnsParamsError()
        {
            var context = CreateContext(new JsonReaderException("json parse error"));

            _filter.OnException(context);

            Assert.True(context.ExceptionHandled);
            var response = ExtractResponse((JsonResult)context.Result!);
            Assert.Equal((int)ClientCode.ParamsError, response.Code);
        }

        [Fact]
        public void OnException_FormatException_ReturnsParamsError()
        {
            var context = CreateContext(new FormatException("format error"));

            _filter.OnException(context);

            Assert.True(context.ExceptionHandled);
            var response = ExtractResponse((JsonResult)context.Result!);
            Assert.Equal((int)ClientCode.ParamsError, response.Code);
        }

        [Fact]
        public void OnException_ArgumentNullException_ReturnsParamsError()
        {
            var context = CreateContext(new ArgumentNullException("param", "argument null"));

            _filter.OnException(context);

            Assert.True(context.ExceptionHandled);
            var response = ExtractResponse((JsonResult)context.Result!);
            Assert.Equal((int)ClientCode.ParamsError, response.Code);
        }

        #endregion

        #region 未知异常 - 应返回 Error(-1)

        [Fact]
        public void OnException_NullReferenceException_ReturnsError()
        {
            var context = CreateContext(new NullReferenceException("null ref"));

            _filter.OnException(context);

            Assert.True(context.ExceptionHandled);
            var response = ExtractResponse((JsonResult)context.Result!);
            Assert.Equal((int)ClientCode.Error, response.Code);
        }

        [Fact]
        public void OnException_GenericException_ReturnsError()
        {
            var context = CreateContext(new Exception("unknown error"));

            _filter.OnException(context);

            Assert.True(context.ExceptionHandled);
            var response = ExtractResponse((JsonResult)context.Result!);
            Assert.Equal((int)ClientCode.Error, response.Code);
        }

        #endregion

        #region ExceptionHandled 确保始终为 true

        [Fact]
        public void OnException_ExceptionHandledAlwaysTrue_ForTimeout()
        {
            var context = CreateContext(new TaskCanceledException());

            _filter.OnException(context);

            Assert.True(context.ExceptionHandled);
        }

        [Fact]
        public void OnException_ExceptionHandledAlwaysTrue_ForError()
        {
            var context = CreateContext(new Exception("test"));

            _filter.OnException(context);

            Assert.True(context.ExceptionHandled);
        }

        [Fact]
        public void OnException_ExceptionHandledAlwaysTrue_ForParamsError()
        {
            var context = CreateContext(new JsonReaderException("test"));

            _filter.OnException(context);

            Assert.True(context.ExceptionHandled);
        }

        #endregion

        #region 异常消息包含原始异常信息

        [Fact]
        public void OnException_ErrorResponse_ContainsExceptionMessage()
        {
            var context = CreateContext(new NullReferenceException("null ref message"));

            _filter.OnException(context);

            var response = ExtractResponse((JsonResult)context.Result!);
            Assert.Contains("NullReferenceException", response.Message);
        }

        [Fact]
        public void OnException_ParamsErrorResponse_ContainsExceptionMessage()
        {
            var context = CreateContext(new FormatException("format error message"));

            _filter.OnException(context);

            var response = ExtractResponse((JsonResult)context.Result!);
            Assert.Contains("FormatException", response.Message);
        }

        #endregion
    }
}