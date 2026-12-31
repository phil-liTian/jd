using Aliyun.OSS;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.OSS
{
    public class AliyunOSSService
    {
        const string ExConfig_AliyunOSS = "AliyunOSS";
        OssClient ossClient;
        OSSUser ossUser = null;
        class OSSUser
        {
            public string AccessKeyId { get; set; }
            public string AccessKeySecret { get; set; }
            public string Endpoint { get; set; }
            public string Bucket { get; set; }
        }
        public async Task Init(long mallId)
        {
            var ossUser = await MallExtentionConfigService.GetMallExtentionConfigValue<OSSUser>(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
            {
                MallID = mallId,
                ConfigKey = ExConfig_AliyunOSS,
            });
            if (ossUser.Item1)
            {
                this.ossUser = ossUser.Item2;
                ossClient = new OssClient(ossUser.Item2.Endpoint, ossUser.Item2.AccessKeyId, ossUser.Item2.AccessKeySecret);
            }
            else
            {
                throw new NotImplementedException("未配置该功能");
            }
        }

        /// <summary>
        /// 上传文件
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="stream"></param>
        /// <param name="path"></param>
        /// <param name="mineType"></param>
        /// <returns></returns>
        public async Task<bool> UploadFile(long mallId, Stream stream, string path, string mineType)
        {
            if (ossUser == null)
            {
                await Init(mallId);
            }
            var metaData = new ObjectMetadata()
            {
                ContentType = mineType,
            };
            //指针置为0，否则会引发异常
            stream.Seek(0, SeekOrigin.Begin);
            var putRes = ossClient.PutObject(ossUser.Bucket, path, stream, metaData);
            if (putRes.HttpStatusCode == System.Net.HttpStatusCode.OK)
            {
                return true;
            }
            return false;
        }

        /// <summary>
        /// 上传文件
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="stream"></param>
        /// <param name="path"></param>
        /// <returns></returns>
        public async Task<bool> UploadFile(long mallId, string file, string path)
        {
            if (ossUser == null)
            {
                await Init(mallId);
            }
            var putRes = ossClient.PutObject(ossUser.Bucket, path, file);
            if (putRes.HttpStatusCode == System.Net.HttpStatusCode.OK)
            {
                return true;
            }
            return false;
        }

        /// <summary>
        /// 下载文件
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="stream"></param>
        /// <param name="path"></param>
        /// <returns></returns>
        public async Task<Tuple<bool, string>> DownloadFile(long mallId, Stream stream, string path)
        {
            if (ossUser == null)
            {
                await Init(mallId);
            }

            using (var ossRes = ossClient.GetObject(ossUser.Bucket, path))
            {
                if (ossRes.HttpStatusCode == System.Net.HttpStatusCode.OK)
                {
                    await ossRes.Content.CopyToAsync(stream);
                    stream.Seek(0, SeekOrigin.Begin);
                    return new Tuple<bool, string>(true, ossRes.Metadata.ContentType);
                }
                else
                {
                    return new Tuple<bool, string>(false, null);
                }
            }
        }

        /// <summary>
        /// 下载文件
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="stream"></param>
        /// <param name="path"></param>
        /// <returns></returns>
        public async Task<Tuple<bool, string, byte[]>> DownloadFile(long mallId, string path)
        {
            if (ossUser == null)
            {
                await Init(mallId);
            }

            using (var ossRes = ossClient.GetObject(ossUser.Bucket, path))
            {
                if (ossRes.HttpStatusCode == System.Net.HttpStatusCode.OK)
                {
                    byte[] data = new byte[ossRes.Content.Length];
                    await ossRes.Content.ReadAsync(data, 0, data.Length);
                    return new Tuple<bool, string, byte[]>(true, ossRes.Metadata.ContentType, data);
                }
                else
                {
                    return new Tuple<bool, string, byte[]>(false, null, null);
                }
            }
        }
    }
}
