<template>
  <div :class="classObj" class="app-wrapper">
    <sideBar class="sidebar-container" />
    <div class="main-container">
      <topHeader/>
      <app-main/>
    </div>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import sideBar from '@/layout/components/sideBar'
import appMain from '@/layout/components/appMain'
import topHeader from './components/topHeader'

export default {
  data() {
    return {}
  },
  components: { sideBar, appMain, topHeader },
  computed: {
    ...mapState({
      sidebar: state => state.app.sidebar,
    }),
    classObj() {
      return {
        hideSidebar: !this.sidebar.opened,
        openSidebar: this.sidebar.opened,
        withoutAnimation: this.sidebar.withoutAnimation,
      }
    },
  },
}
</script>
<style lang="scss" scoped>
@import '~@/styles/mixin.scss';
@import '~@/styles/variables.scss';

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

.fixed-header {
  position: fixed;
  top: 0;
  right: 0;
  z-index: 9;
  width: calc(100% - #{$sideBarWidth});
  transition: width 0.28s;
}

.hideSidebar .fixed-header {
  width: calc(100% - 54px);
}
</style>

