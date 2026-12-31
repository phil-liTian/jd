using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

#if MBusiness
namespace Mc.ClientUser.Business
#else
namespace Mc.ClientUser.ThirdPartAgent
#endif
{
    public class CRM3MapperBusiness
    {
        #region CRM3 2 MP
        public static Mc.Mall.Enum.Status CRM3Status2MpMap(int crm3status)
        {
            Mc.Mall.Enum.Status status = Mall.Enum.Status.Normal;
            switch (crm3status)
            {
                case 1:
                    status = Mall.Enum.Status.Normal;
                    break;
                case 2:
                    status = Mall.Enum.Status.Freezed;
                    break;
                case 3:
                    status = Mall.Enum.Status.Deleted;
                    break;
                default:
                    status = Mall.Enum.Status.Normal;
                    break;
            }
            return status;
        }
        public static CRM.Enum.Status CRM3Status2CRM2Map(int crm3status)
        {
            CRM.Enum.Status status = CRM.Enum.Status.Normal;
            switch (crm3status)
            {
                case 1:
                    status = CRM.Enum.Status.Normal;
                    break;
                case 2:
                    status = CRM.Enum.Status.Freezed;
                    break;
                case 3:
                    status = CRM.Enum.Status.Deleted;
                    break;
                default:
                    status = CRM.Enum.Status.Normal;
                    break;
            }
            return status;
        }
        public static T CRM3Enum2MpMap<T>(int crm3enum)
        {
            object o = (object)(crm3enum - 1);
            return (T)o;
        }

        public static List<T> CRM3Enum2MpMap<T>(List<int> crm3enum)
        {
            List<T> list = new List<T>();
            if (crm3enum != null)
            {
                crm3enum.ForEach(t => { object o = (object)(t - 1); list.Add((T)o); });
            }

            return list;
        }

        public static Mc.ClientUser.Enum.GradeType CRM3GradeType2MpMap(int source)
        {
            int gct = 0;
            switch (source)
            {
                case 0:
                    gct = -1;
                    break;
                case 1:
                    gct = 0;
                    break;

                case 2:
                    gct = 1;
                    break;

                case 3:
                    gct = 2;
                    break;
                default:
                    gct = -1;
                    break;
            }
            return (Mc.ClientUser.Enum.GradeType)gct;
        }

        #endregion

        #region MP 2 CRM3
        public static int MpStatus2CRM3Map(Mall.Enum.Status status)
        {
            int crm3status = 1;
            switch (status)
            {
                case Mall.Enum.Status.Normal:
                    crm3status = 1;
                    break;
                case Mall.Enum.Status.Freezed:
                    crm3status = 2;
                    break;
                case Mall.Enum.Status.Deleted:
                    crm3status = 3;
                    break;
                default:
                    crm3status = 1;
                    break;
            }
            return crm3status;
        }

        public static int MpEnum2CRM3Map<T>(T mpenum)
        {
            int crmenum = 0;
            if (mpenum != null)
            {
                crmenum = Convert.ToInt32(mpenum) + 1;
            }
            return crmenum;
        }

        public static List<int> MpEnum2CRM3Map<T>(List<T> mpenum)
        {
            List<int> list = new List<int>();
            if (mpenum != null)
            {
                mpenum.ForEach(t => { int o = MpEnum2CRM3Map<T>(t); list.Add(o); });
            }
            return list;
        }

        public static int MpGradeType2CRM3Map(Mc.ClientUser.Enum.GradeType source)
        {
            int gct = 0;
            switch (source)
            {
                case Mc.ClientUser.Enum.GradeType.Upgrade:
                    gct = 1;
                    break;
                case Mc.ClientUser.Enum.GradeType.Degrade:
                    gct = 2;
                    break;

                case Mc.ClientUser.Enum.GradeType.Grading:
                    gct = 3;
                    break;
                default:
                    gct = 0;
                    break;
            }
            return gct;
        }

        #endregion
    }
}
