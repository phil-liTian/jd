import { InnerRouteTabType, LocalStorageRouteTabData } from '../typing';

const ROUTE_TAB_DATA_LOCAL_STORAGE_KEY = '__routeTabData__';

const DEFAULT_INIT_DATA = { curTab: '', curTabIndex: 0, tabArr: [] };

export function getInitData(): LocalStorageRouteTabData {
  const jsonStr = localStorage.getItem(ROUTE_TAB_DATA_LOCAL_STORAGE_KEY);
  let localStorageRouteTabData: LocalStorageRouteTabData = DEFAULT_INIT_DATA;
  try {
    localStorageRouteTabData = jsonStr
      ? JSON.parse(jsonStr)
      : { editableTab: '', tabArr: [] };
    if (!localStorageRouteTabData) {
      localStorageRouteTabData = {} as LocalStorageRouteTabData;
    }
    if (!localStorageRouteTabData.curTabIndex) {
      localStorageRouteTabData.curTabIndex = 0;
    }
    if (!localStorageRouteTabData.curTab) {
      localStorageRouteTabData.curTab = '';
    }
    if (!localStorageRouteTabData.tabArr) {
      localStorageRouteTabData.tabArr = [];
    }
  } catch (error) {
    console.warn(
      `从localStorage的[${ROUTE_TAB_DATA_LOCAL_STORAGE_KEY}]中，读取路由tab初始化数据发生异常`,
      error,
    );
    localStorageRouteTabData = DEFAULT_INIT_DATA;
  }
  return localStorageRouteTabData;
}

/**
 * tab数据和状态存储到localstorage中
 */
export function routeTabDataAndStatusPersist(
  curTab: string,
  curTabIndex: number,
  tabArr: InnerRouteTabType[],
) {
  const localStorageRouteTabData: LocalStorageRouteTabData = {
    tabArr,
    curTabIndex,
    curTab,
  };
  localStorage.setItem(
    ROUTE_TAB_DATA_LOCAL_STORAGE_KEY,
    JSON.stringify(localStorageRouteTabData),
  );
}

export function clearLocalStorageRouteTabData() {
  localStorage.removeItem(ROUTE_TAB_DATA_LOCAL_STORAGE_KEY);
}

/**
 * 查找routeName在tabArr中的位置
 *
 * @param   {string}  tabName  [tabName description]
 *
 * @return  {[type]}             [return description]
 */
export function findPos(tabName: string, tabArr: InnerRouteTabType[]) {
  return tabArr.findIndex((item) => item.tabName === tabName);
}
