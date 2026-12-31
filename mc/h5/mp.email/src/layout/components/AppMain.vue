<template>
  <section class="app-main">
    <router-view v-slot="{ Component }">
      <keep-alive :include="catch_components">
        <component :is="Component" />
      </keep-alive>
    </router-view>
  </section>
</template>

<script>
import { defineComponent, watch, ref, computed } from 'vue'
import { useRoute } from 'vue-router'
import { useStore } from 'vuex'
export default defineComponent({
  name: 'AppMain',
  setup() {
    let q = ref('m')
    const route = useRoute()
    const store = useStore()
    let key = computed(() => {
      let key = route.query.keytime || q.value
      return route.path + key
    })
    let catch_components = computed(() => store.state.app.catch_components)

    watch(route, (v1) => {
      q.value = v1.query.keytime || 'm'
    })

    return {
      key,
      catch_components,
    }
  },
})
</script>

<style scoped>
.app-main {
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
.el-popup-parent--hidden {
  .fixed-header {
    padding-right: 15px;
  }
}
</style>
