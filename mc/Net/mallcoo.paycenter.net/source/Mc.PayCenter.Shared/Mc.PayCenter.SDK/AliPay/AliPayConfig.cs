using Mc.Mobile.WebSite.Util;

namespace Mc.PayCenter.SDK.AliPay
{
    public struct AliPayConfig
    {
        /// <summary>
        /// 异步回调通知地址
        /// </summary>http://m-t.mallcoo.cn/api/pay/alipay/wapcallback
        public static readonly string NotifyUrl = SiteCommon.DomainFormat("//m{env}.mallcoo.cn/api/pay/alipay/WapCallBack");
        public static readonly string AppNotifyUrl = SiteCommon.DomainFormat("//m{env}.mallcoo.cn/api/pay/alipay/appcallback");
        public static readonly string NotifyUrlV1 = SiteCommon.DomainFormat("//m{env}.mallcoo.cn/api/pay/alipay/WapCallBackV1");
        public static readonly string AppNotifyUrlV1 = SiteCommon.DomainFormat("//m{env}.mallcoo.cn/api/pay/alipay/appcallbackV1");
        /// <summary>
        /// 旧版手机网站支付网关
        /// </summary>
        public const string PayServerUrlV1 = "https://mapi.alipay.com/gateway.do";
        /// <summary>
        /// 支付宝网关地址
        /// </summary>
        public const string PayServerUrl = "https://openapi.alipay.com/gateway.do";

        public const string ServiceAppId = "2021003145627928";
        /// <summary>
        /// 返佣身份ID
        /// </summary>
        public const string ServicePid = "2088721408559494";
        public const string ServicePublicKey = "MIGfMA0GCSqGSIb3DQEBAQUAA4GNADCBiQKBgQDDI6d306Q8fIfCOaTXyiUeJHkrIvYISRcc73s3vF1ZT7XN8RNPwJxo8pWaJMmvyTn9N4HQ632qJBVHf8sxHi/fEsraprwCtzvzQETrNRwVxLO5jVmRGi60j8Ue1efIlzPXV9je9mkjzOmdssymZkh2QhUrCmZYI/FCEa3/cNMW0QIDAQAB";
        public const string ServicePrivateKey = "MIICXAIBAAKBgQDIN7Bq2Wg2bbpu7O0kqlVjw/1y9GUH1mEWqFgJ2yB9z2iAvwr5v/QyVvr9AQ/JzNZ/HGMGh6sUNNYYH0bigTqYswZMR825QcpGW6y2Z9XA0Di/0Q3QicG4MFnAKdIrw58IZsrZtVmbMH4Si9jUjtRa9RvhgNC9LYwlshy0zg3lzwIDAQABAoGALU5cv3D+4gImg99dMkTRGchJ2+9txT4/rg7eDSzmx1FdxnR0mVtUeOex1/qbhgCyMQVNazbcAbCLGd5J/gtcJLc1hl1GL7bXxto8xP7OkYP9hcm+h43WxJleV+bXmph9RjN5UfWwimmNbvn3f3mc3j3GAqJSXwS8BjUd5nOB0TECQQDldJvbBuJ5IPp4gr5fBgxdx35F5TMGEXOnbu1Cj9FWpP5ARRRBkAyqwUWF2pbjC3zF9twIT92y+C4Miq4YsXzzAkEA32Ewf1dpOC9B1yfpIImLmENyGQygwNxQRVYauoYZp+mYEXiGDDRxc3oFaZakZajDNZir+ikWmHVT6U5L3xi6tQJAaqt6JSmfMVaOemW1oLFMIHC0mEPEI6cLUCQ2coIvfIs5k6FJmG0iJmOxMVf8W1Kkz9dCVS7jzuanabcy1lH01wJBAKsWUkHGHkW1FDWJUOnlzzAgwDvlSx5L34Mrjq871Fyh8iG3cNvaMuaiF5EmmuVt242qUFX6sF62xj0UBdJqq10CQDeSrFY3eYM718CiF1Aufw58KVPoXmCUjXR5EZXgTNzCVNOU8Jeyuh3iKI1eBXF7Ckc0Vm9tt+9OkSDp3EHWQrU=";


        #region 猫酷服务商，主动支付（当面付和支付宝小程序支付）
  
        public const string MallServiceAppId = "2021002170698014";
        /// <summary>
        /// 猫酷服务商返佣身份ID
        /// </summary>
        public const string MallServicePid = "2088031139626081";
        public const string MallServicePublicKey = "MIIBIjANBgkqhkiG9w0BAQEFAAOCAQ8AMIIBCgKCAQEAsw2/nTD9no4YTUm6/QhSJ7ajiNmTHmqp6nCDcv3vU3LBlPIvt8HUBrS86BxMJevF1QAa3ACKr9ANPV4TN4mhMD9MlcGCxsotwiWRpKAT1sEWJqyk3gvhFhk/OWYgau6OB/0jf3E+R9QssXQjgjwZtjT9T1j7AcgvUv3GOzpK1GPo/JOrbnOmXprXxLLDxWUSNwfAiB5iwXaWDpFtMQnVblvODl6PkQ4/YXOIEbqroXMT/XAt5GhOTULhHkQES9FY16B8IOkhPIHJYPutH3aAYAAbgHs+QthiZ9mtl77D8+iVGxTmLSGWzqicCgyOz1s0V3ZGVVcEphWmF4w5kuG2gQIDAQAB";
        public const string MallServicePrivateKey = "MIIEpAIBAAKCAQEAvN8n6Aw88VebQ9OtuTLHuKztE1trtMPqFUjL8esWbTJqOJPohPYt93FmxNH1XMFscHh50BruwUgx9gvsrNZqGSH8nhsuBPwwEkl/b0LEJ9DbY6TvFbGRogmmNw/7sXdiTwVMzGbOER3iLPtaXSB6YhNtIeAxb3QCucFZVImG8vIbznwllGYYwgweVa7evj49M/GFMEYDhqwP0+0ojuLOek2ZC66bq2+NoKmHMptNxFFUPAiP5fIqnpIeKhd5aLttKwTsCHj0AEGp43vvt1D4fF6t7t+DRNpsLyjt6ikhTgtd4ZuS2L9TSqr132rnGGkC0r9jegsCw3oJQgxf7Ci1MQIDAQABAoIBABz9N3fTYQs+AhPQCqsRUzxSNnUxI//zzhsEOGFiTuflxA35DchSrM1892QgQcPB4G4G39OEPr8l4J0+SU5h/pjq8YYm79JODubPpyKhoc/mq7XIm/W9cnfneT6cUmpzw4ATdS0uXlScPJng3obKtF4XUznO2meb68stFRP3o+Hn6cFDj/TtoHag17Xd43E7Nepc/ZTO0+wv3h+fR/DCQMkzmyVjWgLeHIqvu1iCWirhHX33RX6wIDtOM4yEp2uT8yp1yYw9dKbzOgSpvYy9bgs6wUxiZ0HYn2e+NdS4olapm86EB68uqj2G3CFH5Jo8lE6MPeSSRSDoodXxjIqPnU0CgYEA3ouZ0McE+0Y4tm/gIGXR8vx02BCJJ1VbXb0T3yJGjz8EL3YY/EkU3uDmte5CwZVHK3o4VmGmXB28pKfNcU7RKvoY2/472NxLtLUjagy+P3XyzaGpaeSGecc/s2nsCopg7QuWWblbDfmkdJYi2o6/D0F+tfwRLKdMt4JoLxSZ8J8CgYEA2UOqO/Ni9on312aelaXmsy7JGoM19RULt/ssq/CJlBHesUBQl6rVD30z4+pjbEOFBYhNgKZvG43t9grMB/FQKpAunSIcTc0AcaIzGv5ny1uOZe9pKR+WKTcvM3P8RELXCtr2OmPEOzvFsWiIhDMatLP6TDO8DUFdhyCygbgFeC8CgYEAh/Dcr6SyzU8y23ZxgTjRS82dDlLjhQxl+FfEaLwGQABtbRSF5K47un3FUILPcnLee5d4DIQv2/sqPaZnH3zW1prZTqD5K9o9wJAZpvFL0XYaMDQ9SXsYDhGBPvZIApRO6t32JK7OCTZil/kSJ1GlMgt+/GmSkCVN/pcBTykVc98CgYEAiqmP5XFBsP1/K394KSRX5/YtLXmen0uOTh7FdPswo0sAaPoWNaY3Ewqiaoz2ZWt2Y4CJjlkqwlhEDmr3qv4NXwzkYy8ZB2KWLPALU+gYkIZfjJlO8YsSSD3LJziYQWyzWF9FFSEFZZSRaNfBgTYojjnrvmSqWX9lVM++feHXw8sCgYAs3Y1R55L6Gv/hxErZfcsblqasH1B1dnPDmedaCSMPUKPSJhFzcjBdF1nKr8o8IdtWywXELe1REcuaRpXuSC57kgYXqPvRXxzJ4mLEzwTo22CixlEQoTNEdyEU9EQpVXOqnAz77Zr1gxAc6/LRsjA8Gz1rPXpbG/0rOf1rpcZmwQ==";
        #endregion


        #region 猫酷服务商V2（无感停车）

        public const string ServiceAppIdV2 = "2021002186637605";
        /// <summary>
        /// 猫酷服务商返佣身份ID
        /// </summary>
        public const string ServicePidV2 = "2088031139626081";
        public const string ServicePublicKeyV2 = "MIIBIjANBgkqhkiG9w0BAQEFAAOCAQ8AMIIBCgKCAQEAsw2/nTD9no4YTUm6/QhSJ7ajiNmTHmqp6nCDcv3vU3LBlPIvt8HUBrS86BxMJevF1QAa3ACKr9ANPV4TN4mhMD9MlcGCxsotwiWRpKAT1sEWJqyk3gvhFhk/OWYgau6OB/0jf3E+R9QssXQjgjwZtjT9T1j7AcgvUv3GOzpK1GPo/JOrbnOmXprXxLLDxWUSNwfAiB5iwXaWDpFtMQnVblvODl6PkQ4/YXOIEbqroXMT/XAt5GhOTULhHkQES9FY16B8IOkhPIHJYPutH3aAYAAbgHs+QthiZ9mtl77D8+iVGxTmLSGWzqicCgyOz1s0V3ZGVVcEphWmF4w5kuG2gQIDAQAB";
        public const string ServicePrivateKeyV2 = "MIIEowIBAAKCAQEAppuZ3YvW1D4TIyhXu0emj9+9otMoZ/PZMbp7hVN8QmB2cxdxSqV1kfjBq12EqK+mZQrIfaoeY0Sh6RQ8Mxjqw4dCZ6c4H9pC/5Jx4CzJSn6DiGuA9lvW1FO4XuiaeIPcVLFA9V6rig2DggZLC6hbPSmMskCt7uGh/BwKaC4wzvs6hB5tb7eVdyMaUm71Gp1Qn6XexlJ8c40hzo4nN3Dip7b2VEjw8zKiMgh5+S6UMyOx5e25usF4o03q1nSnoV4zjYWxEsYcBmP574kC/sqXA1BnV9RuIYzh3a/fi4JENI34GyCtVP8T8aRrQJrFR3bq4fboUyzTDJfxusn2BNK/2wIDAQABAoIBAQCDVGx5It349+WF9SsSyWwWRTvquaBEMQeoF2N+uUxd1kQIfRYkzUBcDEY9mr4TakIzq8hWpl7FyTgHzpeVf7Ku5lQF+N5Y3Weqpfl1yFfzjL6KLpO9nq89N7FBvwDktqxbZk3aHQIDFJvxRpypV9Bz6eiqKinw/5L8c+4QKTj4LfNbOJulPQuLXF3JZvaIdHsNWxoV4vZ6p9dUkd+AWx79M1So6jPZFZSVKkL3Zv5xPzsnXoVkwfVW/Jk1WAY/j8xuW3w+kadVbj2qqlRcEP11Hr4qbrSgw/u2qYPGlcZmOP4aJyp7wd5p4+uhkRO+zL/Ed44Ej7UD8nSsdmTVO8FBAoGBANCKtciyUaNPHJqRRVFY27MiXDx+jjERyblpyLh7trN3NC/TcpqmopOWJ6Wa/LAzJ69zK+WJ9Puq9N/oqO6wtr80rpcxuZkTWH8+zxZmi26R6zuJGPN1RBl+8JGBnZAK4q0yznn2lCR4ZKU0q9SGOmlxC67IRExfOa0bbU+Ulab5AoGBAMyF4weVIvGopnTIxUMHYDFkM8XqTR+RQ9L5Wa4nAqL8zcW1jKKtKurbPBvber8wgAqVCm7JCMapzcXhKcJ05VGWqkpprAJPSci0c+sEVDOIYztr4EsLJiGxwV/CSfgSmXOG3stZSDdtqVt/GFybQU9EC58M0AS05zbuUTTcWC5zAoGAJVDczGfUIePTG3lpLPA4h+pbFNwUd4VWUl4yc4h3nc9zwCcW98NfjgctWv3Lv3+31zZFoZI5CxuBK9vG9scaPEaiAx37tv92M3a6uahpxMRJkmKq202dfO5w/6hw2EiKXTGdLsfHpGsCn2k4YhQOubVnwMPHLN9RQ7+HpNjSmokCgYBJIY6+hVtLYeyzUZ8Hirmgr527pT4SjZTc+YBRv2037oF9sp8pBBaWh/IEXASWHLeMESL73jKfJtSHby3JdJcTB3a4yPRSlxthAvV4EcIx8xDYjIhVDRWDctYccZKVe8EXCCDeQXyLJVErgFSruHAv8breEmzHYhBTGgA7kJaPdQKBgBByMx63HEUwQIrNlVoOl8miAB4U39pKkPTMVQnML8jBAsGF6fU+O7RUObHU9VSxRh6fjlUWR4HGT1/6uzhr8Ck4RwY2waf3MIrradfVZH69aBWpB6CXoHM6i/M5QuUZoPUhPexQfPF/CIR8+gDtHpfn74YPd83F0gVJRfJ62/Zu";
        #endregion
    }
}
