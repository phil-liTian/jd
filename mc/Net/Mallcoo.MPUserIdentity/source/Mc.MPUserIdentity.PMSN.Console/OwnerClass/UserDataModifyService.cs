using Mc.MPUserIdentity.Entity;
using Mc.MPUserIdentity.Repository;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Security;

namespace Mc.MPUserIdentity.PMSN.SysConsole.OwnerClass
{
    /// <summary>
    /// 第二次清理数据
    /// </summary>
    public class UserDataModifyService
    {
        #region 仓储
        private MPUserRepo mpuserRep
        {
            get { return RepositoryContainer.Resolve<MPUserRepo>(); }
        }
        private CmsUserTemporaryRepo tempRep
        {
            get { return RepositoryContainer.Resolve<CmsUserTemporaryRepo>(); }
        }
        #endregion

        #region GetInstance
        private static readonly Lazy<UserDataModifyService> _lazy = new Lazy<UserDataModifyService>(() => { return new UserDataModifyService(); });
        public static UserDataModifyService GetInstance
        {
            get
            {
                return _lazy.Value;
            }
        }
        private UserDataModifyService() { }
        #endregion

        #region 清理除admin之外的所有内部账号与运营账号

        public void ClearUser()
        {
            Console.WriteLine("开始清理除admin之外的所有内部类型与运营类型的账号");
            //mpuserRep.ClearUser();
            Console.WriteLine("清理完成");

        }

        #endregion

        #region 读取Excel数据
        /// <summary>
        /// 
        /// </summary>
        /// <param name="technologyRoleIDList">技术部</param>
        /// <param name="dataRoleIDList">数据部</param>
        /// <param name="regionRoleIDList">区域</param>
        /// <param name="projectRoleIDList">项目部</param>
        /// <param name="personnelRoleIDList">人事部</param>
        /// <param name="otherRoleIDList">其他</param>
        public void GetExcelData(int isUse, List<long> technologyRoleIDList, List<long> dataRoleIDList, List<long> regionRoleIDList, List<long> projectRoleIDList, List<long> personnelRoleIDList, List<long> otherRoleIDList)
        {

            //判断数据是否已经新建
            if (isUse != 1)
            {
                Console.WriteLine(string.Format("未启用，请先在配置文件里面启用数据{0}",isUse));
                return;
            }
            var tempCount = tempRep.GetListCount();
            if(tempCount>0)
            {
                Console.WriteLine("数据已经清理新增不能再次清理");
                return;
            }
            Console.WriteLine("读取Excel数据");
            //获取Excel位置并读取数据
            var path = AppDomain.CurrentDomain.BaseDirectory;
            if (!path.EndsWith("\\"))
            {
                path = path + "\\";
            }
            Console.WriteLine(string.Format("Excel位置:{0}", path));
            Console.WriteLine("Excel数据读取中......");
            DataTable table = LoadExcelToDataTable(path + "userexcel.", "");
            Console.WriteLine(string.Format("Excel共有{0}条数据", table.Rows.Count));
            var list = ModelConvertHelper<ExportUserData>.ConvertToModel(table);
            if (list != null && list.Count > 0)
            {
                Console.WriteLine(string.Format("转换后共有{0}条数据", list.Count));

                //var clearCount = mpuserRep.GetClearUser();
                Console.WriteLine(string.Format("需要清理的数据共{0}条", 0));

                ClearUser();
                
                //生成随机数
                Random rad = new Random();

                #region 获取数据
                List<CmsUserTemporary> temporaryList = new List<CmsUserTemporary>();
                CmsUserTemporary cmsUserTemp;
                List<CMSUser> cmsUsrList = new List<CMSUser>();
                CMSUser cmsuse;
                foreach (var item in list)
                {
                    #region 循环取数据
                    if (string.IsNullOrEmpty(item.UserName))
                    {
                        continue;
                    }
                    var tupleItem = GetRoleIDList(idepartmentType: item.IdentityType, technologyRoleIDList: technologyRoleIDList, dataRoleIDList: dataRoleIDList,
                                                    regionRoleIDList: regionRoleIDList, projectRoleIDList: projectRoleIDList,
                                                    personnelRoleIDList: personnelRoleIDList, otherRoleIDList: otherRoleIDList);
                    var _passPort = GetPassPort(rad);
                    cmsUserTemp = new CmsUserTemporary();
                    cmsuse = new CMSUser();
                    cmsuse.Name = item.UserName.Replace(" ","");
                    cmsuse.Company = item.Company;
                    cmsuse.Createtime = DateTime.Now;
                    cmsuse.Creator = "批量创建";
                    cmsuse.CreatorID = 1;
                    cmsuse.Email = item.Email;
                    cmsuse.RoleIDList = tupleItem.Item1;
                    cmsuse.IdentityType = tupleItem.Item2;
                    cmsuse.IsActivation = 1;
                    var _mallIdList = GetMallIDList(item.MallIDList);
                    cmsuse.MallIDList = _mallIdList;
                    cmsuse.Mobile = item.Mobile;
                    cmsuse.NickName = item.NickName;
                    cmsuse.Password=StrToMd5(_passPort);
                    cmsuse.PayType = Enum.CMSUserPayType.UnPay;
                    cmsuse.RealName = item.NickName;                    
                    cmsuse.SiteType = 1;
                    cmsuse.Status = 1;
                    cmsUsrList.Add(cmsuse);
                   
                    cmsUserTemp.Company = item.Company;
                    cmsUserTemp.NickName = item.NickName;
                    cmsUserTemp.Email = item.Email;
                    cmsUserTemp.MallIDList = _mallIdList;
                    cmsUserTemp.UserName = item.UserName.Replace(" ", "");
                    cmsUserTemp.UserPwd = _passPort;
                    temporaryList.Add(cmsUserTemp);
                    #endregion
                }
                #endregion

                //mpuserRep.Inser_Batch(list: cmsUsrList);
                Console.WriteLine("用户数据插入完成");

                //tempRep.Inser_Batch(list: temporaryList);
                Console.WriteLine("临时用户数据插入完成");

                #region 发送邮件
                //try
                //{
                //    foreach (var item in temporaryList)
                //    {
                //        var mailList = new List<string>();
                //        mailList.Add(item.Email);
                //        string mailBody = string.Format("<p>{0},您好！</p> &ensp;&ensp;&ensp;&ensp;您新建账号为：{1}，初始密码：{2}，密码请尽快修改，谢谢！<br/><br/>如账号存在问题请及时与王晓佳联系", item.NickName, item.UserName, item.UserPwd);
                //        Mc.Util.EmailHelper.SendEmail(mailFrom: "xiongyongchen@mallcoo.cn", mailToArray: mailList.ToArray(),
                //            mailCcArray: null, mailSubject: "新建账号", mailBody: mailBody, mailPwd: "Xyc123456", host: "smtp.exmail.qq.com", isbodyHtml: true, attachmentsPath: null);

                //        Console.WriteLine(string.Format("{0}邮件发送成功", item.NickName));
                //    }
                //}
                //catch
                //{

                //    Console.WriteLine("邮件发送失败......");
                //}
                Console.WriteLine("邮件发送完成......");

                #endregion

            }

        }
        #endregion

        #region 获取商场IDList
        /// <summary>
        /// 获取商场
        /// </summary>
        /// <param name="strMallIDList"></param>
        /// <returns></returns>
        private List<long> GetMallIDList(string strMallIDList)
        {
            List<long> mallIDList = new List<long>();
            if (string.IsNullOrEmpty(strMallIDList))
            {
                return mallIDList;
            }
            strMallIDList = strMallIDList.ToLower().Replace('，', ',').Replace("\r","").Replace("\n", ""); 
            var mallIdArr = strMallIDList.Split(',');
            for(int i=0;i< mallIdArr.Length; i++)
            {
                if (!string.IsNullOrEmpty(mallIdArr[i]))
                {
                    var isIntValue = IsInt(mallIdArr[i]);
                    if (isIntValue)
                    {
                        mallIDList.Add(Convert.ToInt64(mallIdArr[i]));
                    }
                }
            }
            return mallIDList;
        }

        private bool IsInt(string value)
        {
            return System.Text.RegularExpressions.Regex.IsMatch(value, @"^[+-]?\d*$");
        }

        #endregion

        #region 获取角色
        /// <summary>
        /// 获取角色(1:技术部;2:数据部;3:区域;4:项目部;5:人事;6:其他;)
        /// </summary>
        /// <param name="departmentType">部门</param>
        /// <param name="technologyRoleIDList">技术部角色</param>
        /// <param name="dataRoleIDList">数据部角色</param>
        /// <param name="regionRoleIDList">区域角色</param>
        /// <param name="projectRoleIDList">项目部</param>
        /// <param name="personnelRoleIDList">人事部</param>
        /// <param name="otherRoleIDList">其他</param>
        /// <returns></returns>
        public Tuple<List<long>, Enum.CMSUserType> GetRoleIDList(int idepartmentType, List<long> technologyRoleIDList, List<long> dataRoleIDList, List<long> regionRoleIDList, List<long> projectRoleIDList, List<long> personnelRoleIDList, List<long> otherRoleIDList)
        {
            var roleIdList = new List<long>();
            Enum.CMSUserType identityType = Enum.CMSUserType.InnerUser;

            switch (idepartmentType)
            {
                case 1:
                    roleIdList = technologyRoleIDList;
                    identityType = Enum.CMSUserType.InnerUser;
                    break;
                case 2:
                    roleIdList = dataRoleIDList;
                    identityType = Enum.CMSUserType.InnerUser;
                    break;
                case 3:
                    roleIdList = regionRoleIDList;
                    identityType = Enum.CMSUserType.OperatingUser;
                    break;
                case 4:
                    roleIdList = projectRoleIDList;
                    identityType = Enum.CMSUserType.OperatingUser;
                    break;
                case 5:
                    roleIdList = personnelRoleIDList;
                    identityType = Enum.CMSUserType.OperatingUser;
                    break;
                case 6:
                    roleIdList = otherRoleIDList;
                    identityType = Enum.CMSUserType.InnerUser;
                    break;
                default:
                    break;
            }

            return new Tuple<List<long>, Enum.CMSUserType>(roleIdList, identityType);
        }

        #endregion 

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

        #region 随机生成密码
        /// <summary>
        /// 随机密码
        /// </summary>
        /// <param name="rad">随机</param>
        /// <returns></returns>
        public string GetPassPort(Random rad)
        {
            string upperStr = "A,B,C,D,E,F,G,H,I,J,K,L,M,N,O,P,Q,R,S,T,U,V,W,X,Y,Z";
            string lowerStr = upperStr.ToLower();
            var upperArr = upperStr.Split(',');
            var lowerArr = lowerStr.Split(',');
            var str = rad.Next(100000, 999999)+"";

            if (rad.Next(0, 2)==1)
            {
                str = str.Insert(rad.Next(0, 2), lowerArr[rad.Next(0, 25)]);
                str = str.Insert(rad.Next(4, 6), upperArr[rad.Next(0, 25)]);
            }
            else
            {
                str = str.Insert(rad.Next(0, 2), upperArr[rad.Next(0, 25)]);
                str = str.Insert(rad.Next(4, 6), lowerArr[rad.Next(0, 25)]);
            }
            return str;
        }

        #region 重复了
        private char[] constant ={'0','1','2','3','4','5','6','7','8','9','a','b','c','d','e','f','g','h','i','j','k','l','m','n','o','p','q','r','s','t','u','v','w','x','y','z',
                                  'A','B','C','D','E','F','G','H','I','J','K','L','M','N','O','P','Q','R','S','T','U','V','W','X','Y','Z'};
        public string GenerateRandom(int Length)
        {
            System.Text.StringBuilder newRandom = new System.Text.StringBuilder(62);
            Random rd = new Random();
            for (int i = 0; i < Length; i++)
            {
                newRandom.Append(constant[rd.Next(62)]);
            }
            return newRandom.ToString();
        }
        #endregion

        #endregion

        #region 从Excel读取数据

        /// <summary>  
        /// 加载Excel表到DataTable，跟原始Excel表形式一样，需要筛选自己有用的数据  
        /// </summary>  
        /// <param name="filename">需要读取的Excel文件路径</param>  
        /// <param name="sheetname">工作表名称</param>  
        /// <returns>DataTable</returns>  
        public static DataTable LoadExcelToDataTable(string filename, string worksheetname)
        {
            if (string.IsNullOrEmpty(worksheetname))
            {
                worksheetname = "Sheet1";
            }
            DataTable table;
            //连接字符串  
            String sConnectionString = "Provider=Microsoft.Jet.OLEDB.4.0;" + "Data Source=" + filename + ";" + "Extended Properties=\"Excel 8.0;HDR=Yes;IMEX=1\"";
            OleDbConnection myConn = new OleDbConnection(sConnectionString);
            string strCom = " SELECT * FROM [" + worksheetname + "$]";
            myConn.Open();
            OleDbDataAdapter myCommand = new OleDbDataAdapter(strCom, myConn);
            table = new DataTable();
            myCommand.Fill(table);
            myConn.Close();
            return table;
        }
        #endregion


        #region 修改用户管理的商场

        public void ModifyUserMallIDList()
        {
            Console.WriteLine("读取Excel数据");
            //获取Excel位置并读取数据
            var path = AppDomain.CurrentDomain.BaseDirectory;
            if (!path.EndsWith("\\"))
            {
                path = path + "\\";
            }
            Console.WriteLine(string.Format("Excel位置:{0}", path));
            Console.WriteLine("Excel数据读取中......");
            DataTable table = LoadExcelToDataTable(path + "modifyuser.xls", "");
            Console.WriteLine(string.Format("Excel共有{0}条数据", table.Rows.Count));
            var list = ModelConvertHelper<ModifyUserData>.ConvertToModel(table);
            if(list!=null && list.Count > 0)
            {
                Console.WriteLine(string.Format("转换后共有{0}条数据", list.Count));
                foreach (var item in list)
                {
                    var mallIDList = GetMallIDList(item.MallIDList);
                    Console.WriteLine(string.Format("用户：{0},商场长度:{1}",item.ID, mallIDList.Count));
                    mpuserRep.ModifyMallIDListByUserID(userId: item.ID, mallIdList: mallIDList);
                    Console.WriteLine(string.Format("用户：{0}商场修改完成", item.ID));
                }

            }

        }

        private List<ModifyUserData> GetUserMallIDList()
        {
            var list = new List<ModifyUserData>();

            ModifyUserData modifyUserData = new ModifyUserData(); ;
            modifyUserData.ID = 54405;


            return list;
        }



        #endregion
    }
}
