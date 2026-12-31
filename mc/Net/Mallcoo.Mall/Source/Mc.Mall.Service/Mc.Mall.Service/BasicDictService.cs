using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.Mall.Repository;
using Mc.Mall.Service.Basic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Service
{
    /// <summary>
    /// 
    /// </summary>
    public class BasicDictService
    {
        private static BasicDictRepo BasicDictRepository = new BasicDictRepo();
        private static PromotionSignFieldRepo PromotionSignFieldRepository = new PromotionSignFieldRepo();
        private static MallCardFieldsSettingRepo MallCardFieldsSettingRepository = new MallCardFieldsSettingRepo();


        /// <summary>
        /// 刷新数据
        /// </summary>
        /// <returns></returns>
        public async static Task CreateBasicDictData_FieldData()
        {
            await CreateBasicDictData();
            await CreateBasicDictDataField();
            await CreateFieldData();

            //
            await BasicDictRepository.DeleteManyAsync(o=>o.ID==91 || o.ParentID==91);

            //手动修改_Sequence 数据   {_id:"BasicDict"}=90
        }


        /// <summary>
        /// 基础枚举数据入库
        /// </summary>
        public async static Task CreateBasicDictData()
        {
            BasicDict modelParent = null;
            BasicDict modelChild = null;
            int count = 0;

            foreach (PromotionSignFieldType field in (PromotionSignFieldType[])System.Enum.GetValues(typeof(PromotionSignFieldType)))
            {
                var dataDict=await  GetFieldOptions(field);
                if (dataDict != null && dataDict.Keys.Any())
                {
                    count++;
                    //Parent
                    modelParent = new BasicDict();
                    modelParent.Code = count.ToString();
                    modelParent.Name = field.Description();
                    modelParent.ParentID = 0;
                    modelParent.CreatorID = 1;
                    modelParent.Creator = "admin";

                    await BasicDictRepository.InsertAsync(modelParent);

                    Console.WriteLine(String.Format("ID:{0},{1}是{2}", modelParent.ID, modelParent.Code, modelParent.Name));


                    foreach (var item in dataDict.Keys)
                    {
                        //Children
                        modelChild = new BasicDict();
                        modelChild.Code = item;
                        modelChild.Name = dataDict[item];
                        modelChild.ParentID = modelParent.ID;
                        modelChild.CreatorID = 1;
                        modelChild.Creator = "admin";

                        await BasicDictRepository.InsertAsync(modelChild);

                        Console.WriteLine(String.Format("ID:{0},{1}是{2}", modelChild.ID, modelChild.Code, modelChild.Name));
                    }
                }
                else
                {
                    Console.WriteLine(String.Format("{0}是{1}", ((int)field + 1).ToString(), field.Description()));
                }
            }


            Console.WriteLine("活动报名字段");

            //添加开卡字段
            modelParent = new BasicDict();
            modelParent.Code = ((await BasicDictRepository.CountAsync(o=>o.ParentID==0))+1).ToString();
            modelParent.Name = "活动报名字段";
            modelParent.ParentID = 0;
            modelParent.CreatorID = 1;
            modelParent.Creator = "admin";

            await BasicDictRepository.InsertAsync(modelParent);
            Console.WriteLine(String.Format("ID:{0},{1}是{2}", modelParent.ID, modelParent.Code, modelParent.Name));

            foreach (PromotionSignFieldType field in (PromotionSignFieldType[])System.Enum.GetValues(typeof(PromotionSignFieldType)))
            {
                //Children
                modelChild = new BasicDict();

                var fm = await BasicDictRepository.GetAsync(o=>o.Name== field.Description());
                if (fm != null)
                {
                    modelChild.RefID = fm.ID;
                }

                modelChild.Code = ((int)field).ToString();
                modelChild.Name = field.Description();
                modelChild.ParentID = modelParent.ID;
                modelChild.CreatorID = 1;
                modelChild.Creator = "admin";

                await BasicDictRepository.InsertAsync(modelChild);

                Console.WriteLine(String.Format("ID:{0},{1}是{2}", modelChild.ID, modelChild.Code, modelChild.Name));
            }

            Console.ReadLine();
        }


        /// <summary>
        /// 活动报名字段枚举入库
        /// </summary>
        public async static Task CreateBasicDictDataField()
        {
            BasicDict modelParent = null;
            BasicDict modelChild = null;

            Console.WriteLine("活动报名字段");

            //添加开卡字段
            modelParent = new BasicDict();
            modelParent.Code = ((await BasicDictRepository.CountAsync(o => o.ParentID == 0)) + 1).ToString();
            modelParent.Name = "活动报名字段";
            modelParent.ParentID = 0;
            modelParent.CreatorID = 1;
            modelParent.Creator = "admin";

            await BasicDictRepository.InsertAsync(modelParent);
            Console.WriteLine(String.Format("ID:{0},{1}是{2}", modelParent.ID, modelParent.Code, modelParent.Name));

            foreach (PromotionSignFieldType field in (PromotionSignFieldType[])System.Enum.GetValues(typeof(PromotionSignFieldType)))
            {
                //Children
                modelChild = new BasicDict();

                var fm = await BasicDictRepository.GetAsync(o => o.Name == field.Description());
                if (fm != null)
                {
                    modelChild.RefID = fm.ID;
                }

                modelChild.Code = ((int)field).ToString();
                modelChild.Name = field.Description();
                modelChild.ParentID = modelParent.ID;
                modelChild.CreatorID = 1;
                modelChild.Creator = "admin";

                await BasicDictRepository.InsertAsync(modelChild);

                Console.WriteLine(String.Format("ID:{0},{1}是{2}", modelChild.ID, modelChild.Code, modelChild.Name));
            }

            Console.ReadLine();
        }

        /// <summary>
        /// 创建报名字段
        /// </summary>
        /// <returns></returns>
        public async static Task CreateFieldData(bool hasRef=false)
        {
            var promotionSignField = new PromotionSignField();

            foreach (PromotionSignFieldType field in (PromotionSignFieldType[])System.Enum.GetValues(typeof(PromotionSignFieldType)))
            {
                var mallCardFieldsSetting =await MallCardFieldsSettingRepository.GetAsync(o=>o.Name== field.ToString());
                var basicDict = await BasicDictRepository.GetAsync(o=>o.ParentID==91 && o.Code== ((int)field).ToString());

                if (mallCardFieldsSetting != null)
                {
                    promotionSignField.Name = mallCardFieldsSetting.Name;
                    promotionSignField.PromotionSignFieldType = field;
                    promotionSignField.Desc = mallCardFieldsSetting.Desc;
                    promotionSignField.Type = mallCardFieldsSetting.Type;
                    promotionSignField.Icon = mallCardFieldsSetting.Icon;
                    promotionSignField.PlaceHolder = mallCardFieldsSetting.PlaceHolder;
                    promotionSignField.MinLength = mallCardFieldsSetting.MinLength;
                    promotionSignField.MaxLength = mallCardFieldsSetting.MaxLength;
                    promotionSignField.IsMust = mallCardFieldsSetting.IsMust;
                    promotionSignField.Sort = mallCardFieldsSetting.Sort;
                    promotionSignField.IsSingleSelected = true;
                    promotionSignField.RefID = hasRef? basicDict.RefID:0;
                }
                else
                {
                    promotionSignField.Name = field.ToString();
                    promotionSignField.PromotionSignFieldType = field;
                    promotionSignField.Desc = field.Description();

                    if(field== PromotionSignFieldType.Mobile || field == PromotionSignFieldType.SignUpReason || field == PromotionSignFieldType.CompanionCount || field == PromotionSignFieldType.Message)
                    {
                       promotionSignField.Type = MallCardFieldsType.Text;
                    }
                    if (field == PromotionSignFieldType.Constellation)
                    {
                        promotionSignField.Type = MallCardFieldsType.Dropdownbox;
                    }
                    //if (field == PromotionSignFieldType.Residence)
                    //{
                    //    promotionSignField.Type = MallCardFieldsType.Linkeddropdownbox;
                    //}
                    promotionSignField.Icon = string.Empty;
                    promotionSignField.PlaceHolder = string.Format("请输入{0}", field.Description());
                    promotionSignField.MinLength = 0;
                    promotionSignField.MaxLength = 50;
                    promotionSignField.IsMust = false;
                    promotionSignField.Sort = 0;
                    promotionSignField.IsSingleSelected = true;
                    promotionSignField.RefID = hasRef ? basicDict.RefID:0;
                }

                await PromotionSignFieldRepository.InsertAsync(promotionSignField);

                Console.WriteLine(String.Format("ID:{0},{1}是{2}", promotionSignField.ID, promotionSignField.Name, promotionSignField.Desc));
            }

            Console.ReadLine();
        }

        /// <summary>
        /// 获取字典数据
        /// </summary>
        /// <param name="promotionSignFieldType"></param>
        /// <returns></returns>
        public async static Task<Dictionary<string, string>> GetFieldOptions(PromotionSignFieldType promotionSignFieldType)
        {
            Dictionary<string, string> selectedDic = new Dictionary<string, string>();

            //性别
            if (promotionSignFieldType == PromotionSignFieldType.Gender)
            {
                foreach (var t in DataDict.GenderTypeDicts)
                {
                    selectedDic.Add(((int)t.Key).ToString(), t.Value);
                }
            }
            //学历
            if (promotionSignFieldType == PromotionSignFieldType.Education)
            {
                foreach (var t in DataDict.EducationDicts)
                {
                    selectedDic.Add(((int)t.Key).ToString(), t.Value);
                }
            }

            //星座
            if (promotionSignFieldType == PromotionSignFieldType.Constellation)
            {
                foreach (var t in DataDict.ConstellationDicts)
                {
                    selectedDic.Add(((int)t.Key).ToString(), t.Value);
                }
            }

            //活动喜好
            if (promotionSignFieldType == PromotionSignFieldType.ActiveInterest)
            {
                foreach (var t in DataDict.ActiveInterestDicts)
                {
                    selectedDic.Add(((int)t.Key).ToString(), t.Value);
                }
            }

            //关注信息
            if (promotionSignFieldType == PromotionSignFieldType.FocusInfo)
            {
                foreach (var t in DataDict.FocusInfoDicts)
                {
                    selectedDic.Add(((int)t.Key).ToString(), t.Value);
                }
            }
            //业余爱好
            if (promotionSignFieldType == PromotionSignFieldType.Hobby)
            {
                foreach (var t in DataDict.HobbyDicts)
                {
                    selectedDic.Add(((int)t.Key).ToString(), t.Value);
                }
            }
            //购物喜好
            if (promotionSignFieldType == PromotionSignFieldType.ShoppingInterest)
            {
                foreach (var t in DataDict.ShoppingInterestDicts)
                {
                    selectedDic.Add(((int)t.Key).ToString(), t.Value);
                }
            }

            //收入
            if (promotionSignFieldType == PromotionSignFieldType.Income)
            {
                foreach (var t in DataDict.IncomeDicts)
                {
                    selectedDic.Add(((int)t.Key).ToString(), t.Value);
                }
            }
            //婚姻状况
            if (promotionSignFieldType == PromotionSignFieldType.Marital)
            {
                foreach (var t in DataDict.MaritalDicts)
                {
                    selectedDic.Add(((int)t.Key).ToString(), t.Value);
                }
            }
            //是否有子女
            if (promotionSignFieldType == PromotionSignFieldType.HasChildren)
            {
                foreach (var t in DataDict.HasChildrenDicts)
                {
                    selectedDic.Add(((int)t.Key).ToString(), t.Value);
                }
            }
            //接受信息方式
            if (promotionSignFieldType == PromotionSignFieldType.AcceptInfoType)
            {
                foreach (var t in DataDict.AcceptInfoTypeDicts)
                {
                    selectedDic.Add(((int)t.Key).ToString(), t.Value);
                }
            }

            //是否接受邮递
            if (promotionSignFieldType == PromotionSignFieldType.IsPostal)
            {
                foreach (var t in DataDict.IsPostalDicts)
                {
                    selectedDic.Add(((int)t.Key).ToString(), t.Value);
                }
            }

            //交通工具
            if (promotionSignFieldType == PromotionSignFieldType.Conveyance)
            {
                foreach (var t in DataDict.ConveyanceDicts)
                {
                    selectedDic.Add(((int)t.Key).ToString(), t.Value);
                }
            }

            return selectedDic;
        }

    }
}
