using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Mc.Park.ThirdParty.Util
{
    public class ParameterVerifier
    {
        public ParameterVerifier()
        {
            IncludeEmptyStr = false;
            EncryptType = "md5";
            ValueEncode = false;
            ValueToUpper = false;
        }

        /// <summary>
        /// 最后拼接字符串
        /// </summary>
        public virtual string SignAnd { get; set; }
        /// <summary>
        /// 包含空字符串
        /// </summary>
        public virtual bool IncludeEmptyStr { get; set; }
        public virtual string EncryptType { get; set; }
        public virtual bool ValueEncode { get; set; }
        public virtual bool ValueToUpper { get; set; }

        public virtual string PrivateKey { get; set; }

        public virtual bool HasAnd()
        {
            if (string.IsNullOrEmpty(SignAnd))
            {
                return false;
            }
            else
            {
                return true;
            }
        }

        public string GetSign(Dictionary<string, string> dataDict)
        {
            var pars = dataDict;

            string[] arrKeys = pars.Keys.ToArray();
            Array.Sort(arrKeys, string.CompareOrdinal);

            StringBuilder data = new StringBuilder();
            foreach (var key in arrKeys)
            {
                if (!string.IsNullOrEmpty(pars[key]))
                {
                    data.AppendFormat("{0}={1}&", key, pars[key]);
                }
            }
            data.Remove(data.Length - 1, 1);
            if (HasAnd())
                data.Append(SignAnd);

            string sign = string.Empty;
            switch (EncryptType)
            {
                case "md5":
                    sign = Mc.Park.ThirdParty.Util.EncryptHelper.StrToMd5All(data.ToString());
                    break;
                default:
                    break;
            }
            return sign;
        }

        public string GetSign1(Dictionary<string, string> dataDict, bool valueEncode = false)
        {
            SortedDictionary<string, string> sortedDict = new SortedDictionary<string, string>(dataDict);
            IEnumerator<KeyValuePair<string, string>> dem = sortedDict.GetEnumerator();

            // 第二步：把所有参数名和参数值串在一起
            StringBuilder data = new StringBuilder("");
            while (dem.MoveNext())
            {
                string key = dem.Current.Key;
                string value = ToValue(dem.Current.Value);
                if (IncludeEmptyStr || (!string.IsNullOrEmpty(key) && !string.IsNullOrEmpty(value)))
                {
                    data.Append(key).Append("=").Append(value).Append("&");
                }
            }
            data.Remove(data.Length - 1, 1);
            if (HasAnd())
                data.Append(SignAnd);

            string sign = string.Empty;
            switch (EncryptType)
            {
                case "md5":
                    sign = Mc.Park.ThirdParty.Util.EncryptHelper.StrToMd5All(data.ToString());
                    break;
                case "SHA1":
                    sign = SHA1(data.ToString());
                    break;
                case "RSAFromPkcs8":
                    sign = RSAFromPkcs8(data.ToString());
                    break;
                default:
                    sign = data.ToString();
                    break;
            }
            return sign;
        }

        public Tuple<string, string> GetSignWithSecretName(Dictionary<string, string> dataDict, string secretName = "secret")
        {
            var pars = dataDict;

            string[] arrKeys = pars.Keys.ToArray();
            Array.Sort(arrKeys, string.CompareOrdinal);

            StringBuilder data = new StringBuilder();
            foreach (var key in arrKeys)
            {
                if (!string.IsNullOrEmpty(pars[key]))
                {
                    data.AppendFormat("{0}={1}&", key, pars[key]);
                }
            }
            data.Remove(data.Length - 1, 1);
            if (HasAnd())
                data.AppendFormat("&{0}={1}", secretName, SignAnd);

            string sign = string.Empty;
            switch (EncryptType)
            {
                case "md5":
                    sign = Mc.Park.ThirdParty.Util.EncryptHelper.StrToMd5All(data.ToString());
                    break;
                default:
                    break;
            }
            return new Tuple<string, string>(data.ToString(), sign);
        }


        public Tuple<string, string> GetSignWithSecretNameAndWithNull(Dictionary<string, string> dataDict, string secretName = "secret")
        {
            var pars = dataDict;

            string[] arrKeys = pars.Keys.ToArray();
            Array.Sort(arrKeys, string.CompareOrdinal);

            StringBuilder data = new StringBuilder();
            foreach (var key in arrKeys)
            {
                if (!string.IsNullOrEmpty(pars[key]))
                {
                    data.AppendFormat("{0}={1}&", key, pars[key]);
                }
                else
                {
                    data.AppendFormat("{0}=&", key);
                }
            }
            data.Remove(data.Length - 1, 1);
            if (HasAnd())
                data.AppendFormat("&{0}={1}", secretName, SignAnd);

            string sign = string.Empty;
            switch (EncryptType)
            {
                case "md5":
                    sign = Mc.Park.ThirdParty.Util.EncryptHelper.StrToMd5All(data.ToString());
                    break;
                default:
                    break;
            }
            return new Tuple<string, string>(data.ToString(), sign);
        }

        public string GetFormContent(Dictionary<string, string> dataDict)
        {
            StringBuilder sb = new StringBuilder();
            foreach (var key in dataDict.Keys)
            {
                sb.AppendFormat("{0}={1}&", key, dataDict[key]);
            }
            sb.Remove(sb.Length - 1, 1);
            return sb.ToString();
        }

        public virtual string ToValue(string v)
        {
            string res = v;
            if (ValueEncode)
                res = HttpUtility.UrlEncode(res);
            if (ValueToUpper)
                res = res.ToUpper();
            return res;
        }

        public virtual string SHA1(string data) { return null; }
        public virtual string RSAFromPkcs8(string data)
        {
            string sign = EncryptHelper.RSAFromPkcs8Sign(data, PrivateKey);
            return sign;
        }
    }

    public class KmJdltParameterVerifier : ParameterVerifier
    {
        //public string PrivateKey { get; set; }

        public override string SHA1(string data)
        {
            string sign = EncryptHelper.signForSha(data, PrivateKey);
            return sign;
        }
    }
}
