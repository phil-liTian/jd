using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using ShoppingMall.ClientApp.Business;
using ShoppingMall.ClientApp.BusinessModel;
using ShoppingMall.ClientApp.Code;
using ShoppingMall.ClientApp.Service.HostWeb.Filters;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Http;

namespace ShoppingMall.ClientApp.Service.HostWeb.Controllers
{
    /// <summary>
    /// 评论
    /// </summary>
    [Route("[controller]/[action]")]
    public class CommentController : BaseApiController
    {
        private CommentService commentService;
        private OrderService orderService;
        public CommentController()
        {
            commentService = new CommentService();
            orderService = new OrderService();
        }

        /// <summary>
        /// 评论列表
        /// </summary>
        /// <param name="productID"></param>
        /// <param name="shopID"></param>
        /// <param name="pi"></param>
        /// <param name="ps"></param>
        /// <returns></returns>
        [HttpPost]
        public ResponseModel<List<CommentSModel>> GetList(long productID, long shopID=0,int pi = 1, int ps = 10)
        {
            return commentService.GetList(productID, shopID, MallID, pi, ps);
        }

        /// <summary>
        /// 获取评论统计
        /// </summary>
        /// <param name="productID">商品Id</param>
        /// <returns></returns>
        [HttpPost]
        public ResponseModel<object> GetCommentStatic(long productID)
        {

            ResponseModel<object> response = commentService.GetCommentStaticsView(productID);
            return response;
        }

        #region 添加评论
        /// <summary>
        /// 添加商品评价
        /// </summary>
        /// <param name="model">评价对象</param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public ResponseModel AddComment(string postdata)
        {
            ResponseModel response = new ResponseModel();
            int index = 1;
            StringBuilder sb_Message = new StringBuilder();
            List<CommentSModel> list = JsonConvert.DeserializeObject(postdata, typeof(List<CommentSModel>)) as List<CommentSModel>;
            if (!list.Any())
            {
                response.Code = CodeEnum.ParameterError;
                response.Message = "获取订单信息失败，请刷新后重试";
                return response;
            }
            var order = orderService.Get(list[0].OrderID);
            if (order.IsComment)
            {
                response.Code = CodeEnum.Error;
                response.Message = "该订单已评价过，请勿重复评价";
                return response;
            }
            if (order.IsAllRefund)
            {
                response.Code = CodeEnum.Error;
                response.Message = "该订单已经全部退款，不支持评价";
                return response;
            }
            foreach (var model in list)
            {
                model.UID = UID;
                ResponseModel result = commentService.AddComment(model);
                if (result.Code != CodeEnum.Success)
                {
                    sb_Message.Append("  第" + index + "件商品：" + result.Message + "  ");
                }
            }
            response.Message = sb_Message.ToString();
            return response;
        }

        /// <summary>
        /// 根据订单id获取其对应的所有订单明细（动态生成添加评论页面使用）
        /// </summary>
        /// <param name="orderID">订单Id</param>
        /// <returns></returns>
        [HttpPost]
        public ResponseModel<List<OrderDetailSModel>> GetListOrderDetailByOrderID(long orderID)
        {
            ResponseModel<List<OrderDetailSModel>> response = new ResponseModel<List<OrderDetailSModel>>();
            response.Data = orderService.GetActiveOrderDetailByOrderID(orderID);
            return response;
        }

        #endregion

        #region 添加商品评论 
        /// <summary>
        /// 添加商品评论 新接口
        /// </summary>
        /// <param name="comment"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public ResponseModel AddProductComment(CommentRequest productComments)
        {
            ResponseModel response = new ResponseModel();
            int index = 1;
            StringBuilder sb_Message = new StringBuilder();
            List<CommentSModel> list = productComments.CommentList;
            if (!list.Any())
            {
                response.Code = CodeEnum.ParameterError;
                response.Message = "获取订单信息失败，请刷新后重试";
                return response;
            }
            var order = orderService.Get(list[0].OrderID);
            if (order.IsComment)
            {
                response.Code = CodeEnum.Error;
                response.Message = "该订单已评价过，请勿重复评价";
                return response;
            }
            if (order.IsAllRefund)
            {
                response.Code = CodeEnum.Error;
                response.Message = "该订单已经全部退款，不支持评价";
                return response;
            }
            foreach (var model in list)
            {
                model.UID = UID;
                ResponseModel result = commentService.AddComment(model);
                if (result.Code != CodeEnum.Success)
                {
                    sb_Message.Append("  第" + index + "件商品：" + result.Message + "  ");
                }
            }
            response.Message = sb_Message.ToString();
            return response;
        }
        #endregion



    }
}