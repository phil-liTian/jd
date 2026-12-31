using Mall.Entity;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Repository
{
    /// <summary>
    /// 微信支付
    /// </summary>
    public class MpPayConfigRepository :  MallBaseRepository_Mongo<MpPayConfig, string>
    {
    }
}
