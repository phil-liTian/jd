using Mc.PayCenter.Enum;

namespace Mc.PayCenter.Util.Const
{
    /// <summary>
    /// 货币单位转换
    /// </summary>
    public class CurrencyUnitConvertConst
    {
        public static Dictionary<int, int> UnitConvertRelationDict = null;

        static CurrencyUnitConvertConst()
        {
            UnitConvertRelationDict = new Dictionary<int, int>();
            UnitConvertRelationDict.Add((int)CurrencyType.CNY, 100);
            UnitConvertRelationDict.Add((int)CurrencyType.USD, 100);
            UnitConvertRelationDict.Add((int)CurrencyType.HKD, 100);
            UnitConvertRelationDict.Add((int)CurrencyType.EUR, 100);
            UnitConvertRelationDict.Add((int)CurrencyType.GBP, 100);
            UnitConvertRelationDict.Add((int)CurrencyType.CAD, 100);
            UnitConvertRelationDict.Add((int)CurrencyType.AUD, 100);
            UnitConvertRelationDict.Add((int)CurrencyType.SGD, 100);
            UnitConvertRelationDict.Add((int)CurrencyType.JPY, 1);
        }

        /// <summary>
        /// 获取单位转换率
        /// </summary>
        /// <param name="amount"></param>
        /// <param name="currencyType"></param>
        /// <returns></returns>
        public static int GetCurrencyConvertRate(CurrencyType currencyType)
        {
            int currencyConvertRate = 0;
            try
            {
                if (currencyType != CurrencyType.None)
                {
                    UnitConvertRelationDict.TryGetValue((int)currencyType, out currencyConvertRate);
                }
            }
            catch { }
            return currencyConvertRate;
        }




        /// <summary>
        /// 获取货币最大面值
        /// </summary>
        /// <param name="amount"></param>
        /// <param name="currencyType"></param>
        /// <returns></returns>
        public static decimal GetCurrencyMaxFaceValue(long amount, CurrencyType currencyType)
        {
            //最大面值
            decimal maxFaceValue = 0;
            int currencyConvertRate = 0;
            try
            {
                if (amount > 0 && currencyType != CurrencyType.None && UnitConvertRelationDict.TryGetValue((int)currencyType, out currencyConvertRate))
                {
                    //金额
                    var fAmount = (Convert.ToDecimal(amount) / currencyConvertRate);
                    maxFaceValue = Math.Round(fAmount, 2);
                }
            }
            catch { }
            return maxFaceValue;
        }



    }
}
