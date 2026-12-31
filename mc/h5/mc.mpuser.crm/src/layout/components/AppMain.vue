<template>
  <section class="app-main">
    <keep-alive :include="catch_components">
      <router-view :key="key" />
    </keep-alive>
  </section>
</template>

<script>
export default {
  name: "AppMain",
  data() {
    return {
      q: "a",
    };
  },
  computed: {
    catch_components() {
      return this.$store.state.app.catch_components;
    },
    key() {
      const key = this.$route.query.keytime || this.q;
      return this.$route.path + key;
    },
  },
  watch: {
    $route: function (v1) {
      this.q = v1.query.keytime || "a";
    },
  },
};
</script>

<style scoped>
.app-main {
  /*50 = navbar  */
  min-height: calc(100vh);
  width: 100%;
  min-width: 1200px;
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
