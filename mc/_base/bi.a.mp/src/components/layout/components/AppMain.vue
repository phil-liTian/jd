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
import storeApp from '@/stores/app'
const appStore = storeApp()
export default defineComponent({
  name: 'AppMain',
  components: {},
  setup() {
    let q = ref('m')
    const route = useRoute()

    let key = computed(() => route.path + route.query.keytime || q.value)
    let catch_components = computed(() => appStore.catch_components)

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
  height: 100%;
  width: 100%;
  min-width: 1200px;
  background-color: #f1f3f7;
}
</style>

<style lang="scss">
.el-popup-parent--hidden {
  .c-fixed-header {
    padding-right: 15px;
  }
}
</style>
