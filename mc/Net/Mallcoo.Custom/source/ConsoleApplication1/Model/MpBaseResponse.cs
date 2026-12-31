using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomConsole.Model
{

    public class MpBaseResponse
    {
        public int m { get; set; }

        public string e { get; set; }
    }

    public class MpBaseResponse<T>
    {
        public int m { get; set; }

        public T d { get; set; }

        public string e { get; set; }
    }


    public class MallOpenServiceMd
    {
        public long ID { get; set; }

        // public long MallID { get; set; } = 0;
    }

    public class HttpMessageMd
    {
        public string ID { get; set; }

        public long MallID { get; set; }
        public string Supplier { get; set; } = "";

        public string Url { get; set; }

        public string Method { get; set; }
    }

    public class HttpConfigMd
    {
        public string ID { get; set; }

        public string Name { get; set; } = "";

        public string ProdcutValue { get; set; }
    }
}
