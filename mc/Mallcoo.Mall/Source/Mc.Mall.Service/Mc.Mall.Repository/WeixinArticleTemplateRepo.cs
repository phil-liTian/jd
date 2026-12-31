using Mc.Mall.Entity;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


/****************************************************************

*   作者：景江涛
*   创建时间：2017/12/13 17:24:37
*   描述说明：
*
*   修改历史：
*

*****************************************************************/

namespace Mc.Mall.Repository
{
    public  class WeixinArticleTemplateRepo: MallSPBaseRepository_Mongo<WeixinArticleTemplate, long>
    {

        public  Task<WeixinArticleTemplate> Get(long ID)
        {
            return GetAsync(ID);
        }

    }
}
