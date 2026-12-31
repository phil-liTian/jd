<template>
  <div></div>
</template>

<script lang="ts">
import { defineComponent } from 'vue'
import { useStore } from 'vuex'

export default defineComponent({
  components: {},
  setup() {
    const store = useStore()

    // 根据账号类型做重定向跳转
    const userInfo = store.getters.userInfo
    switch (userInfo.IdentityType) {
      case 1: // 内部用户
      case 6: // 运营用户
      case 8: // 集团用户
      case 4: // 多商场用户
        location.href = `${process.env.VUE_APP_LOCAL}a/org/project/list`
        break
      case 2: // 单商场用户
        location.href = `${process.env.VUE_APP_LOCAL}a/org/home/index?mallID=${userInfo.MallIDList?.[0]}`
        break
    }

    return {}
  },
})
</script>
<style scoped lang="scss">
</style>
