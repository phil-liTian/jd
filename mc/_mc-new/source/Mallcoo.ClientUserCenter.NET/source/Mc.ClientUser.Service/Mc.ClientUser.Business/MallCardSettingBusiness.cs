using Mc.ClientUser.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Business
{
    public class MallCardSettingBusiness
    {
        public static Dictionary<string, string> GetFieldOptions(OpenMallCardField openmallcardfield, Entity.MallCardFieldsSetting item)
        {
            Dictionary<string, string> selectedDic = new Dictionary<string, string>();
            if (!item.IsPre)
            {
                if (!string.IsNullOrEmpty(item.Options))
                {
                    if (item.Type == Mall.Enum.MallCardFieldsType.MultiLevelLinkage)
                    {
                        selectedDic.Add("Json", item.Options);
                    }
                    else
                    {
                        var optionslist = item.Options.Split(',').ToList();
                        if (optionslist != null && optionslist.Count > 0)
                        {
                            foreach (var t in optionslist)
                            {
                                //if (!selectedDic.Keys.Contains(t))
                                //{
                                //    selectedDic.Add(t, t);
                                //}

                                if (t.Split(':').Length == 1)
                                {
                                    if (!selectedDic.Keys.Contains(t))
                                    {
                                        selectedDic.Add(t, t);
                                    }
                                }
                                else if (t.Split(':').Length == 2)
                                {
                                    var key = t.Split(':')[0];
                                    if (!selectedDic.Keys.Contains(key))
                                    {
                                        selectedDic.Add(key, t.Split(':')[1]);
                                    }
                                }

                            }
                        }
                    }

                }
            }

            else if (openmallcardfield == OpenMallCardField.Credentials)
            {
                if (!string.IsNullOrEmpty(item.Options))
                {
                    var optionslist = item.Options.Split(',').ToList();
                    if (optionslist != null && optionslist.Count > 0)
                    {
                        foreach (var t in DataDict.DataDict.CredentialsTypeDict)
                        {
                            if (optionslist.Contains(t.Value) && !selectedDic.Keys.Contains(((int)t.Key).ToString()))
                            {
                                selectedDic.Add(((int)t.Key).ToString(), t.Value);
                            }
                        }
                        //foreach (var t in optionslist)
                        //{
                        //    if (!selectedDic.Keys.Contains(t))
                        //    {
                        //        selectedDic.Add(t, t);
                        //    }
                        //}
                    }
                }
            }
            else if (openmallcardfield == OpenMallCardField.Gender)
            {
                foreach (var t in DataDict.DataDict.GenderTypeDicts)
                {
                    selectedDic.Add(((int)t.Key).ToString(), t.Value);
                }
            }
            else if (openmallcardfield == OpenMallCardField.Education)
            {
                foreach (var t in DataDict.DataDict.EducationDicts)
                {
                    selectedDic.Add(((int)t.Key).ToString(), t.Value);
                }
            }
            else if (openmallcardfield == OpenMallCardField.Marital)
            {
                foreach (var t in DataDict.DataDict.MaritalDicts)
                {
                    selectedDic.Add(((int)t.Key).ToString(), t.Value);
                }
            }
            else if (openmallcardfield == OpenMallCardField.HasChildren)
            {
                foreach (var t in DataDict.DataDict.HasChildrenDicts)
                {
                    selectedDic.Add(((int)t.Key).ToString(), t.Value);
                }
            }
            else if (openmallcardfield == OpenMallCardField.Income)
            {
                foreach (var t in DataDict.DataDict.IncomeDicts)
                {
                    selectedDic.Add(((int)t.Key).ToString(), t.Value);
                }
            }
            else if (openmallcardfield == OpenMallCardField.Conveyance)
            {
                foreach (var t in DataDict.DataDict.ConveyanceDicts)
                {
                    selectedDic.Add(((int)t.Key).ToString(), t.Value);
                }
            }
            else if (openmallcardfield == OpenMallCardField.Hobby)
            {
                foreach (var t in DataDict.DataDict.HobbyDicts)
                {
                    selectedDic.Add(((int)t.Key).ToString(), t.Value);
                }
            }
            else if (openmallcardfield == OpenMallCardField.IsPostal)
            {
                foreach (var t in DataDict.DataDict.IsPostalDicts)
                {
                    selectedDic.Add(t.Key ? "1" : "0", t.Value);
                }
            }
            else if (openmallcardfield == OpenMallCardField.FocusInfo)
            {
                foreach (var t in DataDict.DataDict.FocusInfoDicts)
                {
                    selectedDic.Add(((int)t.Key).ToString(), t.Value);
                }
            }
            else if (openmallcardfield == OpenMallCardField.AcceptInfoType)
            {
                foreach (var t in DataDict.DataDict.AcceptInfoTypeDicts)
                {
                    selectedDic.Add(((int)t.Key).ToString(), t.Value);
                }
            }
            else if (openmallcardfield == OpenMallCardField.ShoppingInterest)
            {
                foreach (var t in DataDict.DataDict.ShoppingInterestDicts)
                {
                    selectedDic.Add(((int)t.Key).ToString(), t.Value);
                }
            }
            else if (openmallcardfield == OpenMallCardField.ActiveInterest)
            {
                foreach (var t in DataDict.DataDict.ActiveInterestDicts)
                {
                    selectedDic.Add(((int)t.Key).ToString(), t.Value);
                }
            }

            return selectedDic;
        }

        public static string GetFieldDefaultValues(OpenMallCardField openmallcardfield, string defaultValue)
        {
            string values = "";
            if (openmallcardfield == OpenMallCardField.Gender)
            {
                foreach (var t in DataDict.DataDict.GenderTypeDicts)
                {
                    if (string.Equals(t.Value, defaultValue))
                    {
                        values = ((int)t.Key).ToString();
                    }
                }
            }
            else if (openmallcardfield == OpenMallCardField.Education)
            {
                foreach (var t in DataDict.DataDict.EducationDicts)
                {
                    if (string.Equals(t.Value, defaultValue))
                    {
                        values = ((int)t.Key).ToString();
                    }
                }
            }
            else if (openmallcardfield == OpenMallCardField.Marital)
            {
                foreach (var t in DataDict.DataDict.MaritalDicts)
                {
                    if (string.Equals(t.Value, defaultValue))
                    {
                        values = ((int)t.Key).ToString();
                    }
                }
            }
            else if (openmallcardfield == OpenMallCardField.HasChildren)
            {
                foreach (var t in DataDict.DataDict.HasChildrenDicts)
                {
                    if (string.Equals(t.Value, defaultValue))
                    {
                        values = ((int)t.Key).ToString();
                    }
                }
            }
            else if (openmallcardfield == OpenMallCardField.Income)
            {
                foreach (var t in DataDict.DataDict.IncomeDicts)
                {
                    if (string.Equals(t.Value, defaultValue))
                    {
                        values = ((int)t.Key).ToString();
                    }
                }
            }
            else if (openmallcardfield == OpenMallCardField.Conveyance)
            {
                foreach (var t in DataDict.DataDict.ConveyanceDicts)
                {
                    if (string.Equals(t.Value, defaultValue))
                    {
                        values = ((int)t.Key).ToString();
                    }
                }
            }
            else if (openmallcardfield == OpenMallCardField.Hobby)
            {
                var defaultList = defaultValue.Split(',').ToList();
                foreach (var t in DataDict.DataDict.HobbyDicts)
                {
                    var defaultCheck = defaultList.FirstOrDefault(x => x == t.Value);
                    if (!string.IsNullOrWhiteSpace(defaultCheck))
                    {
                        values += ((int)t.Key).ToString() + ",";
                    }
                }
                if (!string.IsNullOrEmpty(values))
                {
                    values = values.Substring(0, values.Length - 1);
                }
            }
            else if (openmallcardfield == OpenMallCardField.IsPostal)
            {
                foreach (var t in DataDict.DataDict.IsPostalDicts)
                {
                    if (string.Equals(t.Value, defaultValue))
                    {
                        values = t.Key ? "1" : "0";
                    }
                }
            }
            else if (openmallcardfield == OpenMallCardField.FocusInfo)
            {
                var defaultList = defaultValue.Split(',').ToList();
                foreach (var t in DataDict.DataDict.FocusInfoDicts)
                {
                    var defaultCheck = defaultList.FirstOrDefault(x => x == t.Value);
                    if (!string.IsNullOrWhiteSpace(defaultCheck))
                    {
                        values += ((int)t.Key).ToString() + ",";
                    }
                }
                if (!string.IsNullOrEmpty(values))
                {
                    values = values.Substring(0, values.Length - 1);
                }
            }
            else if (openmallcardfield == OpenMallCardField.AcceptInfoType)
            {
                var defaultList = defaultValue.Split(',').ToList();
                foreach (var t in DataDict.DataDict.AcceptInfoTypeDicts)
                {
                    var defaultCheck = defaultList.FirstOrDefault(x => x == t.Value);
                    if (!string.IsNullOrWhiteSpace(defaultCheck))
                    {
                        values += ((int)t.Key).ToString() + ",";
                    }
                }
                if (!string.IsNullOrEmpty(values))
                {
                    values = values.Substring(0, values.Length - 1);
                }
            }
            else if (openmallcardfield == OpenMallCardField.ShoppingInterest)
            {
                var defaultList = defaultValue.Split(',').ToList();
                foreach (var t in DataDict.DataDict.ShoppingInterestDicts)
                {
                    var defaultCheck = defaultList.FirstOrDefault(x => x == t.Value);
                    if (!string.IsNullOrWhiteSpace(defaultCheck))
                    {
                        values += ((int)t.Key).ToString() + ",";
                    }
                }
                if (!string.IsNullOrEmpty(values))
                {
                    values = values.Substring(0, values.Length - 1);
                }
            }
            else if (openmallcardfield == OpenMallCardField.ActiveInterest)
            {
                var defaultList = defaultValue.Split(',').ToList();
                foreach (var t in DataDict.DataDict.ActiveInterestDicts)
                {
                    var defaultCheck = defaultList.FirstOrDefault(x => x == t.Value);
                    if (!string.IsNullOrWhiteSpace(defaultCheck))
                    {
                        values += ((int)t.Key).ToString() + ",";
                    }
                }
                if (!string.IsNullOrEmpty(values))
                {
                    values = values.Substring(0, values.Length - 1);
                }
            }
            else
            {
                values = defaultValue;
            }

            return values;
        }
    }
}
