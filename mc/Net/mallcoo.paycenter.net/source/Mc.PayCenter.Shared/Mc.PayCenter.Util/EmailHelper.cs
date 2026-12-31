using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Util
{
    /// <summary>
    /// 邮件帮助类
    /// </summary>
    public static class EmailHelper
    {
        #region 发送邮件

        /// <summary>
        /// 发送邮件，默认25端口
        /// </summary>
        /// <param name="mailFrom">发送者邮箱</param>
        /// <param name="mailToArray">收件人邮箱</param>
        /// <param name="mailCcArray">抄送</param>
        /// <param name="mailSubject">标题</param>
        /// <param name="mailBody">正文</param>
        /// <param name="mailPwd">发件人密码</param>
        /// <param name="host">SMTP邮件服务器</param>
        /// <param name="isbodyHtml">正文是否是html格式</param>
        /// <param name="attachments">附件</param>
        /// <returns></returns>
        public static bool SendEmail(string mailFrom, string[] mailToArray, string[] mailCcArray, string mailSubject, string mailBody, string mailPwd, string host, bool isbodyHtml, Dictionary<string,string> attachments)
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
            myMail.Priority = MailPriority.High;
            myMail.IsBodyHtml = isbodyHtml;
            //在有附件的情况下添加附件
            try
            {
                if (attachments != null && attachments.Count > 0)
                {
                    Attachment attachFile = null;
                    foreach (var item in attachments)
                    {

                        FileStream fs = new FileStream(item.Key, FileMode.Open, FileAccess.Read);
                        byte[] buffer = StreamToByte(fs);
                        Stream stream = new MemoryStream(buffer);
                        stream.Seek(0, SeekOrigin.Begin);

                        attachFile = new Attachment(stream, item.Value);
                        myMail.Attachments.Add(attachFile);
                    }
                }
            }
            catch (Exception err)
            {
                throw new Exception("在添加附件时有错误:" + err);
            }
            SmtpClient smtp = new SmtpClient();
            //指定发件人的邮件地址和密码以验证发件人身份
            smtp.Credentials = new System.Net.NetworkCredential(mailFrom, mailPwd);
            //设置SMTP邮件服务器
            smtp.Host = host;
            try
            {
                //将邮件发送到SMTP邮件服务器
                smtp.Send(myMail);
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




        /// <summary>
        /// SSL加密发送邮件，阿里云禁用25端口，采用465端口
        /// </summary>
        /// <param name="mailFrom"></param>
        /// <param name="mailTo"></param>
        /// <param name="mailCc"></param>
        /// <param name="mailSubject"></param>
        /// <param name="mailBody"></param>
        /// <param name="mailPwd"></param>
        /// <param name="host"></param>
        /// <param name="isbodyHtml"></param>
        /// <param name="attachmentsPath"></param>
        /// <returns></returns>
        public static bool SendEmailSSL(string mailFrom, string mailTo, string mailCc, string mailSubject, string mailBody, string mailPwd, string host, bool isbodyHtml, List<string> attachmentsPath)
        {
            //使用指定的邮件地址初始化MailAddress实例
            MailAddress maddr = new MailAddress(mailFrom, "info", Encoding.UTF8);

            MailMessage myMail = new MailMessage();

            //向收件人地址集合添加邮件地址
            myMail.To.Add(new MailAddress(mailTo));
            //发件人地址
            myMail.From= maddr;
            //电子邮件的标题
            myMail.Subject = mailSubject;
            //电子邮件正文
            myMail.Body = mailBody;
            //电子邮件正文的编码
            myMail.BodyEncoding = Encoding.UTF8;
            myMail.SubjectEncoding = Encoding.UTF8;
            myMail.IsBodyHtml = true;
            //在有附件的情况下添加附件
            try
            {
                if (attachmentsPath != null && attachmentsPath.Count > 0)
                {
                    Attachment attachFile = null;
                    foreach (var path in attachmentsPath)
                    {
                        attachFile = new Attachment(path);
                        myMail.Attachments.Add(attachFile);
                    }
                }
            }
            catch (Exception err)
            {
                throw new Exception("在添加附件时有错误:" + err);
            }
            SmtpClient smtp = new SmtpClient(host, 465);
            //指定发件人的邮件地址和密码以验证发件人身份

            smtp.EnableSsl = true;
            smtp.UseDefaultCredentials = false;
            smtp.Credentials = new System.Net.NetworkCredential(mailFrom, mailPwd);

            try
            {
                //将邮件发送到SMTP邮件服务器
                smtp.Send(myMail);
                return true;
            }
            catch (System.Net.Mail.SmtpException ex)
            {
                throw new System.Net.Mail.SmtpException("发送邮件时报错:" + ex);
            }
            finally
            {
                smtp.Dispose();
            }
        }




        /// <summary>
        /// 
        /// </summary>
        /// <param name="stream"></param>
        /// <returns></returns>
        public static byte[] StreamToByte(Stream stream)
        {
            byte[] buffer = new byte[stream.Length];
            stream.Read(buffer, 0, buffer.Length);
            return buffer;
        }


        #endregion
    }
}
