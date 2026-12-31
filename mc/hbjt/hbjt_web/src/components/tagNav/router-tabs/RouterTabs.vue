<script setup lang="ts">
import { EpPropMergeType } from 'element-plus/es/utils';
import { useTabRemove } from './RemoveTab';
import { getInitData } from './UtilRouterTabs';
import { useCustomOnBeforeRouteUpdate } from './AddTab';
import { refreshRoute } from '../router-view-keep-alive-wrapper/RefreshKeepAlive';
import { useToTab } from './ToTab';
import {
  CompNameAndRouteName,
  InnerRouteTabType,
  RouteTabType,
} from '../typing';

export type TitleI18nConvertMethod = (title: string) => string

const props = withDefaults(
  defineProps<{
    /**
     * tab数据
     */
    tabDatas?: RouteTabType[]
    titleI18nConvertMethod?: TitleI18nConvertMethod
    /**
     * 是否启用右侧的工具条
     */
    enableToolBar?: boolean
    /**
     * 卡片风格
     */
    type?:
      | EpPropMergeType<StringConstructor, '' | 'card' | 'border-card', unknown>
      | undefined
  }>(),
  {
    tabDatas: () => [],
    enableToolBar: true,
    type: '',
    titleI18nConvertMethod: (title: string) => title,
  },
);

const { tabDatas } = toRefs(props);


const initData = getInitData();

/**
 * 当前已打开的tab数组
 *
 * @var {[type]}
 */
const tabArr = ref<InnerRouteTabType[]>(initData.tabArr);

/**
 * 当前tab的路由名
 *
 * @var {[type]}
 */
const curTab = ref<string>(initData.curTab);
/**
 * 当前tab在tabArr中的索引位置
 */
const curTabIndex = ref<number>(initData.curTabIndex);
/**
 * 打开的标签数量
 */
const opendTabCount = computed<number>(() => tabArr.value.length);

/**
 * key为路由名
 */
const routeNameCompNameCacheMap = shallowRef<Map<string, CompNameAndRouteName>>(
  new Map<string, CompNameAndRouteName>(),
);

useCustomOnBeforeRouteUpdate(
  curTab,
  curTabIndex,
  tabArr,
  routeNameCompNameCacheMap,
  tabDatas,
);
const { onRemoveTabWrapper, onRemoveOtherTab } = useTabRemove(
  tabArr,
  curTab,
  curTabIndex,
);

const { onToTab } = useToTab(tabArr, curTab, curTabIndex);
const scroll = ref('none');

function onRefresh() {
  refreshRoute();
}
function getScrollDirections() {
  // 父级容器
  const element = document.querySelector('.navs') as any;
  // 父级容器实际长度
  const scrollWidth = element.scrollWidth;
  // 父级容器展示长度
  const clientWidth = element.clientWidth;
  // 出现滚动时
  if (scrollWidth > clientWidth) {
    // 是否在左侧尽头
    const scrollLeft = element.scrollLeft;
    // 是否在右侧尽头
    const scrollRight = scrollWidth - clientWidth - scrollLeft;
    // 20是个安全距离避免页面抖动；严格意义上应为0；
    if (scrollLeft > 20 && scrollRight > 20) {
      scroll.value = 'both'
    } else if (scrollLeft > 20) {
      scroll.value = 'left'
    } else if (scrollRight > 20) {
      scroll.value = 'right'
    }
  } else {
    // 当scrollLeft，scrollRight均小于阈值时 未出现滚动
    scroll.value = 'none'
  }
}
onMounted(() => {
  const element = document.querySelector('.navs') as any;
  // 初始化需要执行一边计算是否滚动
  getScrollDirections()
  // 滚动后重新计算
  element.addEventListener('scroll', () => getScrollDirections())
  // 窗口大小改变后重新计算
  window.addEventListener('resize', () => getScrollDirections())
});
const route = useRoute() as any;
// 监听路由 当路由变化处理滚动条状态
watch(route, async (val: { name: string }) => {
  const element = document.querySelector('.navs') as any;
  if (element) {
    // 父级容器滚动长度
    const scrollWidth = element.scrollWidth;
    // 获取铆点;由于根据name插入的铆点，需替换无法解析字符"/"
    const currentTabIdName = `#id_${val.name}`.replace('/', '');
    // 获取当前routeName所对应的dom
    const currentTabDom =  document.querySelector(currentTabIdName) as any;
    // 计算滚动长度的平均值；用于判断该向左还是向右
    const scrollWidthArg = scrollWidth / 2;
    // 需滚动的长度；为正向右；为负向左滚动
    let left: number;
    if (currentTabDom) {
      if (currentTabDom.offsetLeft > scrollWidthArg) {
        left = currentTabDom.offsetLeft
      } else {
        left = -currentTabDom.offsetLeft
      }
    } else {
      // 当routeName 不存在新增时，需移动至末尾；
      // TODO: bug：无法移动至右侧尽头；
      // 原因: 与右侧箭头计算冲突；时间问题待定；
      left = scrollWidth
    }
    setTimeout(() => {
      element.scrollTo({
        left,
        behavior: 'smooth'
      })
      // 路由改变tab栏长度变化；需重新计算；
      // 由于自动滚动同样涉及上述问题，故setTimeout有个缓冲时间
      getScrollDirections()
    }, 200)
  }
})

const handleMove = (d: string) => {
  const element = document.querySelector('.navs') as any;
  if (d === 'l') {
    element.scrollLeft -= 70
  } else {
    element.scrollLeft += 70
  }
}
</script>

<template>
  <div class="RouteTabs-layout">
    <div class="RouteTabs-layout-left">
      <transition>
        <div class="nav-arrow" v-if="scroll === 'both' || scroll === 'left'" @click="handleMove('l')">
          <el-icon><ArrowLeft /></el-icon>
        </div>
      </transition>
      <div class="navs">
        <div
          class="nav"
          v-for="item in tabArr"
          :class="curTab === item.title && 'active'"
          :key="`${item.tabName}`"
          :id="`id_${item.tabName.replace('/', '')}`"
          @click="onToTab(item.tabName)"
        >
          <span>{{props.titleI18nConvertMethod(item.title)}}</span>
          <el-icon
            class="tag-icon"
            v-if="item.closeAble && tabArr.length > 1"
            @click.prevent="onRemoveTabWrapper(item.tabName)">
            <close />
          </el-icon>
        </div>
      </div>
      <div class="nav-arrow" v-if="scroll === 'both' || scroll === 'right'" @click="handleMove('r')">
        <el-icon><ArrowRight /></el-icon>
      </div>
    </div>
    <div v-if="enableToolBar" class="RouteTabs-layout-right">
      <div class="o-RouteTabsOptItem" @click="onRefresh">
        <el-tooltip
          effect="dark"
          content="刷新"
          placement="bottom"
        >
          <el-icon size="large"><Refresh /></el-icon>
        </el-tooltip>

      </div>
      <div class="o-RouteTabsOptItem" >
        <el-dropdown>
          <div class="el-dropdown-link">
            <el-space>
              <el-icon size="large"><CircleClose /></el-icon>
            </el-space>
          </div>
          <template #dropdown>
            <el-dropdown-menu>
              <el-dropdown-item @click="onRemoveTabWrapper(curTab)">
                关闭当前窗口
              </el-dropdown-item>
              <el-dropdown-item  @click="onRemoveOtherTab">
                关闭其他窗口
              </el-dropdown-item>
            </el-dropdown-menu>
          </template>
        </el-dropdown>
      </div>
    </div>
    <!--      <el-tabs-->
    <!--        v-model="curTab"-->
    <!--        :type="type"-->
    <!--        size="small"-->
    <!--        @tab-remove="tabName => onRemoveTabWrapper(tabName)"-->
    <!--        @tab-click="params => onToTab(params.paneName)"-->
    <!--      >-->
    <!--        <template v-if="!$slots.label">-->
    <!--          <el-tab-pane-->
    <!--            v-for="item in tabArr"-->
    <!--            :key="`${item.tabName}`"-->
    <!--            :label="props.titleI18nConvertMethod(item.title)"-->
    <!--            :name="item.tabName"-->
    <!--            :closable="item.closeAble && tabArr.length > 1"-->
    <!--          />-->
    <!--        </template>-->
    <!--        <template v-else>-->
    <!--          <el-tab-pane-->
    <!--            v-for="item in tabArr"-->
    <!--            :key="item.tabName"-->
    <!--            :name="item.tabName"-->
    <!--          >-->
    <!--            <template #label>-->
    <!--              <slot-->
    <!--                name="label"-->
    <!--                :item="item"-->
    <!--                :close-current-tab="() => onRemoveTabWrapper(item.tabName)"-->
    <!--                :cur-tab="curTab"-->
    <!--                :opend-tab-count="opendTabCount"-->
    <!--              />-->

    <!--            </template>-->
    <!--          </el-tab-pane>-->
    <!--        </template>-->
    <!--      </el-tabs>-->
  </div>
</template>

<style lang="scss" scoped>
.RouteTabs-layout {
  display: flex;
  background: var(--lz-header-bg-color);
  .o-RouteTabsOptItem {
    display: flex;
    align-items: center;
    padding: 0 5px;
    cursor: pointer;
  }
  &-left {
    display: flex;
    align-items: center;
    .navs {
      display: flex;
      font-size: 12px;
      overflow-x: scroll;
      //margin-bottom: -2px;
      //margin-top: 2px;
      &::-webkit-scrollbar {
        height: 4px;
        margin-top: 2px;
        display: none;
      }
      // 滚动条轨道
      &::-webkit-scrollbar-track {
        background-color: var(--el-bg-color);
      }
      // 滚动条滑块
      &::-webkit-scrollbar-thumb {
        background-color: $primary-color;
        border-radius: 3px;
      }
      .nav {
        display: flex;
        align-items: center;
        padding:5px 25px 5px 15px;
        border: 1px solid var(--el-border-color);
        color: var(--el-text-color);
        position: relative;
        cursor: pointer;
        flex-shrink: 0;

        &:not(:last-child) {
          margin-right: 5px;
        }

        &span{
          width: 150px;
        }
        &:hover{
          .tag-icon {
            display: block;
            margin-right: 5px;
          }
        }
        .tag-icon {
          font-size: 10px;
          position: absolute;
          right: 3px;
          cursor: pointer;
          margin-right: 5px;
          display: none;
        }
      }
      .nav.active {
        color: white;
        background: var(--el-color-primary);
        font-weight: 500;
        .tag-icon {
          display: block;
        }
      }
    }


    .nav-arrow {
      display: flex;
      align-items: center;
      justify-content: center;
      padding: 5px;
      border: 1px solid var(--el-border-color);
      cursor: pointer;
      margin: 0 5px;

      &:hover {
        background: var(--el-color-primary);
        color: white;
      }
    }
    flex: 1;
    width: 0;
  }
  &-right {
    flex-shrink: 0;
    display: flex;
    position: relative;
  }
}
</style>
