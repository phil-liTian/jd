<template>
  <div>
    <el-scrollbar wrap-class="scrollbar-wrapper">
      <div class="logo" v-show="!isCollapse">
        <router-link to="/">
          <img src="@/assets/logo.png" :class="['sidebar-logo', { collapse: isCollapse }]" />
        </router-link>
      </div>
      <el-menu
        class="sidebar_menu"
        :default-active="checkIndex"
        :background-color="variables.menuBg"
        :text-color="variables.menuText"
        :unique-opened="true"
        :active-text-color="variables.menuActiveText"
        :collapse="isCollapse"
        @select="menuSelect"
      >
        <template v-for="subItem in showNavList">
          <template v-if="subItem.length > 1">
            <el-submenu :index="subItem.index" :key="subItem.index">
              <template slot="title">
                <i :class="subItem.icon"></i>
                <span slot="title">{{ subItem.title }}</span>
              </template>
              <el-menu-item :index="item.index" v-for="item in subItemt" :key="item.index">
                <router-link :to="item.src">{{ item.text }}</router-link>
              </el-menu-item>
            </el-submenu>
          </template>
          <template v-else>
            <el-menu-item :index="subItem.index" :key="subItem.index">
              <router-link :to="subItem.src">
                <i :class="subItem.icon"></i>
                <span>{{ subItem.text }}</span>
              </router-link>
            </el-menu-item>
          </template>
        </template>
      </el-menu>
    </el-scrollbar>
  </div>
</template>

<script>
import { mapGetters } from 'vuex'
import request from '@/utils/request'
import variables from '@/styles/variables.scss'
import { getpermissions } from '@/api/permission'

export default {
  data() {
    return {
      menus: [],
      showNavList: [],
      navList: [
        {
          title: '公众号列表',
          index: '1',
          icon: 'el-icon-s-data',
          text: '公众号列表',
          permission: ['WuYueWeChat_Basic'],
          index: '1-1',
          src: '/applist',
        },
        {
          title: '用户',
          index: '2',
          icon: 'el-icon-s-data',
          text: '用户',
          permission: ['WuYueWeChat_Basic'],
          index: '2-1',
          src: '/userlist',
        },
        {
          title: '关注来源',
          index: '3',
          icon: 'el-icon-s-grid',
          text: '关注来源',
          permission: ['WuYueWeChat_Basic'],
          index: '3-1',
          src: '/usersourcelist',
        },
        {
          title: '图文',
          index: '4',
          icon: 'el-icon-share',
          text: '图文',
          permission: ['WuYueWeChat_Basic'],
          index: '4-1',
          src: '/wechatarticlelist',
        },
        {
          title: '系统设置',
          index: '5',
          icon: 'el-icon-s-tools',
          text: '商场管理',
          permission: ['WuYueWeChat_MallList'],
          index: '5-1',
          src: '/baseset/malllist',
          childSrc: '/baseset/addmall',
          isCheck: '',
          // { text: '指标管理', permission: ['WuYueParkBI_ParkTarget_List'], index: '5-2', src: '/baseset/targetlist', childSrc: '/baseset/addtarget', isCheck: '' },
        },
      ],
      checkIndex: '',
      variables,
    }
  },
  computed: {
    ...mapGetters(['sidebar']),
    isCollapse() {
      return !this.sidebar.opened
    },
  },
  mounted() {
    this.permission()
    this.menuSelect()
  },
  watch: {
    $route(to, from) {
      console.log(to.path)
      var path = to.path
      self.navList.forEach(t => {
        t.isCheck = ''
        if (path.indexOf(t.src.toLowerCase()) > -1 || (t.childSrc && path.indexOf(t.childSrc.toLowerCase()) > -1)) {
          t.isCheck = true
          self.checkIndex = t.index
        }
      })
    },
  },
  methods: {
    menuSelect(subItemIdx, itemIdx) {
      //导航高亮
      let self = this
      var path = window.location.hash.toLowerCase()
      self.navList.forEach(t => {
        t.isCheck = ''
        if (path.indexOf(t.src.toLowerCase()) > -1 || (t.childSrc && path.indexOf(t.childSrc.toLowerCase()) > -1)) {
          t.isCheck = true
          self.checkIndex = t.index
        }
      })
    },
    //根据权限点生成菜单
    async permission() {
      //获取权限点
      let res = await getpermissions()
      this.showNavList = []
      if (res.d !== undefined) {
        var _permissions = res.d
        this.navList.forEach(o => {
          //深拷贝
          var _o = JSON.parse(JSON.stringify(o))
          _o.list = []
          if (o !== null) {
            if (o.list !== undefined && o.list !== null) {
              o.list.forEach(p => {
                if (p.permission !== undefined && p.permission.length > 0) {
                  p.permission.some(q => {
                    if (_permissions.indexOf(q) > -1) {
                      _o.list.push(p)
                      return true
                    }
                  })
                }
              })
            } else {
              if (o.permission != undefined && o.permission != null) {
                let _flag = o.permission.some(p => {
                  if (_permissions.indexOf(p) > -1) {
                    return true
                  }
                })
                if (_flag === false) {
                  _o = undefined
                }
              }
            }
          }
          if (_o != undefined) {
            this.showNavList.push(_o)
          }
        })
      }
    },
  },
}
</script>

<style lang="scss" scoped>
.logo {
  padding: 5px 0;
  background: #fff;
  text-align: center;
  img {
    width: 50%;
  }
}
</style>

<style lang="scss">
#app .hideSidebar .el-submenu > div.el-submenu__title {
  padding: 0 12px !important;
}
#app .sidebar-container .el-submenu .el-menu-item {
  padding: 0 !important;
  a {
    padding: 0 45px;
  }
}
#app .sidebar-container .el-submenu .el-menu-item.is-active {
  background: #001528 !important;
}
</style>
