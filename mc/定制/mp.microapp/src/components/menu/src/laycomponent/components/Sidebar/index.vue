<template>
  <div>
    <div class="primary-menu" v-if="sysInfo.sysMenuType == 2">
      <div class="menu-logo">
        <img src="@/components/menu/src/assets/logo.png" class="logo-img" />
      </div>
      <div class="menu-container">
        <a
          class="menu-item"
          v-for="(item, index) in menus"
          :key="item.id"
          :class="odata.changeIndex == index ? 'menuactive' : ''"
          :target="TargetOption[item.target]"
          :href="item.menuType && item.menuType == 1 && item.url ? item.url : 'javascript:void(0)'"
          @click="firstClickHandle(index, item)"
        >
          <span
            class="menu-icon iconfont"
            :class="odata.icons[item.GroupID]"
            :style="
              odata.changeIndex == index
                ? `background:url(${
                    (item.icon && formatImgUrl(item.icon)) || ''
                  }) left center/auto 90% no-repeat`
                : `background:url(${
                    (item.icon && formatImgUrl(item.icon)) || ''
                  }) right center/auto 90% no-repeat`
            "
          ></span>
          <span class="menu-txt">{{ item.name }}</span>
        </a>
      </div>
    </div>

    <div class="has-logo">
      <span
        @click="menuHandle"
        class="menu-svg flex_icons"
        style="position: absolute; right: -28px"
      >
        <i v-if="sidebar.opened" class="iconfont icontoggle-left"></i>
        <i v-else class="iconfont icontoggle-right"></i>
        <!-- <el-icon v-if="sidebar.opened">
          <Fold />
        </el-icon>
        <el-icon v-else>
          <Expand />
        </el-icon> -->
      </span>
      <div class="c-sidebar-logo-container">
        <a class="sidebar-logo-link">
          <img
            src="@/components/menu/src/assets/logo.png"
            class="nameicon"
            style="width: 140px"
            @click="toWorkbench"
          />
        </a>
      </div>
      <div style="height: 100%" class="c-sidebar-left-container" ref="curBar">
        <el-scrollbar
          wrap-class="scrollbar-wrapper"
          :class="sysInfo.sysMenuType != 2 ? 'scrollbar-wrapperone' : ''"
        >
          <el-menu
            :default-active="odata.activeMenu"
            class="ec-menu-vertical-demo"
            v-if="odata.sideMen?.length"
            :collapse-transition="false"
          >
            <template v-for="(item, idx) in odata.sideMen" :key="idx">
              <el-sub-menu
                :index="`${idx}`"
                :key="`${idx}_one`"
                :show-timeout="0"
                :hide-timeout="0"
                v-if="item.childMenuList && item.childMenuList.length"
                @click="setTopHighlight(`${idx}_one`)"
                :class="{ istophighlignt: istophighlignt === `${idx}_one`, one_li: true }"
              >
                <template #title>
                  <i class="one_i iconfont" :class="odata.icons[item.name]"></i>
                  <span>{{ item.name }}</span>
                </template>
                <template v-for="(subitem, subIdx) in item.childMenuList" :key="subIdx">
                  <el-sub-menu
                    v-if="subitem.childMenuList && subitem.childMenuList.length"
                    :key="`${subIdx}_two`"
                    :index="`${idx}-${subIdx}`"
                    :show-timeout="0"
                    :hide-timeout="0"
                    class="child-sub-menus is-opacity"
                  >
                    <template v-for="(lastitem, lastidx) in subitem.childMenuList">
                      <el-sub-menu
                        v-if="lastitem.childMenuList && lastitem.childMenuList.length"
                        :key="`${lastidx}_three`"
                        :index="`${idx}-${subIdx}-${lastidx}`"
                        :show-timeout="0"
                        :hide-timeout="0"
                        class="child-sub-menus child2-sub-menus"
                      >
                        <template #title>
                          <el-icon size="12px">
                            <CaretRight />
                          </el-icon>
                          <span>{{ lastitem.name }}</span>
                        </template>
                        <template v-for="(fourItem, fouridx) in lastitem.childMenuList">
                          <Link
                            v-if="!isNotExternal(menuidentify, fourItem.url)"
                            :key="`${fouridx}_four`"
                            :ckey="`${fouridx}_four`"
                            :index="fourItem.name"
                            :item="fourItem"
                          />
                          <Item
                            v-else-if="isNotExternal(menuidentify, fourItem.url)"
                            :key="`${fouridx}_four`"
                            :ckey="`${fouridx}_four`"
                            :index="fourItem.name"
                            :item="fourItem"
                            @click="handleSelect(fourItem)"
                          />
                        </template>
                      </el-sub-menu>

                      <Link
                        v-else-if="!isNotExternal(menuidentify, lastitem.url)"
                        :key="`${lastidx}_three`"
                        :ckey="`${lastidx}_three`"
                        :index="lastitem.name"
                        :item="lastitem"
                      />
                      <Item
                        v-else-if="isNotExternal(menuidentify, lastitem.url)"
                        :key="`${lastidx}_three`"
                        :ckey="`${lastidx}_three`"
                        :index="lastitem.name"
                        :item="lastitem"
                        @click="handleSelect(lastitem)"
                      />
                    </template>
                    <template #title>
                      <el-icon size="12px">
                        <CaretRight />
                      </el-icon>
                      <span>{{ subitem.name }}</span>
                    </template>
                  </el-sub-menu>
                  <Link
                    v-else-if="!isNotExternal(menuidentify, subitem.url)"
                    :key="`${subIdx}_two`"
                    :ckey="`${subIdx}_two`"
                    :index="subitem.name"
                    :item="subitem"
                  />
                  <Item
                    v-else-if="isNotExternal(menuidentify, subitem.url)"
                    :key="`${subIdx}_two`"
                    :ckey="`${subIdx}_two`"
                    :index="subitem.name"
                    :item="subitem"
                    @click="handleSelect(subitem)"
                  />
                </template>
              </el-sub-menu>
              <Link
                v-else-if="!isNotExternal(menuidentify, item.url)"
                :key="`${idx}_one`"
                :ckey="`${idx}_one`"
                :index="item.name"
                :item="item"
                @click="setTopHighlight(`${idx}_one`)"
                :istophighlignt="istophighlignt === `${idx}_one`"
                :iconName="odata.icons[item.name]"
              />
              <Item
                v-else-if="isNotExternal(menuidentify, item.url)"
                :key="`${idx}_one`"
                :ckey="`${idx}_one`"
                :index="item.name"
                :item="item"
                @click="handleSelect(item)"
              />
            </template>
          </el-menu>
        </el-scrollbar>
      </div>
    </div>
  </div>
</template>

<script lang="ts">
import { computed, defineComponent, toRefs, reactive, nextTick, onMounted, watch, ref } from 'vue'
import { useStore } from 'vuex'
import Item from './item.vue'
import Link from './link.vue'
import { useRoute, useRouter } from 'vue-router'
import { formatImgUrl, isNotExternal, TargetOption } from '../../../utils/index'
import { CaretRight, Fold, Expand } from '@element-plus/icons-vue'
import config from '@/utils/config'

export default defineComponent({
  components: {
    Item,
    Link,
    CaretRight,
    Fold,
    Expand,
  },
  props: {
    menuidentify: {
      type: String,
      default: '/a/console/',
    },
    homeUrl: {
      type: String,
      default: '/a/home/mall/index',
    },
    isGo: {
      type: Array,
      default: () => ['首页'],
    },
    logoText: {
      type: String,
      default: '运营平台',
    },
  },
  setup(props) {
    let store = useStore()
    const route = useRoute()
    const router = useRouter()

    let { menuidentify } = toRefs(props)

    let sidebar = computed(() => store.getters.sidebar)
    let mallInfo = computed(() => ({ ...store.getters.mallInfo }))
    const logo = mallInfo.value.MallLogo || mallInfo.value.logo
    mallInfo.value.MallLogo = logo && formatImgUrl(logo, 42, 42)

    let siteId = computed(() => store.getters.siteId)
    let routes_map = computed(() => store.getters.routes_map)
    let appId = computed(() => store.getters.appId)

    let isCollapse = computed(() => sidebar.value.opened)

    let sysInfo = computed(() => store.getters.sysInfo)
    let menus = computed(() => store.state.user.menus[appId.value])

    function findFirstUrl(arr) {
      for (const obj of arr) {
        if (obj.url) {
          return obj
        }
        if (Array.isArray(obj.childMenuList)) {
          const findItem = findFirstUrl(obj.childMenuList)
          if (findItem) {
            return findItem
          }
        }
      }
      return null
    }
    const findFirstItem = findFirstUrl(menus.value)
    const toWorkbench = () => {
      location.href = `${config.local}a/console/org/workbench`
    }

    let odata: any = reactive({
      logo: 'https://i1.mallcoo.cn//sp_mall/6fi2j86d-a007-472a-873c-5eb14b4403c1_500x1_3_0_0.png',
      sideMen: [],
      sideChangeMen: [],
      changeIndex: siteId.value || 1,
      isShowSideChangeMen: false,
      activeMenu: '',
      oldActiveMenu: '',
      icons: {
        数据看板: 'iconkanban',
        数据分析: 'iconshujufenxi',
        标签分群: 'iconbiaoqian',
        智能运营: 'iconyingxiao-',
        数据中心: 'iconshujuzhongxin',
        基础管理: 'iconjichuguanli',
      },
      keyNum: 0,
    })

    const findRoute = (url: string) => {
      let list = routes_map.value
      let item = list.find((i: any) => {
        return url && url.includes(i.path)
      })
      return item
    }

    const getCustomRule = (item, urls) => {
      // ims部分路由单独处理
      if (urls.includes('/ims/v2')) {
        const locationQuerys = getQueryParams()
        const atype = locationQuerys.atype
        if (atype !== undefined) {
          if (atype === '4') {
            // 规则引擎
            return item.url?.includes('/marketingPlan/ruleList')
          } else if (atype === '11') {
            // 运营管家
            return item.url?.includes('/marketingPlan/noticeList')
          } else if (atype === '5' || atype === '6') {
            // 营销插件-规/则5|营销6
            return item.url?.includes('/marketingPlan/pluginList')
          } else {
            // 默认
            return true
          }
        } else {
          return (
            !item.url?.includes('/marketingPlan/ruleList') &&
            !item.url?.includes('/marketingPlan/noticeList') &&
            !item.url?.includes('/marketingPlan/pluginList')
          )
        }
      }
      // 其他路由
      const isHasQueryActor = urls.includes('attribute') && urls.includes('actor=')
      let isSameActor = false
      if (isHasQueryActor) {
        const locationQuerys = getQueryParams()
        const locationQuerys2 = getQueryParams(urls)
        isSameActor = locationQuerys['actor'] == locationQuerys2['actor']
      }
      return !isHasQueryActor || isSameActor
    }

    // 从地址栏获取URL和菜单配置中的关联菜单字段做匹配
    const getMatchMenuByUrl = (pathname: string, arr: any[], i = 0) => {
      arr.forEach((item, index) => {
        item.index = `${i}-${index}`
        if (item.childMenuList?.length) {
          getMatchMenuByUrl(pathname, item.childMenuList, item.index)
        } else {
          // 是叶子节点
          let urls = item.url
          if (item.childUrlList?.length) {
            urls += item.childUrlList.toString()
          }

          // 匹配URLpathname
          const isMatchURL =
            urls &&
            urls
              .replace(/\{mallID\}/g, store.getters.mallId)
              .toLocaleLowerCase()
              .includes(pathname.toLocaleLowerCase())

          // 匹配自定义规则
          const isMatchCustomRule = getCustomRule(item, urls)

          if (isMatchURL && isMatchCustomRule) {
            odata.activeMenu = item.name
            odata.oldActiveMenu = item.name
            setTopHighlight(item.index.split('-')[1] + '_one')
          }
        }
      })
    }

    const getSideMenu = async (type?: string, url?: string, title?: string) => {
      // 修复点击其他外链菜单高亮项重置
      if (type == 'reset') {
        odata.sideMen = []
      }

      let menus = store.state.user.menus[appId.value]

      let pathname = window.location.pathname.substr(1)
      if (pathname.includes('/console/')) {
        pathname = pathname.split('/console/')[1]
      }
      if (menus?.length) {
        getMatchMenuByUrl(pathname, menus)
      }

      if (url) {
        odata.activeMenu = title as string
        odata.oldActiveMenu = title as string
      }
      // 项目下读二级菜单
      if (sysInfo.value.sysMenuType == 2) {
        let siteID = 1
        let lp = location.pathname
        if (lp.includes('/console/')) {
          lp = lp.split('/console/')[1]?.toLocaleLowerCase()
        }
        for (let i = 0; i < menus.length; i++) {
          let item = menus[i]
          let u = (item.url && new URL(item.url)) || {}
          let p = u.pathname
          p = p && p.toLocaleLowerCase()

          if (p && p.includes(lp) && item.menuType == 1) {
            siteID = i
            odata.changeIndex = i
            await store.dispatch('app/showToggle', { isShow: false })
            await store.dispatch('app/closeSideBar', {
              withoutAnimation: false,
            })
            await store.dispatch('user/getFirstMenu', siteID)
            break
          }

          let subitem = item.childMenuList || []
          for (let j = 0; j < subitem.length; j++) {
            let ssubitem = subitem[j].childMenuList || []
            if (ssubitem.length) {
              for (let g = 0; g < ssubitem.length; g++) {
                let urls = ssubitem[g].url
                if (ssubitem[g].childUrlList?.length) {
                  urls += [...ssubitem[g].childUrlList].toString()
                }
                if (
                  urls &&
                  urls
                    .replace(/\{mallID\}/g, store.getters.mallId)
                    .toLocaleLowerCase()
                    .includes(pathname.toLocaleLowerCase())
                ) {
                  siteID = i
                  odata.changeIndex = i
                  await store.dispatch('app/showToggle', { isShow: true })
                  // await store.dispatch('app/openSideBar')
                  await store.dispatch('user/getFirstMenu', siteID)
                  break
                }
              }
            } else {
              let urls = subitem[j].url
              if (subitem[j].childUrlList?.length) {
                urls += [...subitem[j].childUrlList].toString()
              }
              if (
                urls &&
                urls
                  .replace(/\{mallID\}/g, store.getters.mallId)
                  .toLocaleLowerCase()
                  .includes(pathname.toLocaleLowerCase())
              ) {
                siteID = i
                odata.changeIndex = i
                await store.dispatch('app/showToggle', { isShow: true })
                // await store.dispatch('app/openSideBar')
                await store.dispatch('user/getFirstMenu', siteID)
                break
              }
            }
          }
        }
        nextTick(() => {
          odata.sideMen = menus[siteID].childMenuList
        })
      } else {
        // await store.dispatch('app/openSideBar')
        nextTick(() => {
          odata.sideMen = menus
        })
      }
    }

    const firstClickHandle = (index: number, item: any) => {
      let { menuType, url } = item
      odata.changeIndex = index

      if (menuType == 1 && url) {
        store.dispatch('app/showToggle', { isShow: false })
        store.dispatch('app/closeSideBar', { withoutAnimation: true })
      } else {
        store.dispatch('app/showToggle', { isShow: true })
        // store.dispatch('app/openSideBar')
      }

      if (index == siteId.value) {
        odata.isShowSideChangeMen = false
        return
      }
      odata.keyNum = odata.keyNum > 10 ? --odata.keyNum : ++odata.keyNum

      let list = menus.value[index].childMenuList
      odata.isShowSideChangeMen = true
      odata.sideChangeMen = list ? list : []
    }

    // 基座自身路由点击事件
    const handleSelect = (subitem: any) => {
      let { url, target, name } = subitem
      let index = name

      if (!url) {
        return
      }
      if (url.startsWith('//')) {
        url = `${location.protocol}${url}`
      }

      if (!/^https?:\/\//.test(url)) {
        url = `${location.protocol}//${url}`
      }

      const parsedUrl = new URL(url)
      let params: any = {}
      // 点击同菜单
      if (odata.oldActiveMenu == index) {
        params.keytime = Date.now()
      }
      for (let pair of parsedUrl.searchParams.entries()) {
        params[pair[0]] = pair[1]
      }
      if (url.indexOf(menuidentify.value) > -1) {
        const route = findRoute(url) || {}
        router.push({ name: route.name, query: params })
        return
      }

      //window.open(url, target)
      // 重置高亮
      getSideMenu('reset', url, name)
    }
    onMounted(() => {
      getSideMenu()
    })

    watch(route, () => {
      getSideMenu()
    })

    // 监听子应用路由信息变化后更新侧边导航
    watch(
      () => store.getters.childAppRoute,
      () => {
        getSideMenu()
      },
    )
    const istophighlignt = ref('')
    const setTopHighlight = (keys: string) => {
      istophighlignt.value = keys
    }

    const menuHandle = () => {
      store.dispatch('app/toggleSideBar')
    }
    const getQueryParams = (url?: any) => {
      const queryParams = new URLSearchParams(
        (url && new URL(url).search) || window.location.search,
      )
      const paramsObject = {}
      queryParams.forEach((value, key) => {
        paramsObject[key] = value
      })

      return paramsObject
    }

    return {
      sidebar,
      mallInfo,
      appId,
      siteId,
      routes_map,
      isCollapse,
      toWorkbench,
      menus,
      odata,
      // link,
      sysInfo,
      isNotExternal,
      firstClickHandle,
      handleSelect,
      TargetOption,
      formatImgUrl,
      istophighlignt,
      setTopHighlight,
      menuHandle,
    }
  },
})
</script>

<style lang="scss" scoped>
.scrollbar-change {
  position: absolute;
  width: 150px;
  height: 100%;
  left: 0px;
  top: 60px;
  background: #fff;
}

.ec-scrollbar .ec-menu {
  padding-top: 10px;
  padding-bottom: 30px;
}
</style>

<style lang="scss">
@import '../../../assets/iconfont/iconfont.css';

.one_i {
  font-size: 18px;
  margin-right: 10px;
}
</style>
