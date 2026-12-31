using Mc.Park.Entity;
using Mc.Park.ThirdParty.Util;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.ThirdParty
{
    /// <summary>
    /// 支付宝智慧停车接口
    /// https://docs.open.alipay.com/api_19/
    /// </summary>
    public class AlipayParkService : BaseParkService
    {
        private string isv_url = Util.Config.Park_WebSiteUrl + "{0}"; 

        #region 构造
        private long mallID { get; set; }

        private string appid { get; set; }

        private string privatekey { get; set; }

        private string publickey { get; set; }

        private string authtoken { get; set; }

        private string charset { get; set; }

        private string format { get; set; }

        private string signType { get; set; }

        public AlipayParkService(long mallID, string appid, string privatekey, string publickey, string charset = "utf-8", string signType = "RSA", string format = "json", string authtoken = "")
        {
            this.mallID = mallID;
            //this.appid = "2017063007608044"; //appid;
            this.appid = "2021002186637605"; // 购物中心车场appid

            #region 联调

            //this.appid = "2021003145627928"; //联调
            //this.privatekey = "MIIEowIBAAKCAQEAmM9GPdCqIVi3s6P4m9gmJHiCoB2fJ4Ar3lov08WHGtYbHKWSon/5JCwmEA0NICZuYLFUsyK77PUu5+Z9JliQ3gCxcZsyKeea5SYeiV6fj/YKSK/hXamd4fQGQPVfRw+VAswefGZhQHihYOAOsnJ4JKRZ9mKVwvCQx3vU6+lEqBQVY5ed4A8/amDXgXf7wUPy4DTahGHbWDD/FnD/W1u1QzxFfzzZQJZVzAoA0u9nSGycFH7LTOTY1mn9xc37WjMPs3LrzzpMtSCcuo/uLysXDU3cIaOHH4+IBE4hj1zI/7Hdxqicfvg1Tt+CS5LCQywrjefW1SllXJcDLXnwoVx+cQIDAQABAoIBACDXY0xDvVy/WXPVSMgNs1zhPYm19A+kP0lhbqf/6uJ8o4ULnLEp+dypVGDcvTZsrApB8mcxjtwFcdhLNBh6rl/YHErDRQu2iBa5k5SIbpidE2a9zhy4KIN4U6PAWILIOYlJXz/zLPGTO3O7k80MRv/xBpiqZW9pDmShG4i8MJJCr8cjTaBDvFplBELQb0ulMdf6/peSa0WA0Im7AcYm5/Toi1Yn5AfaV6y6ya6IceBtVNxMnBJxuJYSZfkllVzhZfQbGm+T1Ja3gWI+wUh5kdTQ6mBX14F8bc1HZZy20uB+oQvxTs1ziAEJ1HyaI2kgn6s/h164viTHaJVzLg/f0zECgYEA9LJyYkKfrWtuLmv+i2c9RR+OMCO5AV3GaFCX8oLvzeqT3SrgxphML2o+Nb+s4j7f5+lXUwg4f13l6ZW2ZN9iCn+hV0L8NZYA3gYI0osRhBl5D5702Z+GGjsyRpgvE5RxZSc2B4tXoqIBwyetbpLUW0CYMZoHcRizBJaHWjR/AbUCgYEAn95BVhYPI4YOjDl3lT8G2gGhgvHmEaaXC47Njd6SEeqYzwHyzDuFgEarhkaRDEhS1AS9uAIeauLzfjaIxlO5wkWFO+BDLSiJgWwh/SN5u/xE61Ah94EXmbPbssJ2SlLsi7JTSdr+WXw2uUMAK/PhzgOkjKvooaq3fp6V5vDt700CgYEAxduEoe89LfywGtk3+YCBCmN5lXNNJM2uoKqKMo2tWdNTvIHvPqXm9G/z3YIfSNGOOvdypLEA/fvu6/Eiim4V2GdbDjQbuziPevdmKthIUYhHW1osoctbo9o5zNtBNZPSHPiXt4H0Woyk4Cg1FDOlgiO47GKfodNW7V7KEyZfjAECgYA4ZKBLi7B/aXSMRmFGhlsWX+jnVglARLGXZCJiXxbLtyN8MkXBgWWQYF11GkNkP8bn/1wlIqo0LiaSaQ5KV5J5UyiyfGN19Iy82LYMo4z3oP92umeg9SqsD2P6ZNpxUVsb1CXJMbTzP/vV0iqnVnpav7I15RZEoQHlam+abXahKQKBgDw8QIwK0pT0gclTcNcDHH9toBrvQelpUqKx4BwuEFRYy4vLU9RL55TDu2tzk832HdXKDvbiZrPoe8aGKOI25W8wInPOQT00GLBRTzZjyqYolUu3R8DXxDIc9V31EqKKZtDbreHPQkQYr+Bbmje9CK4pvUwD7FV/VUoc0uwb4wgQ"; // privatekey;
            //this.publickey = "MIIBIjANBgkqhkiG9w0BAQEFAAOCAQ8AMIIBCgKCAQEArsOC2IACCn1lht/xtaa20dO4Suh8kBENXrjXC0iY2sKRSHLmDEva6UybnKbhlrS/BwqNZRfv5uTe3GEDDaJxZEtMTt3rR25CPaCJfnXCgnXnw9UYTB/4Ie/YygteCf/YSw/gXbRyxMH0K7AWl2hQVKJsUU136ri6ccBaBrQWemOBgMZzfuttGw2BrBqUHBWoVopzmd/ZKwwMDcj/n5sSu5IE0y5FBPVr6pl0078e1VMOT0BoDY4A5oJN/FDoTeO7ToSDcI3SMRe6X3HdyAItknncHoCWi4S+oFegW62nToH+WgUr6Stc4sGqrbRdrx5J0VxHZ7hrpmOKBgI8QHOEVQIDAQAB"; // publickey;

            #endregion

            this.privatekey = "MIIEowIBAAKCAQEAppuZ3YvW1D4TIyhXu0emj9+9otMoZ/PZMbp7hVN8QmB2cxdxSqV1kfjBq12EqK+mZQrIfaoeY0Sh6RQ8Mxjqw4dCZ6c4H9pC/5Jx4CzJSn6DiGuA9lvW1FO4XuiaeIPcVLFA9V6rig2DggZLC6hbPSmMskCt7uGh/BwKaC4wzvs6hB5tb7eVdyMaUm71Gp1Qn6XexlJ8c40hzo4nN3Dip7b2VEjw8zKiMgh5+S6UMyOx5e25usF4o03q1nSnoV4zjYWxEsYcBmP574kC/sqXA1BnV9RuIYzh3a/fi4JENI34GyCtVP8T8aRrQJrFR3bq4fboUyzTDJfxusn2BNK/2wIDAQABAoIBAQCDVGx5It349+WF9SsSyWwWRTvquaBEMQeoF2N+uUxd1kQIfRYkzUBcDEY9mr4TakIzq8hWpl7FyTgHzpeVf7Ku5lQF+N5Y3Weqpfl1yFfzjL6KLpO9nq89N7FBvwDktqxbZk3aHQIDFJvxRpypV9Bz6eiqKinw/5L8c+4QKTj4LfNbOJulPQuLXF3JZvaIdHsNWxoV4vZ6p9dUkd+AWx79M1So6jPZFZSVKkL3Zv5xPzsnXoVkwfVW/Jk1WAY/j8xuW3w+kadVbj2qqlRcEP11Hr4qbrSgw/u2qYPGlcZmOP4aJyp7wd5p4+uhkRO+zL/Ed44Ej7UD8nSsdmTVO8FBAoGBANCKtciyUaNPHJqRRVFY27MiXDx+jjERyblpyLh7trN3NC/TcpqmopOWJ6Wa/LAzJ69zK+WJ9Puq9N/oqO6wtr80rpcxuZkTWH8+zxZmi26R6zuJGPN1RBl+8JGBnZAK4q0yznn2lCR4ZKU0q9SGOmlxC67IRExfOa0bbU+Ulab5AoGBAMyF4weVIvGopnTIxUMHYDFkM8XqTR+RQ9L5Wa4nAqL8zcW1jKKtKurbPBvber8wgAqVCm7JCMapzcXhKcJ05VGWqkpprAJPSci0c+sEVDOIYztr4EsLJiGxwV/CSfgSmXOG3stZSDdtqVt/GFybQU9EC58M0AS05zbuUTTcWC5zAoGAJVDczGfUIePTG3lpLPA4h+pbFNwUd4VWUl4yc4h3nc9zwCcW98NfjgctWv3Lv3+31zZFoZI5CxuBK9vG9scaPEaiAx37tv92M3a6uahpxMRJkmKq202dfO5w/6hw2EiKXTGdLsfHpGsCn2k4YhQOubVnwMPHLN9RQ7+HpNjSmokCgYBJIY6+hVtLYeyzUZ8Hirmgr527pT4SjZTc+YBRv2037oF9sp8pBBaWh/IEXASWHLeMESL73jKfJtSHby3JdJcTB3a4yPRSlxthAvV4EcIx8xDYjIhVDRWDctYccZKVe8EXCCDeQXyLJVErgFSruHAv8breEmzHYhBTGgA7kJaPdQKBgBByMx63HEUwQIrNlVoOl8miAB4U39pKkPTMVQnML8jBAsGF6fU+O7RUObHU9VSxRh6fjlUWR4HGT1/6uzhr8Ck4RwY2waf3MIrradfVZH69aBWpB6CXoHM6i/M5QuUZoPUhPexQfPF/CIR8+gDtHpfn74YPd83F0gVJRfJ62/Zu"; // privatekey;
            this.publickey = "MIIBIjANBgkqhkiG9w0BAQEFAAOCAQ8AMIIBCgKCAQEAsw2/nTD9no4YTUm6/QhSJ7ajiNmTHmqp6nCDcv3vU3LBlPIvt8HUBrS86BxMJevF1QAa3ACKr9ANPV4TN4mhMD9MlcGCxsotwiWRpKAT1sEWJqyk3gvhFhk/OWYgau6OB/0jf3E+R9QssXQjgjwZtjT9T1j7AcgvUv3GOzpK1GPo/JOrbnOmXprXxLLDxWUSNwfAiB5iwXaWDpFtMQnVblvODl6PkQ4/YXOIEbqroXMT/XAt5GhOTULhHkQES9FY16B8IOkhPIHJYPutH3aAYAAbgHs+QthiZ9mtl77D8+iVGxTmLSGWzqicCgyOz1s0V3ZGVVcEphWmF4w5kuG2gQIDAQAB"; // publickey;
            this.charset = charset;
            //this.signType = signType;
            this.signType = "RSA2";
            this.format = format;
            this.authtoken = authtoken;
        }

        public AlipayParkService(int type, long mallID, string appid = "", string autoken = "", string privatekey = "", string publickey = "")
        {
            this.mallID = mallID;
            this.appid = "2021002170698014"; // mallcoo27 支付宝小程序服务商appid 
            if (!string.IsNullOrWhiteSpace(appid))
            {
                this.appid = appid; // 2021002170686218 测试环境的服务商
            }
            this.privatekey = "MIIEpAIBAAKCAQEAvN8n6Aw88VebQ9OtuTLHuKztE1trtMPqFUjL8esWbTJqOJPohPYt93FmxNH1XMFscHh50BruwUgx9gvsrNZqGSH8nhsuBPwwEkl/b0LEJ9DbY6TvFbGRogmmNw/7sXdiTwVMzGbOER3iLPtaXSB6YhNtIeAxb3QCucFZVImG8vIbznwllGYYwgweVa7evj49M/GFMEYDhqwP0+0ojuLOek2ZC66bq2+NoKmHMptNxFFUPAiP5fIqnpIeKhd5aLttKwTsCHj0AEGp43vvt1D4fF6t7t+DRNpsLyjt6ikhTgtd4ZuS2L9TSqr132rnGGkC0r9jegsCw3oJQgxf7Ci1MQIDAQABAoIBABz9N3fTYQs+AhPQCqsRUzxSNnUxI//zzhsEOGFiTuflxA35DchSrM1892QgQcPB4G4G39OEPr8l4J0+SU5h/pjq8YYm79JODubPpyKhoc/mq7XIm/W9cnfneT6cUmpzw4ATdS0uXlScPJng3obKtF4XUznO2meb68stFRP3o+Hn6cFDj/TtoHag17Xd43E7Nepc/ZTO0+wv3h+fR/DCQMkzmyVjWgLeHIqvu1iCWirhHX33RX6wIDtOM4yEp2uT8yp1yYw9dKbzOgSpvYy9bgs6wUxiZ0HYn2e+NdS4olapm86EB68uqj2G3CFH5Jo8lE6MPeSSRSDoodXxjIqPnU0CgYEA3ouZ0McE+0Y4tm/gIGXR8vx02BCJJ1VbXb0T3yJGjz8EL3YY/EkU3uDmte5CwZVHK3o4VmGmXB28pKfNcU7RKvoY2/472NxLtLUjagy+P3XyzaGpaeSGecc/s2nsCopg7QuWWblbDfmkdJYi2o6/D0F+tfwRLKdMt4JoLxSZ8J8CgYEA2UOqO/Ni9on312aelaXmsy7JGoM19RULt/ssq/CJlBHesUBQl6rVD30z4+pjbEOFBYhNgKZvG43t9grMB/FQKpAunSIcTc0AcaIzGv5ny1uOZe9pKR+WKTcvM3P8RELXCtr2OmPEOzvFsWiIhDMatLP6TDO8DUFdhyCygbgFeC8CgYEAh/Dcr6SyzU8y23ZxgTjRS82dDlLjhQxl+FfEaLwGQABtbRSF5K47un3FUILPcnLee5d4DIQv2/sqPaZnH3zW1prZTqD5K9o9wJAZpvFL0XYaMDQ9SXsYDhGBPvZIApRO6t32JK7OCTZil/kSJ1GlMgt+/GmSkCVN/pcBTykVc98CgYEAiqmP5XFBsP1/K394KSRX5/YtLXmen0uOTh7FdPswo0sAaPoWNaY3Ewqiaoz2ZWt2Y4CJjlkqwlhEDmr3qv4NXwzkYy8ZB2KWLPALU+gYkIZfjJlO8YsSSD3LJziYQWyzWF9FFSEFZZSRaNfBgTYojjnrvmSqWX9lVM++feHXw8sCgYAs3Y1R55L6Gv/hxErZfcsblqasH1B1dnPDmedaCSMPUKPSJhFzcjBdF1nKr8o8IdtWywXELe1REcuaRpXuSC57kgYXqPvRXxzJ4mLEzwTo22CixlEQoTNEdyEU9EQpVXOqnAz77Zr1gxAc6/LRsjA8Gz1rPXpbG/0rOf1rpcZmwQ=="; // privatekey;
            this.publickey = "MIIBIjANBgkqhkiG9w0BAQEFAAOCAQ8AMIIBCgKCAQEAsw2/nTD9no4YTUm6/QhSJ7ajiNmTHmqp6nCDcv3vU3LBlPIvt8HUBrS86BxMJevF1QAa3ACKr9ANPV4TN4mhMD9MlcGCxsotwiWRpKAT1sEWJqyk3gvhFhk/OWYgau6OB/0jf3E+R9QssXQjgjwZtjT9T1j7AcgvUv3GOzpK1GPo/JOrbnOmXprXxLLDxWUSNwfAiB5iwXaWDpFtMQnVblvODl6PkQ4/YXOIEbqroXMT/XAt5GhOTULhHkQES9FY16B8IOkhPIHJYPutH3aAYAAbgHs+QthiZ9mtl77D8+iVGxTmLSGWzqicCgyOz1s0V3ZGVVcEphWmF4w5kuG2gQIDAQAB"; // publickey;
            this.authtoken = autoken; // 支付宝小程序支付需要找个值
            if (!string.IsNullOrWhiteSpace(privatekey))
            {
                this.privatekey = privatekey;
            }
            if (!string.IsNullOrWhiteSpace(publickey))
            {
                this.publickey = publickey;
            }
            //当面付
            //this.appid = "2021002127680935";
            //this.privatekey = "MIIEpAIBAAKCAQEAlIRSLiXleBVCi/Xzwpg8bDPh4cP9QlEm6xpB87WKCdS4OSVEJ0EhYYBms8sW5Z+WC846+oO51Fyrb5TPjlaBZ1+qKmbNTa2U2E7AJE4kyziodSDllmuRf0nMdLKOCBbPRuQyvp+TpUdVjGvDvdOUF0o4dyLiRxpjwRC4t+UP/v2f8MvSrpbs8fsJ/HbIcbPLR7Fh9WP61PNTlXfe1CKsXJ69p9vo188DkpjNV5pdINmGD4gEcHVMOGcWMrKdmG06dU6VYO1bznapt0AhHu5TZcg17NvY2pJ/ejMqPsr/o8mDSA43l1ZrM1asuEYa8/7XI9aHHM2emj7w/Xza7PPZ4wIDAQABAoIBAQCP/Az0YpcqqWnf6S5O/Wqu+EnIqEszbRvPGKDSFrFiQJHuDRwa9oDXVzW6n21uZx6ACYuSbfzOTp2CSwJCm8lPICcIfqwR3/SLFSYgzIXNY/uluqP7BgSEJFcM2ELswrhnoTs1Jd5tgVAGGEAoHCTZw4IktnQrvQDzHzQGTRQJ//BfkPSTTp65+cQtjrpxpL5oXzsST2XztsMXR0y4PjSSDIFDZ/wTg38K9iLetlDNar1ciMui829fnT+IVN82JcF7EMgTEvB4/Df+GZ5TSFTkSy+ASMJFfHy4fQrAtANklX3kXA+AoXm5+uWh95bhqlEjr996F01N3WUxPRi68PApAoGBAP1ZZGhsHlJgGmrFLKbROZyoK2eD76BwPoiMoLimyhPnfVnrhcghIbFJQmQP4gDEhWEqB6J+fi04luSHyKGTK/kN0Tt+Te5hzEa/txBBHfOQZI04m7aZvXN9kgIjhNT2dcmQnbZ7I0JWd5HDT3D+WURsAwp+Cbcisaz34xXNoKPvAoGBAJYSIWh2KxdFAunUmZkmadkF/n4LihGz/CJNO9A5o6nRcBsWIxi//oCj1eTpQYsMJ43vbsZHsXa/+RGysloQlsqxtaRLz8qHxFF6qV2ojM0BPPrhdu6YNIyESrn3ff6D40IG+6z7E4iMl50YS1Mx4bmdjleIMeHYfYUCbbYeHyVNAoGBAPVjvmN+RahYOX4tWWCCyyC3qsLrAhEOZyNvwsTXmGfLEpkkDUKZBL9pTAsLb0Z7Ew3X3elASAqZA157PpNxr2feQEk1v1okE+57B1+REue1dg9rQzeMlfnlKKU1rhVwWwpPLtNvVemNQudGnA2/7srdK9zf050014/H0oZt0yi1AoGAGhc427J/t2H2KbUepzO4f1S9dCiJbp5+HXCUD5WV0LZq6SqmG211z+OsEkpDbOtGDTUtayeXwO+LW/pXa7Uqoj7XN6M+kxWbmhbbTz84i4PFmFCOntizeiKd40sWCqPfZOFV7DMSqFDZIyTQI7yuY9jyoGE7WuqKmA9eB6WhAJkCgYBteBcfL3iF5V0zC5nxA9/WMMkyx2dO+lb531cnGdm0Z04s6vwbWoonEA0NmObC/OlwBOdyqdmw13DhCAnIlYVrAy+Vo0ZDZ7A9ufrSVjjKY+IKsEj63gu2Zwff+tGiXSXTGRayAmh740XreUwPp6ruTBQFrpUEqCAWcpxJOxckFg==";
            //this.publickey = "MIIBIjANBgkqhkiG9w0BAQEFAAOCAQ8AMIIBCgKCAQEApm/TIWgfQN+x3G/AV12xSUa6V2DWK9H36Q7wQJhYmVKdiZmM0gpg+1tBnT0b6DpaQMLRmINze8/4QrogZAuDLkDphYzsqDo0P+JpYgLkL3LngAEaSPQMfM4x3yrRvAo9LmtUpNOgh/s6c4z7OdCrjPNCCjxPqYCKoZzaxrJl5lEKP2pJPlktVLsYmlhMq5SuK46lkTJC24nxXA4nrNuVM7JtIVcHhTLJflRlimx+wOJiJXZYWwN2XgEW0K2moTdkYCIOG42d9Bq+D/9tHQQ5ARgf2rjRHl/tF94coqr1CZ2HcHroDz1jZJ4x/sF3XF59M+upL+/CsQZbhdb06knttQIDAQAB";

            this.charset = "utf-8";
            this.signType = "RSA2";
            this.format = "json";
        }

        #endregion

        #region 接口

        #region 根据auth_code获取access_token
        /// <summary>
        /// 根据auth_code获取access_token
        /// </summary>
        /// <param name="auth_code"></param>
        /// <returns></returns>
        public async Task<ResponseModel<string>> GetAccessTokenByAuthCode(string auth_code)
        {
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<string> res = new ResponseModel<string>();

            var method = "alipay.system.oauth.token";
            var resNode = "alipay_system_oauth_token_response";
            try
            {
                var paramters = GetPublicParamters(method, "1.0");
                paramters.Add("code", auth_code);
                paramters.Add("grant_type", "authorization_code");
                paramters.Add("refresh_token", null);
                paramters.Add("sign", GetRSA2Sign(GetSignContent(paramters)));

                result = await DoPost(method, paramters, charset, "根据auth_code获取access_token");
                if (result.Code == 1)
                {
                    var body = JObject.Parse(result.Data.Response);

                    // api 设计不合理进行的特殊处理
                    if (body["error_response"] != null) resNode = "error_response";

                    var bVerifyResultOriginal = RSACheckContent(body, resNode, "sign", charset, signType);
                    if (!bVerifyResultOriginal)
                    {
                        err = "数据来源验证不通过";
                    }
                    else
                    {
                        if (string.IsNullOrEmpty((string)body[resNode]["code"]))
                        {
                            res.Data = string.Format("{0},{1}", (string)body[resNode]["access_token"], (string)body[resNode]["user_id"]);
                        }
                        else
                        {
                            err = string.Format("msg:{0},submsg:{1}",
                                (string)body[resNode]["msg"],
                                (string)body[resNode]["sub_msg"]);
                        }
                    }
                }
                else
                {
                    err = string.IsNullOrWhiteSpace(result.Message) ? result.Data.ExMessage : result.Message;
                }

            }
            catch (Exception ex)
            {
                err = string.Format("接口异常:{0}", ex.Message);
            }
            finally
            {
                HandleRes(err, res, result);
            }
            return res;
        }

        #endregion

        #region 停车ISV系统配置
        /// <summary>
        /// 停车ISV系统配置
        /// </summary>
        /// <param name="merchant_name">商户简称</param>
        /// <param name="merchant_service_phone">商户客服电话</param>
        /// <param name="account_no">签约支付宝账号</param>
        /// <param name="merchant_logo">商户在停车平台首页露出的LOGO</param>
        /// <returns></returns>
        public async Task<ResponseModel<string>> ISVCofingSet(ISVConfigInfo configInfo)
        {
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<string> res = new ResponseModel<string>();

            var method = "alipay.eco.mycar.parking.config.set";
            var resNode = "alipay_eco_mycar_parking_config_set_response";
            try
            {
                var paramters = GetPublicParamters(method, "1.0");
                paramters.Add("biz_content", Newtonsoft.Json.JsonConvert.SerializeObject(configInfo));
                paramters.Add("sign", GetRSA2Sign(GetSignContent(paramters)));

                result = await DoPost(method, paramters, charset, "停车ISV系统配置");
                if (result.Code == 1)
                {
                    var body = JObject.Parse(result.Data.Response);
                    var bVerifyResultOriginal = RSACheckContent(body, resNode, "sign", charset, signType);
                    if (!bVerifyResultOriginal)
                    {
                        err = "数据来源验证不通过";
                    }
                    else
                    {
                        if ((string)body[resNode]["code"] == "10000")
                        {
                            res.Data = "支付宝：停车ISV系统配置成功";
                        }
                        else
                        {
                            err = string.Format("msg:{0},submsg:{1}",
                                (string)body[resNode]["msg"],
                                (string)body[resNode]["sub_msg"]);
                        }
                    }
                }
                else
                {
                    err = string.IsNullOrWhiteSpace(result.Message) ? result.Data.ExMessage : result.Message;
                }

            }
            catch (Exception ex)
            {
                err = string.Format("接口异常:{0}", ex.Message);
            }
            finally
            {
                HandleRes(err, res, result);
            }
            return res;
        }
        #endregion

        #region ISV系统配置查询
        public async Task<ResponseModel<ISVConfigInfo>> ISVConfigQuery()
        {
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<ISVConfigInfo> res = new ResponseModel<ISVConfigInfo>();

            var method = "alipay.eco.mycar.parking.config.query";
            var resNode = "alipay_eco_mycar_parking_config_query_response";

            try
            {
                var paramters = GetPublicParamters(method, "1.0");
                paramters.Add("biz_content", Newtonsoft.Json.JsonConvert.SerializeObject(new
                {
                    interface_name = "alipay.eco.mycar.parking.userpage.query",
                    interface_type = "interface_page"
                }));
                paramters.Add("sign", GetRSA2Sign(GetSignContent(paramters)));

                result = await DoPost(method, paramters, charset, "ISV系统配置查询");
                if (result.Code == 1)
                {
                    var body = JObject.Parse(result.Data.Response);
                    var bVerifyResultOriginal = RSACheckContent(body, resNode, "sign", charset, signType);
                    if (!bVerifyResultOriginal)
                    {
                        err = "数据来源验证不通过";
                    }
                    else
                    {
                        if ((string)body[resNode]["code"] == "10000")
                        {
                            res.Data = new ISVConfigInfo();
                            {
                                res.Data.merchant_name = (string)body[resNode]["merchant_name"];
                                res.Data.merchant_service_phone = (string)body[resNode]["merchant_service_phone"];
                                res.Data.account_no = (string)body[resNode]["account_no"];
                                res.Data.merchant_logo = (string)body[resNode]["merchant_logo"];
                                res.Data.interface_info_list.Add(new InterfaceInfo()
                                {
                                    interface_name = (string)body[resNode]["interface_info_list"]["interface_name"],
                                    interface_type = (string)body[resNode]["interface_info_list"]["interface_type"],
                                    interface_url = (string)body[resNode]["interface_info_list"]["interface_url"],
                                });
                            };

                        }
                        else
                        {
                            err = string.Format("msg:{0},submsg:{1}",
                                (string)body[resNode]["msg"],
                                (string)body[resNode]["sub_msg"]);
                        }
                    }
                }
                else
                {
                    err = string.IsNullOrWhiteSpace(result.Message) ? result.Data.ExMessage : result.Message;
                }

            }
            catch (Exception ex)
            {
                err = string.Format("接口异常:{0}", ex.Message);
            }
            finally
            {
                HandleRes(err, res, result);
            }
            return res;
        }
        #endregion

        #region 录入停车场信息
        /// <summary>
        /// 录入停车场信息
        /// </summary>
        /// <param name="parkingLotInfo">停车场信息</param>
        /// <returns>支付宝停车场ID</returns>
        public async Task<ResponseModel<string>> CreateParkinglotInfo(ParkingLotInfo2018 parkingLotInfo)
        {
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<string> res = new ResponseModel<string>();

            var method = "alipay.eco.mycar.parking.parkinglotinfo.create";
            var resNode = "alipay_eco_mycar_parking_parkinglotinfo_create_response";

            try
            {
                var paramters = GetPublicParamters(method, "1.0");
                paramters.Add("biz_content", Newtonsoft.Json.JsonConvert.SerializeObject(parkingLotInfo));
                paramters.Add("sign", GetRSA2Sign(GetSignContent(paramters)));

                result = await DoPost(method, paramters, charset, "录入停车场信息");
                if (result.Code == 1)
                {
                    var body = JObject.Parse(result.Data.Response);
                    var bVerifyResultOriginal = RSACheckContent(body, resNode, "sign", charset, signType);
                    if (!bVerifyResultOriginal)
                    {
                        err = "数据来源验证不通过";
                    }
                    else
                    {
                        if ((string)body[resNode]["code"] == "10000")
                        {
                            res.Data = (string)body[resNode]["parking_id"];
                        }
                        else
                        {
                            err = string.Format("msg:{0},submsg:{1}",
                                (string)body[resNode]["msg"],
                                (string)body[resNode]["sub_msg"]);
                        }
                    }
                }
                else
                {
                    err = string.IsNullOrWhiteSpace(result.Message) ? result.Data.ExMessage : result.Message;
                }

            }
            catch (Exception ex)
            {
                err = string.Format("接口异常:{0}", ex.Message);
            }
            finally
            {
                HandleRes(err, res, result);
            }
            return res;
        }
        #endregion

        #region 查询停车场信息
        /// <summary>
        /// 查询停车场信息
        /// </summary>
        /// <param name="parkingLotInfo">停车场信息</param>
        /// <returns>支付宝停车场ID</returns>
        public async Task<ResponseModel<string>> QueryParkinglotInfo(ParkingLotInfoQuery parkingLotInfo)
        {
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<string> res = new ResponseModel<string>();

            var method = "alipay.eco.mycar.parking.parkinglotinfo.query";
            var resNode = "alipay.eco.mycar.parking.parkinglotinfo.query_response";

            try
            {
                var paramters = GetPublicParamters(method, "1.0");
                paramters.Add("biz_content", Newtonsoft.Json.JsonConvert.SerializeObject(parkingLotInfo));
                paramters.Add("sign", GetRSA2Sign(GetSignContent(paramters)));

                result = await DoPost(method, paramters, charset, "查询停车场信息");
                if (result.Code == 1)
                {
                    var body = JObject.Parse(result.Data.Response);
                    var bVerifyResultOriginal = RSACheckContent(body, resNode, "sign", charset, signType);
                    if (!bVerifyResultOriginal)
                    {
                        err = "数据来源验证不通过";
                    }
                    else
                    {
                        if ((string)body[resNode]["code"] == "10000")
                        {
                            res.Data = (string)body[resNode]["parking_id"];
                        }
                        else
                        {
                            err = string.Format("msg:{0},submsg:{1}",
                                (string)body[resNode]["msg"],
                                (string)body[resNode]["sub_msg"]);
                        }
                    }
                }
                else
                {
                    err = string.IsNullOrWhiteSpace(result.Message) ? result.Data.ExMessage : result.Message;
                }

            }
            catch (Exception ex)
            {
                err = string.Format("接口异常:{0}", ex.Message);
            }
            finally
            {
                HandleRes(err, res, result);
            }
            return res;
        }
        #endregion

        #region 修改停车场信息
        /// <summary>
        /// 修改停车场信息
        /// </summary>
        /// <param name="parkingLotInfo">停车场信息</param>
        /// <returns></returns>
        public async Task<ResponseModel<string>> UpdateParkinglotInfo(ParkingLotInfo parkingLotInfo)
        {
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<string> res = new ResponseModel<string>();

            var method = "alipay.eco.mycar.parking.parkinglotinfo.update";
            var resNode = "alipay_eco_mycar_parking_parkinglotinfo_update_response";

            try
            {
                var paramters = GetPublicParamters(method, "1.0");
                paramters.Add("biz_content", Newtonsoft.Json.JsonConvert.SerializeObject(new
                {
                    city_id = parkingLotInfo.city_id,
                    out_parking_id = parkingLotInfo.out_parking_id,
                    parking_address = parkingLotInfo.parking_address,
                    longitude = parkingLotInfo.longitude,
                    latitude = parkingLotInfo.latitude,
                    parking_start_time = parkingLotInfo.parking_start_time,
                    parking_end_time = parkingLotInfo.parking_end_time,
                    parking_number = parkingLotInfo.parking_number,
                    parking_lot_type = ((int)parkingLotInfo.parking_lot_type).ToString(),
                    parking_type = parkingLotInfo.parking_type,
                    payment_mode = ((int)parkingLotInfo.payment_mode).ToString(),
                    pay_type = parkingLotInfo.pay_type,
                    parking_name = parkingLotInfo.parking_name
                }));
                paramters.Add("sign", GetRSA2Sign(GetSignContent(paramters)));

                result = await DoPost(method, paramters, charset, "修改停车场信息");
                if (result.Code == 1)
                {
                    var body = JObject.Parse(result.Data.Response);
                    var bVerifyResultOriginal = RSACheckContent(body, resNode, "sign", charset, signType);
                    if (!bVerifyResultOriginal)
                    {
                        err = "数据来源验证不通过";
                    }
                    else
                    {
                        if ((string)body[resNode]["code"] == "10000")
                        {
                            res.Data = "支付宝：修改停车场信息成功";
                        }
                        else
                        {
                            err = string.Format("msg:{0},submsg:{1}",
                                (string)body[resNode]["msg"],
                                (string)body[resNode]["sub_msg"]);
                        }
                    }
                }
                else
                {
                    err = string.IsNullOrWhiteSpace(result.Message) ? result.Data.ExMessage : result.Message;
                }

            }
            catch (Exception ex)
            {
                err = string.Format("接口异常:{0}", ex.Message);
            }
            finally
            {
                HandleRes(err, res, result);
            }
            return res;
        }
        #endregion

        #region 车辆入场
        /// <summary>
        /// 车辆入场通知
        /// </summary>
        /// <param name="parking_id"></param>
        /// <param name="car_number"></param>
        /// <param name="in_time"></param>
        /// <returns></returns>
        public async Task<ResponseModel<string>> EnterInfoNotify(string parking_id, string car_number, DateTime in_time, string car_color, int free_minutes = 0)
        {
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<string> res = new ResponseModel<string>();

            var method = "alipay.eco.mycar.parking.enterinfo.sync";
            var resNode = "alipay_eco_mycar_parking_enterinfo_sync_response";

            try
            {
                var paramters = GetPublicParamters(method, "1.0");
                paramters.Add("biz_content", Newtonsoft.Json.JsonConvert.SerializeObject(new
                {
                    parking_id = parking_id,
                    car_number = car_number,
                    in_time = in_time.ToString("yyyy-MM-dd HH:mm:ss"),
                    car_color = car_color,
                    free_minutes = free_minutes,
                    isv_url = string.Format(isv_url, mallID),
                    agreement_query = true
                }));
                paramters.Add("sign", GetRSA2Sign(GetSignContent(paramters)));

                result = await DoPost(method, paramters, charset, "车场入场通知");
                if (result.Code == 1)
                {
                    var body = JObject.Parse(result.Data.Response);
                    var bVerifyResultOriginal = RSACheckContent(body, resNode, "sign", charset, signType);
                    if (!bVerifyResultOriginal)
                    {
                        err = "数据来源验证不通过";
                    }
                    else
                    {
                        if ((string)body[resNode]["code"] == "10000")
                        {
                            res.Data = (string)body[resNode]["serial_no"];
                        }
                        else
                        {
                            err = string.Format("msg:{0},submsg:{1}",
                                (string)body[resNode]["msg"],
                                (string)body[resNode]["sub_msg"]);
                        }
                    }
                }
                else
                {
                    err = string.IsNullOrWhiteSpace(result.Message) ? result.Data.ExMessage : result.Message;
                }

            }
            catch (Exception ex)
            {
                err = string.Format("接口异常:{0}", ex.Message);
            }
            finally
            {
                HandleRes(err, res, result);
            }
            return res;
        }
        #endregion

        #region 车牌查询
        /// <summary>
        /// 车牌查询
        /// </summary>
        /// <param name="car_id">支付宝用户车辆ID</param>
        /// <returns></returns>
        public async Task<ResponseModel<string>> PlateNoQuery(string car_id, string auth_token)
        {
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<string> res = new ResponseModel<string>();

            var method = "alipay.eco.mycar.parking.vehicle.query";
            var resNode = "alipay_eco_mycar_parking_vehicle_query_response";

            try
            {
                var paramters = GetPublicParamters(method, "1.0", auth_token);
                paramters.Add("biz_content", Newtonsoft.Json.JsonConvert.SerializeObject(new
                {
                    car_id = car_id
                }));
                paramters.Add("sign", GetRSA2Sign(GetSignContent(paramters)));
                
                result = await DoPost(method, paramters, charset, "车牌查询");
                if (result.Code == 1)
                {
                    var body = JObject.Parse(result.Data.Response);
                    
                    var bVerifyResultOriginal = RSACheckContent(body, resNode, "sign", charset, signType);
                    if (!bVerifyResultOriginal)
                    {
                        err = "数据来源验证不通过";
                    }
                    else
                    {
                        if ((string)body[resNode]["code"] == "10000")
                        {
                            res.Data = (string)body[resNode]["car_number"];
                        }
                        else
                        {
                            err = string.Format("msg:{0},submsg:{1}",
                                (string)body[resNode]["msg"],
                                (string)body[resNode]["sub_msg"]);
                        }
                    }
                }
                else
                {
                    err = string.IsNullOrWhiteSpace(result.Message) ? result.Data.ExMessage : result.Message;
                }

            }
            catch (Exception ex)
            {
                err = string.Format("接口异常:{0}", ex.Message);
            }
            finally
            {
                HandleRes(err, res, result);
            }
            return res;
        }
        #endregion

        #region 订单同步
        /// <summary>
        /// 订单同步
        /// </summary>
        /// <param name="order">订单详情</param>
        /// <returns></returns>
        public async Task<ResponseModel<string>> OrderSync(ParkFeeOrder order)
        {
            #region 获取授权



            #endregion
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<string> res = new ResponseModel<string>();

            var method = "alipay.eco.mycar.parking.order.sync";
            var resNode = "alipay_eco_mycar_parking_order_sync_response";

            try
            {
                string payType = Dict.Get_PayTypeDict_Ali(order.PayType);
                string orderStatus = Dict.Get_OrderStatus_Ali(order.OrderStatus);
                var paramters = GetPublicParamters(method, "1.0");
                paramters.Add("biz_content", Newtonsoft.Json.JsonConvert.SerializeObject(new
                {
                    user_id = order.OpenId,
                    out_parking_id = order.ParkID,
                    parking_name = order.ParkName,
                    car_number = order.PlateNo,
                    out_order_no = order.PayOrderID,
                    order_status = orderStatus,
                    order_time = order.CreateTime.ToString("yyyy-MM-dd HH:mm:ss"),
                    order_no = order.PaymentPlatformTradeNo,
                    pay_time = order.PayTime.Value.ToString("yyyy-MM-dd HH:mm:ss"),
                    pay_type = payType,
                    pay_money = (order.OrderPrice / 100.0).ToString("f2"),
                    in_time = order.EntryTime,
                    parking_id = order.ThirdPayParkID,
                    in_duration = order.ParkingMinutes,
                    card_number = string.IsNullOrWhiteSpace(order.Barcode) ? "*" : order.Barcode
                }));
                paramters.Add("sign", GetRSA2Sign(GetSignContent(paramters)));

                result = await DoPost(method, paramters, charset, "订单同步");
                if (result.Code == 1)
                {
                    var body = JObject.Parse(result.Data.Response);
                    var bVerifyResultOriginal = RSACheckContent(body, resNode, "sign", charset, signType);
                    if (!bVerifyResultOriginal)
                    {
                        err = "数据来源验证不通过";
                    }
                    else
                    {
                        if ((string)body[resNode]["code"] == "10000")
                        {
                            res.Data = "支付宝：订单同步成功";
                        }
                        else
                        {
                            err = string.Format("msg:{0},submsg:{1}",
                                (string)body[resNode]["msg"],
                                (string)body[resNode]["sub_msg"]);
                        }
                    }
                }
                else
                {
                    err = string.IsNullOrWhiteSpace(result.Message) ? result.Data.ExMessage : result.Message;
                }

            }
            catch (Exception ex)
            {
                err = string.Format("接口异常:{0}", ex.Message);
            }
            finally
            {
                HandleRes(err, res, result);
            }
            return res;
        }
        #endregion

        #region 订单更新
        /// <summary>
        /// 订单更新
        /// </summary>
        /// <param name="user_id">停车缴费支付宝用户的ID</param>
        /// <param name="order_no">支付宝支付流水号</param>
        /// <param name="order_status">用户停车订单状态</param>
        /// <returns></returns>
        public async Task<ResponseModel<string>> OrderUpdate(ParkFeeOrder order)
        {
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<string> res = new ResponseModel<string>();

            var method = "alipay.eco.mycar.parking.order.update";
            var resNode = "alipay_eco_mycar_parking_order_update_response";

            try
            {
                string orderStatus = Dict.Get_OrderStatus_Ali(order.OrderStatus);
                var paramters = GetPublicParamters(method, "1.0");
                paramters.Add("biz_content", Newtonsoft.Json.JsonConvert.SerializeObject(new
                {
                    user_id = order.UID,
                    order_no = order.PaymentPlatformTradeNo,
                    order_status = orderStatus
                }));
                paramters.Add("sign", GetRSA2Sign(GetSignContent(paramters)));

                result = await DoPost(method, paramters, charset, "订单更新");
                if (result.Code == 1)
                {
                    var body = JObject.Parse(result.Data.Response);
                    var bVerifyResultOriginal = RSACheckContent(body, resNode, "sign", charset, signType);
                    if (!bVerifyResultOriginal)
                    {
                        err = "数据来源验证不通过";
                    }
                    else
                    {
                        if ((string)body[resNode]["code"] == "10000")
                        {
                            res.Data = "支付宝：订单更新成功";
                        }
                        else
                        {
                            err = string.Format("msg:{0},submsg:{1}",
                                (string)body[resNode]["msg"],
                                (string)body[resNode]["sub_msg"]);
                        }
                    }
                }
                else
                {
                    err = string.IsNullOrWhiteSpace(result.Message) ? result.Data.ExMessage : result.Message;
                }

            }
            catch (Exception ex)
            {
                err = string.Format("接口异常:{0}", ex.Message);
            }
            finally
            {
                HandleRes(err, res, result);
            }
            return res;
        }
        #endregion

        #region 车辆出场
        /// <summary>
        /// 车辆出场
        /// </summary>
        /// <param name="parking_id">支付宝停车场ID</param>
        /// <param name="car_number">车牌号</param>
        /// <param name="out_time">车辆离场时间</param>
        /// <returns></returns>
        public async Task<ResponseModel<string>> ExitInfoNotify(string parking_id, string car_number, DateTime out_time, string serial_no, string car_color)
        {
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<string> res = new ResponseModel<string>();

            var method = "alipay.eco.mycar.parking.exitinfo.sync";
            var resNode = "alipay_eco_mycar_parking_exitinfo_sync_response";

            try
            {
                var paramters = GetPublicParamters(method, "1.0");
                paramters.Add("biz_content", Newtonsoft.Json.JsonConvert.SerializeObject(new
                {
                    parking_id = parking_id,
                    car_number = car_number,
                    out_time = out_time.ToString("yyyy-MM-dd HH:mm:ss"),
                    serial_no = serial_no,
                    car_color = car_color,
                    isv_url = string.Format(isv_url, mallID)
                }));
                paramters.Add("sign", GetRSA2Sign(GetSignContent(paramters)));

                result = await DoPost(method, paramters, charset, "车辆出场通知");
                if (result.Code == 1)
                {
                    var body = JObject.Parse(result.Data.Response);
                    var bVerifyResultOriginal = RSACheckContent(body, resNode, "sign", charset, signType);
                    if (!bVerifyResultOriginal)
                    {
                        err = "数据来源验证不通过";
                    }
                    else
                    {
                        if ((string)body[resNode]["code"] == "10000")
                        {
                            res.Data = "支付宝：车辆出场通知成功";
                        }
                        else
                        {
                            err = string.Format("msg:{0},submsg:{1}",
                                (string)body[resNode]["msg"],
                                (string)body[resNode]["sub_msg"]);
                        }
                    }
                }
                else
                {
                    err = string.IsNullOrWhiteSpace(result.Message) ? result.Data.ExMessage : result.Message;
                }

            }
            catch (Exception ex)
            {
                err = string.Format("接口异常:{0}", ex.Message);
            }
            finally
            {
                HandleRes(err, res, result);
            }
            return res;
        }
        #endregion

        #region 车牌代扣状态查询
        /// <summary>
        /// 车牌代扣状态查询
        /// </summary>
        /// <param name="car_number">车牌</param>
        /// <returns></returns>
        public async Task<ResponseModel<AgreementInfo>> AgreementQuery(string car_number)
        {
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<AgreementInfo> res = new ResponseModel<AgreementInfo>();
            res.Data = new AgreementInfo(appid, System.Web.HttpUtility.UrlEncode(System.Web.HttpUtility.UrlEncode(car_number)));

            var method = "alipay.eco.mycar.parking.agreement.query";
            var resNode = "alipay_eco_mycar_parking_agreement_query_response";

            try
            {
                var paramters = GetPublicParamters(method, "1.0");
                paramters.Add("biz_content", Newtonsoft.Json.JsonConvert.SerializeObject(new
                {
                    car_number = car_number,
                    ver = "v2.1"
                }));
                paramters.Add("sign", GetRSA2Sign(GetSignContent(paramters)));

                result = await DoPost(method, paramters, charset, "车牌代扣状态查询");
                if (result.Code == 1)
                {
                    var body = JObject.Parse(result.Data.Response);
                    var bVerifyResultOriginal = RSACheckContent(body, resNode, "sign", charset, signType);
                    if (!bVerifyResultOriginal)
                    {
                        err = "数据来源验证不通过";
                    }
                    else
                    {
                        if ((string)body[resNode]["code"] == "10000")
                        {
                            string agreement_scene = (string)body[resNode]["agreement_scene"];
                            //string car_status = (string)body[resNode]["car_status"];
                            //(!string.IsNullOrWhiteSpace(car_status) && car_status == "NORMAL")
                            //        &&
                            if ((string)body[resNode]["advance_status"] == "0" && !string.IsNullOrWhiteSpace(agreement_scene))
                            {
                                var agreement_scene_arr = agreement_scene.Split(',').ToList();
                                if ((agreement_scene_arr.Contains("PLATE_PAY") || agreement_scene_arr.Contains("ETC_PAY")))
                                {
                                    res.Data.agreement_status = "0";
                                }
                            }
                        }
                        else
                        {
                            err = string.Format("msg:{0},submsg:{1}",
                                (string)body[resNode]["msg"],
                                (string)body[resNode]["sub_msg"]);
                        }
                    }
                }
                else
                {
                    err = string.IsNullOrWhiteSpace(result.Message) ? result.Data.ExMessage : result.Message;
                }

            }
            catch (Exception ex)
            {
                err = string.Format("接口异常:{0}", ex.Message);
            }
            finally
            {
                HandleRes(err, res, result);
            }
            return res;
        }
        #endregion

        #region 在ISV生活号中 引导用户开通无感代扣
        public string IsvNoSecPayOpen(long mid, string carNumber)
        {
            string isvAppId = appid;
            string returnUrl = Util.Config.Park_WebSiteUrl + mid + "/CallBack/WXNoSecParking";
            //string sign = EncryptHelper.StrToMd5All(System.Web.HttpUtility.UrlEncode(isvAppId + carNumber+ returnUrl));
            //string url = "https://mycar-parkingplatform.alipay-eco.com/pbizplatform/isvNoPayOpenController/withHold?"
            //    + "isvAppId=" + isvAppId
            //    + "&carNumber=" + System.Web.HttpUtility.UrlEncode(carNumber)
                //+"&returnUrl="+ System.Web.HttpUtility.UrlEncode(returnUrl)
                //+"&sign="+sign
                ;
            string url = $"alipays://platformapi/startapp?appId=2021001102642986&page=pages%2Fcredit-parking%2Findex%3FisvAppid%3D{isvAppId}%26carNumber%3D{System.Web.HttpUtility.UrlEncode(carNumber)}%26isvCreditUrl%3D{System.Web.HttpUtility.UrlEncode(returnUrl)}";
            return url;
        }
        #endregion


        #region 车辆停车缴费接口(场内支付)

        /// <summary>
        /// 车辆停车缴费接口
        /// </summary>
        /// <param name="parking_id"></param>
        /// <param name="car_number"></param>
        /// <param name="in_time"></param>
        /// <returns></returns>
        public async Task<ResponseModel<string>> PaymentInfo(long mid, string parking_id, string car_number, string serial_no, DateTime payment_time, int payment_free_minutes)
        {
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<string> res = new ResponseModel<string>();

            var method = "alipay.eco.mycar.parking.paymentinfo.sync";
            var resNode = "alipay_eco_mycar_parking_paymentinfo_sync_response"; 

            try
            {
                var paramters = GetPublicParamters(method, "1.0");
                paramters.Add("biz_content", Newtonsoft.Json.JsonConvert.SerializeObject(new
                {
                    parking_id = parking_id,
                    car_number = car_number,
                    serial_no = serial_no,
                    isv_url = string.Format(isv_url, mallID),
                    payment_time = payment_time.ToString("yyyy-MM-dd HH:mm:ss"),
                    payment_free_minutes = payment_free_minutes
                }));
                paramters.Add("sign", GetRSA2Sign(GetSignContent(paramters)));

                result = await DoPost(method, paramters, charset, "场内支付");
                if (result.Code == 1)
                {
                    var body = JObject.Parse(result.Data.Response);
                    var bVerifyResultOriginal = RSACheckContent(body, resNode, "sign", charset, signType);
                    if (!bVerifyResultOriginal)
                    {
                        err = "数据来源验证不通过";
                    }
                    else
                    {
                        if ((string)body[resNode]["code"] == "10000")
                        {
                            res.Data = (string)body[resNode]["msg"];
                        }
                        else
                        {
                            err = string.Format("msg:{0},submsg:{1}",
                                (string)body[resNode]["msg"],
                                (string)body[resNode]["sub_msg"]);
                        }
                    }
                }
                else
                {
                    err = string.IsNullOrWhiteSpace(result.Message) ? result.Data.ExMessage : result.Message;
                }

            }
            catch (Exception ex)
            {
                err = string.Format("接口异常:{0}", ex.Message);
            }
            finally
            {
                HandleRes(err, res, result);
            }
            return res;
        }
        #endregion


        #region 订单同步(蚂蚁森林，固定payType)
        /// <summary>
        /// 订单同步
        /// </summary>
        /// <param name="order">订单详情</param>
        /// <returns></returns>
        public async Task<ResponseModel<string>> OrderParkingSync(ParkFeeOrder order, bool needAuthToken = false)
        {
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<string> res = new ResponseModel<string>();

            var method = "alipay.eco.mycar.parking.order.sync";
            var resNode = "alipay_eco_mycar_parking_order_sync_response";

            try
            {
                string payType = "FTF_IN_PARKINGLOT_PAY";
                string orderStatus = Dict.Get_OrderStatus_Ali(order.OrderStatus);
                // true
                var paramters = GetPublicParamters(method, "1.0", this.authtoken, needAuthToken);
                paramters.Add("biz_content", Newtonsoft.Json.JsonConvert.SerializeObject(new
                {
                    user_id = order.FWSIdentity,
                    out_parking_id = order.ParkID,
                    parking_name = order.ParkName,
                    car_number = order.PlateNo,
                    out_order_no = order.PayOrderID,
                    order_status = orderStatus,
                    order_time = order.CreateTime.ToString("yyyy-MM-dd HH:mm:ss"),
                    order_no = order.PaymentPlatformTradeNo,
                    pay_time = order.PayTime.Value.ToString("yyyy-MM-dd HH:mm:ss"),
                    pay_type = payType,
                    pay_money = (order.OrderPrice / 100.0).ToString("f2"),
                    in_time = order.EntryTime,
                    parking_id = order.ThirdPayParkID,
                    in_duration = order.ParkingMinutes,
                    card_number = string.IsNullOrWhiteSpace(order.Barcode) ? "*" : order.Barcode
                }));
                paramters.Add("sign", GetRSA2Sign(GetSignContent(paramters)));

                result = await DoPost(method, paramters, charset, "订单同步，蚂蚁森林");
                if (result.Code == 1)
                {
                    var body = JObject.Parse(result.Data.Response);
                    var bVerifyResultOriginal = RSACheckContent(body, resNode, "sign", charset, signType);
                    if (!bVerifyResultOriginal)
                    {
                        err = "数据来源验证不通过";
                    }
                    else
                    {
                        if ((string)body[resNode]["code"] == "10000")
                        {
                            res.Data = "支付宝：订单同步成功";
                        }
                        else
                        {
                            err = string.Format("msg:{0},submsg:{1}",
                                (string)body[resNode]["msg"],
                                (string)body[resNode]["sub_msg"]);
                        }
                    }
                }
                else
                {
                    err = string.IsNullOrWhiteSpace(result.Message) ? result.Data.ExMessage : result.Message;
                }

            }
            catch (Exception ex)
            {
                err = string.Format("接口异常:{0}", ex.Message);
            }
            finally
            {
                HandleRes(err, res, result);
            }
            return res;
        }
        #endregion

        #endregion

        #region 公共

        #region 构建公共参数

        private AopDictionary GetPublicParamters(string method, string version, string auth_token = null, bool need = false)
        {
            var paramters = new AopDictionary();

            paramters.Add("method", method);
            paramters.Add("version", version);
            paramters.Add("app_id", appid);
            paramters.Add("format", format);
            paramters.Add("timestamp", DateTime.Now);
            //paramters.Add("auth_token", auth_token);
            if (need)
            {
                paramters.Add("app_auth_token", auth_token);
            }
            paramters.Add("sign_type", signType);
            paramters.Add("terminal_type", null);
            paramters.Add("terminal_info", null);
            paramters.Add("prod_code", null);
            paramters.Add("charset", charset);

            #region 联调

            //paramters.Add("ws_service_url", "11.166.191.182:12200");

            #endregion

            return paramters;
        }
        #endregion

        #region 请求封装
        /// <summary>
        /// 执行HTTP POST请求。
        /// </summary>
        /// <param name="url">请求地址</param>
        /// <param name="parameters">请求参数</param>
        /// <param name="charset">编码字符集</param>
        /// <returns>HTTP响应</returns>
        private Task<ResponseModel<ParkExternCall>> DoPost(string method, IDictionary<string, string> parameters, string charset, string memo = "支付宝接口", string url = "https://openapi.alipay.com/gateway.do")
        {
            var contentType = "application/x-www-form-urlencoded;charset=" + charset;
            var body = BuildQuery(parameters, charset);
            byte[] postBuf = Encoding.GetEncoding(charset).GetBytes(body);

            #region

            //url = "http://openapi.stable.dl.alipaydev.com/gateway.do";

            #endregion

            url = url + "?charset=" + charset;

            return HttpRequestUtil.SendRequest(mallID, method, url, body, contentType, "POST", memo, postBuf);
        }

        /// <summary>
        /// 组装普通文本请求参数。
        /// </summary>
        /// <param name="parameters">Key-Value形式请求参数字典</param>
        /// <returns>URL编码后的请求数据</returns>
        private string BuildQuery(IDictionary<string, string> parameters, string charset)
        {
            StringBuilder postData = new StringBuilder();
            bool hasParam = false;

            IEnumerator<KeyValuePair<string, string>> dem = parameters.GetEnumerator();
            while (dem.MoveNext())
            {
                string name = dem.Current.Key;
                string value = dem.Current.Value;
                // 忽略参数名或参数值为空的参数
                if (!string.IsNullOrEmpty(name) && !string.IsNullOrEmpty(value))
                {
                    if (hasParam)
                    {
                        postData.Append("&");
                    }

                    postData.Append(name);
                    postData.Append("=");

                    string encodedValue = System.Web.HttpUtility.UrlEncode(value, Encoding.GetEncoding(charset));

                    postData.Append(encodedValue);
                    hasParam = true;
                }
            }

            return postData.ToString();
        }

        #endregion

        #region 接口签名及验签
        public string GetSignContent(IDictionary<string, string> parameters)
        {
            // 第一步：把字典按Key的字母顺序排序
            IDictionary<string, string> sortedParams = new SortedDictionary<string, string>(parameters);
            IEnumerator<KeyValuePair<string, string>> dem = sortedParams.GetEnumerator();

            // 第二步：把所有参数名和参数值串在一起
            StringBuilder query = new StringBuilder("");
            while (dem.MoveNext())
            {
                string key = dem.Current.Key;
                string value = dem.Current.Value;
                if (!string.IsNullOrEmpty(key) && !string.IsNullOrEmpty(value))
                {
                    query.Append(key).Append("=").Append(value).Append("&");
                }
            }
            string content = query.ToString().Substring(0, query.Length - 1);

            return content;
        }

        public string GetRSA2Sign(string data)
        {
            byte[] signatureBytes = null;
            try
            {
                RSACryptoServiceProvider rsaCsp = null;
                //字符串获取
                rsaCsp = LoadCertificateString();

                byte[] dataBytes = null;
                if (string.IsNullOrEmpty(charset))
                {
                    dataBytes = Encoding.UTF8.GetBytes(data);
                }
                else
                {
                    dataBytes = Encoding.GetEncoding(charset).GetBytes(data);
                }
                if (null == rsaCsp)
                {
                    throw new Exception("您使用的私钥格式错误，请检查RSA私钥配置" + ",charset = " + charset);
                }
                if ("RSA2".Equals(signType))
                {
                    signatureBytes = rsaCsp.SignData(dataBytes, "SHA256");
                }
                else
                {
                    signatureBytes = rsaCsp.SignData(dataBytes, "SHA1");
                }
            }
            catch (Exception ex)
            {
                throw new Exception("您使用的私钥格式错误，请检查RSA私钥配置" + ",charset = " + charset);
            }

            return Convert.ToBase64String(signatureBytes);
        }

        private RSACryptoServiceProvider LoadCertificateString()
        {
            byte[] data = null;
            //读取
            data = Convert.FromBase64String(privatekey);

            try
            {
                RSACryptoServiceProvider rsa = DecodeRSAPrivateKey(data);
                return rsa;
            }
            catch (Exception ex)
            {

            }
            return null;
        }

        private RSACryptoServiceProvider DecodeRSAPrivateKey(byte[] privkey)
        {
            byte[] MODULUS, E, D, P, Q, DP, DQ, IQ;

            // --------- Set up stream to decode the asn.1 encoded RSA private key ------
            MemoryStream mem = new MemoryStream(privkey);
            BinaryReader binr = new BinaryReader(mem);  //wrap Memory Stream with BinaryReader for easy reading
            byte bt = 0;
            ushort twobytes = 0;
            int elems = 0;
            try
            {
                twobytes = binr.ReadUInt16();
                if (twobytes == 0x8130) //data read as little endian order (actual data order for Sequence is 30 81)
                    binr.ReadByte();    //advance 1 byte
                else if (twobytes == 0x8230)
                    binr.ReadInt16();    //advance 2 bytes
                else
                    return null;

                twobytes = binr.ReadUInt16();
                if (twobytes != 0x0102) //version number
                    return null;
                bt = binr.ReadByte();
                if (bt != 0x00)
                    return null;


                //------ all private key components are Integer sequences ----
                elems = GetIntegerSize(binr);
                MODULUS = binr.ReadBytes(elems);

                elems = GetIntegerSize(binr);
                E = binr.ReadBytes(elems);

                elems = GetIntegerSize(binr);
                D = binr.ReadBytes(elems);

                elems = GetIntegerSize(binr);
                P = binr.ReadBytes(elems);

                elems = GetIntegerSize(binr);
                Q = binr.ReadBytes(elems);

                elems = GetIntegerSize(binr);
                DP = binr.ReadBytes(elems);

                elems = GetIntegerSize(binr);
                DQ = binr.ReadBytes(elems);

                elems = GetIntegerSize(binr);
                IQ = binr.ReadBytes(elems);


                // ------- create RSACryptoServiceProvider instance and initialize with public key -----
                //CspParameters CspParameters = new CspParameters();
                //CspParameters.Flags = CspProviderFlags.UseMachineKeyStore;

                int bitLen = 1024;
                if ("RSA2".Equals(signType))
                {
                    bitLen = 2048;
                }

                //RSACryptoServiceProvider RSA = new RSACryptoServiceProvider(bitLen, CspParameters);
                RSACryptoServiceProvider RSA = new RSACryptoServiceProvider(bitLen);
                RSAParameters RSAparams = new RSAParameters();
                RSAparams.Modulus = MODULUS;
                RSAparams.Exponent = E;
                RSAparams.D = D;
                RSAparams.P = P;
                RSAparams.Q = Q;
                RSAparams.DP = DP;
                RSAparams.DQ = DQ;
                RSAparams.InverseQ = IQ;
                RSA.ImportParameters(RSAparams);
                return RSA;
            }
            catch (Exception ex)
            {
                return null;
            }
            finally
            {
                binr.Close();
            }
        }

        private int GetIntegerSize(BinaryReader binr)
        {
            byte bt = 0;
            byte lowbyte = 0x00;
            byte highbyte = 0x00;
            int count = 0;
            bt = binr.ReadByte();
            if (bt != 0x02)		//expect integer
                return 0;
            bt = binr.ReadByte();

            if (bt == 0x81)
                count = binr.ReadByte();	// data size in next byte
            else
                if (bt == 0x82)
            {
                highbyte = binr.ReadByte(); // data size in next 2 bytes
                lowbyte = binr.ReadByte();
                byte[] modint = { lowbyte, highbyte, 0x00, 0x00 };
                count = BitConverter.ToInt32(modint, 0);
            }
            else
            {
                count = bt;     // we already have the data size
            }

            while (binr.ReadByte() == 0x00)
            {	//remove high order zeros in data
                count -= 1;
            }

            binr.BaseStream.Seek(-1, SeekOrigin.Current);		//last ReadByte wasn't a removed zero, so back up a byte
            return count;
        }

        private bool RSACheckContent(JObject contentObj, string resNode, string signNode, string charset, string signType)
        {
            string signContent = Newtonsoft.Json.JsonConvert.SerializeObject(contentObj[resNode]);
            string sign = (string)contentObj[signNode];
            if (string.IsNullOrWhiteSpace(sign)) return true;

            return RSACheckContent(signContent, sign, charset, signType);
        }

        public bool RSACheckContent(string signContent, string sign, string charset, string signType)
        {
            try
            {
                if (string.IsNullOrEmpty(charset))
                {
                    charset = "GBK";
                }

                // 公钥处理
                var sPublicKeyPEM = "-----BEGIN PUBLIC KEY-----\r\n";
                sPublicKeyPEM += publickey;
                sPublicKeyPEM += "-----END PUBLIC KEY-----\r\n\r\n";

                if ("RSA2".Equals(signType))
                {
                    using (RSACryptoServiceProvider rsa = new RSACryptoServiceProvider())
                    {
                        rsa.PersistKeyInCsp = false;
                        RSAParameters paraPub = ConvertFromPublicKeyCore(publickey);
                        rsa.ImportParameters(paraPub);
                        bool bVerifyResultOriginal = rsa.VerifyData(Encoding.GetEncoding(charset).GetBytes(signContent), "SHA256", Convert.FromBase64String(sign));
                        return bVerifyResultOriginal;
                    }
                }
                else
                {

                    RSACryptoServiceProvider rsa = new RSACryptoServiceProvider();
                    rsa.PersistKeyInCsp = false;
                    RSACryptoServiceProviderExtension.LoadPublicKeyPEM(rsa, sPublicKeyPEM);

                    SHA1CryptoServiceProvider sha1 = new SHA1CryptoServiceProvider();
                    bool bVerifyResultOriginal = rsa.VerifyData(Encoding.GetEncoding(charset).GetBytes(signContent), sha1, Convert.FromBase64String(sign));
                    return bVerifyResultOriginal;
                }
            }
            catch
            {
                return false;
            }

        }
        #endregion

        #region

        internal static RSAParameters ConvertFromPublicKeyCore(string pemFileConent)
        {

            if (string.IsNullOrEmpty(pemFileConent))
            {
                throw new ArgumentNullException("pemFileConent", "This arg cann't be empty.");
            }
            pemFileConent = pemFileConent.Replace("-----BEGIN PUBLIC KEY-----", "").Replace("-----END PUBLIC KEY-----", "").Replace("\n", "").Replace("\r", "");
            byte[] keyData = Convert.FromBase64String(pemFileConent);
            bool keySize1024 = (keyData.Length == 162);
            bool keySize2048 = (keyData.Length == 294);
            if (!(keySize1024 || keySize2048))
            {
                throw new ArgumentException("pem file content is incorrect, Only support the key size is 1024 or 2048");
            }
            byte[] pemModulus = (keySize1024 ? new byte[128] : new byte[256]);
            byte[] pemPublicExponent = new byte[3];
            Array.Copy(keyData, (keySize1024 ? 29 : 33), pemModulus, 0, (keySize1024 ? 128 : 256));
            Array.Copy(keyData, (keySize1024 ? 159 : 291), pemPublicExponent, 0, 3);
            RSAParameters para = new RSAParameters();
            para.Modulus = pemModulus;
            para.Exponent = pemPublicExponent;
            return para;
        }

        #endregion

        #endregion
    }
}
