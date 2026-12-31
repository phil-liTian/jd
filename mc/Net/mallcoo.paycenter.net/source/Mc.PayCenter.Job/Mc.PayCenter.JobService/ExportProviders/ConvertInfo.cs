using Mc.Mall.Enum;

namespace Mc.PayCenter.JobService.ExportProviders
{
    public class ConvertInfo
    {
        public string FieldName { get; set; }
        public string Key { get; set; }
        public Func<object,string> GetStringValue { get; set; }

        public ConvertInfo(string key, string filedName, Func<object, string> getvalue = null)
        {
            FieldName = filedName;
            Key = key;
            GetStringValue = getvalue ?? (c => c?.ToString());
        }
    }

    public static class FuncConst
    {
        public static Func<object, string> DateTimFunc => c => ((DateTime) c).ToString("yyyy-MM-dd HH:mm:ss");
        public static Func<object, string> IntAmount => c => Math.Round((int) c/100.00,2)+"元";
        public static Func<object, string> DoubleAmount => c => Math.Round((double) c,2)+"元";
        public static Func<object, string> EnumFunc => c => ((System.Enum) c).Description();

    }
}
