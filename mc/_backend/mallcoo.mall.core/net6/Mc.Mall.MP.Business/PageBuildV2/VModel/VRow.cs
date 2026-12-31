using Mc.Mall.Entity;
using Mc.Mall.Entity.PageBuild;
using Mc.Mall.MP.Repository;
using MongoDB.Bson;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.MP.Business.PageBuildV2
{
    public class VRow : VPageItem
    {
        public VRow(IPageItem pageItem, List<SysfunctionRes> sysResList, IBaseETRepo repo, long mallID, long userID, string userName, bool isPubModel) 
            :base(pageItem, sysResList, repo, mallID, userID, userName, isPubModel)
        {
        }
        protected override void ConvertPubModel()
        {
            PageItem = JsonConvert.DeserializeObject<Row>(JsonConvert.SerializeObject(PageItem));
        }
        protected override IPageItem SetData(IPageItem orgPageItem)
        {
            var orginModel = orgPageItem as Row;
            var model = PageItem as Row;

            orginModel.TemplateID = model.TemplateID;
            orginModel.TmplClass = model.TmplClass;
            orginModel.IsTextFloat = model.IsTextFloat;
            orginModel.Attributes = model.Attributes;
            orginModel.Blocks = model.Blocks;
            orginModel.AlignType = model.AlignType;
            orginModel.PublishState = model.PublishState;
            orginModel.TempHeight = model.TempHeight;

            return orginModel;
        }

        protected override List<ISysfunctionRes> GetResList()
        { 
            var model = PageItem as Row;

            var iResList = new List<ISysfunctionRes>();
            foreach (var block in model.Blocks)
            {
                if (block.Contents == null)
                {
                    continue;
                }

                var iContents = block.Contents.Select(t => t as ISysfunctionRes).ToList();
                iResList.AddRange(iContents);
            }
            return iResList;
        }

        protected override List<long> GetOrgResIDList(IPageItem orgPageItem)
        {
            var model = orgPageItem as Row;
            if (model == null)
            {
                return null;
            }

            var orginResIDList = new List<long>();
            if (model.Blocks != null)
            {
                foreach (var block in model.Blocks)
                {
                    if (block == null || block.Contents == null)
                    {
                        continue;
                    }
                    orginResIDList.AddRange(block.Contents.Select(t => t.SysfunctionResID).ToList());
                }
            }
            return orginResIDList;
        }
    }
}
