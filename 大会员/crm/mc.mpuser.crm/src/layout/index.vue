<template>
  <div :class="classObj" class="app-wrapper">
    <div
      v-if="device === 'mobile' && sidebar.opened"
      class="drawer-bg"
      @click="handleClickOutside"
    />
    <sidebar class="sidebar-container" @click.native="handleClose" />
    <div class="main-container">
      <div :class="{ 'fixed-header': fixedHeader }">
        <span class="menu-svg" @click="menuHandle">
          <svg-icon v-if="sidebar.opened" icon-class="toggleleft" />
          <svg-icon v-else icon-class="toggleright" />
        </span>
        <navbar />
      </div>
      <app-main />
    </div>
  </div>
</template>

<script>
import { Navbar, Sidebar, AppMain } from "./components";
import LoadMixin from "./mixin/LoadHandle";
import { mapGetters } from "vuex";

export default {
  name: "Layout",
  components: {
    Navbar,
    Sidebar,
    AppMain
  },
  mixins: [LoadMixin],
  computed: {
    ...mapGetters(["appId", "groupId", "projectId"]),
    mallName() {
      return this.$store.state.user.mallInfo.MallName;
    },
    sidebar() {
      return this.$store.state.app.sidebar;
    },
    device() {
      return this.$store.state.app.device;
    },
    fixedHeader() {
      return this.$store.state.settings.fixedHeader;
    },
    classObj() {
      return {
        hideSidebar: !this.sidebar.opened,
        openSidebar: this.sidebar.opened,
        noOneMenu: this.appId != 5,
        withoutAnimation: this.sidebar.withoutAnimation,
        mobile: this.device === "mobile"
      };
    }
  },
  methods: {
    handleClose() {
      this.$store.dispatch("app/offProject");
    },
    menuHandle() {
      this.$store.dispatch("app/toggleSideBar", { withoutAnimation: false });
    },
    handleClickOutside() {
      this.$store.dispatch("app/closeSideBar", { withoutAnimation: false });
    }
  }
};
</script>

<style lang="scss" scoped>
@import "~@/styles/mixin.scss";
@import "~@/styles/variables.scss";

.menu-svg {
  font-size: 20px;
  color: #606266;
  float: left;
  position: relative;
  z-index: 2;
  left: 10px;
  height: 60px;
  line-height: 60px;
}
.app-wrapper {
  @include clearfix;
  position: relative;
  height: 100%;
  width: 100%;
  &.mobile.openSidebar {
    position: fixed;
    top: 0;
  }
}
.drawer-bg {
  background: #000;
  opacity: 0.3;
  width: 100%;
  top: 0;
  height: 100%;
  position: absolute;
  z-index: 999;
}

.fixed-header {
  position: fixed;
  top: 0;
  right: 0;
  z-index: 9;
  width: calc(100% - #{$sideBarWidth});
  min-width: 1000px;
  transition: width 0.28s;
  background: #fff;
  z-index: 2000;
  box-shadow: 0 1px 4px rgba(0, 21, 41, 0.1);
}

.hideSidebar .fixed-header {
  width: calc(100% - 10px);
}

.mobile .fixed-header {
  width: 100%;
}
</style>
