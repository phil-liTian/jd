/* eslint-disable vue/no-use-v-if-with-v-for */
<template>
  <div>
    <div class="has-logo">
      <div class="sidebar-logo-container">
        <a :href="href_home" class="sidebar-logo-link">
          <svg-icon icon-class="logo" class="sidebar-logo" />
          <!-- <img src="@/assets/crmlogo.png" class="sidebar-logo" /> -->
        </a>
      </div>
      <el-scrollbar wrap-class="scrollbar-wrapper">
        <el-menu
          v-if="sideMen.length"
          :default-active="activeMenu"
          class="el-menu-vertical-demo"
          :collapse="isCollapse"
          :collapse-transition="false"
          :unique-opened="true"
          @select="handleSelect"
        >
          <el-submenu
            v-for="(item, idx) in sideMen"
            :key="idx"
            :index="idx.toString()"
            :show-timeout="10"
            :hide-timeout="10"
          >
            <template slot="title">
              <span slot="title">{{ item.Title }}</span>
            </template>
            <el-menu-item
              v-for="(subitem, subIdx) in childMenu(item.ChildMenuList)"
              v-if="subitem.IsDisPlay"
              :key="subIdx"
              :index="link(subitem.Url)"
              :data-item="subitem.Url"
              :data-target="subitem.Target"
              :title="subitem.Title"
            >
              {{ subitem.Title }}
            </el-menu-item>
          </el-submenu>
        </el-menu>
      </el-scrollbar>
    </div>
  </div>
</template>

<script>
import { mapGetters } from "vuex";
import variables from "@/styles/variables.scss";
export default {
  data() {
    return {
      logo: "/@sources_i1/sp_mall/6fi2j86d-a007-472a-873c-5eb14b4403c1_500x1_3_0_0.png",
      sideMen: [],
      sideChangeMen: [],
      changeIndex: "",
      isShowSideChangeMen: false,
      activeMenu: "",
      oldActiveMenu: "",
      icons: {
        0: "icon-home",
        1: "icon-operate",
        3: "icon-transaction",
        4: "icon-configure",
        5: "icon-member",
        6: "icon-service",
        7: "icon-manage",
        8: "icon-info",
        12: "icon-marketing",
        11: "icon-log"
      }
    };
  },
  computed: {
    ...mapGetters([
      "sidebar",
      "mallInfo",
      "appId",
      "siteId",
      "menus",
      "menusKey",
      "groupId",
      "projectId"
    ]),
    showLogo() {
      return this.$store.state.settings.sidebarLogo;
    },
    variables() {
      return variables;
    },
    isCollapse() {
      return !this.sidebar.opened;
    },
    href_home() {
      let env = this.$store.getters.env,
        url = window.MallcooApi.logoUrl;
      //url = url || `//mp${env === "test" ? "-t" : ""}.mallcoo.cn` + window.MallcooApi.urlAgent;
      url = url || `//${process.env.VUE_APP_COOKIE_DOMAIN}` + window.MallcooApi.urlAgent;

      return url;
    },
    menusCon() {
      const { appId, groupId, projectId } = this;
      const key = `${appId}-${groupId}-${projectId}`;
      return this.menus[key];
    }
  },
  watch: {
    $route() {
      this.getSideMenu();
    }
    // menusCon(val) {
    //   this.getSideMenu();
    // },
  },
  mounted() {
    this.getSideMenu();
  },
  created() {},
  methods: {
    findRoute(url) {
      const list = this.$store.getters.routes_map;
      const item = list.find(i => {
        return url && url.includes(i.path);
      });
      return item;
    },
    // link
    link(url) {
      if (!url) {
        return "";
      }
      if (url.startsWith("//")) {
        url = `${location.protocol}${url}`;
      }
      if (url.indexOf(window.MallcooApi.urlAgent) > -1) {
        const route = this.findRoute(url) || {};
        return route.name;
      } else {
        return url;
      }
    },
    getSideMenu(type) {
      // 修复点击其他外链菜单高亮项重置
      if (type === "reset" || this.oldAppId !== this.appId) {
        this.sideMen = [];
      }

      // this.sideMen = this.$store.state.user.menus[this.$store.state.user.appId]
      const menus = this.menusCon || [];

      let activeMenu = "";
      const route = this.$route;
      const { meta, name } = route;
      activeMenu = name;
      // if set path, the sidebar will highlight the path you set
      if (meta.activeMenu) {
        activeMenu = meta.activeMenu;
      }

      this.activeMenu = activeMenu;
      // 历史高亮
      this.oldActiveMenu = activeMenu;
      this.oldAppId = this.appId;

      this.$nextTick(() => {
        this.sideMen = menus;
      });
    },
    mouseHandle(index, groupid) {
      index = groupid == 0 ? this.siteId : index;
      const list = this.menusCon[index].ChildMenuList;
      if (index == this.siteId) {
        this.isShowSideChangeMen = false;
        return;
      }
      this.changeIndex = index;
      this.isShowSideChangeMen = true;
      this.sideChangeMen = list || [];
    },
    changeEnterHandle() {
      const { changeIndex, menusCon } = this,
        list = menusCon[changeIndex].ChildMenuList;
      this.isShowSideChangeMen = true;
      this.sideChangeMen = list || [];
    },
    leaveHandle() {
      this.isShowSideChangeMen = false;
    },
    // index: 外链 | routeName
    handleSelect(index, indexPath, comp) {
      const url = comp.$attrs["data-item"];
      const target = comp.$attrs["data-target"];
      const parsedUrl = new URL(url);
      const params = {};

      // 点击同菜单
      if (this.oldActiveMenu == index) {
        params.keytime = Date.now();
      }
      for (var pair of parsedUrl.searchParams.entries()) {
        params[pair[0]] = pair[1];
      }
      if (url.indexOf(window.MallcooApi.urlAgent) > -1) {
        this.$router.push({ name: index, query: params });
        return;
      }

      window.open(url, target);
      // 重置高亮
      this.getSideMenu("reset");
    },
    // filterSubMenu
    childMenu(list) {
      return list.filter(i => {
        if (i.Url.indexOf(window.MallcooApi.urlAgent) > -1) {
          const route = this.findRoute(i.Url) || {};
          if (!route.hidden) {
            return i;
          }
        } else {
          return i;
        }
      });
    }
  }
};
</script>

<style lang="scss" scoped>
.has-logo {
  position: relative;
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
  padding-top: 15px;
  padding-bottom: 30px;
}

.sidebar-logo-container {
  position: relative;
  width: 100%;
  height: 60px;
  line-height: 60px;
  background: #4a90e2;
  text-align: center;
  overflow: hidden;

  & .sidebar-logo-link {
    font-family: PangMenZhengDao;
    height: 100%;
    width: 100%;
    color: #fff;
    font-size: 28px;
    border-bottom: 1px solid #ebeef5;

    & .sidebar-logo {
      width: 4em;
      height: 2em;
      margin-right: 0px !important;
      margin-top: 2px;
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
