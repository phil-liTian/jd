import emitter from '../comm/Emitter';
import { onBeforeUnmount, Ref } from 'vue';
import {
  removeKeepAliveCache,
  removeKeepAliveCacheMutil,
} from '../router-view-keep-alive-wrapper/RemoveKeepAliveCache';
import { findPos, routeTabDataAndStatusPersist } from './UtilRouterTabs';
import { Router, useRouter } from 'vue-router';
import {

  RouteNameAndTabUK,
  TabNameProjectPromiseReslove,
  PromiseReslove,
  InnerRouteTabType,
} from '../typing';

const closeTabEvt = Symbol();
const closeCurTabEvt = Symbol();
const closeOtherTabEvt = Symbol();

export function closeTab(tabName: string) {
  return new Promise<void>((resolve, reject) => {
    const params: TabNameProjectPromiseReslove = {
      tabName,
      reject,
      resolve,
    };
    emitter.emit(closeTabEvt, params);
  });
}
export function closeCurTab() {
  return new Promise<void>((resolve, reject) => {
    const params: PromiseReslove = {
      reject,
      resolve,
    };
    emitter.emit(closeCurTabEvt, params);
  });
}

/**
 * 关闭当前页，并跳转到新页面
 * 注：仅剩1个tab页签，无法关闭当前页签
 * @param { router }
 * @param { to } 跳转到页面路由
 */
export function closePage(router: Router, to?: string) {
  closeCurTab().finally(() => {
    if (to) {
      router.replace(to);
    } else {
      router.push('/home');
    }
  })
}

export function closeOtherTab() {
  return new Promise<void>((resolve, reject) => {
    const params: PromiseReslove = {
      reject,
      resolve,
    };
    emitter.emit(closeOtherTabEvt, params);
  });
}
export function useTabRemove(
  tabArr: Ref<InnerRouteTabType[]>,
  curTab: Ref<string>,
  curTabIndex: Ref<number>,
) {
  /**
   * 根据tabName删除tab数据
   *
   * @param   {string}  tabName  [tabName description]
   *
   * @return  {InnerRouteTabType|void}  有返回数据，说明需要进行路由跳转
   */
  function onRemoveTab(tabName: string) {
    if (tabArr.value.length <= 1) {
      // 如果只剩最后一个tab了，则禁止关闭
      console.warn('至少要保持一个tab处于打开状态');
      return;
    }
    let idx = findPos(tabName, tabArr.value);

    if (idx >= 0) {
      // 清除keep-alive缓存
      const willDeletedTab = tabArr.value[idx];
      if (!willDeletedTab.closeAble) {
        // 当前tab是不可关闭的，直接返回
        return;
      }
      const tabUK = willDeletedTab.enableCompMutilTabMode
        ? willDeletedTab.tabName
        : undefined;
      removeKeepAliveCache({ routeName: willDeletedTab.routeName, tabUK });

      // 删除tab数据
      tabArr.value.splice(idx, 1);
      // 判断关闭的是否为当前活动中的tab
      if (willDeletedTab.tabName === curTab.value) {
        // 关闭的是当前活动中的tab，则可能需要进行路由切换
        let toTabData = tabArr.value[--idx];
        if (!toTabData) {
          toTabData = tabArr.value[++idx];
        } else {
          curTabIndex.value = idx;
        }
        if (toTabData) {
          curTabIndex.value = idx;
          curTab.value = toTabData.tabName;
          return toTabData;
        }
      } else {
        // 关闭的是非活动中的tab
        // 删除了tab数据，可能影响了curTabIndex,所以更新下curTabIndex
        idx = findPos(curTab.value, tabArr.value);
        curTabIndex.value = idx;
      }
      routeTabDataAndStatusPersist(
        curTab.value,
        curTabIndex.value,
        tabArr.value,
      );
    }
  }

  /**
   * 关闭其他标签
   */
  function onRemoveOtherTab() {
    const tabIndex = curTabIndex.value;
    if (tabIndex >= 0) {
      const curTabInfo = tabArr.value[tabIndex];
      if (!curTabInfo) {
        return;
      }
      // 获取将要关闭的tab
      const willDeletedTabArr = tabArr.value.filter(
        (item, idx) => idx !== tabIndex && item.closeAble,
      );
      // 保留无需关闭的tab
      tabArr.value = tabArr.value.filter(
        (item, idx) => idx === tabIndex || !item.closeAble,
      );

      const routeNameAndTabUKArr: RouteNameAndTabUK[] = [];
      willDeletedTabArr.forEach((willDeletedTab) => {
        const tabUK = willDeletedTab.enableCompMutilTabMode
          ? willDeletedTab.tabName
          : undefined;
        routeNameAndTabUKArr.push({
          routeName: willDeletedTab.routeName,
          tabUK,
        });
      });
      removeKeepAliveCacheMutil(routeNameAndTabUKArr);
    }
  }
  const $router = useRouter();

  function onRemoveTabWrapper(tabName: string) {
    const tabInfo = onRemoveTab(tabName);
    if (tabInfo) {
      $router.push(tabInfo.fullPath);
    }
  }

  function removeTabCallWrapper(_data: unknown) {
    const params = _data as TabNameProjectPromiseReslove;
    try {
      onRemoveTab(params.tabName);
      params.resolve();
    } catch (error) {
      params.reject(error);
    }
  }
  function removeCurTabCallWrapper(_data: unknown) {
    const params = _data as PromiseReslove;
    try {
      onRemoveTab(curTab.value);
      params.resolve();
    } catch (error) {
      params.reject(error);
    }
  }
  function removeOtherTabCallWrapper(_data: unknown) {
    const params = _data as PromiseReslove;
    try {
      onRemoveOtherTab();
      params.resolve();
    } catch (error) {
      params.reject(error);
    }
  }

  emitter.on(closeTabEvt, removeTabCallWrapper);
  emitter.on(closeCurTabEvt, removeCurTabCallWrapper);
  emitter.on(closeOtherTabEvt, removeOtherTabCallWrapper);
  onBeforeUnmount(() => {
    emitter.off(closeTabEvt, removeTabCallWrapper);
    emitter.off(closeCurTabEvt, removeCurTabCallWrapper);
    emitter.off(closeOtherTabEvt, removeOtherTabCallWrapper);
  });

  return { onRemoveTabWrapper, onRemoveOtherTab };
}
