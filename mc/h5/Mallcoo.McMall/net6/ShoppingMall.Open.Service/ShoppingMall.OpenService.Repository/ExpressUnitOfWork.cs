using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.OpenService.Repository
{
    public class ExpressUnitOfWork
    {
        ExpressRepository ExpressRep
        {
            get { return RepositoryContainer.Resolve<ExpressRepository>(); }
        }


        ExpressFollowRepository ExpressFollowRep
        {
            get { return RepositoryContainer.Resolve<ExpressFollowRepository>(); }
        }

        ExpressCompanyRepository ExpressCompanyRep
        {
            get { return RepositoryContainer.Resolve<ExpressCompanyRepository>(); }
        }

        public void Update(long orderId, List<ExpressFollow> follows, ExpressCurrentStatus status, string msg)
        {
            follows = follows.OrderBy(r => r.FollowTime).ToList();
            //var express = this.ExpressRep.Get(r => r.OrderID == orderId);
            var express = this.ExpressRep.Get(x => x.OrderID == orderId && x.SourceType == Enum.Express.SourceType.Shopping && x.ExpressNumber == follows.FirstOrDefault().ExpressNumber && x.CompanyCode == follows.FirstOrDefault().CompanyCode);

            if (express != null)
            {
                var expressFollows = this.ExpressFollowRep.GetList(r => r.ExpressID == express.ID).ToList();
                var hit = 0;
                foreach (var follow in follows)
                {
                    var same = expressFollows.FirstOrDefault(r => r.FollowTime.ToLocalTime() == follow.FollowTime);
                    if (same == null)
                    {
                        hit = hit + 1;
                        follow.ExpressID = express.ID;
                        follow.CompanyCode = express.CompanyCode;
                        follow.CompanyName = express.CompanyName;
                        follow.ExpressNumber = express.ExpressNumber;
                        this.ExpressFollowRep.Insert(follow);
                    }
                }
                if (hit > 0)
                {
                    this.ExpressRep.UpdateOne(r => r.ID == express.ID, t => t.Set(r => r.Message, msg)
                                                                          .Set(r => r.CurrentStatus, status));
                }
            }
            else
            {
                throw new Exception("订单快递不存在orderId:" + orderId);
            }
        }

        public void UpdateOld(List<ExpressFollow> follows, ExpressCurrentStatus status, string msg)
        {
            var companyName = "";

            var all = new List<ExpressFollow>();
            if (follows.Count > 0)
            {
                var number = follows.FirstOrDefault().ExpressNumber;
                var code = follows.FirstOrDefault().CompanyCode;
                all = this.ExpressFollowRep.GetList(r => r.ExpressNumber == number && r.CompanyCode == code).ToList();
            }
            foreach (var follow in follows)
            {
                var same = all.Where(r => r.FollowTime.ToLocalTime() == follow.FollowTime).FirstOrDefault();
                if (same == null)
                {
                    if (string.IsNullOrWhiteSpace(companyName))
                    {
                        var company = this.ExpressCompanyRep.GetList(r => r.CompanyCode == follow.CompanyCode).FirstOrDefault();
                        if (company != null)
                        {
                            companyName = company.CompanyName;
                        }
                    }
                    follow.CompanyName = companyName;
                    this.ExpressFollowRep.Insert(follow);
                }
            }
        }


        /// <summary>
        /// 根据Expressid 找到主表信息  再根据CompanyCode  ExpressNumber 去添加 物流跟踪信息
        /// </summary>
        /// <param name="expressId"></param>
        /// <param name="follows"></param>
        /// <param name="status"></param>
        /// <param name="msg"></param>
        public void UpdateByExpressId(long expressId, List<ExpressFollow> follows, ExpressCurrentStatus status, string msg)
        {
            follows = follows.OrderBy(r => r.FollowTime).ToList();
            var express = this.ExpressRep.Get(x => x.ID == expressId && x.ExpressNumber == follows.FirstOrDefault().ExpressNumber && x.CompanyCode == follows.FirstOrDefault().CompanyCode);

            if (express != null)
            {
                var expressFollows = this.ExpressFollowRep.GetList(r => r.ExpressNumber == express.ExpressNumber && r.CompanyCode == express.CompanyCode).ToList();
                var hit = 0;
                foreach (var follow in follows)
                {
                    var same = expressFollows.FirstOrDefault(r => r.FollowTime.ToLocalTime() == follow.FollowTime);
                    if (same == null)
                    {
                        hit = hit + 1;
                        follow.ExpressID = express.ID;
                        follow.CompanyCode = express.CompanyCode;
                        follow.CompanyName = express.CompanyName;
                        follow.ExpressNumber = express.ExpressNumber;
                        this.ExpressFollowRep.Insert(follow);
                    }
                }
                if (hit > 0)
                {
                    var lastFollow = follows.OrderByDescending(x => x.FollowTime).FirstOrDefault();
                    this.ExpressRep.UpdateOne(r => r.ID == express.ID, t => t.Set(r => r.Message, msg)
                                                                          .Set(r => r.CurrentStatus, status)
                                                                          .Set(r => r.LastFollow, lastFollow!.ExpressContext)
                                                                          .Set(r => r.LastFollowTime, lastFollow!.FollowTime));
                }
            }
            else
            {
                throw new Exception("订单快递不存在expressId:" + expressId);
            }
        }
    }
}
