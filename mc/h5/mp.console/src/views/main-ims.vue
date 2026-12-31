<template>
  <!-- 
	name(必传)：应用名称
	url(必传)：应用地址，会被自动补全为http://localhost:3000/index.html
	baseroute(可选)：基座应用分配给子应用的基础路由，就是上面的 `/my-page`
	-->
  <micro-app name="ims" :url="childProjectAddress" @datachange="handleDataChange" inline disableSandbox></micro-app>

  <!-- 选券组件 - 集团层 -->
  <GroupCouponList ref="selectGroupCouponRef" :groupId="groupId" @selectCoupon="selectCouponCallback" />
  <!-- 选券组件 - 商场层 -->
  <MallCouponList ref="selectMallCouponRef" :mallId="mallId" @selectCoupon="selectCouponCallback" />
</template>

<script lang="ts">
import { defineComponent, ref } from 'vue'
import { useStore } from 'vuex'
import { useRoute } from 'vue-router'
import { getDictData } from '@/api/coupon'
import microApp, { EventCenterForMicroApp } from '@micro-zoe/micro-app'
import GroupCouponList from '@/components/SelectCoupon/groupCouponList.vue'
import MallCouponList from '@/components/SelectCoupon/mallCouponList.vue'

export default defineComponent({
  components: {
    GroupCouponList,
    MallCouponList,
  },
  setup() {
    const store = useStore()
    const route = useRoute()

    // 子项目地址
    const childProjectAddress = route.query._host || process.env.VUE_APP_IMS_URL
    // 集团ID
    const groupId = ref<any>()
    // 商场ID
    const mallId = ref<any>()
    // 选集团券组件ref
    const selectGroupCouponRef = ref<InstanceType<typeof GroupCouponList>>()
    // 选商场券组件ref
    const selectMallCouponRef = ref<InstanceType<typeof MallCouponList>>()

    /**
     * 获取字典数据
     */
    const getDict = async () => {
      const para: any = {}
      const res: any = await getDictData(para)
      if (res.bizCode === 1) {
        const dictData = res.data || {}
        store.dispatch('coupon/setDictData', dictData)
      }
    }

    /**
     * 监听子应用发来的命令
     */
    const handleDataChange = (e: any) => {
      const { type, data } = e.detail.data
      switch (type) {
        case 'updateRoute':
          store.dispatch('app/setChildAppRoute', data)
          break
        case 'selectCoupon':
          groupId.value = route.query.mgroupID ? parseInt(route.query.mgroupID as string) : undefined
          mallId.value = route.query.mallID ? parseInt(route.query.mallID as string) : undefined
          if (groupId.value) {
            selectGroupCouponRef.value?.handleOpen()
          }
          if (mallId.value) {
            selectMallCouponRef.value?.handleOpen()
          }
          break
      }
    }

    /**
     * 选择完券回调
     */
    const selectCouponCallback = (data: any) => {
      microApp.setData('ims', {
        type: 'selectCouponCallback',
        data,
      })
    }

    // 这里相当于onCreated
    getDict()
    // 全局注册通信对象
    ;(window as any).eventCenterForIms = new EventCenterForMicroApp('ims')

    return {
      childProjectAddress,
      groupId,
      mallId,
      selectGroupCouponRef,
      selectMallCouponRef,
      handleDataChange,
      selectCouponCallback,
    }
  },
})
</script>
<style scoped lang="scss">
micro-app {
  height: 100%;
}
</style>
