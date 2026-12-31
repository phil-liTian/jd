<template>
  <div>
    <div class="has-logo">
      <div class="sidebar-logo-container">
        <a :href="href_home" class="sidebar-logo-link">
          <svg-icon icon-class="logo" class="sidebar-logo"></svg-icon>
        </a>
      </div>
      <el-scrollbar wrap-class="scrollbar-wrapper">
        <el-menu
          :default-active="activeMenu"
          class="el-menu-vertical-demo"
          :collapse="isCollapse"
          :collapse-transition="false"
          :unique-opened="true"
          @select="handleSelect"
          v-if="sideMen.length"
        >
          <el-submenu
            :index="idx.toString()"
            v-for="(item, idx) in sideMen"
            :show-timeout="10"
            :hide-timeout="10"
            :key="idx"
          >
            <template slot="title">
              <span slot="title">{{ item.Title }}</span>
            </template>
            <el-menu-item
              :index="link(subitem.Url)"
              :data-item="subitem.Url"
              :data-target="subitem.Target"
              v-for="(subitem, subIdx) in childMenu(item.ChildMenuList)"
              v-if="subitem.IsDisPlay"
              :key="subIdx"
              :title="subitem.Title"
              >{{ subitem.Title }}</el-menu-item
            >
          </el-submenu>
        </el-menu>
      </el-scrollbar>
    </div>
  </div>
</template>

<script>
import { mapGetters } from "vuex";
import variables from "@/styles/variables.scss";
import config from "@/utils/config";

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
        11: "icon-log",
      },
    };
  },
  computed: {
    ...mapGetters([
      "sidebar",
      "mallInfo",
      "appId",
      "siteId",
      "menus",
      "groupId",
      "projectId",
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
      //url = url ? url : `//mp${env === "test" ? "-t" : ""}.mallcoo.cn/a/crm`;
      url = url ? url : `//${config.mpHost}/a/crm`;

      return url;
    },
    menusCon() {
      let { appId, groupId, projectId } = this;
      let key = `${appId}-${groupId}-${projectId}`;

      return this.menus[key];
    },
  },
  mounted() {
    this.getSideMenu();
  },
  created() {},
  watch: {
    $route() {
      this.getSideMenu();
    },
  },
  methods: {
    findRoute(url) {
      let list = this.$store.getters.routes_map;
      let item = list.find((i) => {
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
      if (url.indexOf("/a/crmrisk3") > -1) {
        let route = this.findRoute(url) || {};
        return route.name;
      } else {
        return url;
      }
    },
    async getSideMenu(type) {
      // 修复点击其他外链菜单高亮项重置
      if (type === "reset" || this.oldAppId !== this.appId) {
        this.sideMen = [];
      }

      // this.sideMen = this.$store.state.user.menus[this.$store.state.user.appId]
      let menus = this.menusCon || [];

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
      let list = this.menusCon[index].ChildMenuList;
      if (index == this.siteId) {
        this.isShowSideChangeMen = false;
        return;
      }
      this.changeIndex = index;
      this.isShowSideChangeMen = true;
      this.sideChangeMen = list ? list : [];
    },
    changeEnterHandle() {
      let { changeIndex, menusCon } = this,
        list = menusCon[changeIndex].ChildMenuList;
      this.isShowSideChangeMen = true;
      this.sideChangeMen = list ? list : [];
    },
    leaveHandle() {
      this.isShowSideChangeMen = false;
    },
    // index: 外链 | routeName
    handleSelect(index, indexPath, comp) {
      const url = comp.$attrs["data-item"];
      const target = comp.$attrs["data-target"];
      const parsedUrl = new URL(url);
      let params = {};

      // 点击同菜单
      if (this.oldActiveMenu == index) {
        params.keytime = Date.now();
      }
      for (var pair of parsedUrl.searchParams.entries()) {
        params[pair[0]] = pair[1];
      }
      if (url.indexOf("/a/crmrisk3") > -1) {
        this.$router.push({ name: index, query: params });
        return;
      }

      window.open(url, target);
      // 重置高亮
      this.getSideMenu("reset");
    },
    // filterSubMenu
    childMenu(list) {
      return list.filter((i) => {
        if (i.Url.indexOf("/a/crmrisk3") > -1) {
          let route = this.findRoute(i.Url) || {};
          if (!route.hidden) {
            return i;
          }
        } else {
          return i;
        }
      });
    },
  },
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
