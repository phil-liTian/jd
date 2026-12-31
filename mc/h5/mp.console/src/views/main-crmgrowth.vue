<template>
  <!-- 
	name(必传)：应用名称
	url(必传)：应用地址，会被自动补全为http://localhost:3000/index.html
	baseroute(可选)：基座应用分配给子应用的基础路由，就是上面的 `/my-page`
	-->
  <micro-app name="crmgrowth" :url="childProjectAddress" @datachange="handleDataChange" inline disableSandbox></micro-app>
</template>

<script lang="ts">
import { defineComponent } from 'vue'
import { useStore } from 'vuex'
import { useRoute } from 'vue-router'
import { EventCenterForMicroApp } from '@micro-zoe/micro-app'

export default defineComponent({
  components: {},
  setup() {
    const store = useStore()
    const route = useRoute()

    // 子项目地址
    const childProjectAddress = route.query._host || process.env.VUE_APP_CRMGROWTH_URL

    /**
     * 监听子应用发来的命令
     */
    const handleDataChange = (e: any) => {
      const { type, data } = e.detail.data
      switch (type) {
        case 'updateRoute':
          store.dispatch('app/setChildAppRoute', data)
          break
      }
    }

    // 这里相当于onCreated
    // 全局注册通信对象
    ;(window as any).eventCenterForCrmgrowth = new EventCenterForMicroApp('crmgrowth')

    return {
      childProjectAddress,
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
