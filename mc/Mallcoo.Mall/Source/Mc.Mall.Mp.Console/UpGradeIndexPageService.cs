using Mc.Mall.Entity;
using Mc.Mall.MP.Repository;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Mp.Console
{
    /// <summary>
    /// 批量更新页面管理数据
    /// </summary>
    public class UpGradeIndexPageService
    {
        private static IndexPageDraftRepo indexPageDraftRepo
        {
            get
            {
                return RepositoryContainer.Resolve<IndexPageDraftRepo>();
            }
        }

        public static async Task Start()
        {
            var mallIdList = new List<long>();
            // 查询需要批量刷数据的商场列表
            var refreshPageList = await indexPageDraftRepo.GetNeedRefreshPageListByMallIdList(mallIdList);
            if (refreshPageList != null && refreshPageList.Count > 0)
            {
                ////// 个人中心沿用之前都是放在微信中
                List<PageApplyPlatform> pageApplyList;
                foreach (var item in refreshPageList)
                {
                    pageApplyList = new List<PageApplyPlatform>();
                    var isHasAppID = false;
                    if (!string.IsNullOrEmpty(item.AppId))
                    {
                        isHasAppID = true;
                    }
                    pageApplyList.Add(new PageApplyPlatform()
                    {
                        AppID = string.IsNullOrEmpty(item.AppId) ? "" : item.AppId,
                        GUID = Mc.Util.GUDIHelper.GetBy32(),
                        OperatorID = item.UpdatorID,
                        OperateTime = item.UpdateTime,
                        Operator = item.Updator,
                        PageStatus = 0,
                        PageType = item.PageType,
                        PlatForm = isHasAppID ? Enum.PlatForm.WeixinMini : item.PlatForm
                    }); ;
                    await indexPageDraftRepo.ModifyRefreshPageIndex(pageId: item.ID, pageApplyPlatList: pageApplyList);
                }
               
            }

        }

    }
}
