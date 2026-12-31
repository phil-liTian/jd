using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace OuterApi.Models
{
    public interface IAPISign
    {
        string Sign { get; set; }
        string Signature(string appSecret);
    }
}