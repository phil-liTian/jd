using Mc.InvoiceCenter.ClientApp.Repository;
using Mc.InvoiceCenter.Entity;
using Mc.InvoiceCenter.Enum;
using Mc.InvoiceCenter.Service.HostWins.Util;
using Mc.Mall.Service.ContractModel;
using MongoDB.Repository;
using Quartz;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace Mc.InvoiceCenter.Service.HostWins.Job
{
    public class SendEmailJob : IJob
    {
        private InvoiceOrderRepo invoiceOrderRepo => RepositoryContainer.Resolve<InvoiceOrderRepo>();

        public void Execute(IJobExecutionContext context)
        {
            Action ac = async () =>
            {
                await SendEmail();
            };
            ac.Invoke();
        }

        public async Task SendEmail()
        {
            var dealOrderList = await invoiceOrderRepo.GetListAsync(InvoiceOrderRepo.Filter.Where(e => e.InvoiceStatus == Enum.InvoiceStatus.InvoiceSuccess && e.EmailStatus == EmailStatus.ToBeSent && e.HasInvoiceUrl == true),
                sort: InvoiceOrderRepo.Sort.Descending(e => e.InvoiceTime), limit: 15);
            if (dealOrderList.Count == 0)
            {
                return;
            }
            var mallList = Mc.Mall.Client.APIClient.GetInstance.GetMallList(new GetMallListRequest
            {
                MallIDList = dealOrderList.Select(e => e.MallID).ToList(),
                PageIndex = 1,
                PageSize = 30
            });
            foreach (var order in dealOrderList)
            {

                if (!string.IsNullOrEmpty(order.InvoiceUrl))
                {
                    if (order.EmailStatus == EmailStatus.ToBeSent)
                    {
                        await SendEmail(order, mallList.Data.FirstOrDefault(e => e.MallID == order.MallID).MallName);
                    }
                }

            }
        }

        private async Task SendEmail(InvoiceOrder order, string mall)
        {
            if (string.IsNullOrEmpty(order.Email))
            {
                await CommonUtil.AddInvoiceOrderLog(order, OrderLogEvent.SendEmailFail_NotEmail, optor: "发送邮件服务");
                await invoiceOrderRepo.UpdateOneAsync(InvoiceOrderRepo.Filter.Where(e => e.ID == order.ID), InvoiceOrderRepo.Update.Set(e => e.EmailStatus, EmailStatus.SendFail));
                return;
            }
            var mailTos = new string[] { order.Email };
            try
            {
                var mailBody = "<p style='text-align: center;'><span style='font-family: 黑体; font-variant-numeric: normal; font-variant-east-asian: normal; font-weight: bold; line-height: normal; text-align: center; background-color: rgb(255, 255, 255); font-size: 32px;'>您申请的电子发票已开出</span></p>";
                mailBody += "<p style='text-align: center;'><span style='color: rgb(51, 51, 51); font-family: 黑体; font-variant-numeric: normal; font-variant-east-asian: normal; font-weight: bold; line-height: normal; text-align: center; background-color: rgb(255, 255, 255); font-size: 15px;'>请点击下方链接查看并核对发票明细</span><span style='font-family: 黑体; font-variant-numeric: normal; font-variant-east-asian: normal; font-weight: bold; line-height: normal; text-align: center; background-color: rgb(255, 255, 255); font-size: 16px;'><br/></span></p>";
                mailBody += "<p><span style='color: rgb(51, 51, 51); font-family: 黑体; font-variant-numeric: normal; font-variant-east-asian: normal; font-weight: bold; line-height: normal; text-align: center; background-color: rgb(255, 255, 255); font-size: 18px;'></span></p>";
                mailBody += "<hr/><span style='font-size: 20px;font-family: 黑体; font-variant-numeric: normal; font-variant-east-asian: normal; font-weight: bold; line-height: 30px; background-color: rgb(255, 255, 255);'>尊敬的" + mall + "用户:</span>";
                mailBody += "<p><span style='color: rgb(51, 51, 51); font-family: 黑体; font-variant-numeric: normal; font-variant-east-asian: normal; font-weight: bold; line-height: normal; text-align: center; background-color: rgb(255, 255, 255); font-size: 18px;'></span><span style='color: rgb(51, 51, 51); font-family: 黑体; font-size: 14px; font-variant-numeric: normal; font-variant-east-asian: normal; line-height: normal; background-color: rgb(255, 255, 255);'>感谢您使用" + mall + "开票业务，查看发票对应的开票内容请单击下方“点我查看/下载发票”。</span></p><br/>";
                mailBody += "<p><span style='color: rgb(51, 51, 51); font-family: 黑体; font-size: 14px; font-variant-numeric: normal; font-variant-east-asian: normal; line-height: normal; background-color: rgb(255, 255, 255);'><a href='" + order.InvoiceUrl + "' class='' style='font-family: 黑体; font-size: 14px; font-variant-numeric: normal; font-variant-east-asian: normal; line-height: normal; white-space: normal; background-color: rgb(255, 255, 255); text-decoration-line: none !important;'>点我查看/下载发票</a></span></p>";


                //await SendEmail("invoicecenter@mallcoo.cn", mailTos, null, $"{mall}电子发票", mailBody, "Fapiaozhongxin123",
                //    "smtp.exmail.qq.com", true, order.InvoiceUrl);
                await SendEmailByMc(mailTos, $"{mall}电子发票", mailBody);
                await CommonUtil.AddInvoiceOrderLog(order, OrderLogEvent.SendEmailSuccess, optor: "发送邮件服务");
                await invoiceOrderRepo.UpdateOneAsync(InvoiceOrderRepo.Filter.Where(e => e.ID == order.ID), InvoiceOrderRepo.Update.Set(e => e.EmailStatus, EmailStatus.BeenSent));
            }
            catch (Exception ex)
            {
                await CommonUtil.AddInvoiceOrderLog(order, OrderLogEvent.SendEmailFail, ex.Message, optor: "发送邮件服务");
                await invoiceOrderRepo.UpdateOneAsync(InvoiceOrderRepo.Filter.Where(e => e.ID == order.ID), InvoiceOrderRepo.Update.Set(e => e.EmailStatus, EmailStatus.SendFail));
            }
        }

        /// <summary>
        /// 邮件发送
        /// </summary>
        /// <param name="mailToArray"></param>
        /// <param name="mailSubject"></param>
        /// <param name="mailBody"></param>
        /// <returns></returns>
        public static async Task<bool> SendEmailByMc(string[] mailToArray,string mailSubject, string mailBody)
        {

            var ret = await Mc.MallCardHelper.MallCardOutSideHelper.AnyAsync(new MVip.Contract.Param.AnyParam
            {
                MallID = 10000,
                Args = new List<string> { mailBody, "1", DataDict.EmailSenderID, mailSubject, mailToArray.FirstOrDefault() },
                Method = "SendEmail"
            });
            if (ret.Code == 1 && ret.Data != null && ret.Data.IsSuccess)
            {
                return true;
            }
            throw new Exception(ret.Data?.ExceptionMessage);
        }


            /// <summary>
            /// 邮件发送
            /// </summary>
            /// <param name="mailFrom"></param>
            /// <param name="mailToArray"></param>
            /// <param name="mailCcArray"></param>
            /// <param name="mailSubject"></param>
            /// <param name="mailBody"></param>
            /// <param name="mailPwd"></param>
            /// <param name="host"></param>
            /// <param name="isbodyHtml"></param>
            /// <param name="pdfPath"></param>
            /// <returns></returns>
            public static async Task<bool> SendEmail(string mailFrom, string[] mailToArray, string[] mailCcArray, string mailSubject, string mailBody, string mailPwd, string host, bool isbodyHtml, string pdfPath)
            {
            //使用指定的邮件地址初始化MailAddress实例
            MailAddress maddr = new MailAddress(mailFrom);
            //初始化MailMessage实例
            MailMessage myMail = new MailMessage();

            //向收件人地址集合添加邮件地址
            if (mailToArray != null)
            {
                for (int i = 0; i < mailToArray.Length; i++)
                {
                    myMail.To.Add(mailToArray[i].ToString());
                }
            }
            //向抄送收件人地址集合添加邮件地址
            if (mailCcArray != null)
            {
                for (int i = 0; i < mailCcArray.Length; i++)
                {
                    myMail.CC.Add(mailCcArray[i].ToString());
                }
            }
            //发件人地址
            myMail.From = maddr;
            //电子邮件的标题
            myMail.Subject = mailSubject;
            //电子邮件的主题内容使用的编码
            myMail.SubjectEncoding = Encoding.UTF8;
            //电子邮件正文
            myMail.Body = mailBody;
            //电子邮件正文的编码
            myMail.BodyEncoding = Encoding.UTF8;
            myMail.Priority = MailPriority.Normal;
            myMail.IsBodyHtml = isbodyHtml;
            //在有附件的情况下添加附件
            //try
            //{
            //    // 获取pdf流信息
            //    HttpWebRequest requestPdf = (HttpWebRequest)WebRequest.Create(pdfPath);
            //    var fileStream = (await requestPdf.GetResponseAsync()).GetResponseStream();
            //    Attachment attachFile = new Attachment(fileStream, Path.GetFileName(pdfPath), "application/pdf");
            //    myMail.Attachments.Add(attachFile);
            //}
            //catch (Exception err)
            //{
            //    throw new Exception("在添加附件时有错误:" + err);
            //}
            SmtpClient smtp = new SmtpClient(host, 587);
            smtp.UseDefaultCredentials = false;
            smtp.DeliveryMethod = SmtpDeliveryMethod.Network;
            //指定发件人的邮件地址和密码以验证发件人身份
            smtp.Credentials = new System.Net.NetworkCredential(mailFrom, mailPwd);
            //设置SMTP邮件服务器
            smtp.EnableSsl = true;
            try
            {
                //将邮件发送到SMTP邮件服务器
                await smtp.SendMailAsync(myMail);
                return true;
            }
            catch (System.Net.Mail.SmtpException ex)
            {
                Console.WriteLine("发送邮件失败，出错信息是：{0}", ex);
                throw ex;
            }
            finally
            {
                smtp.Dispose();
            }
        }
    }
}
