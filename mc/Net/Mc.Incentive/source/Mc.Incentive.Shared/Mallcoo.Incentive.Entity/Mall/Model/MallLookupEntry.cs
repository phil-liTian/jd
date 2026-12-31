namespace Mc.Incentive.Entity
{
    public class MallLookupEntry
    {
        public static MallLookupEntry Of(long id, string name, string logo) => new MallLookupEntry(id, name, logo);
        
        private MallLookupEntry(long id, string name, string logo)
        {
            ID = id;
            Name = name;
            Logo = logo;
        }

        public long ID { get; }
        public string Name { get; }
        public string Logo { get; }
    }
}