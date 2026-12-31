using Mc.CatCoupon.API.ContractModel;
using Mc.CatCoupon.API.ContractModel.DTO;
using Mc.CatCoupon.API.Repository;
using Mc.CatCoupon.Entity;
using Mc.CatCoupon.Enum;
using Mc.CatCoupon.Util;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Driver;

namespace Mc.CatCoupon.API.Service
{
    /// <summary>
    /// 猫管家菜单服务
    /// </summary>
    [DependencyIoc(typeof(CatMenuService))]
    public class CatMenuService
    {
        #region 初始化

        private CatMenuRespository catMenu = GlobalAppContext.ServiceProvider.GetRequiredService<CatMenuRespository>();

        private CatMenuGroupRespository catMenuGroupResp = GlobalAppContext.ServiceProvider.GetRequiredService<CatMenuGroupRespository>();
        
        #endregion


        public async Task<APIResponse<MenuListModel>> GetMenuList(MenuListParam param)
        {
            APIResponse<MenuListModel> result = new APIResponse<MenuListModel>
            {
                Data = new MenuListModel() { },
                Message = ClientCode.APIClientCode.Success.Description()
            };
            var isNeedH5Channel = false;
            var isNeedMiniAppChannel = false;
            if (param.Channel == MenuChannel.None || param.Channel == MenuChannel.H5)
            {
                isNeedH5Channel = true;
            }
            else
            {
                isNeedMiniAppChannel = true;
            }
            var menuList = await catMenu.GetMenuList(isNeedH5Channel, isNeedMiniAppChannel);
            var menuGroupList = await catMenuGroupResp.GetList();

            var menuModelList = new List<MenuModel>();
            foreach(var menu in menuList)
            {

                var model = new MenuModel()
                {
                    ID = menu.ID,
                    Icon = menu.Icon,
                    MenuUrl = menu.MenuUrl,
                    MenuShowName = menu.MenuShowName,
                    CmsUserType = menu.CmsUserType,
                    SystemType = menu.SystemType,
                    PermissionName = menu.PermissionName,
                    PermissionSite = menu.PermissionSite,
                    MenuGroupId = menu.MenuGroupId,
                    Weight = menu.Weight,
                    PmsProductId = menu.PmsProductId,
                    MiniParams=new MiniParamsModel()
                };

                if (model.SystemType == SystemType.GotMini)
                {
                    model.MiniParams.AppId = menu?.MiniParams?.AppId;
                    model.MiniParams.ExtraData = menu?.MiniParams?.ExtraData;
                    model.MiniParams.Path = menu?.MiniParams?.Path;
                }
                menuModelList.Add(model);
            }

            var menuGroupModelList = new List<MenuGroupModel>();
            foreach (var menuGroup in menuGroupList)
            {
                menuGroupModelList.Add(new MenuGroupModel()
                {
                    ID = menuGroup.ID,
                    GroupName = menuGroup.GroupName,
                    Weight = menuGroup.Weight
                });
            }

            result.Data.MenuList = menuModelList;
            result.Data.MenuGroupList = menuGroupModelList;
            return result;
        }

        private int GetWeight(long groupId, List<CatMenuGroup> menuGroupList)
        {
            if (menuGroupList == null || menuGroupList.Count <= 0) return 0;
           var group =  menuGroupList.FirstOrDefault(x=> x.ID == groupId);
            if (group == null) return 0;
            return group.Weight;
        }
    }
}
