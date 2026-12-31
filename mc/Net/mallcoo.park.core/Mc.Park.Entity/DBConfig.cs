using Microsoft.Extensions.Configuration;
using System.Linq;

namespace Mc.Park.Entity
{
    public class DBConfig
    {
        private static IConfiguration configuration = RepositoryContainer.Resolve<IConfiguration>();

        public static DBProperty Park = DBProperty.of(configuration.GetSection("Mongo:MongoDB_SP_Park"));

        public static DBProperty ParkHidden=DBProperty.of(configuration.GetSection("Mongo:MongoDB_SP_Park_Hidden"));

        public static DBProperty ParkExt=DBProperty.of(configuration.GetSection("Mongo:MongoDB_SP_Park_Ext"));

        public static DBProperty Discount=DBProperty.of(configuration.GetSection("Mongo:MongoDB_SP_Discount"));

        public static ESProperty Es = ESProperty.of(configuration.GetSection("ES"));

        public static DBProperty ParkBackup = DBProperty.of(configuration.GetSection("Mongo:MongoDB_SP_Park_Backup_Ext"));

        public static DBProperty ParkHistory = DBProperty.of(configuration.GetSection("Mongo:MongoDB_SP_Park_History"));

    }
    public class DBProperty
    {
        public string ConnString;
        public string DbName;
        public static DBProperty of(IConfigurationSection section)
        {
            if(section.GetChildren().Count()==0) return new DBProperty();
            return new DBProperty
            {
                ConnString= section["ConnString"],
                DbName = section["DbName"]
            };
        }
    }
    public class ESProperty
    {
        public string ConnString;
        public bool OpenEs;
        public int ESMax;
        public int OneGetMax;

        public static ESProperty of(IConfigurationSection section)
        {
            if (section.GetChildren().Count() == 0) return new ESProperty();

            return new ESProperty
            {
                ConnString = section["ConnString"],
                OpenEs =bool.Parse(section["OpenEs"]),
                ESMax = int.Parse(section["ESMax"]),
                OneGetMax = int.Parse(section["OneGetMax"])
            };
        }
    }
}
