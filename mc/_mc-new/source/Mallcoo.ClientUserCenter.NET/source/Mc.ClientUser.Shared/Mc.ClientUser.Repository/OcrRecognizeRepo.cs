using Mc.ClientUser.BaseRepository.Mongo;
using Mc.ClientUser.Entity.OCRTemplate;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Repository
{
    public class OcrRecognizeRepo : MallBaseOcrRepository_Mongo<OcrRecognize, long>
    {
        private static readonly string collectionName = $"{nameof(OcrRecognize)}_{DateTime.Now.ToString("yyyyMM")}";
        public OcrRecognizeRepo() : base(collectionName)
        {
        }
    }
}
