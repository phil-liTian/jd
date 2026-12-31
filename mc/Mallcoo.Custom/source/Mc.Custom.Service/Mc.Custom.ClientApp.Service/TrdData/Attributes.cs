using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.TrdData
{
    [System.AttributeUsage(AttributeTargets.Property, Inherited = true, AllowMultiple = true)]
    sealed class SignIgnoreAttribute : Attribute
    {

        // This is a positional argument
        public SignIgnoreAttribute()
        {
            
        }
    }
}
