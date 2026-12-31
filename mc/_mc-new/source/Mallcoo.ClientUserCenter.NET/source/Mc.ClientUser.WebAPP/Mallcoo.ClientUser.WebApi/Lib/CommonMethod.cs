using System.Text;
using Mc.ClientUser.API.ContractModel;

namespace Mc.ClientUser.API.HostCore.Lib
{
    public static class Process2
    {
        public static string FieldProcess(List<MallCardFieldsSettingCModel> list, MallCardSettingCModel setting, StringBuilder mutipleSelect, StringBuilder singleSelect, IList<ReturnFieldCModel> fieldList, List<MallCardValuesCModel> values)
        {
            StringBuilder sb = new StringBuilder();

            foreach (var field in list)
            {
                AddField(fieldList, field);
                var defaultValue = values.First(m => m.Name == field.Field.Name);
                string value = string.Empty;
                if (defaultValue != null && !string.IsNullOrWhiteSpace(defaultValue.Value))
                {
                    value = defaultValue.Value;
                    if (field.Type == 6 && !string.IsNullOrWhiteSpace(value))
                    {
                        value = DateTime.Parse(value).ToString("yyyy-MM-dd");
                    }

                    //if (field.Type == 8)
                    //{
                    //    linked = value;
                    //}
                }

                sb.Append("<div class=\"enterbar\"><span class=\"type\"><i class=\"slicon-" + field.Field.Name + "\"></i></span>");
                string returnValue;
                switch (field.Type)
                {
                    case 1:
                        sb.Append(string.Format("<input type='text' class='sm-input font16' id='{0}' value='{1}' placeholder='{2}'/>", field.Field.Name, string.IsNullOrWhiteSpace(value) ? string.Empty : value, field.PlaceHolder));
                        break;
                    case 2: sb.Append(string.Format("<div class='section-l clearfixed'><label>{0}</label><textarea id='{1}' placeholder='{2}'>{3}</textarea></div>", field.Field.Desc, field.Field.Name, field.PlaceHolder, string.IsNullOrWhiteSpace(value) ? string.Empty : value)); break;
                    case 3: sb.Append(string.Format("<div class='section'><label>{0}</label><input type='text' class='gm-born' id='{1}' value='{2}' placeholder='{3}/></div>", field.Field.Name, field.PlaceHolder, string.IsNullOrWhiteSpace(value) ? string.Empty : value, field.PlaceHolder)); break;
                    case 4:
                        sb.Append(string.Format("<div class='seleinput' id='{0}'>", field.Field.Name));
                        sb.Append(ProcessType4(setting, field.Field.Name, value));
                        sb.Append("</div>");

                        //sb.Append(string.Format("<div class='section'><label>{1}</label><div class='sradiobox' id='{0}'>", field.Field.Name, field.Field.Desc));
                        //sb.Append(ProcessType4(setting, field.Field.Name, value));
                        //sb.Append("</div></div>");
                        break;
                    case 5:
                        mutipleSelect.Append(ProcessType57(setting, field, 5, value, out returnValue));
                        sb.Append(string.Format("<div class='section sechecked clearfixed'><label>{2}</label><div class='selectbox selebox' id='{0}' data-placeholder='{3}'><div class='itemrobust'>{1}</div></div></div>", field.Field.Name, string.IsNullOrWhiteSpace(returnValue) ? field.PlaceHolder : returnValue, field.Field.Desc, field.PlaceHolder));
                        break;
                    //case 6: sb.Append(string.Format("<input type='text' class='sm-input font16 calendar_N' id='{1}' placeholder='{2}' value='{3}'/>", field.Field.Desc, field.Field.Name, field.PlaceHolder, string.IsNullOrWhiteSpace(value) ? "1985-01-01" : value)); break;
                    case 6: sb.Append(string.Format("<input type='text' id='{0}' placeholder='{1}' class='sm-input font16 calendar_N' value='{2}'>", field.Field.Name, field.PlaceHolder, string.IsNullOrWhiteSpace(value) ? "" : value)); break;
                    case 7:
                        singleSelect.Append(ProcessType57(setting, field, 7, value, out returnValue));
                        sb.Append(string.Format("<div class='section'><label>{2}</label><div class='selectbox selebox' id='{0}' data-placeholder='{3}'><div class='itemrobust'>{1}</div></div></div>", field.Field.Name, string.IsNullOrWhiteSpace(returnValue) ? field.PlaceHolder : returnValue, field.Field.Desc, field.PlaceHolder));
                        break;
                    case 8:
                        sb.Append(string.Format("<div class='section' id='{1}'><label>{0}</label><div class='pca-plugin fr' style='text-align:right; width:60%'><select id='cmbProvince'></select><select id='cmbCity'></select><select id='cmbArea'></select></div></div>", field.Field.Desc, field.Field.Name)); break;
                    case 9: sb.Append(string.Format("<div class='section'><label>{0}</label><input type='number' class='gm-born' id='{1}' value='{2}' placeholder='{3}'/></div>", field.Field.Desc, field.Field.Name, string.IsNullOrWhiteSpace(value) ? string.Empty : value, field.PlaceHolder)); break;
                }
                sb.Append("</div>");
            }
            return sb.ToString();
        }

        private static void AddField(IList<ReturnFieldCModel> list, MallCardFieldsSettingCModel field)
        {
            list.Add(new ReturnFieldCModel { FieldName = field.Field.Name, FieldType = field.Type });
        }

        private static string ProcessType4(MallCardSettingCModel setting, string name, string value)
        {
            StringBuilder sb = new StringBuilder();
            var val = setting.MallCardOptionsList.FirstOrDefault(m => m.Name == name);

            if (val != null)
            {
                var list = val.OptionsRelations;
                sb.Append("<select data-value='1'>");
                foreach (var d in list)
                {
                    sb.Append(string.Format("<option data-value='{0}' {1}>{2}</option>", d.Key, d.Key == value ? "selected" : "", d.Value));
                }
                sb.Append("</select>");
            }
            return sb.ToString();


            //StringBuilder sb = new StringBuilder();
            ////var val = setting.MallCardOptionsList.First(m => m.Name == name);

            ////if (val != null)
            ////{
            ////    var list = val.ApiMallCardOptionList;
            ////    for (int i = 0; i < list.Count; i++)
            ////    {
            ////        if (value == list[i].ID)
            ////        {
            ////            sb.Append(string.Format("<span data-value='{0}' class='checked'><i class='icon-sinradio'></i>{1}</span>", list[i].ID, list[i].Name));
            ////        }
            ////        else
            ////        {
            ////            sb.Append(string.Format("<span data-value='{0}'><i class='icon-sinradio'></i>{1}</span>", list[i].ID, list[i].Name));
            ////        }
            ////    }
            ////}

            ////return sb.ToString();
            //return null;
        }

        private static string ProcessType57(MallCardSettingCModel setting, MallCardFieldsSettingCModel field, int type, string value, out string returnValue)
        {
            StringBuilder sb = new StringBuilder();
            var t = "";
            if (type == 5)
            {
                t = "multiple";
                sb.Append(string.Format("<div class='selectpop' style='display:none' id='{1}_pop'><div class='tit'>" +
    "<h3>{0}</h3><span class='close' id='popclose'>确认</span></div><div id='{1}_scroll' class='scroll mulradiobox' data-type='{2}'><ul class='hbylist'>", field.PlaceHolder, field.Field.Name, t));
            }
            if (type == 7)
            {
                t = "single";
                sb.Append(string.Format("<div class='selectpop' style='display:none' id='{1}_pop'><div class='tit'>" +
    "<h3>{0}</h3><span class='close' id='popclose'>确认</span></div><div id='{1}_scroll' class='scroll' data-type='{2}'><ul class='hbylist'>", field.PlaceHolder, field.Field.Name, t));
            }


            //var val = setting.MallCardOptionsList.FirstOrDefault(m => m.Name == field.Field.Name);

            returnValue = string.Empty;
            //if (val != null)
            //{
            //    var list = val.ApiMallCardOptionList;
            //    StringBuilder selectValue = new StringBuilder();

            //    //多选
            //    if (type == 5)
            //    {
            //        var values = value.Split('|');
            //        for (int i = 0; i < list.Count; i++)
            //        {
            //            //选中的
            //            if (values.Contains(list[i].ID))
            //            {
            //                sb.Append(string.Format("<li data-value='{0}' data-id='{2}' class='cur'>{1}<i class='icon-sinradio'></i></li>", list[i].ID, list[i].Name, field.Field.Name));
            //                selectValue.Append(list[i].Name);
            //                selectValue.Append(",");
            //            }
            //            else
            //            {
            //                sb.Append(string.Format("<li data-value='{0}' data-id='{2}'>{1}<i class='icon-sinradio'></i></li>", list[i].ID, list[i].Name, field.Field.Name));
            //            }
            //        }
            //        returnValue = selectValue.ToString();
            //        if (returnValue.LastIndexOf(",") > 0)
            //        {
            //            returnValue = returnValue.Substring(0, returnValue.LastIndexOf(","));
            //        }
            //    }
            //    //单选
            //    if (type == 7)
            //    {
            //        for (int i = 0; i < list.Count; i++)
            //        {
            //            //选中的
            //            if (list[i].ID == value)
            //            {
            //                sb.Append(string.Format("<li data-value='{0}' data-id='{2}' class='cur'>{1}<i class='icon-sinradio'></i></li>", list[i].ID, list[i].Name, field.Field.Name));
            //                selectValue.Append(list[i].Name);
            //            }
            //            else
            //            {
            //                sb.Append(string.Format("<li data-value='{0}' data-id='{2}'>{1}<i class='icon-sinradio'></i></li>", list[i].ID, list[i].Name, field.Field.Name));
            //            }
            //        }
            //        returnValue = selectValue.ToString();
            //    }
            //}
            //sb.Append("</ul></div></div></div>");

            return sb.ToString();
        }
    }

    public static class Process1
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="list"></param>
        /// <param name="setting"></param>
        /// <param name="mutipleSelect">多选</param>
        /// <param name="singleSelect">单选</param>
        /// <param name="fieldList">字段列表</param>
        /// <param name="type">1：必填；2：选填</param>
        /// <returns></returns>
        public static string FieldProcess(List<MallCardFieldsSettingCModel> list, MallCardSettingCModel setting, StringBuilder mutipleSelect, StringBuilder singleSelect, IList<ReturnFieldCModel> fieldList, int type = 1)
        {
            StringBuilder sb = new StringBuilder();
            if (list != null && list.Count > 0)
            {
                //如果开卡必填字段没有手机号，加上手机号
                if (list.Count(m => m.Field.Name == "Mobile") == 0 && type == 1)
                {
                    MallCardFieldsCModel mobileField = new MallCardFieldsCModel();
                    mobileField.Desc = "手机号";
                    mobileField.Name = "Mobile";

                    MallCardFieldsSettingCModel mobileSetting = new MallCardFieldsSettingCModel();
                    mobileSetting.Field = mobileField;
                    mobileSetting.PlaceHolder = "手机号";
                    mobileSetting.Type = 1;

                    list.Add(mobileSetting);
                }

                foreach (var field in list)
                {
                    if (field.Field.Name == "Mobile")
                    {
                        sb.Append("<div class=\"enterbar\" style='display:none;'><span class=\"type\"><i class=\"slicon-" + field.Field.Name + "\"></i></span>");
                    }
                    sb.Append("<div class=\"enterbar\"><span class=\"type\"><i class=\"slicon-" + field.Field.Name + "\"></i></span>");
                    AddField(fieldList, field);
                    switch (field.Type)
                    {
                        case 1:
                            if (field.Field.Name == "Mobile")
                            {
                                sb.Append(string.Format("<input type='text' id='{0}' placeholder='{1}' class='sm-input font16' disabled style='display:none;'>", field.Field.Name, field.PlaceHolder));
                            }
                            else
                            {
                                sb.Append(string.Format("<input type='text' id='{0}' placeholder='{1}' class='sm-input font16'>", field.Field.Name, field.PlaceHolder));
                            }
                            break;
                        case 2: sb.Append(string.Format("<textarea class='txtArea' placeholder='{1}' id='{0}'></textarea>", field.Field.Name, field.PlaceHolder)); break;
                        case 3: sb.Append(string.Format("<input type='text' id='{0}' placeholder='{1}'>", field.Field.Name, field.PlaceHolder)); break;
                        case 4:
                            sb.Append(string.Format("<div class='seleinput' id='{0}'>", field.Field.Name));
                            sb.Append(ProcessType4(setting, field.Field.Name));
                            sb.Append("</div>");
                            break;
                        case 5:
                            sb.Append(string.Format("<div class='selectbox' id='{0}' data-placeholder='{1}'><div class='item'>{1}</div></div>", field.Field.Name, field.PlaceHolder));
                            mutipleSelect.Append(ProcessType57(setting, field, 5)); break;
                        case 6: sb.Append(string.Format("<input type='text' id='{0}' placeholder='{1}' class='sm-input font16 calendar_N' value='1985-01-01'>", field.Field.Name, field.PlaceHolder)); break;
                        case 7:
                            sb.Append(string.Format("<div class='selectbox' id='{0}' data-placeholder='{1}'><div class='item'>{1}</div></div>", field.Field.Name, field.PlaceHolder));
                            singleSelect.Append(ProcessType57(setting, field, 7)); break;
                        case 8: sb.Append(string.Format("<div class='section' style='margin:15px 0 20px 0' id='{1}'><label style='font-size:16px'>{0}</label><div class='pca-plugin fr' style='text-align:right; width:80%'><select id='cmbProvince'></select><select id='cmbCity'></select><select id='cmbArea'></select></div></div>", field.PlaceHolder, field.Field.Name)); break;
                        case 9: sb.Append(string.Format("<input type='number' id='{0}' placeholder='{1}' class='gm-input'>", field.Field.Name, field.PlaceHolder)); break;
                        case 10: sb.Append(string.Format("<div class='identitest'><input type='text' id='{0}' placeholder='{1}' class='t1' autocomplete='off'><div class='get-code' id='get_code_register'>获取验证码</div></div>", field.Field.Name, field.PlaceHolder)); break;
                    }
                    sb.Append("</div>");
                }
            }
            return sb.ToString();
        }

        private static string ProcessType4(MallCardSettingCModel setting, string name)
        {
            StringBuilder sb = new StringBuilder();
            var val = setting.MallCardOptionsList.FirstOrDefault(m => m.Name == name);

            if (val != null)
            {
                var list = val.OptionsRelations;
                sb.Append("<select data-value='1'>");
                foreach (var d in list)
                {
                    sb.Append(string.Format("<option data-value='{0}' {1}>{2}</option>", d.Key, d.Key == "1" ? "selected" : "", d.Value));
                    //sb.Append(string.Format("<span data-value='{0}' class='{1}'><i class='icon-sinradio'></i>{2}</span>", d.Key, d.Key == "1" ? "checked" : "", d.Value));
                }
                sb.Append("</select>");
            }
            return sb.ToString();
        }

        private static string ProcessType57(MallCardSettingCModel setting, MallCardFieldsSettingCModel field, int type)
        {
            StringBuilder sb = new StringBuilder();
            var t = "";
            if (type == 5)
            {
                t = "multiple";
                sb.Append(string.Format("<div class='selectpop' style='display:none' id='{1}_pop'><div class='tit'>" +
    "<h3>{0}</h3><span class='close' id='popclose'>确认</span></div><div id='{1}_scroll' class='scroll mulradiobox' data-type='{2}'><ul class='hbylist'>", field.PlaceHolder, field.Field.Name, t));
            }
            if (type == 7)
            {
                t = "single";
                sb.Append(string.Format("<div class='selectpop' style='display:none' id='{1}_pop'><div class='tit'>" +
    "<h3>{0}</h3><span class='close' id='popclose'>确认</span></div><div id='{1}_scroll' class='scroll' data-type='{2}'><ul class='hbylist'>", field.PlaceHolder, field.Field.Name, t));
            }

            var val = setting.MallCardOptionsList.FirstOrDefault(m => m.Name == field.Field.Name);

            if (val != null)
            {
                var list = val.OptionsRelations;
                foreach (var k in list)
                {
                    sb.Append(string.Format("<li data-value='{0}' data-id='{2}'>{1}<i class='icon-sinradio'></i></li>", k.Key, k.Value, field.Field.Name));
                }
            }
            sb.Append("</ul></div></div></div>");

            return sb.ToString();
        }


        private static void AddField(IList<ReturnFieldCModel> fieldList, MallCardFieldsSettingCModel field)
        {
            fieldList.Add(new ReturnFieldCModel { FieldName = field.Field.Name, FieldType = field.Type });
        }
    }
}