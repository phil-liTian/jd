using Mc.InvoiceCenter.ClientApp.Repository;
using Mc.InvoiceCenter.ClientApp.Service.ContractModel;
using Mc.InvoiceCenter.Enum;
using MongoDB.Driver;
using MongoDB.Repository;
using Senparc.Weixin.HttpUtility;
using System;
using System.Collections.Generic;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace Mc.InvoiceCenter.ClientApp.Service
{
    public class EmailService
    {
        public static InvoiceOrderRepo invoiceOrderRepo => RepositoryContainer.Resolve<InvoiceOrderRepo>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel> sendEmail(SendEmailRequest request)
        {
            try
            {
                var mailTos = new string[] { request.Email };
                var invoice = await invoiceOrderRepo.GetAsync(s => s.MallID == request.MallID && s.InvoiceOrderNo == request.InvoiceOrderNo);
                ResponseModel<string> response = new ResponseModel<string>();
                if (!invoice.HasInvoiceUrl || string.IsNullOrWhiteSpace(invoice.InvoiceUrl))
                {
                    response = await InvoiceService.getInvoicePDF(invoice);
                    if (response.Code == 1)
                    {
                        invoice.InvoiceUrl = response.Data;
                    }
                    else
                    {
                        return new ResponseModel()
                        {
                            Code = 0,
                            Message = response.Message
                        };
                    }
                }

                var mallConfig = Mc.Mall.Client.APIClient.GetInstance.GetMallInfo(new Mall.Service.ContractModel.GetMallInfoRequest() { MallID = request.MallID });
                string mallName = mallConfig.Data?.MallName;
                var email = emailContent(mallName, invoice.InvoiceUrl);
                var ret = await Mc.MallCardHelper.MallCardOutSideHelper.AnyAsync(new MVip.Contract.Param.AnyParam
                {
                    MallID = 10000,
                    Args = new List<string> { email, "1", DataDict.EmailSenderID, $"{mallName}电子发票", request.Email },
                    Method = "SendEmail"
                });
                if (ret.Code == 1 && ret.Data != null && ret.Data.IsSuccess)
                {
                    // 发送成功，更新状态
                    var filter = InvoiceOrderRepo.Filter.Where(e => e.ID == invoice.ID);
                    var updator = InvoiceOrderRepo.Update.Set(e => e.EmailStatus, EmailStatus.BeenSent)
                        .Set(e => e.Email, request.Email);
                    await invoiceOrderRepo.FindOneAndUpdateAsync(filter, updator);
                }
                //var issend = sendEmailDo("invoicecenter@mallcoo.cn", mailTos, null, $"{mallName}电子发票", email, "Fapiaozhongxin123",
                //      "smtp.exmail.qq.com", true, invoice.InvoiceUrl);
                return new ResponseModel { 
                    Code = (ret.Code == 1 && ret.Data != null && ret.Data.IsSuccess)?1:0,
                    Message = ret.Data?.ExceptionMessage
                };
            }
            catch (Exception ex)
            {
                return new ResponseModel
                {
                    Code =  0,
                    Message = ex.Message
                };
            }
        }

        private static ResponseModel sendEmailDo(string mailFrom, string[] mailToArray, string[] mailCcArray, string mailSubject, string mailBody, string mailPwd, string host, bool isbodyHtml, string pdfPath)
        {
            ResponseModel response = new ResponseModel();
            try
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
                    smtp.Send(myMail);
                    response.Code = 1;
                    response.Message = "邮件发送成功，请查收";
                    return response;
                }
                catch (System.Net.Mail.SmtpException ex)
                {
                    response.Code = 0;
                    response.Message = ex.Message;
                    return response;
                }
                finally
                {
                    smtp.Dispose();
                }
            }
            catch (Exception)
            {
                response.Code = 0;
                response.Message = "邮件发送失败";
                return response;
            }
        }

        private static string emailContent(string mallName, string InvoiceUrl)
        {
            StringBuilder mailBody = new StringBuilder();
            mailBody.Append("<p style='text-align: center;'><span style='font-family: 黑体; font-variant-numeric: normal; font-variant-east-asian: normal; font-weight: bold; line-height: normal; text-align: center; background-color: rgb(255, 255, 255); font-size: 32px;'>您申请的电子发票已开出</span></p>");
            mailBody.Append("<p style='text-align: center;'><span style='color: rgb(51, 51, 51); font-family: 黑体; font-variant-numeric: normal; font-variant-east-asian: normal; font-weight: bold; line-height: normal; text-align: center; background-color: rgb(255, 255, 255); font-size: 15px;'>请点击下方链接查看并核对发票明细</span><span style='font-family: 黑体; font-variant-numeric: normal; font-variant-east-asian: normal; font-weight: bold; line-height: normal; text-align: center; background-color: rgb(255, 255, 255); font-size: 16px;'><br/></span></p>");
            mailBody.Append("<p><span style='color: rgb(51, 51, 51); font-family: 黑体; font-variant-numeric: normal; font-variant-east-asian: normal; font-weight: bold; line-height: normal; text-align: center; background-color: rgb(255, 255, 255); font-size: 18px;'></span></p>");
            mailBody.Append("<hr/><span style='font-size: 20px;font-family: 黑体; font-variant-numeric: normal; font-variant-east-asian: normal; font-weight: bold; line-height: 30px; background-color: rgb(255, 255, 255);'>尊敬的" + mallName + "用户:</span>");
            mailBody.Append("<p><span style='color: rgb(51, 51, 51); font-family: 黑体; font-variant-numeric: normal; font-variant-east-asian: normal; font-weight: bold; line-height: normal; text-align: center; background-color: rgb(255, 255, 255); font-size: 18px;'></span><span style='color: rgb(51, 51, 51); font-family: 黑体; font-size: 14px; font-variant-numeric: normal; font-variant-east-asian: normal; line-height: normal; background-color: rgb(255, 255, 255);'>感谢您使用" + mallName + "开票业务，查看发票对应的开票内容请单击下方“点我查看/下载发票”。</span></p><br/>");
            mailBody.Append("<p><span style='color: rgb(51, 51, 51); font-family: 黑体; font-size: 14px; font-variant-numeric: normal; font-variant-east-asian: normal; line-height: normal; background-color: rgb(255, 255, 255);'><a href='" + InvoiceUrl + "' class='' style='font-family: 黑体; font-size: 14px; font-variant-numeric: normal; font-variant-east-asian: normal; line-height: normal; white-space: normal; background-color: rgb(255, 255, 255); text-decoration-line: none !important;'>点我查看/下载发票</a></span></p>");
            return mailBody.ToString();
        }

    }
}
