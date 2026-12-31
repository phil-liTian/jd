namespace Mallcoo.LiteApp.Business
{
    public class GlobalConfigContainerUtil
    {
        /// <summary>
        /// 
        /// </summary>
        private static GlobalConfigContainer configData;
        public static void Init(GlobalConfigContainer option)
        {
            configData = option;
        }


        public static GlobalConfigContainer Instance()
        {
            return configData;
        }
    }
}
