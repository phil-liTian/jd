using Mc.MPUserIdentity.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Security;

namespace Mc.MPUserIdentity.PMSN.SysConsole.OwnerClass
{
    /// <summary>
    /// 重置用户账号
    /// </summary>
    public class ResetUserPwd
    {
        #region 仓储
        /// <summary>
        /// 用户
        /// </summary>
        private MPUserRepo mpuserRep
        {
            get { return RepositoryContainer.Resolve<MPUserRepo>(); }
        }

        /// <summary>
        /// 用户登录Token
        /// </summary>
        private AuthTokenRepo tokenRep
        {
            get { return RepositoryContainer.Resolve<AuthTokenRepo>(); }
        }

        #endregion  

        #region GetInstance
        private static readonly Lazy<ResetUserPwd> _lazy = new Lazy<ResetUserPwd>(() => { return new ResetUserPwd(); });
        public static ResetUserPwd GetInstance
        {
            get
            {
                return _lazy.Value;
            }
        }
        private ResetUserPwd() { }
        #endregion

        /// <summary>
        /// 重置运营与内部账号密码 admin除外
        /// </summary>
        public void ResetUser_Pwd()
        {
            Console.WriteLine("开始查询需要更改的记录数量");
            #region 查询所有有效的内部账号与运营账号
            var findOne = mpuserRep.Get_OpXyc();
            if (findOne == null)
            {
                Console.WriteLine("已执行过；不需要再次执行");
                return;
            }

            if (findOne.IsActivation == 1)
            {
                Console.WriteLine("已执行过；不需要再次执行");
                return;
            }
            var list = mpuserRep.Get_ResetUserPwd();
            if(list!=null && list.Count > 0)
            {
                Console.WriteLine("需要处理的用户数量为:"+list.Count);
                //生成随机数
                Random rad = new Random();
                foreach (var item in list)
                {
                    var pwd = GetPassPort(rad);
                    var update_True = mpuserRep.Modify_ResetPwd(id: item.ID, pwd: StrToMd5(pwd));
                    if (update_True)
                    {
                        if (!string.IsNullOrEmpty(item.Email))
                        {
                            #region 发邮件
                            var mailList = new List<string>();
                            mailList.Add(item.Email);
                            string mailBody = string.Format("<p>{0},您好！</p> &ensp;&ensp;&ensp;&ensp;您账号为：{1}，新密码：{2}，密码请尽快修改，谢谢！<br/><br/>如账号存在问题请及时与王晓佳联系",
                                string.IsNullOrEmpty(item.NickName) ? item.Name : item.NickName, item.Name, pwd);
                            Mc.Util.EmailHelper.SendEmail(mailFrom: "xiongyongchen@mallcoo.cn", mailToArray: mailList.ToArray(),
                                mailCcArray: null, mailSubject: "重置密码", mailBody: mailBody, mailPwd: "Xyc123456", host: "smtp.exmail.qq.com", isbodyHtml: true, attachmentsPath: null);
                            #endregion
                        }
                    }
                }
                Console.WriteLine("重置密码处理完成");
                //删除登录用户Token
                var userIdList = list.Select(o => o.ID).ToList();
                tokenRep.ClearAuthToken_ResetPwd(userIdList: userIdList);
                Console.WriteLine("删除登录信息完成");
            }
            Console.WriteLine("所有处理完成");
            #endregion
        }

        private string GetPassPort(Random rad)
        {
            string upperStr = "A,B,C,D,E,F,G,H,I,J,K,L,M,N,O,P,Q,R,S,T,U,V,W,X,Y,Z";
            string lowerStr = upperStr.ToLower();
            var upperArr = upperStr.Split(',');
            var lowerArr = lowerStr.Split(',');
            var str = rad.Next(100000, 999999) + "";
            if (rad.Next(0, 2) == 1)
            {
                //先小写  随机插入到
                str = str.Insert(rad.Next(0, 5), lowerArr[rad.Next(0, 25)]);
                str = str.Insert(rad.Next(0, 6), upperArr[rad.Next(0, 25)]);
            }
            else
            {
                str = str.Insert(rad.Next(0, 5), upperArr[rad.Next(0, 25)]);
                str = str.Insert(rad.Next(0, 6), lowerArr[rad.Next(0, 25)]);
            }
            return str;
        }

        #region MD5加密
        private string StrToMd5(string s)
        {
            string tt = FormsAuthentication.HashPasswordForStoringInConfigFile(s, "MD5");
            if (tt == "" || tt.Length < 30)
            {
                return string.Empty;
            }
            else
            {
                return tt.Substring(8, 16);
            }
        }
        #endregion

    }
}

