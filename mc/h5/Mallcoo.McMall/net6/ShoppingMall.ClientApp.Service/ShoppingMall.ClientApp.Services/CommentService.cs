using Mc.Mall.Entity;
using ShoppingMall.ClientApp.Business;
using ShoppingMall.ClientApp.BusinessModel;
using ShoppingMall.ClientApp.Code;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Service
{
    /// <summary>
    /// 评论
    /// </summary>
    public class CommentService
    {
        /// <summary>
        /// 评论列表
        /// </summary>
        /// <param name="projectID"></param>
        /// <param name="pi"></param>
        /// <param name="ps"></param>
        /// <param name="mallId">MallID</param>
        /// <returns></returns>
        public ResponseModel<List<CommentSModel>> GetList(long productID, long shopID, long mallId, int pi = 1, int ps = 10)
        {
            ResponseModel<List<CommentSModel>> response = new ResponseModel<List<CommentSModel>>();
            var result = CommentBusiness.GetInstance.GetCommentList(productID, shopID, pi, ps);
            List<ShoppingMall.Entity.Comment> list = result.Item2;

            List<CommentSModel> sList = list.Select(x => ModelConverter.ConvertObject<ShoppingMall.Entity.Comment, CommentSModel>(x)).ToList();
            if (sList != null && sList.Count > 0)
            {

                //根据订单详细Id获取其对应的商品规格信息
                List<long> orderDetailids = sList.Select(x => x.OrderDetailID).ToList();
                List<OrderDetail> orderDetailList = OrderBusiness.GetInstance.GetListByIds(orderDetailids);

                //获取评价对应的所有上传图片
                List<long> commentids = sList.Select(x => long.Parse(x.ID.ToString())).ToList();
                List<ShoppingMall.Entity.Photo> photoList = PhotoBusiness.GetInstance.GetListByIDs(commentids, PhotoType.CommentPhoto);

                //获取其对应的所有用户信息
                List<long> uids = sList.Select(x => x.UID).ToList();
                var userList = UserBusiness.GetInstance.GetListByUids(uids, mallId);

                foreach (var sModel in sList)
                {
                    //商品规格相关
                    var detail = orderDetailList.Where(x => x.ID == sModel.OrderDetailID).FirstOrDefault();
                    if (detail != null)
                    {
                        sModel.PropertyIds = detail.PropertyIds;
                        sModel.PropertyNames = detail.PropertyNames;
                        sModel.PropertyValueIds = detail.PropertyValueIds;
                        sModel.PropertyValueNames = detail.PropertyValueNames;
                    }
                    //用户
                    var user_S = userList.Where(x => x.ID == sModel.UID).FirstOrDefault();
                    if (user_S != null)
                    {
                        sModel.Avatar = ImageUtility.GetPhotoUrl(user_S.Avatar);
                    }

                    //评价对应所有图片
                    List<ShoppingMall.Entity.Photo> pList = photoList.Where(x => x.RID == sModel.ID).ToList();
                    //拼接完整图片路径
                    foreach (ShoppingMall.Entity.Photo p in pList)
                    {
                        p.Url = ImageUtility.GetPhotoUrl(p.Url);
                    }
                    sModel.Count = result.Item1;
                    sModel.PhotoList = pList.Select(x => ModelConverter.ConvertObject<ShoppingMall.Entity.Photo, PhotoSModel>(x)).ToList();
                }
            }
            response.Data = sList;
            return response;
            ;
        }
        /// <summary>
        /// 评论统计（前端展示）
        /// </summary>
        /// <param name="productId"></param>
        /// <returns></returns>
        public ResponseModel<object> GetCommentStaticsView(long productId)
        {
            CommentStatics commentStatics = CommentStaticsBusiness.GetInstance.GetCommentStaticsByPID(productId, CommitType.ItemCommit);

            CommentList data = new CommentList();
            data.GetCommentStatics = BusinessModelHelper.ConvertToCommentStaticsSModel(commentStatics);

            ResponseModel<object> response = new ResponseModel<object>();
            if (data != null && data.GetCommentStatics != null && data.GetCommentStatics.ID > 0)
            {
                CommentStaticsSModel commentStaticSModel = data.GetCommentStatics;
                if (commentStaticSModel.CommentStaticsList == null)
                {
                    commentStaticSModel.CommentStaticsList = new List<CommentStaticsValueSModel>();
                }
                //分割平均分
                string AVGScore_Str = commentStaticSModel.AVGScore.ToString("F1");
                //计算每个星级类别对应的百分比
                int typeOne = 0;
                int typeTwo = 0;
                int typeThree = 0;
                int typeFour = 0;
                int typeFive = 0;
                foreach (CommentStaticsValueSModel valueModel in commentStaticSModel.CommentStaticsList)
                {
                    switch (valueModel.Type)
                    {
                        case 1:
                            typeOne = int.Parse(Math.Ceiling(double.Parse(valueModel.CommentSum.ToString()) / double.Parse(commentStaticSModel.CommentSum.ToString()) * 100).ToString());
                            break;
                        case 2:
                            typeTwo = int.Parse(Math.Ceiling(double.Parse(valueModel.CommentSum.ToString()) / double.Parse(commentStaticSModel.CommentSum.ToString()) * 100).ToString());
                            break;
                        case 3:
                            typeThree = int.Parse(Math.Ceiling(double.Parse(valueModel.CommentSum.ToString()) / double.Parse(commentStaticSModel.CommentSum.ToString()) * 100).ToString());
                            break;
                        case 4:
                            typeFour = int.Parse(Math.Ceiling(double.Parse(valueModel.CommentSum.ToString()) / double.Parse(commentStaticSModel.CommentSum.ToString()) * 100).ToString());
                            break;
                        case 5:
                            typeFive = int.Parse(Math.Ceiling(double.Parse(valueModel.CommentSum.ToString()) / double.Parse(commentStaticSModel.CommentSum.ToString()) * 100).ToString());
                            break;
                    }
                }
                //如果从1-5星中有类别没有数据（即该类别还没有评价，则动态添加并将其数量设置为0，占据的整体百分比设置为0%）
                //注：如果其对应的百分比为0，则肯定没有该类别的数据（计算百分比方法为小数进位成整数）
                if (typeOne == 0)
                {
                    CommentStaticsValueSModel vModel = new CommentStaticsValueSModel() { Type = 1, CommentSum = 0 };
                    commentStaticSModel.CommentStaticsList.Add(vModel);
                }
                if (typeTwo == 0)
                {
                    CommentStaticsValueSModel vModel = new CommentStaticsValueSModel() { Type = 2, CommentSum = 0 };
                    commentStaticSModel.CommentStaticsList.Add(vModel);
                }
                if (typeThree == 0)
                {
                    CommentStaticsValueSModel vModel = new CommentStaticsValueSModel() { Type = 3, CommentSum = 0 };
                    commentStaticSModel.CommentStaticsList.Add(vModel);
                }
                if (typeFour == 0)
                {
                    CommentStaticsValueSModel vModel = new CommentStaticsValueSModel() { Type = 4, CommentSum = 0 };
                    commentStaticSModel.CommentStaticsList.Add(vModel);
                }
                if (typeFive == 0)
                {
                    CommentStaticsValueSModel vModel = new CommentStaticsValueSModel() { Type = 5, CommentSum = 0 };
                    commentStaticSModel.CommentStaticsList.Add(vModel);
                }
                commentStaticSModel.CommentStaticsList = commentStaticSModel.CommentStaticsList.OrderByDescending(a => a.Type).ToList();
                var newObj = new { sModel = commentStaticSModel, AVGScore_A = AVGScore_Str.Substring(0, AVGScore_Str.IndexOf('.') + 1), AVGScore_B = AVGScore_Str.Substring(AVGScore_Str.IndexOf('.') + 1), AVGScore = Math.Round(commentStaticSModel.AVGScore), typeOne = typeOne, typeTwo = typeTwo, typeThree = typeThree, typeFour = typeFour, typeFive = typeFive };
                response.Data = newObj;
            }

            return response;
        }

        /// <summary>
        /// 添加评论
        /// </summary>
        /// <param name="com"></param>
        /// <returns></returns>
        public ResponseModel AddComment(CommentSModel com)
        {
            var user = UserBusiness.GetInstance.GetByUID(com.UID, com.MallID);
            ShoppingMall.Entity.Comment comment = ModelConverter.ConvertObject<CommentSModel, ShoppingMall.Entity.Comment>(com);
            comment.CommitType = CommitType.ItemCommit;
            comment.CommentTime = DateTime.Now;
            comment.RefType = CommitType.ItemCommit;
            comment.Status = Mc.Mall.Enum.Status.Normal;
            comment.IsReply = false;
            comment.ParentID = 0;
            comment.NickName = user.NickName;
            comment.Avatar = user.Avatar;
            comment.UpdateTime = DateTime.Now;
            comment.Updator = user.NickName;
            comment.UpdatorID = com.UID;


            #region 评论统计
            int type = (int)com.Score / 2;
            var staticModel = CommentStaticsBusiness.GetInstance.GetCommentStaticsByPID(long.Parse(com.RefID.ToString()), CommitType.ItemCommit);
            CommentStaticsSModel commentStatics = BusinessModelHelper.ConvertToCommentStaticsSModel(staticModel);
            if (commentStatics == null)
            {
                commentStatics = new CommentStaticsSModel();
                commentStatics.RefID = long.Parse(com.RefID.ToString());
                commentStatics.AVGScore = com.Score;
                commentStatics.Type = com.CommitType;
                commentStatics.CommentSum = 1;
                commentStatics.CommentStaticsList = new List<CommentStaticsValueSModel>();
                commentStatics.CommentStaticsList.Add(new CommentStaticsValueSModel()
                {
                    CommentSum = 1,
                    Type = type
                });
            }
            else
            {
                commentStatics.AVGScore = (commentStatics.AVGScore * commentStatics.CommentSum + com.Score) / (commentStatics.CommentSum + 1);
                commentStatics.CommentSum += 1;
                CommentStaticsValueSModel commentStaticsValue = commentStatics.CommentStaticsList.FirstOrDefault(x => x.Type == type);
                if (commentStaticsValue != null)
                {
                    commentStaticsValue.CommentSum += 1;
                }
                else
                {
                    commentStatics.CommentStaticsList.Add(new CommentStaticsValueSModel()
                    {
                        CommentSum = 1,
                        Type = type
                    });
                }
            }
            #endregion
            //添加评论主信息
            Result result = CommentBusiness.GetInstance.AddComment(comment);
            ResponseModel response = new ResponseModel();
            if (result.Code == CodeEnum.Success)
            {
                if (com.PhotoList != null && com.PhotoList.Count > 0)
                {
                    var photos = ModelConverter.ConvertObject<List<PhotoSModel>, List<ShoppingMall.Entity.Photo>>(com.PhotoList);
                    photos.ForEach(x =>
                    {
                        if (!string.IsNullOrEmpty(x.Url))
                        {
                            x.RID = comment.ID;
                            x.Status = Mc.Mall.Enum.Status.Normal;
                            x.Type = PhotoType.CommentPhoto;
                        }
                    });
                    PhotoBusiness.GetInstance.InsertPhotos(photos);
                }
            }
            else {
                response.Code = result.Code;
                response.Message = result.Message;
                return response;
            }
          
           

            //添加或修改评论统计
            ResponseModel responseStatics = AddOrUpdateCommentStatics(commentStatics);
            if (responseStatics.Code == CodeEnum.Error)
            {
                response.Code = responseStatics.Code;
                response.Message = responseStatics.Message;
                return response;
            }

            //修改订单 是否已评价
            OrderBusiness.GetInstance.UpdateForIsCommentById(com.OrderID, true);


            return response;
        }

        public ResponseModel AddOrUpdateCommentStatics(CommentStaticsSModel model)
        {
            Result result = CommentStaticsBusiness.GetInstance.AddOrUpdateCommentStatics(BusinessModelHelper.ConvertToCommentStatics(model));
            ResponseModel response = new ResponseModel();
            response.Code = result.Code;
            response.Message = result.Message;
            return response;
        }
    }
}
