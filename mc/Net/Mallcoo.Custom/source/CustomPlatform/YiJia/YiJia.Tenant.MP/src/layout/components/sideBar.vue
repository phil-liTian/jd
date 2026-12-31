<template>
  <div>
    <el-scrollbar wrap-class="scrollbar-wrapper">
      <div class="logo" v-show="!isCollapse">
        <router-link to="/">
          <img src="@/assets/logo.jpg" :class="['sidebar-logo',{'collapse':isCollapse}]" />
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
        <el-submenu :index="subItem.index" v-for="subItem in showNavList" :key="subItem.index">
          <template slot="title">
            <i :class="subItem.icon"></i>
            <span slot="title">{{subItem.title}}</span>
          </template>
          <el-menu-item :index="item.index" v-for="item in subItem.list" :key="item.index">
            <router-link :to="item.src">{{item.text}}</router-link>
          </el-menu-item>
        </el-submenu>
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
          title: '店铺分布分析',
          index: '1',
          icon: 'el-icon-share',
          list: [
            { text: '店铺销售分析', permission: ['IngkaCentresTenant'], index: '1-1', src: '/shop/analysis', childSrc: '', isCheck: '' },
            { text: '店铺合同分析', permission: ['IngkaCentresTenant'], index: '1-2', src: '/shop/contract', childSrc: '', isCheck: '' },
          ],
        },
        {
          title: '店铺业绩明细',
          index: '2',
          icon: 'el-icon-s-data',
          list: [
            { text: 'PD租户业绩分析', permission: ['IngkaCentresTenant'], index: '2-1', src: '/achievement/pdanalysis', childSrc: '', isCheck: '' },
            { text: '单租户业绩分析', permission: ['IngkaCentresTenant'], index: '2-2', src: '/achievement/analysis', childSrc: '', isCheck: '' },
          ],
        },
        {
          title: '店铺租约计划',
          index: '3',
          icon: 'el-icon-date',
          list: [
            { text: '租约店铺分布', permission: ['IngkaCentresTenant'], index: '3-1', src: '/lease/distribute', childSrc: '', isCheck: '' },
            { text: '租约店铺维护', permission: ['IngkaCentresTenant'], index: '3-2', src: '/lease/defend', childSrc: '', isCheck: '' },
          ],
        },
      ],
      checkIndex: '',
      variables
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
  methods: {
    menuSelect(subItemIdx, itemIdx) {
      //导航高亮
      let self = this
      var path = window.location.hash.toLowerCase()
      self.navList.forEach(t => {
        t.list.forEach(g => {
          g.isCheck = ''
          if (path.indexOf(g.src.toLowerCase()) > -1 || (g.childSrc && path.indexOf(g.childSrc.toLowerCase()) > -1)) {
            g.isCheck = true
            self.checkIndex = g.index
          }
        })
      })
    },
    //根据权限点生成菜单
    async permission() {
      //获取权限点
      let res = await getpermissions()
      this.showNavList = []
      if (res.d !== undefined) {
        var _permissions = res.d;
        this.navList.forEach(o => {
          //深拷贝
          var _o = JSON.parse(JSON.stringify(o))
          _o.list = []
          if (o !== null && o.list !== undefined && o.list !== null) {
            o.list.forEach(p => {
              if (p.permission !== undefined && p.permission.length > 0) {
                p.permission.some(q => {
                  if (_permissions.indexOf(q) > -1) {
                    _o.list.push(p)
                    return true;
                  }
                })
              }
            })
          }
          if (_o.list.length > 0) {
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
