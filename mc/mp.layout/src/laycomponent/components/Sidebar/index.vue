<template>
  <div :class="`sidebar-${mpVersion}`">
    <template v-if="mpVersion === '1.0.52'">
      <div class="primary-menu" v-if="appId == 5">
        <div class="menu-logo">
          <img :src="logo ? logo : `//${staticDefUrl}/sp_mall/62ncbf2e-07f8-4786-b09e-df0e3411031e.png`" class="logo-img" />
        </div>
        <div class="menu-container">
          <a
            class="menu-item"
            v-for="(item, index) in menus"
            :key="item.ID"
            :class="changeIndex == index ? 'menuactive' : ''"
            :href="siteId != 0 && isGo.includes(item.Title) ? item.Url : 'javascript:void(0)'"
            @click="firstClickHandle(index, item)">
            <span class="menu-icon iconfont" :class="icons[item.GroupID]"></span>
            <span class="menu-txt">{{ item.Title }}</span>
          </a>
        </div>
        <!-- <div class="sidelist_bot" @mouseenter="enterHandle"></div> -->
      </div>

      <div class="has-logo">
        <div class="sidebar-logo-container">
          <a :href="href_home" class="sidebar-logo-link">{{ logoText }}</a>
        </div>
        <div style="height: 100%" ref="curBar">
          <el-scrollbar wrap-class="scrollbar-wrapper" :class="appId != 5 ? 'scrollbar-wrapperone' : ''">
            <el-menu
              :default-active="activeMenu"
              class="el-menu-vertical-demo"
              :collapse="isCollapse"
              @select="handleSelect"
              v-if="sideMen.length"
              :key="Math.random()"
              :collapse-transition="false">
              <el-submenu
                :index="idx.toString()"
                v-for="(item, idx) in sideMen"
                :key="idx"
                :show-timeout="0"
                :hide-timeout="0">
                <template slot="title">
                  <span slot="title">{{ item.Title }}</span>
                </template>
                <el-menu-item
                  :index="link(subitem.Url, subitem.Title)"
                  :data-item="subitem.Url"
                  :data-target="subitem.Target"
                  v-for="(subitem, subIdx) in childMenu(item.ChildMenuList || [])"
                  v-if="subitem.IsDisPlay"
                  :key="subIdx">
                  {{ subitem.Title }}
                </el-menu-item>
              </el-submenu>
            </el-menu>
          </el-scrollbar>
        </div>
        <div class="scrollbar-change" v-if="isShowSideChangeMen">
          <el-scrollbar wrap-class="scrollbar-wrapper">
            <el-menu
              :default-active="activeMenu"
              class="el-menu-vertical-demo"
              @select="handleSelect"
              v-if="sideChangeMen.length"
              :key="Math.random()"
              :collapse-transition="false">
              <el-submenu
                :index="idx.toString()"
                v-for="(item, idx) in sideChangeMen"
                :key="idx"
                :show-timeout="0"
                :hide-timeout="0">
                <template slot="title">
                  <span slot="title">{{ item.Title }}</span>
                </template>
                <el-menu-item
                  :index="link(subitem.Url, subitem.Title)"
                  :data-item="subitem.Url"
                  :data-target="subitem.Target"
                  v-for="(subitem, subIdx) in childMenu(item.ChildMenuList || [])"
                  v-if="subitem.IsDisPlay"
                  :key="subIdx">
                  {{ subitem.Title }}
                </el-menu-item>
              </el-submenu>
            </el-menu>
          </el-scrollbar>
        </div>
      </div>
    </template>
    <template v-else>
      <div class="primary-menu" v-if="sysInfo.sysMenuType == 2">
        <div class="menu-logo">
          <img
            :src="
              logo
                ? logo
                : `//${staticDefUrl}/sp_mall/62ncbf2e-07f8-4786-b09e-df0e3411031e.png`
            "
            class="logo-img"
          />
        </div>
        <div class="menu-container">
          <a
            class="menu-item"
            v-for="(item, index) in menus"
            :key="item.id"
            :class="changeIndex == index ? 'menuactive' : ''"
            :target="item.menuType != 1 ? '_self' : TargetOption[item.target]"
            :href=" (mpVersion === '1.0.53' ? siteId != 0 && isGo.includes(item.Title) :
              item.menuType && item.menuType == 1 && item.url)
                ? item.url
                : 'javascript:void(0)'
            "
            @click="firstClickHandle(index, item)"
          >
            <span
              class="menu-icon iconfont"
              :class="icons[item.GroupID]"
              :style="
                changeIndex == index
                  ? `background:url(${
                      (item.icon && formatimg(item.icon)) || ''
                    }) left center/auto 90% no-repeat`
                  : `background:url(${
                      (item.icon && formatimg(item.icon)) || ''
                    }) right center/auto 90% no-repeat`
              "
            ></span>
            <span class="menu-txt">{{ item.name }}</span>
          </a>
        </div>
      </div>

      <div class="has-logo">
        <div class="sidebar-logo-container">
          <img
            class="sysicon"
            :src="formatimg(sysInfo.sysIcon)"
            v-if="sysInfo.sysMenuType == 1 && sysInfo.sysIcon"
          />
          <a :href="href_home" class="sidebar-logo-link">
            <img
              :src="formatimg(sysInfo.nameIcon)"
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
              :default-active="activeMenu"
              class="el-menu-vertical-demo"
              :collapse="isCollapse"
              @select="handleSelect"
              v-if="sideMen.length"
              :key="Math.random()"
              :collapse-transition="false"
            >
              <template v-for="(item, idx) in sideMen">
                <el-submenu
                  :index="idx.toString()"
                  :key="`${idx}_one`"
                  :show-timeout="0"
                  :hide-timeout="0"
                  v-if="item.childMenuList && item.childMenuList.length"
                >
                  <template slot="title">
                    <span slot="title">{{ item.name }}</span>
                  </template>
                  <template v-for="(subitem, subIdx) in childMenu(item.childMenuList)">
                    <el-submenu
                      class="el-last-menu"
                      v-if="subitem.childMenuList && subitem.childMenuList.length"
                      :key="`${subIdx}_two`"
                      :index="link(subitem.url, subitem.name)"
                    >
                      <template
                        v-for="(lastitem, lastidx) in childMenu(subitem.childMenuList)"
                      >
                        <Link
                          v-if="!isNotExternal(menuidentify, lastitem.url)"
                          :key="`${lastidx}_three`"
                          :ckey="`${lastidx}_three`"
                          :index="link(lastitem.url, lastitem.name)"
                          :item="lastitem"
                        />
                        <Item
                          v-else-if="isNotExternal(menuidentify, lastitem.url)"
                          :key="`${lastidx}_three`"
                          :ckey="`${lastidx}_three`"
                          :index="link(lastitem.url, lastitem.name)"
                          :item="lastitem"
                        />
                      </template>
                      <template slot="title">{{ subitem.name }}</template>
                    </el-submenu>

                    <Link
                      v-else-if="!isNotExternal(menuidentify, subitem.url)"
                      :key="`${subIdx}_two`"
                      :ckey="`${subIdx}_two`"
                      :index="link(subitem.url, subitem.name)"
                      :item="subitem"
                    />
                    <Item
                      v-else-if="isNotExternal(menuidentify, subitem.url)"
                      :key="`${subIdx}_two`"
                      :ckey="`${subIdx}_two`"
                      :index="link(subitem.url, subitem.name)"
                      :item="subitem"
                    />
                  </template>
                </el-submenu>
                <Link
                  v-else-if="!isNotExternal(menuidentify, item.url)"
                  :key="`${idx}_one`"
                  :ckey="`${idx}_one`"
                  :index="link(item.url, item.name)"
                  :item="item"
                />
                <Item
                  v-else-if="isNotExternal(menuidentify, item.url)"
                  :key="`${idx}_one`"
                  :ckey="`${idx}_one`"
                  :index="link(item.url, item.name)"
                  :item="item"
                />
              </template>
            </el-menu>
          </el-scrollbar>
        </div>
        <div class="scrollbar-change" v-if="isShowSideChangeMen">
          <el-scrollbar wrap-class="scrollbar-wrapper">
            <el-menu
              :default-active="activeMenu"
              class="el-menu-vertical-demo"
              @select="handleSelect"
              v-if="sideChangeMen.length"
              :key="Math.random()"
              :collapse-transition="false"
            >
              <template v-for="(item, idx) in sideChangeMen">
                <el-submenu
                  v-if="item.childMenuList && item.childMenuList.length"
                  :index="idx.toString()"
                  :key="`${idx}_one`"
                  :show-timeout="0"
                  :hide-timeout="0"
                >
                  <template slot="title">
                    <span slot="title">{{ item.name }}</span>
                  </template>
                  <template v-for="(subitem, subIdx) in childMenu(item.childMenuList)">
                    <el-submenu
                      class="el-last-menu"
                      v-if="subitem.childMenuList && subitem.childMenuList.length"
                      :key="`${subIdx}_two`"
                      :index="link(subitem.url, subitem.name)"
                    >
                      <template
                        v-for="(lastitem, lastidx) in childMenu(subitem.childMenuList)"
                      >
                        <Link
                          v-if="!isNotExternal(menuidentify, lastitem.url)"
                          :key="`${lastidx}_three`"
                          :ckey="`${lastidx}_three`"
                          :index="link(lastitem.url, lastitem.name)"
                          :item="lastitem"
                        />
                        <Item
                          v-else-if="isNotExternal(menuidentify, lastitem.url)"
                          :key="`${lastidx}_three`"
                          :ckey="`${lastidx}_three`"
                          :index="link(lastitem.url, lastitem.name)"
                          :item="lastitem"
                        />
                      </template>
                      <template slot="title">{{ subitem.name }}</template>
                    </el-submenu>

                    <Link
                      v-else-if="!isNotExternal(menuidentify, subitem.url)"
                      :key="`${subIdx}_two`"
                      :ckey="`${subIdx}_two`"
                      :index="link(subitem.url, subitem.name)"
                      :item="subitem"
                    />
                    <Item
                      v-else-if="isNotExternal(menuidentify, subitem.url)"
                      :key="`${subIdx}_two`"
                      :ckey="`${subIdx}_two`"
                      :index="link(subitem.url, subitem.name)"
                      :item="subitem"
                    />
                  </template>
                </el-submenu>
                <Link
                  v-else-if="!isNotExternal(menuidentify, item.url)"
                  :key="`${idx}_one`"
                  :ckey="`${idx}_one`"
                  :index="link(item.url, item.name)"
                  :item="item"
                />
                <Item
                  v-else-if="isNotExternal(menuidentify, item.url)"
                  :key="`${idx}_one`"
                  :ckey="`${idx}_one`"
                  :index="link(item.url, item.name)"
                  :item="item"
                />
              </template>
            </el-menu>
          </el-scrollbar>
        </div>
      </div>
    </template>
  </div>
</template>

<script>
import { mapGetters } from 'vuex'
import Item from './item.vue'
import Link from './link.vue'
import { formatImgUrl, isNotExternal, TargetOption } from '../../../utils/index.js'
import $store from '../../../store/index'

export default {
  store: $store,
  components: {
    Item,
    Link,
  },
  props: {
    menuidentify: {
      type: String,
      default: '/a/fun/',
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
    // store 获取参数改为 props 传参
    propOptions: {
      type: Object,
      default: () => ({}),
    },
    isCollapse: {
      type: Boolean,
      default: false,
    },
  },
  data() {
    return {
      TargetOption,
      logo: '',
      sideMen: [],
      sideChangeMen: [],
      changeIndex: this.siteId || 0,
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
      initNum: 0,
    }
  },
  computed: {
    ...mapGetters(['sidebar', 'mallInfo', 'appId', 'siteId', 'mpVersion', 'sysInfo', 'routes_map', "staticDefUrl"]),
    // isCollapse() {
    //   return !this.sidebar.opened
    // },
    href_home() {
      let env = this.propOptions.baseUrl
      return env
    },

    menus() {
      return $store.state.user.menus[this.appId]
    },
  },
  mounted() {
    this.getSideMenu()
  },
  created() {
    const logo = this.mallInfo?.MallLogo || this.mallInfo?.logo
    this.logo = logo && this.formatimg(logo, 42, 42)
  },
  watch: {
    $route() {
      this.getSideMenu()
    },
  },
  methods: {
    isNotExternal,
    formatimg(value, width, height) {
      const imgPath = this.propOptions.imgPath || `//${this.staticDefUrl}`
      return formatImgUrl(imgPath, value, width, height)
    },
    findRoute(url) {
      let list = this.routes_map

      let item = list.find((i) => {
        return url && url.includes(i.path)
      })
      return item
    },
    // link
    link(url, name) {
      if (!url || url == 'null') {
        return ''
      }
      if (url.startsWith('//')) {
        url = `${location.protocol}${url}`
      }

      if (!/^https?:\/\//.test(url)) {
        url = `${location.protocol}//${url}`
      }
      const parsedUrl = new URL(url)
      let params = {}
      for (let pair of parsedUrl.searchParams.entries()) {
        params[pair[0]] = pair[1]
      }
      if (url.indexOf(this.menuidentify) > -1) {
        let route = this.findRoute(url) || {}
        return route.name
      } else {
        return name
      }
    },
    async getSideMenu(type, url, title) {
      console.log('type, url, title', type, url, title);
      
      // 修复点击其他外链菜单高亮项重置
      if (type == 'reset') {
        this.sideMen = []
      }

      // this.sideMen = $store.state.user.menus[$store.state.user.appId]
      let menus = $store.state.user.menus[this.appId]

      let activeMenu = ''
      const route = this.$route
      const { meta, name } = route
      activeMenu = name
      // if set path, the sidebar will highlight the path you set

      if (meta.activeMenu) {
        activeMenu = meta.activeMenu
      }

      if (meta.titleId) {
        activeMenu = meta.titleId
      }

      if (url) {
        activeMenu = title
      }
      console.log('activeMenu', activeMenu);
      
      this.activeMenu = activeMenu
      // 历史高亮
      this.oldActiveMenu = activeMenu
      if ( this.mpVersion === '~1.0.53' ) {
        if (this.appId == '5') {
          let siteID = 1
          let homeUrl = this.homeUrl
          if (location.href.includes(homeUrl)) {
            siteID = 0
            this.changeIndex = 0
            await this.$store.dispatch('app/showToggle', { isShow: false })
            await this.$store.dispatch('app/closeSideBar', {
              withoutAnimation: false,
            })
            await this.$store.dispatch('user/getFirstMenu', siteID)
          } else {
            for (let i = 0; i < menus.length; i++) {
              let item = menus[i]
              let subitem = item.ChildMenuList || []
              for (let j = 0; j < subitem.length; j++) {
                let ssubitem = subitem[j].ChildMenuList || []
                for (let g = 0; g < ssubitem.length; g++) {
                  if (ssubitem[g].Url.indexOf(this.menuidentify) > -1) {
                    let route = this.findRoute(ssubitem[g].Url)
                    if (route) {
                      siteID = i
                      this.changeIndex = i
                      await this.$store.dispatch('user/getFirstMenu', siteID)
                      break
                    }
                  }
                }
              }
            }
            await this.$store.dispatch('app/showToggle', { isShow: true })
            await this.$store.dispatch('app/openSideBar')
          }

          this.$nextTick(() => {
            this.sideMen = menus[siteID].ChildMenuList
          })
        } else {
          await this.$store.dispatch('app/openSideBar');
          this.$nextTick(() => {
            this.sideMen = menus
          })
          // this.$nextTick(() => {
          //   this.sideMen = menus
          // })
        }
      } else if (this.sysInfo.sysMenuType == 2) {
        // 商场下读二级菜单

        let siteID = 1
        let lp = location.pathname

        for (let i = 0; i < menus.length; i++) {
          let item = menus[i]
          let u = (item.url && new URL(item.url)) || {}
          let p = u.pathname
          p = p && p.toLocaleLowerCase()
          
          if (lp == p && item.menuType == 1) {
            siteID = i
            this.changeIndex = i
            await $store.dispatch('app/showToggle', { isShow: false })
            await $store.dispatch('app/closeSideBar', {
              withoutAnimation: false,
            })
            await $store.dispatch('user/getFirstMenu', siteID)
            this.$emit('changeKey');
            break
          }
          if(lp.indexOf('/customgroup/') > -1) {
            siteID = 2
            this.changeIndex = 2
            await $store.dispatch('app/showToggle', { isShow: true })
            await $store.dispatch('app/openSideBar')
            await $store.dispatch('user/getFirstMenu', siteID)
            this.$emit('changeKey');
            break
          }

          let subitem = item.childMenuList || []
          for (let j = 0; j < subitem.length; j++) {
            let ssubitem = subitem[j].childMenuList || []
            for (let g = 0; g < ssubitem.length; g++) {
              if (ssubitem[g].url.indexOf(this.menuidentify) > -1) {
                let route = this.findRoute(ssubitem[g].url)
                if (route) {
                  siteID = i
                  this.changeIndex = i
                  await $store.dispatch('app/showToggle', { isShow: true })
                  await $store.dispatch('app/openSideBar')
                  await $store.dispatch('user/getFirstMenu', siteID)
                  this.$emit('changeKey');
                  break
                }
              }
            }
          }
        }

        this.$nextTick(() => {
          this.sideMen = menus[siteID].childMenuList
        })
      } else {
        await $store.dispatch('app/openSideBar')
        this.$emit('changeKey');
        this.$nextTick(() => {
          this.sideMen = menus
        })
      }
      
    },
    firstClickHandle(index, item) {
      let { menuType, url, GroupID } = item
      this.changeIndex = index
      
      if ( this.mpVersion === '1.0.52' ) {
        index = GroupID == 0 ? this.siteId : index
        
        if (index == 0) {
          $store.dispatch('app/showToggle', { isShow: false })
          $store.dispatch('app/closeSideBar', { withoutAnimation: true })
        } else {
          $store.dispatch('app/showToggle', { isShow: true })
          $store.dispatch('app/openSideBar')
        }
      } else {
        // index = groupid == 0 ? this.siteId : index;
        if (menuType == 1 && url) {
          $store.dispatch('app/showToggle', { isShow: false })
          $store.dispatch('app/closeSideBar', { withoutAnimation: true })
        } else {
          $store.dispatch('app/showToggle', { isShow: true })
          $store.dispatch('app/openSideBar')
        }
      }
      this.$emit('changeKey')
      if (index == this.siteId) {
        this.isShowSideChangeMen = false
        return
      }

      let list = this.menus[index].childMenuList
      this.isShowSideChangeMen = true
      this.sideChangeMen = list ? list : []
    },
    // index: 外链 | routeName
    handleSelect(index, indexPath, comp) {
      if (this.mpVersion === '1.0.52') {
        let url = comp.$attrs['data-item'],
        target = comp.$attrs['data-target']
        if (!url) {
          return ''
        }
        if (url.startsWith('//')) {
          url = `${location.protocol}${url}`
        }

        const parsedUrl = new URL(url)
        let params = {}
        // 点击同菜单
        if (this.oldActiveMenu == index) {
          params.keytime = Date.now()
        }
        for (var pair of parsedUrl.searchParams.entries()) {
          params[pair[0]] = pair[1]
        }

        if (url.indexOf(this.menuidentify) > -1) {
          this.$router.push({ name: index, query: params })
          return
        }

        window.open(url, target)
        // 重置高亮
        this.getSideMenu('reset')
      } else {
        let url = comp.$attrs['data-url'],
        title = comp.$attrs['data-title'],
        target = comp.$attrs['data-target']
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
        let params = {}
        // 点击同菜单
        if (this.oldActiveMenu == index) {
          params.keytime = Date.now()
        }

        for (var pair of parsedUrl.searchParams.entries()) {
          params[pair[0]] = pair[1]
        }

        if (url.indexOf(this.menuidentify) > -1) {
          this.$router.push({ name: index, query: params })
          return
        }

        // window.open(url, target);
        // 重置高亮
        this.getSideMenu('reset', url, title)
      }
    },
    // filterSubMenu
    childMenu(list) {
      return list.filter((i) => {
        if (i.url && i.url.indexOf(this.menuidentify) > -1) {
          let route = this.findRoute(i.url) || {}
          if (!route.hidden) {
            return i
          }
        } else {
          return i
        }
      })
    },
  },
}
</script>

<style lang="scss" scoped>
.svg-span-con {
  display: inline-block;
  width: 18px;
  height: 26px;
  color: #fff;
  svg {
    width: 16px;
    height: 17px;
    vertical-align: -0.15em;
    fill: currentColor;
    overflow: hidden;
  }
}
.has-logo {
  position: relative;
}
.sidelist_bot {
  height: 100%;
}
.scrollbar-change {
  position: absolute;
  width: 150px;
  height: 100%;
  left: 0px;
  top: 60px;
  background: #fff;
}
.el-scrollbar .el-menu {
  padding-top: 10px;
  padding-bottom: 30px;
}

.sidebar-logo-container {
  position: relative;
  width: 100%;
  height: 60px;
  line-height: 60px;
  background: #fff;
  text-align: center;
  overflow: hidden;

  & .sidebar-logo-link {
    font-family: PangMenZhengDao;
    height: 100%;
    width: 100%;
    color: #409eff;
    font-size: 28px;
    border-bottom: 1px solid #ebeef5;

    & .sidebar-logo {
      width: 132px;
      vertical-align: middle;
      margin-right: 12px;
    }

    & .sidebar-title {
      display: inline-block;
      margin: 0;
      color: #fff;
      font-weight: 400;
      line-height: 50px;
      font-size: 20px;
      font-family: Avenir, Helvetica Neue, Arial, Helvetica, sans-serif;
      vertical-align: middle;
    }
  }

  &.collapse {
    .sidebar-logo {
      margin-right: 0px;
    }
  }
}
</style>
