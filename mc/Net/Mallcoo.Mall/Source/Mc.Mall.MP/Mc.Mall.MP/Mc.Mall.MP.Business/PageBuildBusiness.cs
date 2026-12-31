using Mc.Mall.Entity.PageBuild;
using Mc.Mall.Enum.PageBuild;
using Mc.Mall.MP.Repository;
using Mc.Mall.MP.Repository.PageBuild;
using Attribute = Mc.Mall.Entity.PageBuild.Attribute;
using Block = Mc.Mall.Entity.PageBuild.Block;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Mall.Entity;
using MongoDB.Bson;
using Mc.Mall.Enum;

namespace Mc.Mall.MP.Business
{
    public static class PageBuildBusiness
    {
        #region 初始化
        private static RowRepo rowRepo
        {
            get
            {
                return RepositoryContainer.Resolve<RowRepo>();
            }
        }
        private static RowDraftRepo rowDraftRepo
        {
            get
            {
                return RepositoryContainer.Resolve<RowDraftRepo>();
            }
        }
        private static AppTempleteRepo appTempleteRepo
        {
            get
            {
                return RepositoryContainer.Resolve<AppTempleteRepo>();
            }
        }

        private static RowHtmlRepo rowHtmlRepo
        {
            get
            {
                return RepositoryContainer.Resolve<RowHtmlRepo>();
            }
        }
        #endregion

        #region 模板数据处理
        public static async Task<AppTemplete> AddNewTemplate()
        {
            var row = new Row();
            row.Attributes = new List<Attribute>();
            row.Attributes.Add(new Attribute() { Name = "margin-top", Value = "1" });
            row.Attributes.Add(new Attribute() { Name = "margin-left", Value = "" });
            row.Attributes.Add(new Attribute() { Name = "margin-between", Value = "10" });

            row.Blocks = new List<Block>();
            var block1 = new Block();
            block1.Variables = new List<Variable>();
            block1.Variables.Add(new Variable() { VarType = VariableType.Photo, Attributes = new List<Attribute>() { new Attribute() { } } });
            block1.Variables.Add(new Variable() { VarType = VariableType.Url });
            block1.Variables.Add(new Variable() { VarType = VariableType.Title, Attributes = new List<Attribute>() { new Attribute() { Name = "font-size", Value = "14px" }, new Attribute() { Name = "color", Value = "#FFF" }, new Attribute() { Name = "text-align", Value = "" } } });
            block1.Variables.Add(new Variable() { VarType = VariableType.SubTitle });
            block1.Variables.Add(new Variable() { VarType = VariableType.Remark });
            block1.Variables.Add(new Variable() { VarType = VariableType.TimeRegion });
            block1.Variables.Add(new Variable() { VarType = VariableType.CountDown });
            row.Blocks.Add(block1);

            var template = new AppTemplete() { MallID = 0, RowConfig = row };
            template.TemplateID = "AppTemplete_Index_Product";
            template.Photo = "sp_mall/e3/f2/1d/eb-d641-4c18-85c3-39f1cd31eeb0.jpg";
            template.HtmlCode = "";
            await appTempleteRepo.InsertAsync(template);
            return template;
        }


        public static async Task<AppTemplete> AddNewTemplate(long ID, string name,string templateID,string photo,string htmlCode,string tmplClass, List<TemplateType> tmplTypeList, int blockCount, int type, List<ImgConstraint> imgCons, int dyBlockCount=0,int dyType=0,BlockType dyBlockType= BlockType.ScrollHorz, List<int> exTypes=null)
        {
            AppTemplete template = null;
            if (ID > 0)
            {
                template = await appTempleteRepo.GetAsync(ID);
                if (template == null)
                {
                    return template;
                }
            }
            else
            {
                template = new AppTemplete();
            }

            template.Name = name;
            template.TemplateID = templateID;
            template.Photo = photo;
            template.HtmlCode = htmlCode;
            template.TmplClass = tmplClass;
            template.TypeList = tmplTypeList;

            Row rowConfig = new Row() { Blocks = new List<Entity.PageBuild.Block>() };
            for (int i = 0; i < blockCount; i++)
            {
                var block = PageBuildSetter.GetBlock(type);
                rowConfig.Blocks.Add(block);
            }

            //动态列表block
            for (int i = 0; i < dyBlockCount; i++)
            {
                var block = PageBuildSetter.GetBlock(dyType);
                block.BlockType = dyBlockType;
                rowConfig.Blocks.Add(block);
            }

            //多种类型的处理
            if (exTypes != null)
            {
                foreach(var exType in exTypes)
                {
                    var block = PageBuildSetter.GetBlock(exType);
                    rowConfig.Blocks.Add(block);
                }
            }

            //整行边距
            bool hasMarginBetween = blockCount > 1;
            rowConfig.Attributes = PageBuildSetter.GetRowAttrs(hasMarginBetween);

            //图片约束
            PageBuildSetter.SetImgConstraints(rowConfig.Blocks, imgCons);

            template.RowConfig = rowConfig;
            await appTempleteRepo.InsertAsync(template);
            return template;
        }

        public static async Task<AppTemplete> UpdateTemplate(long ID,string name, List<TemplateType> tmplTypeList, int blockCount,int type, List<ImgConstraint> imgCons)
        {
            var template = await appTempleteRepo.GetAsync(ID);
            if (template == null)
            {
                return template;
            }
            template.Name = name;
            template.TypeList = tmplTypeList;

            Row rowConfig = new Row() {  Blocks = new List<Entity.PageBuild.Block>()};
            for(int i=0;i< blockCount; i++)
            {
                var block = PageBuildSetter.GetBlock(type);
                rowConfig.Blocks.Add(block);
            }
            //整行边距
            bool hasMarginBetween = blockCount > 1;
            rowConfig.Attributes = PageBuildSetter.GetRowAttrs(hasMarginBetween);

            //图片约束
            PageBuildSetter.SetImgConstraints(rowConfig.Blocks, imgCons);

            template.RowConfig = rowConfig;
            await appTempleteRepo.UpdateOneAsync(t => t.ID == ID, template);
            return template;
        }

        public static async Task<AppTemplete> UpdateTemplateEx(long ID,string name, List<TemplateType> tmplTypeList, int imgBlockCount, int richTextBlockCount, List<ImgConstraint> imgCons)
        {
            var template = await appTempleteRepo.GetAsync(ID);
            if (template == null)
            {
                return template;
            }
            template.Name = name;
            template.TypeList = tmplTypeList;

            Row rowConfig = new Row() { Blocks = new List<Entity.PageBuild.Block>() };
            for (int i = 0; i < imgBlockCount; i++)
            {
                var block = PageBuildSetter.GetBlock(1);
                rowConfig.Blocks.Add(block);
            }
            for (int i = 0; i < richTextBlockCount; i++)
            {
                var block = PageBuildSetter.GetBlock(2);
                rowConfig.Blocks.Add(block);
            }

            PageBuildSetter.SetImgConstraints(rowConfig.Blocks, imgCons);


            template.RowConfig = rowConfig;
            await appTempleteRepo.UpdateOneAsync(t => t.ID == ID, template);
            return template;
        }

        public static async Task CopyTemplateFromOld()
        {
            var list = await appTempleteRepo.GetListAsync(t => t.MallID == 45 && t.ID > 2,sortExp: t => t.ID);

            foreach(var item in list)
            {
                await CopyTemplateFromOld(item);
            }
        }

        private static async Task CopyTemplateFromOld(AppTemplete oldModel)
        {
            AppTemplete model = new AppTemplete();
            model.MallID = 0;
            model.Name = oldModel.Name;
            model.HtmlCode = "";
            model.Photo = oldModel.Photo;
            model.TemplateID = oldModel.TemplateID;
            model.TmplClass = "temp" + oldModel.ID;
            await appTempleteRepo.InsertAsync(model);
        }

        public static async Task<AppTemplete> UpdateImgConstraints(long ID, List<ImgConstraint> imgCons)
        {
            var template = await appTempleteRepo.GetAsync(ID);
            if (template == null || template.RowConfig == null || template.RowConfig.Blocks == null)
            {
                return template;
            }

            PageBuildSetter.SetImgConstraints(template.RowConfig.Blocks, imgCons);

            await appTempleteRepo.UpdateOneAsync(t => t.ID == ID, template);

            return template;
        }

        public static async Task<AppTemplete> UpdateTemplate_RowAttr(long ID)
        {
            var template = await appTempleteRepo.GetAsync(ID);
            if (template == null)
            {
                return template;
            }
            bool hasMarginBetween = template.RowConfig.Blocks.Count > 1;
            template.RowConfig.Attributes = PageBuildSetter.GetRowAttrs(hasMarginBetween);

            await appTempleteRepo.UpdateOneAsync(t => t.ID == ID, template);
            return template;
        }

        public static async Task UpdateTemplate_RowAttr()
        {
            var list = await appTempleteRepo.GetListAsync(t => t.MallID == 0 && t.Status == Enum.Status.Normal);

            foreach (var item in list)
            {
                await UpdateTemplate_RowAttr(item.ID);
            }
        }

        public static async Task AddNewTemplate_Quick()
        {
            string name = "双图文模板";
            string templateID = "AppTemplete_Index_jfsc";
            string tmplClass = "temp20";
            string photo = "mc/0e/ae/95/8a-d38f-48c8-9e14-87f357fc9dcc.jpg";
            string htmlCode = "";
            var tmplTypeList = new List<TemplateType>();
            tmplTypeList.Add(TemplateType.RichText);
            int blockCount = 2;
            int type = 2;
            var imgCon1 = new Entity.PageBuild.ImgConstraint();
            var imgCon2 = new Entity.PageBuild.ImgConstraint();
            var imgCon3 = new Entity.PageBuild.ImgConstraint();
            var imgCons = new List<Entity.PageBuild.ImgConstraint>();

            //双图文 temp20(取自1.0 图片尺寸有变更)
            imgCon1 = new Entity.PageBuild.ImgConstraint()
            {
                WhType = Enum.PageBuild.ImgWhType.Width,
                Width = 375,
                SugWidth = 375,
                SugHeight = 230,
                DisplayWidth = 375,
                DisplayHeight = 230,
                Size = 4
            };
            imgCons.Clear();
            imgCons.Add(imgCon1);
            imgCons.Add(imgCon1);
            await AddNewTemplate(0, name, templateID, photo, htmlCode, tmplClass, tmplTypeList, blockCount, type, imgCons);


            //四图模板1 temp16(取自1.0 图片尺寸有变更)
            name = "四图模板1";
            templateID = "AppTemplete_Index_Buy";
            tmplClass = "temp16";
            photo = "mc/e5/fc/e3/9e-68dd-4ce3-aa68-ccda04ed1a6a.png";
            htmlCode = "";
            blockCount = 4;
            type = 1;
            tmplTypeList.Clear();
            tmplTypeList.Add(TemplateType.Photo);
            tmplTypeList.Add(TemplateType.Photo4);
            imgCon1 = new Entity.PageBuild.ImgConstraint()
            {
                WhType = Enum.PageBuild.ImgWhType.Width,
                Width = 188,
                SugWidth = 188,
                SugHeight = 230,
                DisplayWidth = 188,
                DisplayHeight = 230,
                Size = 4
            };
            imgCons.Clear();
            imgCons.Add(imgCon1);
            imgCons.Add(imgCon1);
            imgCons.Add(imgCon1);
            imgCons.Add(imgCon1);
            await AddNewTemplate(0, name, templateID, photo, htmlCode, tmplClass, tmplTypeList, blockCount, type, imgCons);

            //四图模板3 temp18(取自1.0 图片尺寸有变更)
            name = "四图模板3";
            templateID = "AppTemplete_Index_QDWXC_item2";
            tmplClass = "temp18";
            photo = "mc/9a/a7/a4/ae-00aa-4cda-8fea-c3aed6ce3d19.jpg";
            htmlCode = "";
            blockCount = 1;
            type = 1;
            tmplTypeList.Clear();
            tmplTypeList.Add(TemplateType.Photo);
            tmplTypeList.Add(TemplateType.Photo4);
            imgCon1 = new Entity.PageBuild.ImgConstraint()
            {
                WhType = Enum.PageBuild.ImgWhType.WH,
                Width = 750,
                Height = 355,
                DisplayWidth = 750,
                DisplayHeight = 355,
                Size = 4
            };
            imgCon2 = new Entity.PageBuild.ImgConstraint()//动态列表中的图
            {
                WhType = Enum.PageBuild.ImgWhType.WH,
                Width = 250,
                Height = 250,
                DisplayWidth = 250,
                DisplayHeight = 250,
                Size = 4
            };
            imgCons.Clear();
            imgCons.Add(imgCon1);
            imgCons.Add(imgCon2);
            await AddNewTemplate(0, name, templateID, photo, htmlCode, tmplClass, tmplTypeList, blockCount, type, imgCons, 1, 1);

            #region 动态模板
            //图文滚动模板 temp15
            name = "图文滚动模板";
            templateID = "AppTemplete_Index_WX_GongGao";
            tmplClass = "temp15";
            photo = "mc/fc/08/86/43-5f89-4191-b9a9-537165b0a9c9.png";
            htmlCode = "";
            blockCount = 1;
            type = 1;
            tmplTypeList.Clear();
            tmplTypeList.Add(TemplateType.RichText);
            tmplTypeList.Add(TemplateType.Dynamic);
            imgCon1 = new Entity.PageBuild.ImgConstraint()
            {
                WhType = Enum.PageBuild.ImgWhType.Height,
                Height = 40,
                SugWidth = 140,
                SugHeight = 40,
                DisplayWidth = 140,
                DisplayHeight = 40,
                Size = 4
            };
            imgCons.Clear();
            imgCons.Add(imgCon1);
            await AddNewTemplate(0, name, templateID, photo, htmlCode, tmplClass, tmplTypeList, blockCount, type, imgCons, 1, 5, BlockType.ScrollVert);

            //三图滑动模板 
            name = "三图滑动模板";
            templateID = "";
            tmplClass = "temp10";
            photo = "sp_mall/e3/f2/1d/eb-d641-4c18-85c3-39f1cd31eeb0.jpg";
            htmlCode = "";
            blockCount = 0;//无静态图
            type = 0;
            tmplTypeList.Clear();
            tmplTypeList.Add(TemplateType.Photo);
            tmplTypeList.Add(TemplateType.Photo3);
            tmplTypeList.Add(TemplateType.Dynamic);
            imgCon1 = new Entity.PageBuild.ImgConstraint()
            {
                WhType = Enum.PageBuild.ImgWhType.Width,
                Width = 300,
                SugWidth = 300,
                SugHeight = 450,
                DisplayWidth = 300,
                DisplayHeight = 450,
                Size = 4
            };
            imgCons.Clear();
            imgCons.Add(imgCon1);
            await AddNewTemplate(0, name, templateID, photo, htmlCode, tmplClass, tmplTypeList, blockCount, type, imgCons, 1, 1);

            //四图滚动模板 
            name = "四图滑动模板";
            templateID = "";
            tmplClass = "temp10";
            photo = "sp_mall/e3/f2/1d/eb-d641-4c18-85c3-39f1cd31eeb0.jpg";
            htmlCode = "";
            blockCount = 0;//无静态图
            type = 0;
            tmplTypeList.Clear();
            tmplTypeList.Add(TemplateType.Photo);
            tmplTypeList.Add(TemplateType.Photo4);
            tmplTypeList.Add(TemplateType.Dynamic);
            imgCon1 = new Entity.PageBuild.ImgConstraint()
            {
                WhType = Enum.PageBuild.ImgWhType.Width,
                Width = 210,
                SugWidth = 210,
                SugHeight = 260,
                DisplayWidth = 210,
                DisplayHeight = 260,
                Size = 4
            };
            imgCons.Clear();
            imgCons.Add(imgCon1);
            await AddNewTemplate(0, name, templateID, photo, htmlCode, tmplClass, tmplTypeList, blockCount, type, imgCons, 1, 1);

            //六图滑动模板 
            name = "六图滑动模板";
            templateID = "";
            tmplClass = "temp10";
            photo = "sp_mall/e3/f2/1d/eb-d641-4c18-85c3-39f1cd31eeb0.jpg";
            htmlCode = "";
            blockCount = 0;//无静态图
            type = 0;
            tmplTypeList.Clear();
            tmplTypeList.Add(TemplateType.Photo);
            tmplTypeList.Add(TemplateType.MorePhoto);
            tmplTypeList.Add(TemplateType.Dynamic);
            imgCon1 = new Entity.PageBuild.ImgConstraint()
            {
                WhType = Enum.PageBuild.ImgWhType.Width,
                Width = 136,
                SugWidth = 136,
                SugHeight = 165,
                DisplayWidth = 136,
                DisplayHeight = 165,
                Size = 4
            };
            imgCons.Clear();
            imgCons.Add(imgCon1);
            await AddNewTemplate(0, name, templateID, photo, htmlCode, tmplClass, tmplTypeList, blockCount, type, imgCons, 1, 1);
            #endregion

            #region 标题模板
            //图文标题
            name = "图文标题";
            templateID = "";
            tmplClass = "temp_title1";
            photo = "mc/9a/a7/a4/ae-00aa-4cda-8fea-c3aed6ce3d19.jpg";
            htmlCode = "";
            blockCount = 2;
            type = 2;
            tmplTypeList.Clear();
            tmplTypeList.Add(TemplateType.Title);
            imgCon1 = new Entity.PageBuild.ImgConstraint()
            {
                WhType = Enum.PageBuild.ImgWhType.WH,
                Width = 40,
                Height = 40,
                DisplayWidth = 40,
                DisplayHeight = 40,
                Size = 0.5
            };
            imgCons.Clear();
            imgCons.Add(imgCon1);
            imgCons.Add(imgCon1);
            await AddNewTemplate(0, name, templateID, photo, htmlCode, tmplClass, tmplTypeList, blockCount, type, imgCons);

            //倒计时标题
            name = "倒计时标题";
            templateID = "";
            tmplClass = "temp_title2";
            photo = "mc/9a/a7/a4/ae-00aa-4cda-8fea-c3aed6ce3d19.jpg";
            htmlCode = "";
            blockCount = 0;//通过exTypes来处理
            type = 0;
            tmplTypeList.Clear();
            tmplTypeList.Add(TemplateType.Title);
            imgCon1 = new Entity.PageBuild.ImgConstraint()
            {
                WhType = Enum.PageBuild.ImgWhType.WH,
                Width = 40,
                Height = 40,
                DisplayWidth = 40,
                DisplayHeight = 40,
                Size = 0.5
            };
            imgCons.Clear();
            imgCons.Add(imgCon1);
            imgCons.Add(imgCon1);
            await AddNewTemplate(0, name, templateID, photo, htmlCode, tmplClass, tmplTypeList, blockCount, type, imgCons, exTypes: new List<int>() { 12, 2 });//一个倒计时图文，一个图文

            //图片标题
            name = "图片标题";
            templateID = "";
            tmplClass = "temp_title3";
            photo = "mc/9a/a7/a4/ae-00aa-4cda-8fea-c3aed6ce3d19.jpg";
            htmlCode = "";
            blockCount = 1;
            type = 1;
            tmplTypeList.Clear();
            tmplTypeList.Add(TemplateType.Title);
            imgCon1 = new Entity.PageBuild.ImgConstraint()
            {
                WhType = Enum.PageBuild.ImgWhType.WH,
                Width = 750,
                Height = 90,
                DisplayWidth = 750,
                DisplayHeight = 90,
                Size = 4
            };
            imgCons.Clear();
            imgCons.Add(imgCon1);
            await AddNewTemplate(0, name, templateID, photo, htmlCode, tmplClass, tmplTypeList, blockCount, type, imgCons);
            #endregion
        }

        public static async Task UpdateTemplate_Quick()
        {
            long ID = 0;
            string name = "";
            var tmplTypeList = new List<TemplateType>();
            int blockCount = 0;
            int type = 0;
            var imgCon1 = new Entity.PageBuild.ImgConstraint();
            var imgCon2 = new Entity.PageBuild.ImgConstraint();
            var imgCon3 = new Entity.PageBuild.ImgConstraint();
            var imgCons = new List<Entity.PageBuild.ImgConstraint>();

            //103 （七图3图4图文）
            ID = 103;
            name = "七图模板";
            tmplTypeList.Clear();
            tmplTypeList.Add(TemplateType.Photo);
            tmplTypeList.Add(TemplateType.MorePhoto);
            imgCon1 = new Entity.PageBuild.ImgConstraint()//图1
            {
                WhType = Enum.PageBuild.ImgWhType.WH,
                Width = 375,
                Height = 464,
                DisplayWidth = 375,
                DisplayHeight = 464,
                Size = 4
            };
            imgCon2 = new Entity.PageBuild.ImgConstraint()//图2图3
            {
                WhType = Enum.PageBuild.ImgWhType.WH,
                Width = 375,
                Height = 220,
                DisplayWidth = 375,
                DisplayHeight = 220,
                Size = 4
            };
            imgCon3 = new Entity.PageBuild.ImgConstraint()//图文1-4
            {
                WhType = Enum.PageBuild.ImgWhType.WHRatio,
                SugWidth = 66,
                SugHeight = 66,
                DisplayWidth = 66,
                DisplayHeight = 66,
                Size = 4
            };
            imgCons.Clear();
            imgCons.Add(imgCon1);
            imgCons.Add(imgCon2);
            imgCons.Add(imgCon2);//图3同图2
            imgCons.Add(imgCon3);
            imgCons.Add(imgCon3);
            imgCons.Add(imgCon3);
            imgCons.Add(imgCon3);
            await UpdateTemplateEx(ID, name, tmplTypeList, 3, 4, imgCons);


            //105 三图并列
            ID = 105;
            name = "三图模板1";
            tmplTypeList.Clear();
            tmplTypeList.Add(TemplateType.Photo);
            tmplTypeList.Add(TemplateType.Photo3);
            blockCount = 3;
            type = 1;
            imgCon1 = new Entity.PageBuild.ImgConstraint()
            {
                WhType = Enum.PageBuild.ImgWhType.Width,
                Width = 250,
                SugWidth = 250,
                SugHeight = 150,
                DisplayWidth = 250,
                DisplayHeight = 270,
                Size = 4
            };
            imgCons.Clear();
            imgCons.Add(imgCon1);
            imgCons.Add(imgCon1);
            imgCons.Add(imgCon1);
            await UpdateTemplate(ID, name, tmplTypeList, blockCount, type, imgCons);


            //106 三图上2下1
            ID = 106;
            name = "三图模板2";
            tmplTypeList.Clear();
            tmplTypeList.Add(TemplateType.Photo);
            tmplTypeList.Add(TemplateType.Photo3);
            blockCount = 3;
            type = 1;
            imgCon1 = new Entity.PageBuild.ImgConstraint()
            {
                WhType = Enum.PageBuild.ImgWhType.WH,
                Width = 375,
                Height = 220,
                DisplayWidth = 375,
                DisplayHeight = 220,
                Size = 4
            };
            imgCon3 = new Entity.PageBuild.ImgConstraint()
            {
                WhType = Enum.PageBuild.ImgWhType.WH,
                Width = 750,
                Height = 262,
                DisplayWidth = 750,
                DisplayHeight = 262,
                Size = 4
            };
            imgCons.Clear();
            imgCons.Add(imgCon1);
            imgCons.Add(imgCon1);//图2同图1
            imgCons.Add(imgCon3);
            await UpdateTemplate(ID, name, tmplTypeList, blockCount, type, imgCons);

            //107 单大图
            ID = 107;
            name = "单图模板";
            tmplTypeList.Clear();
            tmplTypeList.Add(TemplateType.Photo);
            tmplTypeList.Add(TemplateType.LessPhoto);
            blockCount = 1;
            type = 1;
            imgCon1 = new Entity.PageBuild.ImgConstraint()
            {
                WhType = Enum.PageBuild.ImgWhType.Width,
                Width = 750,
                SugWidth = 750,
                SugHeight = 300,
                DisplayWidth = 750,
                DisplayHeight = 400,
                Size = 4
            };
            imgCons.Clear();
            imgCons.Add(imgCon1);
            await UpdateTemplate(ID, name, tmplTypeList, blockCount, type, imgCons);

            //108 小图文
            ID = 108;
            name = "小图文模板";
            tmplTypeList.Clear();
            tmplTypeList.Add(TemplateType.RichText);
            blockCount = 1;
            type = 2;
            imgCon1 = new Entity.PageBuild.ImgConstraint()
            {
                WhType = Enum.PageBuild.ImgWhType.WH,
                Width = 120,
                Height = 120,
                DisplayWidth = 120,
                DisplayHeight = 120,
                Size = 4
            };
            imgCons.Clear();
            imgCons.Add(imgCon1);
            await UpdateTemplate(ID, name, tmplTypeList, blockCount, type, imgCons);

            //109 四图错开对称
            ID = 109;
            name = "四图模板4";
            tmplTypeList.Clear();
            tmplTypeList.Add(TemplateType.Photo);
            tmplTypeList.Add(TemplateType.Photo4);
            blockCount = 4;
            type = 1;
            imgCon1 = new Entity.PageBuild.ImgConstraint()
            {
                WhType = Enum.PageBuild.ImgWhType.WH,
                Width = 375,
                Height = 182,
                DisplayWidth = 375,
                DisplayHeight = 182,
                Size = 4
            };
            imgCon2 = new Entity.PageBuild.ImgConstraint()
            {
                WhType = Enum.PageBuild.ImgWhType.WH,
                Width = 375,
                Height = 388,
                DisplayWidth = 375,
                DisplayHeight = 388,
                Size = 4
            };
            imgCons.Clear();
            imgCons.Add(imgCon1);
            imgCons.Add(imgCon2);
            imgCons.Add(imgCon2);
            imgCons.Add(imgCon1);
            await UpdateTemplate(ID, name, tmplTypeList, blockCount, type, imgCons);

            //111 四图平分
            ID = 111;
            name = "四图模板2";
            tmplTypeList.Clear();
            tmplTypeList.Add(TemplateType.Photo);
            tmplTypeList.Add(TemplateType.Photo4);
            blockCount = 4;
            type = 1;
            imgCon1 = new Entity.PageBuild.ImgConstraint()
            {
                WhType = Enum.PageBuild.ImgWhType.WH,
                Width = 375,
                Height = 210,
                DisplayWidth = 375,
                DisplayHeight = 210,
                Size = 4
            };
            imgCons.Clear();
            imgCons.Add(imgCon1);
            imgCons.Add(imgCon1);
            imgCons.Add(imgCon1);
            imgCons.Add(imgCon1);
            await UpdateTemplate(ID, name, tmplTypeList, blockCount, type, imgCons);

            //112 双图
            ID = 112;
            name = "双图模板";
            tmplTypeList.Clear();
            tmplTypeList.Add(TemplateType.Photo);
            tmplTypeList.Add(TemplateType.LessPhoto);
            blockCount = 2;
            type = 1;
            imgCon1 = new Entity.PageBuild.ImgConstraint()
            {
                WhType = Enum.PageBuild.ImgWhType.Width,
                Width = 375,
                SugWidth = 375,
                SugHeight = 200,
                DisplayWidth = 375,
                DisplayHeight = 180,
                Size = 4
            };
            imgCons.Clear();
            imgCons.Add(imgCon1);
            imgCons.Add(imgCon1);
            await UpdateTemplate(ID, name, tmplTypeList, blockCount, type, imgCons);

            //114 大图文（南充王府井）
            ID = 114;
            name = "大图文模板";
            tmplTypeList.Clear();
            tmplTypeList.Add(TemplateType.RichText);
            blockCount = 1;
            type = 4;
            imgCon1 = new Entity.PageBuild.ImgConstraint()
            {
                WhType = Enum.PageBuild.ImgWhType.WH,
                Width = 750,
                Height = 434,
                DisplayWidth = 750,
                DisplayHeight = 434,
                Size = 4
            };
            imgCons.Clear();
            imgCons.Add(imgCon1);
            await UpdateTemplate(ID, name, tmplTypeList, blockCount, type, imgCons);
        }

        public static async Task UpdateTemplateData()
        {
            //var list = await appTempleteRepo.GetListAsync(t => t.MallID == 0 && t.Status == Enum.Status.Normal);

            //foreach (var item in list)
            //{
            //    await appTempleteRepo.UpdateOneAsync(t => t.ID == item.ID, item);
            //}
        }

        #endregion


        #region 行数据处理
        public static async Task<Row> GetRow(long ID)
        {
            return await rowRepo.GetAsync(ID);
        }
        /// <summary>
        /// 保存行数据
        /// </summary>
        /// <param name="model"></param>
        /// <param name="userID"></param>
        /// <param name="userName"></param>
        /// <param name="isPublish"></param>
        /// <returns></returns>
        public static async Task UpdateRow(RowDraft model, List<SysfunctionRes> sysResList, long userID, string userName, int isPublish)
        {
            //保存系统功能资源列表
            if (model.Blocks != null && sysResList != null)
            {
                var itemList = new List<ISysfunctionRes>();
                foreach (var block in model.Blocks)
                {
                    if (block.Contents == null)
                    {
                        continue;
                    }

                    var iContents = block.Contents.Select(t => t as ISysfunctionRes).ToList();
                    itemList.AddRange(iContents);
                }
                await SysfuncBusiness.DealRes(model.MallID, itemList, sysResList, userID, userName);
            }

            //保存
            DateTime now = DateTime.Now;
            if (model.ID > 0)
            {//编辑
                var orginModel = await rowDraftRepo.GetAsync(t => t.ID == model.ID && t.MallID == model.MallID);
                if (orginModel == null)
                {
                    return;
                }
                var oldomcc = orginModel.ToBsonDocument();

                //update
                orginModel.TemplateID = model.TemplateID;
                orginModel.IsTextFloat = model.IsTextFloat;
                orginModel.Attributes = model.Attributes;
                orginModel.Blocks = model.Blocks;
                orginModel.PublishState = isPublish;
                orginModel.AlignType = model.AlignType;

                await rowDraftRepo.UpdateAsync(orginModel, oldomcc, userID, userName);
                model.PublishState = orginModel.PublishState;
            }
            else
            {//新增
                model.PublishState = isPublish;

                await rowDraftRepo.InsertAsync(model, userID, userName);
            }
        }

        public static async Task UpdateRowList(List<RowDraft> rowList, List<SysfunctionRes> rowResList, long userID, string userName, int isPublish)
        {
            foreach (var row in rowList)
            {
                await UpdateRow(row, rowResList, userID, userName, isPublish);
                int tRowResCount = 0;
                foreach (var block in row.Blocks)
                {
                    tRowResCount += block != null && block.Contents != null ? block.Contents.Count : 0;
                }
                if (tRowResCount > 0)
                {
                    rowResList.RemoveRange(0, tRowResCount);
                }
            }
        }


        public static async Task<List<Row>> PublishRowList(List<RowDraft> rowDraftList, List<string> rowHtmlCodeList, PageType pageType, PlatForm platForm, long mallID, long userID, string userName, string remark, bool needLog = true)
        {
            var pubRowList = new List<Row>();
            if(rowDraftList==null || rowHtmlCodeList == null || rowDraftList.Count==0)
            {
                return pubRowList;
            }

            var originRowList = await rowRepo.GetListAsync(t => t.MallID == mallID && t.Status == Status.Normal && t.PageType == pageType && t.PlatForm == platForm);
            int rowIndex = 0;
            foreach (var rowDraft in rowDraftList)
            {
                var originRow = rowIndex < originRowList.Count ? originRowList[rowIndex] : new Row();
                var rowHtmlCode = rowHtmlCodeList != null && rowIndex < rowHtmlCodeList.Count ? rowHtmlCodeList[rowIndex] : "";
                var pubRow = await PublishRow(rowDraft, originRow, rowHtmlCode, userID, userName, remark, needLog);
                pubRowList.Add(pubRow);
                rowIndex++;
            }

            return pubRowList;
        }

        /// <summary>
        /// 发布行数据
        /// </summary>
        /// <param name="model"></param>
        /// <param name="userID"></param>
        /// <param name="userName"></param>
        /// <param name="remark"></param>
        /// <param name="needLog"></param>
        /// <returns></returns>
        public static async Task<Row> PublishRow(RowDraft model, Row originRow, string htmlCode, long userID, string userName, string remark, bool needLog = true)
        {
            var now = DateTime.Now;
            #region 保存到发布
            Row pubModel = null;
            if (originRow.ID == 0)
            {//新增
                pubModel = Mc.Util.ModelConverter.ConvertObject<RowDraft, Row>(model);
                pubModel.ID = 0;
                pubModel.PublishState = 1;
                //复制资源
                await CopySysRes(pubModel);
                await rowRepo.InsertAsync(pubModel, userID, userName);
            }
            else
            {//修改
                var oldomcc_pub = originRow.ToBsonDocument();

                var orginID = originRow.ID;
                var orginResIDList = new List<long>();
                if (originRow.Blocks != null)
                {
                    foreach (var block in originRow.Blocks)
                    {
                        if (block == null || block.Contents == null)
                        {
                            continue;
                        }
                        orginResIDList.AddRange(block.Contents.Select(t => t.SysfunctionResID).ToList());
                    }
                }
                pubModel = Mc.Util.ModelConverter.ConvertObject<RowDraft, Row>(model);
                pubModel.ID = orginID;
                pubModel.PublishState = 1;
                //复制资源
                await CopySysRes(pubModel, orginResIDList);

                await rowRepo.UpdateAsync(t => t.ID == pubModel.ID, pubModel, oldomcc_pub, userID, userName);
            }

            #endregion

            //保存htmlcode
            await PublishRowHtml(pubModel, htmlCode, userID, userName);

            return pubModel;
        }

        public static async Task PublishRowHtml(Row model, string htmlCode, long userID, string userName)
        {
            var rowHtml = await rowHtmlRepo.GetAsync(t => t.rowID == model.ID);
            BsonDocument oldDoc = null;
            if (rowHtml == null)
            {
                rowHtml = new RowHtml();
            }
            else {
                oldDoc = rowHtml.ToBsonDocument();
            }

            //赋值
            rowHtml.PlatForm = model.PlatForm;
            rowHtml.MallID = model.MallID;
            rowHtml.rowID = model.ID;
            rowHtml.PageAsse = model.PageAsse;
            rowHtml.HtmlCode = htmlCode;

            if (rowHtml.ID <= 0)
            {//新增
                await rowHtmlRepo.InsertAsync(rowHtml);
            }
            else
            {//修改
                await rowHtmlRepo.UpdateAsync(rowHtml, oldDoc, userID, userName);
            }
        }

        /// <summary>
        /// 复制资源（发布时从草稿复制）
        /// </summary>
        /// <param name="model"></param>
        /// <param name="orgResIDList">原有资源ID列表</param>
        /// <returns></returns>
        private static async Task<bool> CopySysRes(Row model, List<long> orgResIDList = null)
        {
            var flag = false;
            if (model.Blocks == null)
            {
                return flag;
            }

            long userID = model.UpdatorID;
            string userName = model.Updator;
            var itemList = new List<ISysfunctionRes>();
            foreach (var block in model.Blocks)
            {
                if (block.Contents == null)
                {
                    continue;
                }
                var iContents = block.Contents.Select(t => t as ISysfunctionRes).ToList();
                itemList.AddRange(iContents);
            }
            await SysfuncBusiness.CopyRes(itemList, orgResIDList, userID, userName);
            return flag;
        }
        #endregion

        #region 数据迁移
        public static async Task<List<RowDraft>> GetRows(long mallID, TempleteActivity tmplAct, long userID, string userName)
        {
            var tmplList = await appTempleteRepo.GetListAsync(t => t.MallID == 0 && t.Status == Status.Normal);

            List<RowDraft> rows = new List<RowDraft>();
            var row1 = await GetTitleRow(mallID, tmplAct, tmplList, userID, userName);
            var row2 = await GetContentRow(mallID, tmplAct, tmplList, userID, userName);
            if (row1 != null)
            {
                rows.Add(row1);
            }
            if (row2 != null)
            {
                rows.Add(row2);
            }

            //原有上边距10px
            if (rows.Count > 0)
            {
                if (rows[0].Attributes == null)
                {
                    rows[0].Attributes = new List<Attribute>();
                }
                rows[0].Attributes.Add(new Attribute() { Name = "margin-top", Value = "10px" });
            }

            return rows;
        }

        #region 获取标题行
        /// <summary>
        /// 获取标题行
        /// </summary>
        /// <returns></returns>
        private static async Task<RowDraft> GetTitleRow(long mallID, TempleteActivity tmplAct, List<AppTemplete> tmplList, long userID, string userName)
        {
            var row = new RowDraft() { Blocks = new List<Block>() };
            row.MallID = mallID;
            row.TempleteActivityID = tmplAct.ID;
            row.TemplateID = 122;//标题模板ID
            row.TmplClass = "temp_title1";
            var template = tmplList.FirstOrDefault(t => t.ID == row.TemplateID);
            if (tmplAct.IsDisplayTitle)
            {
                //标题模板
                {
                    var block = GetTitleBlock(mallID, tmplAct, template, userID, userName);
                    if (block != null)
                    {
                        row.Blocks.Add(block);
                    }
                }
                //更多
                {
                    var block = await GetMoreBlock(mallID, tmplAct, template, userID, userName);
                    if (block != null)
                    {
                        row.Blocks.Add(block);
                    }
                }
            }

            if (row.Blocks.Count == 0)
            {
                return null;
            }



            return row;
        }
        private static Block GetTitleBlock(long mallID, TempleteActivity tmplAct, AppTemplete template, long userID, string userName)
        {
            var block = new Block() { Contents = new List<Content>() };
            block.BlockType = BlockType.Title;
            var content = new Content();
            block.Contents.Add(content);

            content.Title = tmplAct.Name;
            content.Photo = tmplAct.Icon;
            //if (string.IsNullOrEmpty(content.Title) && string.IsNullOrEmpty(content.Photo))
            //{
            //    return null;
            //}
            content.Width = tmplAct.Width;
            content.Height = tmplAct.Height;
            int displayHeght = 0;
            content.DisplayWidth = GetPhotoDisplayWidth(template, 0, out displayHeght);
            content.DisplayHeight = displayHeght;

            string color = tmplAct.FontColor;// !string.IsNullOrEmpty(tmplAct.FontColor) ? tmplAct.FontColor : "#f37474";
            block.Variables = GetVars(2);
            block.Variables[1].Attributes.Add(new Attribute() { Name = "color", Value = color });//颜色
            block.Variables[1].Attributes.Add(new Attribute() { Name = "font-size", Value = "" });//字体

            return block;
        }

        private static List<Variable> GetVars(int type)
        {
            var attrs = new List<Variable>();
            if (type == 1)
            {
                attrs.Add(new Variable() { VarType = VariableType.Photo, Attributes = new List<Entity.PageBuild.Attribute>() });
                attrs.Add(new Variable() { VarType = VariableType.Url, Attributes = new List<Entity.PageBuild.Attribute>() });
                attrs.Add(new Variable() { VarType = VariableType.Title, Attributes = new List<Entity.PageBuild.Attribute>() });
            }
            else if (type == 2)
            {
                attrs.Add(new Variable() { VarType = VariableType.Photo, Attributes = new List<Entity.PageBuild.Attribute>() });
                attrs.Add(new Variable() { VarType = VariableType.Title, Attributes = new List<Entity.PageBuild.Attribute>() });
            }

            return attrs;
        }
        private static async Task<Block> GetMoreBlock(long mallID, TempleteActivity tmplAct, AppTemplete template, long userID, string userName)
        {
            var block = new Block() { Contents = new List<Content>() };
            block.BlockType = BlockType.Title;
            var content = new Content();
            block.Contents.Add(content);

            content.Title = tmplAct.NameMore;
            content.Photo = tmplAct.IconMore;
            //if (string.IsNullOrEmpty(content.Title) && string.IsNullOrEmpty(content.Photo))
            //{
            //    return null;
            //}
            content.Width = tmplAct.Width;
            content.Height = tmplAct.Height;
            int displayHeght = 0;
            content.DisplayWidth = GetPhotoDisplayWidth(template, 1, out displayHeght);
            content.DisplayHeight = displayHeght;

            block.Variables = GetVars(1);
            block.Variables[2].Attributes.Add(new Attribute() { Name = "color", Value = "" });//颜色
            block.Variables[2].Attributes.Add(new Attribute() { Name = "font-size", Value = "" });//字体

            string newSysResErr = "";
            var sysRes = SysfuncBusiness.GetNewSysfunctionRes(mallID, tmplAct, out newSysResErr);
            if (sysRes != null)
            {
                await SysfuncBusiness.UpdateSysfunctionRes(sysRes, userID, userName);
                content.SysfunctionResID = sysRes.ID;
                content.ResDesc = sysRes.ResDesc;
            }

            return block;
        }
        #endregion

        #region 获取内容行
        /// <summary>
        /// 获取内容行
        /// </summary>
        /// <returns></returns>
        private static async Task<RowDraft> GetContentRow(long mallID, TempleteActivity tmplAct, List<AppTemplete> tmplList, long userID, string userName)
        {
            var row = new RowDraft() { Blocks = new List<Block>(),Attributes =new List<Attribute>() };
            //row整体
            row.MallID = mallID;
            row.TempleteActivityID = tmplAct.ID;
            string tmplClass = null;
            string margin_between = null;
            row.TemplateID = GetRowTemplateID(tmplAct.TempleteID, out tmplClass, out margin_between);
            row.TmplClass = tmplClass;
            if (!string.IsNullOrEmpty(margin_between))//有图片分割线时
            {
                row.Attributes.Add(new Attribute() { Name = "margin-between", Value = margin_between });
            }

            //内容模板
            var template = tmplList.FirstOrDefault(t => t.ID == row.TemplateID);
            int blockIndex = 0;

            if (tmplClass == "temp9" && tmplAct.ActivityInfoList != null && tmplAct.ActivityInfoList.Count == 4)
            {
                await DoWithRowTemp9(mallID, template, tmplClass, row, tmplAct.ActivityInfoList, userID, userName);
            }
            else
            {
                foreach (var item in tmplAct.ActivityInfoList)
                {
                    var block = await GetBlock(mallID, item, template, blockIndex, userID, userName);
                    blockIndex++;
                    if (block == null)
                    {
                        continue;
                    }
                    row.Blocks.Add(block);
                }
            }

            return row;
        }

        /// <summary>
        /// temp9 的图文次序处理
        /// </summary>
        private static async Task DoWithRowTemp9(long mallID, AppTemplete template, string tmplClass, RowDraft row, IList<ItemActivityInfo> actInfoList,long userID,string userName)
        {
            //新图文与原图文次序对应关系
            Dictionary<int, int> block2ActIndexs = new Dictionary<int, int>() {
                { 0,1},
                { 1,0},
                { 2,2},
                { 3,3},
            };

            var blocks = new List<Block>();
            for (var blockIndex = 0; blockIndex < actInfoList.Count; blockIndex++)
            {
                var actIndex = block2ActIndexs[blockIndex];
                var item = actInfoList[actIndex];
                var block = await GetBlock(mallID, item, template, blockIndex, userID, userName);
                if (block == null)
                {
                    continue;
                }
                row.Blocks.Add(block);
            }
        }

        private static async Task<Block> GetBlock(long mallID, ItemActivityInfo actInfo, AppTemplete template,int blockIndex, long userID, string userName)
        {
            var block = new Block() { Contents = new List<Content>() };
            block.BlockType = BlockType.Normal;
            var content = new Content();
            block.Contents.Add(content);

            //图文处理
            bool hasWh = false;
            if (template != null)
            {
                switch (template.ID)
                {
                    case 103://七图（3图4图文）
                        if (blockIndex == 0)//七图第一个图从原来的375*464改为375*440
                        {
                            content.Width = 375;
                            content.Height = 440;
                        }
                        else if (blockIndex >= 3)//4个小图文
                        {
                            content.Title = actInfo.ActivityName;
                            content.Width = 90;
                            content.Height = 90;
                        }
                        hasWh = true;
                        break;

                    case 108://小图文
                        content.Title = actInfo.ActivityName;
                        content.SubTitle = actInfo.Content;
                        break;

                    case 114://大图文
                        content.Title = actInfo.ActivityName;
                        content.SubTitle = actInfo.Content;
                        content.Remark = actInfo.Remark;
                        break;

                    default:
                        break;
                }
            }

            content.Photo = actInfo.Photo;
            if (!hasWh)
            {
                content.Width = actInfo.Width;
                content.Height = actInfo.Height;
            }
            int displayHeght = 0;
            content.DisplayWidth = GetPhotoDisplayWidth(template, blockIndex, out displayHeght);
            content.DisplayHeight = displayHeght;

            //保存系统功能资源SysfunctionRes，并返回资源ID
            string newSysResErr = "";
            var sysRes = SysfuncBusiness.GetNewSysfunctionRes(mallID, actInfo, out newSysResErr);
            if (sysRes != null)
            {
                await SysfuncBusiness.UpdateSysfunctionRes(sysRes, userID, userName);
                content.SysfunctionResID = sysRes.ID;
                content.ResDesc = sysRes.ResDesc;
            }

            return block;
        }
        #endregion

        private static long GetRowTemplateID(long orginTemplateID, out string tmplClass,out string margin_between)
        {
            long templateID = -1;
            string mgThin = "1px";//图片分割线 细
            string mgThick = "10px";//图片分割线 粗

            tmplClass = "temp" + orginTemplateID;
            margin_between = "";//图片间隔
            switch (orginTemplateID)
            {
                //原有第一排
                case 1:
                    templateID = 101;
                    margin_between = mgThick;
                    break;

                case 7:
                    templateID = 107;
                    break;

                case 2:
                    templateID = 102;
                    margin_between = mgThick;
                    break;

                case 3:
                    templateID = 103;
                    margin_between = mgThick;
                    break;

                case 5:
                    templateID = 105;
                    margin_between = mgThick;
                    break;

                case 6:
                    templateID = 106;
                    margin_between = mgThick;
                    break;



                //原有第二排
                case 8:
                    templateID = 108;
                    break;

                case 9:
                    templateID = 109;
                    margin_between = mgThick;
                    break;

                case 12:
                    templateID = 101;
                    margin_between = mgThin;
                    tmplClass = "temp1";
                    break;

                case 13://原直销（细分割）
                    templateID = 111;
                    margin_between = mgThin;
                    break;

                case 14:
                    templateID = 112;
                    margin_between = mgThin;
                    break;

                case 22://原南充王府井
                    templateID = 114;
                    break;


                default:
                    tmplClass = null;
                    break;
            }

            return templateID;
        } 

        private static int GetPhotoDisplayWidth(AppTemplete template, int blockIndex,out int displayHeght)
        {
            int displayWidth = 0;
            displayHeght = 0;

            if (template != null && template.RowConfig!=null && template.RowConfig.Blocks!=null && blockIndex<template.RowConfig.Blocks.Count
                && template.RowConfig.Blocks[blockIndex]!=null && template.RowConfig.Blocks[blockIndex].Variables!=null )
            {
                var vari = template.RowConfig.Blocks[blockIndex].Variables.FirstOrDefault(t => t.VarType == VariableType.Photo);
                if (vari != null && vari.ImgConstraint != null)
                {
                    displayWidth = vari.ImgConstraint.DisplayWidth;
                    displayHeght = vari.ImgConstraint.DisplayHeight;
                }
            }

            return displayWidth;
        }

        /// <summary>
        /// 是否存在null值对象
        /// </summary>
        /// <param name="objs"></param>
        /// <returns></returns>
        private static bool HasNull(params object[] objs)
        {
            foreach(var obj in objs)
            {
                if (obj == null)
                {
                    return true;
                }
            }
            return false;
        }
        #endregion
    }

    public class PageBuildSetter
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="type">1|图,2|图文,3|带备注的图文,4|带备注及活动开始结束时间的图文,5|文本,12|倒计时</param>
        /// <returns></returns>
        public static Block GetBlock(int type)
        {
            var model = new Block() { Variables = new List<Variable>() };

            if (type == 1 || type == 2 || type == 3 || type == 4 || type == 12)
            {
                var var2 = GetAttr(VariableType.Photo);
                model.Variables.Add(var2);
            }
            //url
            if (type > 0)
            {
                var var1 = GetAttr(VariableType.Url);
                model.Variables.Add(var1);
            }

            if (type >= 2 && type<=4)
            {
                var var3 = GetAttr(VariableType.Title);
                var var4 = GetAttr(VariableType.SubTitle);
                model.Variables.Add(var3);
                model.Variables.Add(var4);
            }

            if (type == 3 && type <= 4)
            {
                var var5 = GetAttr(VariableType.Remark);
                model.Variables.Add(var5);
            }

            if (type == 4)
            {
                var var6 = GetAttr(VariableType.TimeRegion);
                model.Variables.Add(var6);
            }

            if (type == 5)
            {
                var var = GetAttr(VariableType.Title);
                model.Variables.Add(var);
            }

            if (type == 12)
            {
                model.Variables.Add(GetAttr(VariableType.CountDown));
            }

            return model;
        }

        private static Variable GetAttr(VariableType varType)
        {
            var model = new Variable() { Attributes = new List<Attribute>() };
            model.VarType = varType;
            switch (varType)
            {
                case VariableType.Title:
                case VariableType.SubTitle:
                case VariableType.Remark:
                case VariableType.TimeRegion:
                    model.Attributes.Add(new Attribute() { Name = "font-size", Value = "" });
                    model.Attributes.Add(new Attribute() { Name = "color", Value = "" });
                    model.Attributes.Add(new Attribute() { Name = "text-align", Value = "" });
                    break;

                default:
                    break;
            };

            return model;
        }

        public static List<Entity.PageBuild.Attribute> GetRowAttrs(bool hasMarginBetween=true)
        {
            var attrs = new List<Entity.PageBuild.Attribute>();
            var attr1 = new Entity.PageBuild.Attribute() {
                Name = "margin-top",
                Value = "1px"
            };
            var attr2 = new Entity.PageBuild.Attribute()
            {
                Name = "margin-left",
                Value = ""
            };
            var attr3 = new Entity.PageBuild.Attribute()
            {
                Name = "margin-between",
                Value = ""
            };
            attrs.Add(attr1);
            //attrs.Add(attr2);左右边距需求待定
            if (hasMarginBetween)
            {
                attrs.Add(attr3);
            }
            return attrs;
        }
        public static void SetImgConstraints(List<Block> blocks, List<ImgConstraint> imgCons)
        {
            int i = 0;
            foreach (var block in blocks)
            {
                if (block != null)
                {
                    var imgVar = block.Variables.FirstOrDefault(t => t.VarType == VariableType.Photo);
                    if (imgVar != null && i < imgCons.Count)
                    {
                        imgVar.ImgConstraint = imgCons[i];
                    }
                }
                i++;
            }
        }
    }
}
