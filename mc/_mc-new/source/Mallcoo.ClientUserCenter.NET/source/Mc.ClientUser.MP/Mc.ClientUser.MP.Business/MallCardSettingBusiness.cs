
using Mc.ClientUser.Entity;
using Mc.ClientUser.Enum;
using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.MP.Business
{
    public class MallCardSettingBusiness
    {
        /// <summary>
        /// 判断是否可以访问
        /// </summary>
        /// <param name="IsSuperAdmin"></param>
        /// <param name="mallID"></param>
        /// <param name="mallIDList"></param>
        /// <returns></returns>
        public static bool IsAccessible(bool IsSuperAdmin, long mallID, List<long> mallIDList)
        {
            if (!IsSuperAdmin)
                return mallIDList.Contains(mallID);
            return true;
        }

        //public static List<MallCardFieldsSetting> InitMallCardFieldsSetting()
        //{
        //    List<MallCardFieldsSetting> mallCardFieldsSettingList = new List<MallCardFieldsSetting>();
        //    MallCardFieldsSetting mallCardFieldsSetting1 = new MallCardFieldsSetting();
        //    mallCardFieldsSetting1.Field = new MallCardFields(OpenMallCardField.UserName.ToString(), DataDict.DataDict.MallCardFieldDict[OpenMallCardField.UserName], 1);
        //    mallCardFieldsSetting1.Type = MallCardFieldsType.Text;
        //    mallCardFieldsSetting1.PlaceHolder = "请输入姓名";
        //    mallCardFieldsSetting1.MinLength = 2;
        //    mallCardFieldsSetting1.MaxLength = 20;
        //    mallCardFieldsSetting1.IsMust = false;
        //    mallCardFieldsSettingList.Add(mallCardFieldsSetting1);

        //    MallCardFieldsSetting mallCardFieldsSetting2 = new MallCardFieldsSetting();
        //    mallCardFieldsSetting2.Field = new MallCardFields(OpenMallCardField.Gender.ToString(), DataDict.DataDict.MallCardFieldDict[OpenMallCardField.Gender], 2);
        //    mallCardFieldsSetting2.Type = MallCardFieldsType.Radiobutton;
        //    mallCardFieldsSetting2.IsMust = false;
        //    mallCardFieldsSettingList.Add(mallCardFieldsSetting2);

        //    MallCardFieldsSetting mallCardFieldsSetting3 = new MallCardFieldsSetting();
        //    mallCardFieldsSetting3.Field = new MallCardFields(OpenMallCardField.IDNum.ToString(), DataDict.DataDict.MallCardFieldDict[OpenMallCardField.IDNum], 3);
        //    mallCardFieldsSetting3.Type = MallCardFieldsType.Text;
        //    mallCardFieldsSetting3.PlaceHolder = "请输入身份证";
        //    mallCardFieldsSetting3.MinLength = 18;
        //    mallCardFieldsSetting3.MaxLength = 18;
        //    mallCardFieldsSetting3.IsMust = false;
        //    mallCardFieldsSettingList.Add(mallCardFieldsSetting3);

        //    MallCardFieldsSetting mallCardFieldsSetting4 = new MallCardFieldsSetting();
        //    mallCardFieldsSetting4.Field = new MallCardFields(OpenMallCardField.Birthday.ToString(), DataDict.DataDict.MallCardFieldDict[OpenMallCardField.Birthday], 4);
        //    mallCardFieldsSetting4.Type = MallCardFieldsType.Datepicker;
        //    mallCardFieldsSetting4.PlaceHolder = "请选择生日";
        //    mallCardFieldsSetting4.IsMust = false;
        //    mallCardFieldsSettingList.Add(mallCardFieldsSetting4);

        //    MallCardFieldsSetting mallCardFieldsSetting5 = new MallCardFieldsSetting();
        //    mallCardFieldsSetting5.Field = new MallCardFields(OpenMallCardField.Address.ToString(), DataDict.DataDict.MallCardFieldDict[OpenMallCardField.Address], 5);
        //    mallCardFieldsSetting5.Type = MallCardFieldsType.Text;
        //    mallCardFieldsSetting5.PlaceHolder = "请输入地址";
        //    mallCardFieldsSetting5.MinLength = 2;
        //    mallCardFieldsSetting5.MaxLength = 50;
        //    mallCardFieldsSetting5.IsMust = false;
        //    mallCardFieldsSettingList.Add(mallCardFieldsSetting5);

        //    MallCardFieldsSetting mallCardFieldsSetting6 = new MallCardFieldsSetting();
        //    mallCardFieldsSetting6.Field = new MallCardFields(OpenMallCardField.Business.ToString(), DataDict.DataDict.MallCardFieldDict[OpenMallCardField.Business], 6);
        //    mallCardFieldsSetting6.Type = MallCardFieldsType.Text;
        //    mallCardFieldsSetting6.PlaceHolder = "请输入职业";
        //    mallCardFieldsSetting6.MinLength = 2;
        //    mallCardFieldsSetting6.MaxLength = 50;
        //    mallCardFieldsSetting6.IsMust = false;
        //    mallCardFieldsSettingList.Add(mallCardFieldsSetting6);

        //    MallCardFieldsSetting mallCardFieldsSetting7 = new MallCardFieldsSetting();
        //    mallCardFieldsSetting7.Field = new MallCardFields(OpenMallCardField.XingYUNCardNO.ToString(), DataDict.DataDict.MallCardFieldDict[OpenMallCardField.XingYUNCardNO], 7);
        //    mallCardFieldsSetting7.Type = MallCardFieldsType.Text;
        //    mallCardFieldsSetting7.PlaceHolder = "请输入星云卡号";
        //    mallCardFieldsSetting7.MinLength = 2;
        //    mallCardFieldsSetting7.MaxLength = 50;
        //    mallCardFieldsSetting7.IsMust = false;
        //    mallCardFieldsSettingList.Add(mallCardFieldsSetting7);

        //    return mallCardFieldsSettingList;
        //}
    }
}
