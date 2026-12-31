using System;
using System.Collections.Generic;
using System.Text;

namespace Mallcoo.AppStore.ClientAPI.ContractModel.DTO.Base
{
    public class BasePageModel<T> : BaseModel
    {
        public long TotalCount { get; set; }
        public T DataList { get; set; }
    }
}
