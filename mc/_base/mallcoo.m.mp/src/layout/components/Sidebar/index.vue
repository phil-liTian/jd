<template>
  <div class="has-logo">
    <div class="sidebar-logo-container">
      <a :href="href_home" class="sidebar-logo-link">
        <img :src="logo" class="sidebar-logo" />
      </a>
    </div>
    <el-scrollbar wrap-class="scrollbar-wrapper">
      <el-menu
        :default-active="activeMenu"
        class="el-menu-vertical-demo"
        :collapse="isCollapse"
        @select="handleSelect"
        :unique-opened="true"
        v-if="sideMen.length"
      >
        <el-submenu :index="idx.toString()" v-for="(item, idx) in sideMen" :key="idx">
          <template slot="title">
            <span slot="title">{{ item.Title }}</span>
          </template>
          <el-menu-item :index="link(subitem.Url)" :data-item="subitem.Url" v-for="(subitem, subIdx) in childMenu(item.ChildMenuList)" :key="subIdx">{{
            subitem.Title
          }}</el-menu-item>
        </el-submenu>
      </el-menu>
    </el-scrollbar>
  </div>
</template>

<script>
import { mapGetters } from 'vuex'
import variables from '@/styles/variables.scss'

export default {
  data() {
    return {
      logo: 'https://i1.mallcoo.cn//sp_mall/6fi2j86d-a007-472a-873c-5eb14b4403c1_500x1_3_0_0.png',
      sideMen: [],
      activeMenu: '',
      oldActiveMenu: '',
    }
  },
  computed: {
    ...mapGetters(['sidebar', 'mallInfo', 'appId']),
    showLogo() {
      return this.$store.state.settings.sidebarLogo
    },
    variables() {
      return variables
    },
    isCollapse() {
      return !this.sidebar.opened
    },
    href_home() {
      let env = this.$store.getters.env
      return env === 'test' ? '//mp-t.mallcoo.cn' : '//mp.mallcoo.cn'
    },
  },
  mounted() {
    this.getSideMenu()
  },
  created() {},
  watch: {
    $route() {
      this.getSideMenu()
    },
  },
  methods: {
    findRoute(url) {
      let list = this.$store.getters.routes_map
      let item = list.find(i => {
        return url && url.includes(i.path)
      })
      return item
    },
    // link
    link(url) {
      if (!url) {
        return ''
      }
      if (url.startsWith('//')) {
        url = `${location.protocol}url`
      }
      const parsedUrl = new URL(url)
      let params = {}
      for (var pair of parsedUrl.searchParams.entries()) {
        params[pair[0]] = pair[1]
      }
      if (url.indexOf('/a/fun') > -1) {
        let route = this.findRoute(url) || {}
        return route.name
      } else {
        return url
      }
    },
    async getSideMenu(type) {
      // 修复点击其他外链菜单高亮项重置
      if (type === 'reset') {
        this.sideMen = []
      }

      // this.sideMen = this.$store.state.user.menus[this.$store.state.user.appId]
      let menus = this.$store.state.user.menus[this.appId]

      let activeMenu = ''
      const route = this.$route
      const { meta, name } = route
      activeMenu = name
      // if set path, the sidebar will highlight the path you set
      if (meta.activeMenu) {
        activeMenu = meta.activeMenu
      }
      this.activeMenu = activeMenu
      // 历史高亮
      this.oldActiveMenu = activeMenu

      // 商场下读二级菜单
      if (this.appId === '5') {
        let siteID = 1
        for (let i = 0; i < menus.length; i++) {
          let item = menus[i]
          let subitem = item.ChildMenuList || []
          for (let j = 0; j < subitem.length; j++) {
            let ssubitem = subitem[j].ChildMenuList || []
            for (let g = 0; g < ssubitem.length; g++) {
              if (ssubitem[g].Url.indexOf('/a/fun') > -1) {
                let route = this.findRoute(ssubitem[g].Url)
                if (route) {
                  siteID = i
                  await this.$store.dispatch('user/getFirstMenu', siteID)
                  break
                }
              }
            }
          }
        }
        this.$nextTick(() => {
          this.sideMen = menus[siteID].ChildMenuList
        })
      } else {
        this.$nextTick(() => {
          this.sideMen = menus
        })
      }
    },
    // index: 外链 | routeName
    handleSelect(index, indexPath, comp) {
      let url = comp.$attrs['data-item']

      const parsedUrl = new URL(url)
      let params = {}
      // 点击同菜单
      if (this.oldActiveMenu == index) {
        params.keytime = Date.now()
      }
      for (var pair of parsedUrl.searchParams.entries()) {
        params[pair[0]] = pair[1]
      }
      if (url.indexOf('/a/fun') > -1) {
        this.$router.push({ name: index, query: params })
        return
      }

      window.open(url, '_blank')
      // 重置高亮
      this.getSideMenu('reset')
    },
    // filterSubMenu
    childMenu(list) {
      return list.filter(i => {
        if (i.Url.indexOf('/a/fun') > -1) {
          let route = this.findRoute(i.Url) || {}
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
.el-scrollbar .el-menu {
  padding-bottom: 30px;
}

.sidebar-logo-container {
  position: relative;
  width: 100%;
  height: 50px;
  line-height: 50px;
  background: #0085d7;
  text-align: center;
  overflow: hidden;

  & .sidebar-logo-link {
    height: 100%;
    width: 100%;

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
