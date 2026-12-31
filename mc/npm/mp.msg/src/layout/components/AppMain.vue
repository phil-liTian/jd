<template>
  <section class="app-main">
    <router-view :key="key" />
  </section>
</template>

<script>
export default {
  name: "AppMain",
  data() {
    return {
      q: ""
    };
  },
  computed: {
    key() {
      return this.$route.path + this.q;
    }
  },
  watch: {
    $route: function (v1) {
      this.q = JSON.stringify(v1.query);
    }
  },
  components: {}
};
</script>

<style scoped>
.app-main {
  /*50 = navbar  */
  min-height: calc(100vh);
  width: 100%;
  overflow: hidden;
  background-color: #f2f6fc;
}
.fixed-header + .app-main {
  padding-top: 60px;
}
</style>

<style lang="scss">
// fix css style bug in open el-dialog
.el-popup-parent--hidden {
  .fixed-header {
    padding-right: 15px;
  }
}
</style>
