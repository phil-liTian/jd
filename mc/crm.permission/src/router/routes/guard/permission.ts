import NProgress from 'nprogress';
import { getToken } from '@u/auth';
import config from '@/utils/config';
import { useUserStoreWithOut } from '@s/modules/user';
import { ElMessage } from 'element-plus';
import checkPermission from '@u/checkPermission';

NProgress.configure({ showSpinner: false });

interface menuO {
  appId: string | any;
  siteId: number | any;
  groupId: number;
  subGroupId: number;
  mallId: number;
  shopId: number;
}

const menu_data: menuO = {
  appId: '7', // 商场层：5, 运营层4, 集团层15
  siteId: '', // 站点siteId
  groupId: 0, // 集团Id
  subGroupId: 0,
  mallId: 0,
  shopId: 0,
};

export function createPermission(router) {
  const {
    setMallId,
    getUserInfo,
    getPermission,
    getMenu,
    getBasic,
    getName: name,
    setAppId,
  } = useUserStoreWithOut();
  router.beforeEach(async (to, from, next) => {
    console.log('from', from);

    const { iMenus } = useUserStoreWithOut();
    NProgress.start();
    document.title = `${to.meta.title || ''} - 互动商场管理系统`;
    const hasToken = getToken();

    // 不区分大小写获取mallId参数
    const mallIdKey = Object.keys(to.query).find(key => key.toLowerCase() === 'mallid');
    const templateId = mallIdKey ? to.query[mallIdKey] : undefined;
    const mallId = Number(templateId);
    const permissions = to.meta.permission;

    menu_data.mallId = mallId;
    menu_data.siteId = to.meta.siteId;
    menu_data.groupId = to.query.mgroupID ? Number(to.query.mgroupID) : 0;
    if (to.meta.appId) {
      menu_data.appId = to.meta.appId;
    }

    setAppId(menu_data.appId);
    // 设置mallId
    setMallId(mallId);
    if (hasToken) {
      if (to.path === '/login') {
        next({ path: '/' });
        NProgress.done();
      } else {
        const hasMenu = iMenus[menu_data.appId];

        if (hasMenu) {
          if (permissions) {
            if (permissions.some((item: any) => checkPermission(item))) {
              next();
            } else {
              ElMessage.error('无访问权限');
              next(false);
            }
          } else {
            next();
          }
        } else {
          try {
            // 获取菜单
            getMenu(menu_data);

            if (!name) {
              // 获取用户信息
              getUserInfo();
              // 获取权限信息
              await getPermission({});
              mallId && (await getBasic({ MallID: mallId }));
            }

            if (permissions) {
              if (permissions.some((item: any) => checkPermission(item))) {
                next();
              } else {
                ElMessage.error('无访问权限');
                next(false);
              }
            } else {
              next();
            }
          } catch (error) {
            ElMessage.error(error || '出现错误了');
            location.href = `${config.HOME_URL}/a/passport/login?callbackUrl=${encodeURIComponent(location.href)}`;
            NProgress.done();
          }
        }
      }
      return;
    } else {
      location.href = `${config.HOME_URL}/a/passport/login?callbackUrl=${encodeURIComponent(location.href)}`;
    }

    next();
  });
}
