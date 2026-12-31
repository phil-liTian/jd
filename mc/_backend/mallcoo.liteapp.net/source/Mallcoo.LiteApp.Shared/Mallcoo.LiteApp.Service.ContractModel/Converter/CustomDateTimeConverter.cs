using Newtonsoft.Json.Converters;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mallcoo.LiteApp.Service.ContractModel.Converter
{
    public  class CustomDateTimeConverter : IsoDateTimeConverter
    {
        public CustomDateTimeConverter()
        {
            DateTimeFormat = "yyyy/M/d H:m:s";
        }
    }
}
