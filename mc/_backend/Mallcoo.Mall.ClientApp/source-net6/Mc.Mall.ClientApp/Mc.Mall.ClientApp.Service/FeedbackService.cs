using Mc.Mall.ClientApp.Repository;
//using Mc.Mall.ClientApp.Service.Code;
using Mc.Mall.ClientApp.Service.ContractModel;
using Mc.Mall.Code;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using MongoDB.Bson.IO;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.Encodings.Web;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Service
{
    /// <summary>
    /// 评论
    /// </summary>
    public class FeedbackService
    {
        private readonly FeedbackRepo feedbackRepo;
        private readonly UserRepo userRepo;
        private readonly MallRepo mallRepo;

        public FeedbackService(FeedbackRepo feedbackRepo, UserRepo userRepo, MallRepo mallRepo)
        {
            this.feedbackRepo = feedbackRepo;
            this.userRepo = userRepo;
            this.mallRepo = mallRepo;
        }

        #region 反馈列表
        /// <summary>
        /// 反馈列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetFeedbackListResponse> GetList(GetFeedbackListRequest request)
        {
            GetFeedbackListResponse result = new GetFeedbackListResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            //反馈列表
            var list = await feedbackRepo.GetListAsync(x => x.MallID == request.MallID && x.UID == request.UID && x.Status == Status.Normal);
            //用户信息
            var uidlist = list.Select(t => t.UID).Distinct().ToList();
            var ulist = await userRepo.GetListAsync(t => uidlist.Contains(t.ID), includeFieldExp: s => new { s.ID, s.NickName, s.Avatar });

            //商场信息
            var mall = await mallRepo.GetAsync(x => x.ID == request.MallID);

            List<FeedbackListModel> feedbackList = new List<FeedbackListModel>();
            if (list != null && list.Count > 0)
            {
                foreach (var item in list)
                {
                    var user = ulist.FirstOrDefault(s => s.ID == item.UID);
                    FeedbackListModel fbModel = new FeedbackListModel();

                    if (item.IsReply)
                    {
                        //拆分为用户
                        fbModel.IsReply = false;
                        fbModel.Content = item.Content;
                        fbModel.Avatar = user != null ? user.Avatar : "";
                        fbModel.Time = GetDateFormat(item.CreateTime);
                        fbModel.ActualTime = item.CreateTime;
                        fbModel.PhotoList = item.PhotoList;
                        fbModel.RePhotoList = null;
                        feedbackList.Add(fbModel);

                        //拆分为商场回复
                        FeedbackListModel fbModel1 = new FeedbackListModel();
                        fbModel1.IsReply = true;
                        fbModel1.Content = item.ReContent;
                        fbModel1.Avatar = mall != null ? mall.Logo : "";
                        fbModel1.Time = GetDateFormat(item.ReTime);
                        fbModel1.ActualTime = item.ReTime;
                        fbModel1.PhotoList = null;
                        fbModel1.RePhotoList = item.RePhotoList;
                        feedbackList.Add(fbModel1);
                    }
                    else
                    {
                        //没有回复的反馈
                        fbModel.IsReply = false;
                        fbModel.Content = item.Content;
                        fbModel.Avatar = user != null ? user.Avatar : "";
                        fbModel.Time = GetDateFormat(item.CreateTime);
                        fbModel.ActualTime = item.CreateTime;
                        fbModel.PhotoList = item.PhotoList;
                        feedbackList.Add(fbModel);
                    }
                }
            }

            if (feedbackList != null && feedbackList.Count > 0)
            {
                feedbackList = feedbackList.OrderBy(x => x.ActualTime).ToList();
                await feedbackRepo.FindOneAndUpdateAsync(t => t.MallID == request.MallID && t.UID == request.UID && t.Status == Status.Normal && t.IsRead == false, FeedbackRepo.Update.Set("IsRead", true));
            }
            else
            {
                FeedbackListModel fbModel = new FeedbackListModel();
                fbModel.IsReply = true;
                fbModel.Content = "您好，请留下你的宝贵意见或建议，我们会及时与你联系！";
                fbModel.Avatar = mall != null ? mall.Logo : "";
                fbModel.Time = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
                fbModel.PhotoList = null;
                feedbackList.Add(fbModel);
            }
            result.Data = new GetFeedbackListModel()
            {
                List = feedbackList
            };
            return result;
        }

        /// <summary>
        /// 意见反馈用户未读数量
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetFeedbackCountResponse> GetNotReadCount(GetFeedbackListRequest request)
        {
            GetFeedbackCountResponse result = new GetFeedbackCountResponse();
            result.Data = new GetFeedbackCountModel();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            //反馈未读数量
            var count = await feedbackRepo.CountAsync(x => x.MallID == request.MallID && x.UID == request.UID && x.Status == Status.Normal && x.IsRead == false);
            result.Data.Count = count;
            return result;
        }

        /// <summary>
        /// 时间显示格式
        /// </summary>
        /// <param name="date"></param>
        /// <returns></returns>
        private string GetDateFormat(DateTime date)
        {
            var myDate = DateTime.Now;
            var oldDate = date.ToString("yyyy-MM-dd");
            var nowaday = myDate.ToString("yyyy-MM-dd");
            var yesterday = myDate.AddDays(-1).ToString("yyyy-MM-dd");
            var bfYesterda = myDate.AddDays(-2).ToString("yyyy-MM-dd");

            if (oldDate == nowaday)
            {
                return string.Format("{0:t}", date);
            }
            if (oldDate == yesterday)
            {
                return string.Format("昨天 {0:t}", date);
            }
            if (oldDate == bfYesterda)
            {
                return string.Format("前天 {0:t}", date);
            }
            CultureInfo ci = new CultureInfo("zh-CN");
            return string.Format(ci, "{0:f}", date);
        }

        private Task<User> GetUserByID(long uid)
        {
            return userRepo.GetAsync(uid);
        }
        #endregion

        #region 发布反馈
        public async Task<ResponseModel> PostFeedback(PostFeedbackRequest request)
        {
            ResponseModel result = new ResponseModel();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            MallQA mallQARequest = new MallQA();
            if (request.ID > 0)
            {
                mallQARequest = await feedbackRepo.GetAsync(request.ID);
            }

            mallQARequest.MallID = request.MallID;
            mallQARequest.UID = request.UID;
            mallQARequest.UserNickName = request.UserNickName;
            mallQARequest.UserPhoto = request.UserAvatar;
            mallQARequest.UserMobile = request.UserMobile;
            mallQARequest.UserCardNo = request.UserCardNo;
            if (!string.IsNullOrEmpty(request.Content))
            {
                //处理表情符号报错问题，处理后表情符号无法正常展示，但不报错（临时解决）
                mallQARequest.Content = Encoding.UTF8.GetString(Encoding.UTF8.GetBytes(request.Content));
            }

            mallQARequest.SourceType = 1;
            mallQARequest.UserName = request.UserName;

            if (!string.IsNullOrEmpty(request.Photo))
            {
                string[] photoStrList = request.Photo.Split(new string[] { "," }, StringSplitOptions.RemoveEmptyEntries);
                List< Mall.Entity.MallQA.Photo> photoList = new List<Mall.Entity.MallQA.Photo>();
                foreach (var photo in photoStrList)
                {
                    MallQA.Photo obj = new MallQA.Photo();
                    //obj.Type = PhotoType.FeedBackPhoto;
                    obj.Url = photo;

                    photoList.Add(obj);
                }
                //List<Photo> photoList = new List<Photo>() {
                //    new Photo() {
                //        Type=PhotoType.FeedBackPhoto,
                //        Url=request.Photo
                //    }
                //};

                mallQARequest.PhotoList = photoList;
            }

            mallQARequest.CreateTime = DateTime.Now;
            mallQARequest.Status = Status.Normal;
            mallQARequest.IsReply = false;
            mallQARequest.IsRead = true;

            if (request.ID > 0)
            {
                await feedbackRepo.UpdateOneAsync(x => x.ID == request.ID, mallQARequest);
            }
            else
            {
                await feedbackRepo.InsertAsync(mallQARequest);
            }

            return result;
        }
        #endregion
    }
}
