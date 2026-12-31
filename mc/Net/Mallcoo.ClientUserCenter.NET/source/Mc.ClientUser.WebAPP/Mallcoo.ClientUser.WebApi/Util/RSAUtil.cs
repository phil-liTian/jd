using System.Security.Cryptography;
using System.Text;

namespace Mc.ClientUser.API.HostCore.Util
{
    public static class RSAUtil
    {
        
        #region { RSA加密公钥和私钥 }
        
        private static readonly string RSA_Public_Key = @"-----BEGIN PUBLIC KEY-----
MIIBIjANBgkqhkiG9w0BAQEFAAOCAQ8AMIIBCgKCAQEA31B6DIojLIZUP1Hn7g5Q
5Ux5fUNmIo/hSxQQaWQB1TVrKLd40/Mt6W5zUk85P5Wzo/rP19blfILDlpmXjWBT
ry3EHDYyZYxxoNu/dvqVmyYut5w1o1v/szSpKFK9HK9IoS504HA1SenzLpNsrPDo
yI5eXMsbz3eczAfbfd9yDRaQhtJnUOEpg5QlIg2TcMc5OnA+OiWFmFxUVtbU2lDM
l8xEX3iBFNSL0Ktn1KECLYVkGNUHr98mtkx017Saf4wkhDIZGbWmARuPl+QRDTbE
kBkIN7Je5EDMGpVO7uBfSgB1e/hxOqvZfeW8/WW52AMol97TGjBefAYWiPfJ58ey
jQIDAQAB
-----END PUBLIC KEY-----
";

        private static readonly string RSA_Private_Key = @"-----BEGIN PRIVATE KEY-----
MIIEvgIBADANBgkqhkiG9w0BAQEFAASCBKgwggSkAgEAAoIBAQDfUHoMiiMshlQ/
UefuDlDlTHl9Q2Yij+FLFBBpZAHVNWsot3jT8y3pbnNSTzk/lbOj+s/X1uV8gsOW
mZeNYFOvLcQcNjJljHGg2792+pWbJi63nDWjW/+zNKkoUr0cr0ihLnTgcDVJ6fMu
k2ys8OjIjl5cyxvPd5zMB9t933INFpCG0mdQ4SmDlCUiDZNwxzk6cD46JYWYXFRW
1tTaUMyXzERfeIEU1IvQq2fUoQIthWQY1Qev3ya2THTXtJp/jCSEMhkZtaYBG4+X
5BENNsSQGQg3sl7kQMwalU7u4F9KAHV7+HE6q9l95bz9ZbnYAyiX3tMaMF58BhaI
98nnx7KNAgMBAAECggEAN1xlFWy9cZFPm277t2l3JpFB4QrvbAwNRyaPNwFi7u9S
RILPgoPb0u3dyv7260t6gGFyW0jcFXT5dgFXr+W8eUY4QuIwtjoOBVnU6nMO2aqq
lDw2k+v/xPZ+JQ/18AGIWOUCdo16uHs2HUrQ+0KyAt5AiHKVz2YQygf8owTc6l9C
Ig1tCYL35yIlJ+qxU0z6xYFvyMF9F6eNCxPt5BoBb+NNrllArejARyeYYg0Qwpe6
m3dDppZqH4sljpF/pARpKbqNeogpUI+G6IndGYUKbLX6xHMy0RvXdhVH2SwHr2I9
xRKWlS7ju8H5EBboN0kQJhiJCu40neZXR+6bvIzKZQKBgQDwEqL1CpiNmnj9PiGk
WewzsKBnAXMrKuFYXHG1+uO7RVe8Ht/eyFf6Ghv8HLJgNtG8q/O2j2ergGAali9C
huqq1p+Czm6UVPpD89SvQQpWouBNd4aFa7qlVN12yHkEk2vy1SGztyVnBIDwE46P
MreeQmNH1IJGBEKlUQ4RmBI7iwKBgQDuITebYokQOa90Lv07JbGQgVjjbg9+afDV
dWyW/GuL6Ux4N6nG4ic6R8bIEwvhU7TJDBKaKWZXrghh2u2CHMakhLhGI1sND15c
e9o5dEe4kf/XDwzWA+XdYOkV1KDKO6WmutAQmk1Qghiahbj4ycyQyqupuP/1hIbu
+AFcPf1tRwKBgFKCVTdamOux93sx62YM8b0iKz67pNVlO2WfAAXHYJVwU6L4CYEL
4hC3AH85baTbsmHhxzUrPDoZOO5qR3vZ2rU0ZkYSpLaeLhVErAg/lkoIWIbHWZhp
WhCQhjzY0Z7c+/DNh3O4skYhqh7Y2dolWC4wKub5Bn0B4dXncapiVYHZAoGBAN6Y
snBP5awDIF3M5u55R8i7AKpoYZdb1MLU51MkViwNQ2xFLDE7ikvSeKDiHQLeymn9
HQ56kK55gmBm1AoCeDWl0tPNjPliWmS9abq3VavU3oDcErWkIyWTx46emkcxBqIa
kxBSDN+rHPCk+8mkadMXgOxAgROydKfBsRPW5qVVAoGBAOxHj+Fm5VtLrifN2BE7
0cdqVfhPuo1teYxCpyYa1H60+E/Zxl8SYJ+SpAUNZuVgaFJ47BTVk87IoQl+xH87
mpe8nV7n1n8NrLedrjupPl/EGsi98vCiinDlUXimV4DQXYqHGrrPgZXpWIkOQCxa
1cVVq8RGdiQUlQIOrPeRreOU
-----END PRIVATE KEY-----
";

        #endregion
        
        /// <summary>
        /// 使用RSA实现加密
        /// </summary>
        /// <param name="data">待加密数据</param>
        /// <returns></returns>
        public static string Encrypt(string data)
        {
            // 创建RSA对象并载入[公钥]
            var rsa = new RSACryptoServiceProvider();
            rsa.FromXmlString(RSA_Public_Key);
            // 对数据进行加密
            var publicValue = rsa.Encrypt(Encoding.UTF8.GetBytes(data), false);
            return Convert.ToBase64String(publicValue); // 使用Base64将byte转换为string
        }
        
        /// <summary>
        /// 使用RSA实现解密
        /// </summary>
        /// <param name="data">解密数据</param>
        /// <returns></returns>
        public static string Decrypt(string data)
        {
            //创建RSA对象并载入[私钥]
            var rsa = new RSACryptoServiceProvider();
            rsa.FromXmlString(RSA_Private_Key);
            //对数据进行解密
            var privateValue = rsa.Decrypt(Convert.FromBase64String(data), false); // 使用Base64将string转换为byte
            return Encoding.UTF8.GetString(privateValue);
        }

    }
}