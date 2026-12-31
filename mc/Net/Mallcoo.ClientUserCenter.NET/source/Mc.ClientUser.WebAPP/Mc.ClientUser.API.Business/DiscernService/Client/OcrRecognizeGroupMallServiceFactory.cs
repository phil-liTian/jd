using Mc.OCR.Client.Abstracts;
using Mc.OCR.Client.Models;
using System;
using System.Configuration;

namespace Mc.ClientUser.API.Business.DiscernService
{
    public sealed class OcrRecognizeGroupMallServiceFactory
    {
        private readonly IOcrRecognizeService _service;
        public static IOcrRecognizeService Instance => _instance.Value._service;
        private static readonly Lazy<OcrRecognizeGroupMallServiceFactory> _instance = new Lazy<OcrRecognizeGroupMallServiceFactory>(() => new OcrRecognizeGroupMallServiceFactory());

        public static void Init()
        {
            _ = _instance.Value;
        }

        public OcrRecognizeGroupMallServiceFactory()
        {
            var text = ConfigurationManager.AppSettings["OcrRecognizeGroupMall.Uri"];
            if (string.IsNullOrWhiteSpace(text))
            {
                throw new ArgumentNullException("Uri");
            }

            var ocrRecognize = new OcrRecognizeOptions
            {
                Uri = text
            };
            _service = new OcrRecognizeGroupMallService(ocrRecognize);
        }
    }
}
