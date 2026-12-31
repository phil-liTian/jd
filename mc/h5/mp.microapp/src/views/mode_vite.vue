<template>
  <!-- 
	name(必传)：应用名称
	url(必传)：应用地址，会被自动补全为http://localhost:3000/index.html
	baseroute(可选)：基座应用分配给子应用的基础路由，就是上面的 `/my-page`
	-->
  <micro-app
    :name="route.meta.name"
    :url="route.meta.url"
    @datachange="handleDataChange"
    iframe
  ></micro-app>
</template>

<script lang="ts">
import { defineComponent, onBeforeMount } from 'vue'
import { useStore } from 'vuex'
import { useRoute } from 'vue-router'
import microApp from '@micro-zoe/micro-app'
import { EventCenterForMicroApp } from '@micro-zoe/micro-app'

export default defineComponent({
  components: {},
  setup() {
    const route = useRoute()
    const store = useStore()

    /**
     * 监听子应用发来的命令
     */
    const handleDataChange = (e: any) => {
      // console.log(e.detail.data)
      const { type, data } = e.detail.data
      switch (type) {
        case 'updateRoute':
          store.dispatch('app/setChildAppRoute', data)
          break
      }
    }

    return {
      route,
      handleDataChange,
    }
  },
})
</script>
<style scoped lang="scss">
micro-app {
  height: 100%;
}
</style>
