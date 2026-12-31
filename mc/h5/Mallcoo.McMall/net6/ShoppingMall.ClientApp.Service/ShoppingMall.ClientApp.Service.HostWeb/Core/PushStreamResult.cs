using Microsoft.AspNetCore.Mvc;

namespace ShoppingMall.ClientApp.Service.HostWeb.Core
{
    public class PushStreamResult : FileResult
    {
        private readonly Func<Stream, HttpContext, Task> _onStreamAvailable;

        public PushStreamResult(string contentType, Func<Stream, HttpContext, Task> onStreamAvailable)
            : base(contentType)
        {
            _onStreamAvailable = onStreamAvailable ?? throw new ArgumentNullException(nameof(onStreamAvailable));
        }

        public override async Task ExecuteResultAsync(ActionContext context)
        {
            if (context == null)
            {
                throw new ArgumentNullException(nameof(context));
            }

            var response = context.HttpContext.Response;

            // Set the content type
            response.ContentType = ContentType;

            // Execute the callback
            await _onStreamAvailable(response.Body, context.HttpContext);
        }
    }
}
