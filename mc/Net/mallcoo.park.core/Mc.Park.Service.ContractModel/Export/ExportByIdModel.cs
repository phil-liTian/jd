using Mc.Park.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service.ContractModel
{
    public class ExportModel
    {
        /// <summary>
        ///  
        /// </summary>
        public string TaskId { get; set; }

    }

    public class ExportByIdRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 任务ID
        /// </summary>
        public string TaskId { get; set; }

        public string GetSearchKey()
        {
            return $"{TaskId}";
        }
    }

    public class ExportByIdResponse : ResponseModel<ExportModel>
    {

    }

    public class ExportAddRequest : RequestModel, ISearchKey
    {
        public long MallID { get; set; }

        public long UserID { get; set; }

        public string ConnectionString { get; set; }

        public string DatabaseName { get; set; }

        public string CollectionName { get; set; }

        public string Filter { get; set; }

        public string Sorter { get; set; }

        public string SkipExp { get; set; }

        public int Limit { get; set; }

        public List<string> Fields { get; set; }

        public List<string> DisplayFieldNames { get; set; }

        public List<Extension> Extensions { get; set; }

        public string Author { get; set; }

        public string BusinessName { get; set; }


        public string GetSearchKey()
        {
            return $"{MallID}_{UserID}";
        }
    }

    public class Extension
    {
        public string Field { get; set; }

        public string FieldDict { get; set; }
    }

    public class ExportAddResponse: ResponseModel<ExportModel>
    {

    }

}