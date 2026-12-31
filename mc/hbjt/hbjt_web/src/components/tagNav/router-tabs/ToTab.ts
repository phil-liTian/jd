import { InnerRouteTabType } from '../typing';
import { Ref } from 'vue';
import { useRouter } from 'vue-router';
import { findPos, routeTabDataAndStatusPersist } from './UtilRouterTabs';

export function useToTab(

  tabArr: Ref<InnerRouteTabType[]>,
  curTab: Ref<string>,
  curTabIndex: Ref<number>,
) {
  function updateCurTabAndCurTabIndex(tabName: string) {
    const idx = findPos(tabName, tabArr.value);
    if (idx >= 0) {
      curTab.value = tabName;
      curTabIndex.value = idx;
      routeTabDataAndStatusPersist(
        curTab.value,
        curTabIndex.value,
        tabArr.value,
      );
      return tabArr.value[idx];
    }
  }

  const $router = useRouter();
  function onToTab(tabName: string) {
    const tabInfo = updateCurTabAndCurTabIndex(tabName);
    if (tabInfo) {
      $router.push(tabInfo.fullPath);
    }
  }
  return { updateCurTabAndCurTabIndex, onToTab };
}
