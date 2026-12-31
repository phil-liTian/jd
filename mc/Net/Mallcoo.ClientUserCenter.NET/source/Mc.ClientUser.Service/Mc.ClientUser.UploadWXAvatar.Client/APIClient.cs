using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;

namespace Mc.ClientUser.UploadWXAvatar.Client
{
    public class APIClient
    {
        private static APIClient _instance = null;
        private HttpClient _client;
        private static string baseurl;
        /// <summary>
        /// 获取实例
        /// </summary>
        public static APIClient GetInstance
        {
            get
            {
                if (_instance == null)
                {
                    throw new Exception("请先执行APIClient.Init初始化方法");
                }
                return _instance;
            }
        }
        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="client"></param>
        private APIClient(string url)
        {
            baseurl = url;
            _client = new HttpClient();
            _client.Timeout = TimeSpan.FromMilliseconds(2000);
            _client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/x-www-form-urlencoded"));

        }

        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="client"></param>
        public static void Init(string url)
        {
            _instance = new APIClient(url);

        }


        //上传微信头像
        public async Task<string> UploadWxAvatar(string avatarStr)
        {

            HttpContent postContent = new FormUrlEncodedContent(new Dictionary<string, string>()
            {
               {"pid", avatarStr},
               {"type", "2"}
            });

            var result = await _client.PostAsync(baseurl + "/Upload/UploadFile", postContent);
            if (result != null)
            {
                var str = await result.Content.ReadAsStringAsync();

                if (str != null)
                {
                    var filemodel = Newtonsoft.Json.JsonConvert.DeserializeObject<FileModel>(str);
                    if (filemodel != null && !string.IsNullOrEmpty(filemodel.filePath))
                    {
                        return "sp_mall/" + filemodel.filePath;
                    }
                    else
                    {
                        return "";
                    }

                }

            }
            else
            {
                return "";
            }
            return "";
        }
    }
    internal class FileModel
    {
        public string filePath { get; set; }
    }
}
