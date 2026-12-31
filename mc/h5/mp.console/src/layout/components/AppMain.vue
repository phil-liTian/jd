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
  components: {},
  setup() {
    let q = ref('m')
    const route = useRoute()
    const store = useStore()

    let key = computed(() => route.path + route.query.keytime || q.value)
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
  height: 100%;
  width: 100%;
  min-width: 1200px;
  background-color: #f2f6fc;
}
</style>

<style lang="scss">
.ec-popup-parent--hidden {
  .c-fixed-header {
    padding-right: 15px;
  }
}
</style>
