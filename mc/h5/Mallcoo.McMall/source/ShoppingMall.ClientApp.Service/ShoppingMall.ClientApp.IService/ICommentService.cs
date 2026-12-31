using ShoppingMall.ClientApp.BusinessModel;
using ShoppingMall.ClientApp.ServiceModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.IService
{
    public interface ICommentService
    {
        ResponseModel<CommentList> GetList(long projectID, int pi = 1, int ps = 10);

        Result AddComment(CommentSModel comSModel);
    }
}
