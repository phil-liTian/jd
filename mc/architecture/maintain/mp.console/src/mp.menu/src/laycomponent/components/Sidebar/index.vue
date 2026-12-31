<template>
  <div>
    <div class="primary-menu" v-if="sysInfo.sysMenuType == 2">
      <div class="menu-logo">
        <img
          :src="
            mallInfo.MallLogo
              ? mallInfo.MallLogo
              : '//i1.mallcoo.cn/sp_mall/62ncbf2e-07f8-4786-b09e-df0e3411031e.png'
          "
          class="logo-img"
        />
      </div>
      <div class="menu-container">
        <a
          class="menu-item"
          v-for="(item, index) in menus"
          :key="item.id"
          :class="odata.changeIndex == index ? 'menuactive' : ''"
          :target="TargetOption[item.target]"
          :href="
            item.menuType && item.menuType == 1 && item.url
              ? item.url
              : 'javascript:void(0)'
          "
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
      <div class="c-sidebar-logo-container">
        <img
          class="sysicon"
          :src="formatImgUrl(sysInfo.sysIcon)"
          v-if="sysInfo.sysMenuType == 1 && sysInfo.sysIcon"
        />
        <a :href="href_home" class="sidebar-logo-link">
          <img
            :src="formatImgUrl(sysInfo.nameIcon)"
            v-if="sysInfo.nameIcon"
            class="nameicon"
          />
          <span v-else>{{ sysInfo.sysName || logoText }}</span>
        </a>
      </div>
      <div style="height: 100%" ref="curBar">
        <el-scrollbar
          wrap-class="scrollbar-wrapper"
          :class="sysInfo.sysMenuType != 2 ? 'scrollbar-wrapperone' : ''"
        >
          <el-menu
            :default-active="odata.activeMenu"
            class="ec-menu-vertical-demo"
            v-if="odata.sideMen.length"
            :collapse-transition="false"
          >
            <template v-for="(item, idx) in odata.sideMen" :key="idx">
              <el-sub-menu
                :index="`${idx}`"
                :key="`${idx}_one`"
                :show-timeout="0"
                :hide-timeout="0"
                v-if="item.childMenuList && item.childMenuList.length"
              >
                <template #title>
                  <span title>{{ item.name }}</span>
                </template>
                <template
                  v-for="(subitem, subIdx) in item.childMenuList"
                  :key="subIdx"
                >
                  <el-sub-menu
                    v-if="subitem.childMenuList && subitem.childMenuList.length"
                    :key="`${subIdx}_two`"
                    :index="`${idx}-${subIdx}`"
                    :show-timeout="0"
                    :hide-timeout="0"
                  >
                    <template
                      v-for="(lastitem, lastidx) in subitem.childMenuList"
                    >
                      <Link
                        v-if="!isNotExternal(menuidentify, lastitem.url)"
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
                      <span title>{{ subitem.name }}</span>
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
                  <!-- <el-menu-item
                    :index="link(subitem.url, subitem.Title)"
                    :route="subitem"
                    :data-item="subitem.url"
                    :data-target="subitem.Target"
                    @click="handleSelect(subitem)"
                    v-if="subitem.IsDisPlay"
                  >
                    {{ subitem.Title }}
                  </el-menu-item> -->
                </template>
              </el-sub-menu>
              <Link
                v-else-if="!isNotExternal(menuidentify, item.url)"
                :key="`${idx}_one`"
                :ckey="`${idx}_one`"
                :index="item.name"
                :item="item"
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
      <div class="scrollbar-change" v-show="odata.isShowSideChangeMen">
        <el-scrollbar wrap-class="scrollbar-wrapper">
          <el-menu
            :default-active="odata.activeMenu"
            class="ec-menu-vertical-demo"
            v-if="odata.sideChangeMen.length"
            :key="odata.keyNum"
            :collapse-transition="false"
          >
            <template v-for="(item, idx) in odata.sideChangeMen" :key="idx">
              <el-sub-menu
                v-if="item.childMenuList && item.childMenuList.length"
                :index="`${idx}`"
                :key="`${idx}_one`"
              >
                <template #title>
                  <span title>{{ item.name }}</span>
                </template>
                <template
                  v-for="(subitem, subIdx) in item.childMenuList"
                  :key="subIdx"
                >
                  <el-sub-menu
                    v-if="subitem.childMenuList && subitem.childMenuList.length"
                    :key="`${subIdx}_two`"
                    :index="`${idx}-${subIdx}`"
                  >
                    <template
                      v-for="(lastitem, lastidx) in subitem.childMenuList"
                    >
                      <Link
                        v-if="!isNotExternal(menuidentify, lastitem.url)"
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
                      <span title>{{ subitem.name }}</span>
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
                  />
                </template>
              </el-sub-menu>
              <Link
                v-else-if="!isNotExternal(menuidentify, item.url)"
                :key="`${idx}_one`"
                :ckey="`${idx}_one`"
                :index="item.name"
                :item="item"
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
import {
  computed,
  defineComponent,
  toRefs,
  reactive,
  nextTick,
  onMounted,
  watch,
} from 'vue'
import { useStore } from 'vuex'
import Item from './item.vue'
import Link from './link.vue'
import { useRoute, useRouter } from 'vue-router'
import { formatImgUrl, isNotExternal, TargetOption } from '../../../utils/index'

export default defineComponent({
  components: {
    Item,
    Link,
  },
  props: {
    menuidentify: {
      type: String,
      default: '/a/console/pedestal/',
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
    let href_home = process.env.VUE_APP_LOCAL

    let sysInfo = computed(() => store.getters.sysInfo)
    let menus = computed(() => store.state.user.menus[appId.value])

    let odata = reactive({
      logo: 'https://i1.mallcoo.cn//sp_mall/6fi2j86d-a007-472a-873c-5eb14b4403c1_500x1_3_0_0.png',
      sideMen: [],
      sideChangeMen: [],
      changeIndex: siteId.value || 1,
      isShowSideChangeMen: false,
      activeMenu: '',
      oldActiveMenu: '',
      icons: {
        0: 'icon-home',
        1: 'icon-operate',
        3: 'icon-transaction',
        4: 'icon-configure',
        5: 'icon-member',
        6: 'icon-service',
        7: 'icon-page',
        8: 'icon-manage',
        12: 'icon-marketing',
        11: 'icon-log',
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

    // const link = (url: string, name: string) => {
    //   //console.log(url, name, 'link')
    //   if (!url) {
    //     return ''
    //   }
    //   if (url.startsWith('//')) {
    //     url = `${location.protocol}${url}`
    //   }
    //   if (!/^https?:\/\//.test(url)) {
    //     url = `${location.protocol}//${url}`
    //   }
    //   const parsedUrl = new URL(url)
    //   let params: any = {}
    //   for (let pair of parsedUrl.searchParams.entries()) {
    //     params[pair[0]] = pair[1]
    //   }
    //   if (url.indexOf(menuidentify.value) > -1) {
    //     let route = findRoute(url) || {}
    //     //console.log(route.name, menuidentify.value, '')
    //     return route.name
    //   } else {
    //     //console.log(name)
    //     return name
    //   }
    // }

    // 从地址栏获取URL和菜单配置中的关联菜单字段做匹配
    const getMatchMenuByUrl = (pathname: string, arr: any[]) => {
      arr.forEach(item => {
        if (item.childMenuList?.length) {
          getMatchMenuByUrl(pathname, item.childMenuList)
        } else { // 是叶子节点
          if (item.childUrlList?.length) { // 配置了关联菜单
            if (item.childUrlList.includes(pathname)) { // 和pathname匹配
              odata.activeMenu = item.name
              odata.oldActiveMenu = item.name
            }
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

      const pathname = window.location.pathname.substr(1)
      getMatchMenuByUrl(pathname, menus)

      if (url) {
        odata.activeMenu = title as string
        odata.oldActiveMenu = title as string
      }

      // 商场下读二级菜单
      if (sysInfo.value.sysMenuType == 2) {
        let siteID = 1
        let lp = location.pathname
        for (let i = 0; i < menus.length; i++) {
          let item = menus[i]
          let u = (item.url && new URL(item.url)) || {}
          let p = u.pathname
          p = p && p.toLocaleLowerCase()

          if (lp == p && item.menuType == 1) {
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
                if (ssubitem[g].childUrlList?.includes(pathname)) {
                  siteID = i
                  odata.changeIndex = i
                  await store.dispatch('app/showToggle', { isShow: true })
                  await store.dispatch('app/openSideBar')
                  await store.dispatch('user/getFirstMenu', siteID)
                  break
                }
              }
            } else {
              if (subitem[j].childUrlList?.includes(pathname)) {
                siteID = i
                odata.changeIndex = i
                await store.dispatch('app/showToggle', { isShow: true })
                await store.dispatch('app/openSideBar')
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
        await store.dispatch('app/openSideBar')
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
        store.dispatch('app/openSideBar')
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
      }
    )

    return {
      sidebar,
      mallInfo,
      appId,
      siteId,
      routes_map,
      isCollapse,
      href_home,
      menus,
      odata,
      // link,
      sysInfo,
      isNotExternal,
      firstClickHandle,
      handleSelect,
      TargetOption,
      formatImgUrl,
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
