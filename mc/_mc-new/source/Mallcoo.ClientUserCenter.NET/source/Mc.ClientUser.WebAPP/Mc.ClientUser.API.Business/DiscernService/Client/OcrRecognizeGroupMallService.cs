using Mc.OCR.Client.Abstracts;
using Mc.OCR.Client.Models;
using Raven.Rpc.HttpProtocol;
using System.Threading.Tasks;

namespace Mc.ClientUser.API.Business.DiscernService
{
    /// <summary>
    /// Ocr集团商场
    /// </summary>
    internal class OcrRecognizeGroupMallService : IOcrRecognizeService
    {
        private const string MEDIA_TYPE = "application/x-www-form-urlencoded";

        private readonly IRpcHttpClient _rpcHttpClient;

        public OcrRecognizeGroupMallService(OcrRecognizeOptions ocrRecognize)
        {
            _rpcHttpClient = new RpcHttpClient(ocrRecognize.Uri.TrimEnd(new char[1] { '/' }) + "/", MEDIA_TYPE, ocrRecognize.Timeout);
        }

        public async Task<OcrRecognizeResponse> PostAsync(long mallID, OcrRecognizeRequest request)
        {
            string data = $"trace_id={request.TraceID}&image_url={request.ImageUrl}&data_source={request.DataSource}";
            return await _rpcHttpClient.PostAsync<string, OcrRecognizeResponse>(mallID.ToString(), data);
        }
    }

    public class OcrRecognizeGroupMallRpcRequest : Raven.Rpc.IContractModel.RequestModel
    {
        public string trace_id { get; set; }
        public string image_url { get; set; }
        public int data_source { get; set; }
        public OcrRecognizeGroupMallRpcRequest(string trace_id, string image_url, int data_source)
        {
            this.trace_id = trace_id;
            this.image_url = image_url;
            this.data_source = data_source;
        }
    }
}
