using Mc.Mall.Code;
using Mc.Tuan.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Tuan.Entity.ViewModels;

namespace Mc.Tuan.MP.WebSite.Util
{
    /// <summary>
    /// excel文件下载
    /// </summary>
    public class DownExcelBLL
    {
        /// <summary>
        /// 导出订单信息
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        public static DataTable GetOrderDataTable(List<OrderViewModel> list)
        {
            var table = new DataTable();

            table.Columns.Add("订单单号", typeof(string));
            table.Columns.Add("支付单号", typeof(string));
            table.Columns.Add("团购类型", typeof(string));
            table.Columns.Add("团购ID", typeof(string));
            table.Columns.Add("订单名称", typeof(string));
            table.Columns.Add("团购分类", typeof(string));
            table.Columns.Add("用户名", typeof(string));
            table.Columns.Add("手机号", typeof(string));
            table.Columns.Add("下单时间", typeof(string));
            table.Columns.Add("买家留言", typeof(string));
            table.Columns.Add("购买数量", typeof(string));
            table.Columns.Add("支付金额(元)", typeof(string));
            table.Columns.Add("支付积分", typeof(string));
            table.Columns.Add("支付时间", typeof(string));
            table.Columns.Add("支付渠道", typeof(string));
            table.Columns.Add("状态", typeof(string));

            foreach (var gc in list)
            {
                DataRow row = table.NewRow();
                row["订单单号"] = gc.ID;
                row["支付单号"] = gc.PayOrderId;
                row["团购类型"] = gc.TuanType.GetDesc();
                row["团购ID"] = gc.TuanId;
                row["订单名称"] = gc.TuanName;
                row["团购分类"] = gc.TuanCategoryName;
                row["用户名"] = gc.NickName;
                row["手机号"] = gc.UserMobile;
                row["下单时间"] = gc.CreateTime.ToString("yyyy-MM-dd HH:mm");
                row["买家留言"] = gc.BuyerMessage;
                row["购买数量"] = gc.BuyCount;
                row["支付金额(元)"] = gc.PayCash;
                row["支付积分"] = 0;
                row["支付时间"] = gc.PayTime == DateTime.MinValue ? "" : gc.PayTime.ToString("yyyy-MM-dd HH:mm");
                row["支付渠道"] = gc.PayChannel.ToString();
                row["状态"] = gc.OrderStatus.GetDesc();
                //添加行 
                table.Rows.Add(row);
            }

            return table;
        }

        /// <summary>
        /// 导出退款订单信息
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        public static DataTable GetRefundOrderDataTable(List<RefundOrderViewModel> list)
        {
            var table = new DataTable();

            table.Columns.Add("订单单号", typeof(string));
            table.Columns.Add("退款单号", typeof(string));
            table.Columns.Add("团购类型", typeof(string));
            table.Columns.Add("团购ID", typeof(string));
            table.Columns.Add("团购分类", typeof(string));
            table.Columns.Add("订单名称", typeof(string));
            table.Columns.Add("用户名", typeof(string));
            table.Columns.Add("手机号", typeof(string));
            table.Columns.Add("申请时间", typeof(string));
            table.Columns.Add("退款金额(元)", typeof(string));
            table.Columns.Add("退款时间", typeof(string));
            table.Columns.Add("退款渠道", typeof(string));
            table.Columns.Add("状态", typeof(string));
            table.Columns.Add("退款原因", typeof(string));
            table.Columns.Add("支付中心退款单号", typeof(string));

            foreach (var gc in list)
            {
                DataRow row = table.NewRow();
                row["订单单号"] = gc.OrderId;
                row["退款单号"] = gc.ID;
                row["团购类型"] = gc.TuanType.GetDesc();
                row["团购ID"] = gc.TuanId;
                row["团购分类"] = gc.TuanCategoryName;
                row["订单名称"] = gc.TuanName;
                row["用户名"] = gc.NickName;
                row["手机号"] = gc.UserMobile;
                row["申请时间"] = gc.ApplyTime.ToString("yyyy-MM-dd HH:mm");
                row["退款金额(元)"] = gc.Cash;
                row["退款时间"] = gc.RefundTime == DateTime.MinValue ? "" : gc.RefundTime.ToString("yyyy-MM-dd HH:mm");
                if (string.IsNullOrEmpty(gc.ManualRefundChannel))
                    row["退款渠道"] = gc.PayChannel.ToString();
                else
                    row["退款渠道"] = gc.ManualRefundChannel;
                row["状态"] = gc.RefundStatus.GetDesc();
                row["退款原因"] = gc.RefundReason;
                row["支付中心退款单号"] = gc.RefundNumber;
                //添加行 
                table.Rows.Add(row);
            }

            return table;
        }

        ///// <summary>
        ///// 导出用户信息
        ///// </summary>
        ///// <param name="userList"></param>
        ///// <returns></returns>
        //public static DataTable GetUserExcelDataTable(IEnumerable<User> userList, IEnumerable<UserSNSInfo> userSNSInfoList)
        //{
        //    DataTable dt = new DataTable();
        //    dt.Columns.Add("用户ID", typeof(string));
        //    dt.Columns.Add("用户昵称", typeof(string));
        //    dt.Columns.Add("OpenID", typeof(string));
        //    dt.Columns.Add("手机号", typeof(string));
        //    dt.Columns.Add("注册日期", typeof(string));
        //    dt.Columns.Add("最后修改", typeof(string));
        //    dt.Columns.Add("状态", typeof(string));

        //    if (userList != null)
        //    {
        //        foreach (var user in userList)
        //        {
        //            DataRow dr = dt.NewRow();
        //            dr["用户ID"] = user.ID;
        //            dr["用户昵称"] = user.NickName;
        //            if (userSNSInfoList!=null && userSNSInfoList.Count()>0)
        //            {
        //                dr["OpenID"] = userSNSInfoList.Where(x=>x.UserID==user.ID).Select(x=>x.OauthID).FirstOrDefault();
        //            }
        //            dr["手机号"] = user.Mobile;
        //            dr["注册日期"] = user.CreateTime.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss");
        //            dr["最后修改"] = user.UpdateTime.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss");
        //            dr["状态"] = user.Status.Description();

        //            dt.Rows.Add(dr);
        //        }
        //    }
        //    return dt;
        //}


        ///// <summary>
        ///// 导出验证码短信历史信息
        ///// </summary>
        ///// <param name="list"></param>
        ///// <returns></returns>
        //public static DataTable GetSMSVcodeHistoryDataTable(List<SMSVCode> list)
        //{
        //    var table = new DataTable();
        //    table.Columns.Add("编号", typeof(string));
        //    table.Columns.Add("手机号码", typeof(string));
        //    table.Columns.Add("短信内容", typeof(string));
        //    table.Columns.Add("发送结果", typeof(string));
        //    table.Columns.Add("短信类型", typeof(string));
        //    table.Columns.Add("验证码", typeof(string));
        //    table.Columns.Add("发送时间", typeof(string));

        //    foreach (var gc in list)
        //    {
        //        DataRow row = table.NewRow();
        //        row["编号"] = gc.ID;
        //        row["手机号码"] = gc.Mobile;
        //        row["短信内容"] = gc.Content;
        //        row["发送结果"] = gc.SendResult;
        //        row["短信类型"] = gc.SMSType.Description();
        //        row["验证码"] = gc.VCode;
        //        row["发送时间"] = gc.CreateTime.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss");
        //        //添加行 
        //        table.Rows.Add(row);
        //    }
        //    return table;
        //}
    }
}
