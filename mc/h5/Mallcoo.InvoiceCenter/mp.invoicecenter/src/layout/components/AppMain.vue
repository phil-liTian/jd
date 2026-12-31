<template>
  <section class="app-main">
    <router-view v-slot="{ Component }">
      <keep-alive>
        <component :is="Component" :key="key" v-if="route.meta.keepAlive" />
      </keep-alive>
      <component :is="Component" :key="key" v-if="!route.meta.keepAlive" />
    </router-view>
  </section>
</template>

<script>
import { defineComponent, watch, ref, computed, onActivated } from "vue";
import { useRoute } from "vue-router";
export default defineComponent({
  name: "AppMain",
  components: {},
  setup() {
    let q = ref("");
    const route = useRoute();
    let key = computed(() => route.path + q.value);

    watch(route, (val) => {
      q.value = JSON.stringify(val.name);
    });

    return {
      key,
      route
    };
  },
});
</script>

<style scoped>
.app-main {
  min-height: calc(100vh);
  width: 100%;
  min-width: 1200px;
  overflow: hidden;
  background-color: #f2f6fc;
}

.fixed-header+.app-main {
  padding-top: 60px;
}
</style>

<style lang="scss">
.el-popup-parent--hidden {
  .fixed-header {
    padding-right: 15px;
  }
}
</style>
