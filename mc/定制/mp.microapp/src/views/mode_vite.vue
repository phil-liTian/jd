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
      const { type, data } = e.detail.data
      switch (type) {
        case 'updateRoute':
          store.dispatch('app/setChildAppRoute', data)
          break
        case 'setLayout': // 子应用请求基座隐藏/显示外壳（header+menu）
          store.dispatch('app/setHideLayoutByChild', !!data?.hideLayout)
          break
      }
    }

    // microApp.setGlobalData() 设置全局数据， 子应用可通过 (window as any).microApp?.getGlobalData() 获取主应用
    const userInfo = store.state.user.userInfo
    microApp.setGlobalData({ userInfo })

    setTimeout(() => {
      store.dispatch('user/getProjectDropdown')
    }, 100)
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
