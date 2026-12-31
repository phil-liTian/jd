import { Md5 } from 'ts-md5';
import emitter from '../comm/Emitter';
import { onBeforeUnmount, Ref, ShallowRef } from 'vue';
import {
  LocationQuery,
  onBeforeRouteUpdate,
  RouteLocationNamedRaw,
  RouteLocationNormalized,
  useRoute,
  useRouter,
} from 'vue-router';
import {
  getCompNameFromRouteLocationNormalizedCacheWrapper,
  getTabUkFromQuery,
  isEnableCompMutilTabMode,
  QUERY_PARAM_NAME_COMP_MUTIL_TAB,
  QUERY_PARAM_NAME_TAB_UK,
} from '../comm/Utils';
import { removeKeepAliveCache } from '../router-view-keep-alive-wrapper/RemoveKeepAliveCache';
import { refreshRoute } from '../router-view-keep-alive-wrapper/RefreshKeepAlive';
import { findPos } from './UtilRouterTabs';
import { useToTab } from './ToTab';
import {
  NewTabParam,
  NewTabParamPromise,
  CompNameAndRouteName,
  InnerRouteTabType,
  RouteTabType,
  OpenTabMode,
} from '../typing';

const openTabEvt = Symbol();
/**
 * 供外部调用
 */
export function useOpenTabAndPush() {
  const $router = useRouter();

  function openTabAndPush(to: RouteLocationNamedRaw, tabParam: NewTabParam) {
    const routeName = to.name;
    if (!routeName) {
      throw new Error('必须指定name');
    }
    // 第一次构造是为了获取未修改前的fullPath
    let toRouteLocation = $router.resolve(to, $router.currentRoute.value);
    if (tabParam.enableCompMutilTabMode) {
      if (!to.query) {
        to.query = {};
      }
      to.query[QUERY_PARAM_NAME_COMP_MUTIL_TAB] = 'true';
      to.query[QUERY_PARAM_NAME_TAB_UK] = Md5.hashStr(toRouteLocation.fullPath);
    }
    // 第二次构造是为了让query参数包含新增加的参数
    toRouteLocation = $router.resolve(to, $router.currentRoute.value);
    return new Promise<void>((resolve, reject) => {
      const params: NewTabParamPromise = {
        ...tabParam,
        resolve,
        reject,
        toRouteLocation,
        routeName: routeName.toString(),
      };
      emitter.emit(openTabEvt, params);
    }).then(() => $router.push(to));
  }
  return { openTabAndPush };

}

export function useCustomOnBeforeRouteUpdate(
  curTab: Ref<string>,
  curTabIndex: Ref<number>,
  tabArr: Ref<InnerRouteTabType[]>,
  routeNameCompNameCacheMap: ShallowRef<Map<string, CompNameAndRouteName>>,
  tabDatas: Ref<RouteTabType[]>,
) {
  const { updateCurTabAndCurTabIndex } = useToTab(tabArr, curTab, curTabIndex);

  function findTabTitle(routeName: string, ignoreNotFound = false) {
    if (!routeName) {
      return;
    }
    const _tabDatas = tabDatas.value;
    const item = _tabDatas.find((item) => item.routeName === routeName);
    if (ignoreNotFound && !item) {
      return;
    }
    if (!item) {
      throw new Error('无法根据路由名找到title配置');
    }
    return item.title;
  }

  async function addOrUpdateTabInfoWrapper(route: RouteLocationNormalized) {
    const tabTitle = findTabTitle(route.name as string, true);
    if (!tabTitle) return;

    const routeNameCompName = await getCompNameFromRouteLocationNormalizedCacheWrapper(
      route,
      routeNameCompNameCacheMap.value,
    );
    if (!routeNameCompName) return;

    const { tabName, oldFullPath } = await addOrUpdateTabInfo(
      route.fullPath,
      route.query,
      routeNameCompName,
      tabTitle,
    );
    updateCurTabAndCurTabIndex(tabName);
    // console.log('tab(new vs old)', route.name, route.fullPath, oldFullPath);
    if (routeNameCompName.keepAlive && route.fullPath !== oldFullPath && oldFullPath) { // bug-53522, 页面缓存，但fullPath不一致，强制刷新
      refreshRoute();
    }
  }

  const $route = useRoute();
  addOrUpdateTabInfoWrapper($route);


  watch($route, async (val, old) => {
    await addOrUpdateTabInfoWrapper(val);

  })
  onBeforeRouteUpdate(async (to) => {
    // console.log('onBeforeRouteUpdate');
    // await addOrUpdateTabInfoWrapper(to);
  });

  /**
   * 更新或添加tab
   *
   * @return  {string}  最新的tabName. tabName有两种，一种是路由名，一种是tabUK
   */
  async function addOrUpdateTabInfo(
    routeFullPath: string,
    routeQuery: LocationQuery,
    routeNameCompName: CompNameAndRouteName,
    title: string,
    openTabMode: OpenTabMode = 'AppendLast',
  ) {
    const enableCompMutilTabMode = isEnableCompMutilTabMode(routeQuery);
    let tmpCurTab = routeNameCompName.routeName;
    if (enableCompMutilTabMode) {
      // 启用了同一组件多标签模式，则curTab值为query的tabUK
      tmpCurTab = getTabUkFromQuery(routeQuery);
    }
    const _tabArr = tabArr.value;
    const tmpCurTabIdx = findPos(tmpCurTab, _tabArr);
    if (tmpCurTabIdx >= 0) {
      // tab已存在, 更新 fullPath
      const oldFullPath = _tabArr[tmpCurTabIdx].fullPath
      _tabArr[tmpCurTabIdx].fullPath = routeFullPath;
      _tabArr[tmpCurTabIdx].closeAble = routeNameCompName.closeAble;
      _tabArr[tmpCurTabIdx].keepAlive = routeNameCompName.keepAlive;
      return { tabName: tmpCurTab, oldFullPath };
    }

    const tabInfo = buildInnerRouteTabType(
      title,
      routeNameCompName,
      enableCompMutilTabMode,
      routeFullPath,
      routeQuery,
    );
    switch (openTabMode) {
      case 'AppendLast': {
        tabArr.value.push(tabInfo);
        break;
      }
      case 'AppendNext': {
        addTabAppendNext(curTabIndex.value, tabInfo);
        break;
      }
      case 'ReplaceCur': {
        await addTabReplaceCur(curTabIndex.value, tabInfo);
        break;
      }
    }
    return { tabName: tabInfo.tabName, oldFullPath: '' };
  }

  async function addTabReplaceCur(
    _curTabIndex: number,
    tabInfo: InnerRouteTabType,
  ) {
    const tmpTabArr: InnerRouteTabType[] = [];

    // 获取旧tab数据
    const oldCurTab = tabArr.value[_curTabIndex];
    tabArr.value.forEach((item, idx) => {
      if (idx === _curTabIndex) {
        // 替换当前位置的tab数据
        tmpTabArr.push(tabInfo);
      } else {
        tmpTabArr.push(item);
      }
    });

    tabArr.value = tmpTabArr;

    if (oldCurTab) {
      // 删除旧tab的keep-alive缓存
      const tabUK = oldCurTab.enableCompMutilTabMode
        ? oldCurTab.tabName
        : undefined;
      await removeKeepAliveCache({ routeName: oldCurTab.routeName, tabUK });
    }
  }

  function addTabAppendNext(_curTabIndex: number, tabInfo: InnerRouteTabType) {
    const tmpTabArr: InnerRouteTabType[] = [];

    tabArr.value.forEach((item, idx) => {
      tmpTabArr.push(item);
      if (idx === _curTabIndex) {
        // 在当前位置的下一个位置插入
        tmpTabArr.push(tabInfo);
      }
    });

    tabArr.value = tmpTabArr;
  }

  function buildInnerRouteTabType(
    title: string,
    routeNameCompName: CompNameAndRouteName,
    enableCompMutilTabMode: boolean,
    routeFullPath: string,
    routeQuery: LocationQuery,
  ): InnerRouteTabType {
    return {
      title,
      routeName: routeNameCompName.routeName,
      tabName: enableCompMutilTabMode
        ? getTabUkFromQuery(routeQuery)
        : routeNameCompName.routeName,
      closeAble: routeNameCompName.closeAble,
      keepAlive: routeNameCompName.keepAlive,
      enableCompMutilTabMode,
      fullPath: routeFullPath,
    };
  }

  async function openTabEvtCall(params: NewTabParamPromise) {
    const tabTitle = params.title
      ? params.title
      : findTabTitle(params.routeName);
    if (!tabTitle) {
      return;
    }

    const { toRouteLocation } = params;
    const routeNameCompName = await getCompNameFromRouteLocationNormalizedCacheWrapper(
      toRouteLocation,
      routeNameCompNameCacheMap.value,
    );
    if (routeNameCompName) {
      const { tabName, oldFullPath } = await addOrUpdateTabInfo(
        toRouteLocation.fullPath,
        toRouteLocation.query,
        routeNameCompName,
        tabTitle,
        params.openTabMode,
      );
      const pos = findPos(tabName, tabArr.value);
      if (pos >= 0) {
        if (tabArr.value[pos]) {
          tabArr.value[pos].title = tabTitle;
        }
      }
      return tabName;
    }
  }
  async function openTabEvtCallWrapper(_data: unknown) {
    const params = _data as NewTabParamPromise;
    try {
      await openTabEvtCall(params);
      params.resolve();
    } catch (error) {
      params.reject(error);
    }
  }
  emitter.on(openTabEvt, openTabEvtCallWrapper);

  onBeforeUnmount(() => {
    emitter.off(openTabEvt, openTabEvtCallWrapper);
  });
}
