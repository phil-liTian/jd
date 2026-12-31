<template>
  <div>
    <div class="primary-menu" v-if="appId == 5">
      <div class="menu-logo">
        <img :src="mallInfo.MallLogo ? mallInfo.MallLogo : '//i1.mallcoo.cn/sp_mall/62ncbf2e-07f8-4786-b09e-df0e3411031e.png'" class="logo-img" />
      </div>
      <div class="menu-container">
        <a
          class="menu-item"
          v-for="(item, index) in menus"
          :key="item.ID"
          :class="odata.changeIndex == index ? 'menuactive' : ''"
          :href="isGo.includes(item.Title) ? item.Url : 'javascript:void(0)'"
          @click="firstClickHandle(index, item.GroupID)"
        >
          <span class="menu-icon iconfont" :class="odata.icons[item.GroupID]"></span>
          <span class="menu-txt">{{ item.Title }}</span>
        </a>
      </div>
    </div>

    <div class="has-logo">
      <div class="sidebar-logo-container">
        <a :href="href_home" class="sidebar-logo-link">{{ logoText }}</a>
      </div>
      <div style="height: 100%" ref="curBar">
        <el-scrollbar wrap-class="scrollbar-wrapper" :class="appId != 5 ? 'scrollbar-wrapperone' : ''">
          <el-menu :default-active="odata.activeMenu" class="el-menu-vertical-demo" v-if="odata.sideMen.length" :collapse-transition="false">
            <el-sub-menu :index="idx.toString()" v-for="(item, idx) in odata.sideMen" :key="idx" :show-timeout="0" :hide-timeout="0">
              <template #title>
                <span title>{{ item.Title }}</span>
              </template>
              <template v-for="(subitem, subIdx) in childMenu(item.ChildMenuList)" :key="subIdx">
                <el-menu-item
                  :index="link(subitem.Url, subitem.Title)"
                  :route="subitem"
                  :data-item="subitem.Url"
                  :data-target="subitem.Target"
                  @click="handleSelect(subitem)"
                  v-if="subitem.IsDisPlay"
                >
                  {{ subitem.Title }}
                </el-menu-item>
              </template>
            </el-sub-menu>
          </el-menu>
        </el-scrollbar>
      </div>
      <div class="scrollbar-change" v-show="odata.isShowSideChangeMen">
        <el-scrollbar wrap-class="scrollbar-wrapper">
          <el-menu
            :default-active="odata.activeMenu"
            class="el-menu-vertical-demo"
            v-if="odata.sideMen.length"
            :key="odata.keyNum"
            :collapse-transition="false"
          >
            <el-sub-menu :index="idx.toString()" v-for="(item, idx) in odata.sideChangeMen" :key="idx">
              <template #title>
                <span title>{{ item.Title }}</span>
              </template>
              <template v-for="(subitem, subIdx) in childMenu(item.ChildMenuList)" :key="subIdx">
                <el-menu-item
                  :index="link(subitem.Url, subitem.Title)"
                  :route="subitem"
                  :data-item="subitem.Url"
                  :data-target="subitem.Target"
                  @click="handleSelect(subitem)"
                  v-if="subitem.IsDisPlay"
                >
                  {{ subitem.Title }}
                </el-menu-item>
              </template>
            </el-sub-menu>
          </el-menu>
        </el-scrollbar>
      </div>
    </div>
  </div>
</template>

<script lang="ts">
import { computed, defineComponent, toRefs, reactive, nextTick, onMounted, watch } from 'vue'
import { useStore } from 'vuex'
import { useRoute, useRouter } from 'vue-router'
import { formatImgUrl } from '../../../utils/index'

export default defineComponent({
  props: {
    menuidentify: {
      type: String,
      default: '/a/fun/',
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

    let { menuidentify, isGo, logoText } = toRefs(props)

    let sidebar = computed(() => store.getters.sidebar)
    let mallInfo = computed(() => ({ ...store.getters.mallInfo }))
    const logo = mallInfo.value.MallLogo || mallInfo.value.logo
    mallInfo.value.MallLogo = logo && formatImgUrl(logo, 42, 42)

    let siteId = computed(() => store.getters.siteId)
    let routes_map = computed(() => store.getters.routes_map)
    let appId = computed(() => store.getters.appId)

    let isCollapse = computed(() => sidebar.value.opened)
    let href_home = computed(() => {
      let env = store.getters.env
      return env == 'test' ? '//mp-t.mallcoo.cn' : '//mp.mallcoo.cn'
    })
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

    const link = (url: string, Title: string) => {
      //console.log(url, Title, 'link')
      if (!url) {
        return ''
      }
      if (url.startsWith('//')) {
        url = `${location.protocol}${url}`
      }
      const parsedUrl = new URL(url)
      let params: any = {}
      for (let pair of parsedUrl.searchParams.entries()) {
        params[pair[0]] = pair[1]
      }
      if (url.indexOf(menuidentify.value) > -1) {
        let route = findRoute(url) || {}
        //console.log(route.name, menuidentify.value, '')
        return route.name
      } else {
        //console.log(Title)
        return Title
      }
    }
    const getSideMenu = async (type?: string) => {
      // 修复点击其他外链菜单高亮项重置
      if (type == 'reset') {
        odata.sideMen = []
      }

      let menus = store.state.user.menus[appId.value]
      let activeMenu: any = ''
      const { meta, name } = route
      activeMenu = name

      if (meta.activeMenu) {
        activeMenu = meta.activeMenu
      }

      if (meta.titleId) {
        activeMenu = meta.titleId
      }

      odata.activeMenu = activeMenu
      // 历史高亮
      odata.oldActiveMenu = activeMenu

      // 商场下读二级菜单
      if (appId.value == '5') {
        let siteID = 1
        for (let i = 0; i < menus.length; i++) {
          let item = menus[i]
          let subitem = item.ChildMenuList || []
          for (let j = 0; j < subitem.length; j++) {
            let ssubitem = subitem[j].ChildMenuList || []
            for (let g = 0; g < ssubitem.length; g++) {
              if (ssubitem[g].Url.indexOf(menuidentify.value) > -1) {
                let route = findRoute(ssubitem[g].Url)
                if (route) {
                  siteID = i
                  odata.changeIndex = i
                  await store.dispatch('user/getFirstMenu', siteID)
                  break
                }
              }
            }
          }
        }
        nextTick(() => {
          odata.sideMen = menus[siteID].ChildMenuList
        })
      } else {
        nextTick(() => {
          odata.sideMen = menus
        })
      }
    }

    const firstClickHandle = (index: number, groupid: number) => {
      index = groupid == 0 ? siteId.value : index
      odata.changeIndex = index

      if (index == siteId.value) {
        odata.isShowSideChangeMen = false
        return
      }
      odata.keyNum = odata.keyNum > 10 ? --odata.keyNum : ++odata.keyNum

      let list = menus.value[index].ChildMenuList
      odata.isShowSideChangeMen = true
      odata.sideChangeMen = list ? list : []
    }

    const childMenu = (list: Array<object>) => {
      return list.filter((i: any) => {
        if (i.Url.indexOf(menuidentify.value) > -1) {
          let route = findRoute(i.Url) || {}
          if (!route.hidden) {
            return i
          }
        } else {
          return i
        }
      })
    }

    // index: 外链 | routeName
    const handleSelect = (subitem: any) => {
      let { Url: url, Target: target, Title } = subitem
      let index = link(url, Title)

      if (!url) {
        return
      }
      if (url.startsWith('//')) {
        url = `${location.protocol}${url}`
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
        router.push({ name: index, query: params })
        return
      }

      window.open(url, target)
      // 重置高亮
      getSideMenu('reset')
    }
    const openHandle = () => {}
    onMounted(() => {
      getSideMenu()
    })

    watch(route, () => {
      getSideMenu()
    })

    return {
      menuidentify,
      isGo,
      logoText,
      sidebar,
      mallInfo,
      appId,
      siteId,
      routes_map,
      isCollapse,
      href_home,
      menus,
      odata,
      link,
      firstClickHandle,
      childMenu,
      handleSelect,
      openHandle,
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
</style>
