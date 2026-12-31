<template>
  <div class="toolpage">
    <!-- 签名生成工具 -->
    <div class="toolItem" v-if="toolType === 'sign'">
      <h1>签名生成工具</h1>
      <signTemp />
    </div>

    <!-- API调试工具 -->
    <div class="toolItem" v-if="toolType === 'api'">
      <h1>API调试工具</h1>
      <apiTemp />
    </div>

    <!-- C端用户授权调试工具 -->
    <div class="toolItem" v-if="toolType === 'client'">
      <h1>C端用户授权调试工具</h1>
      <clientTemp />
    </div>

    <!-- 后台用户授权调试工具 -->
    <div class="toolItem" v-if="toolType === 'mpuser'">
      <h1>后台用户授权调试工具</h1>
      <mpuserTemp />
    </div>
  </div>
</template>

<script lang="ts">
import { defineComponent, reactive, toRefs, onMounted, computed, watch } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import signTemp from './sign.vue'
import apiTemp from './api.vue'
import clientTemp from './client.vue'
import mpuserTemp from './mpuser.vue'

export default defineComponent({
  name: 'tools',
  components: { signTemp, apiTemp, clientTemp, mpuserTemp },
  setup() {
    const route = useRoute()
    const router = useRouter()

    let state = reactive({
      toolType: '',
    })
    let queryToolType: any = computed(() => route.query.toolType)
    state.toolType = queryToolType.value
    onMounted(async () => {})

    return {
      ...toRefs(state),
    }
  },
})
</script>

<style lang="scss" scoped>
.toolpage {
  padding-top: 20px;
  width: 100%;
  height: 100%;
  background: #fff;
  display: flex;
  position: relative;
  h1 {
    font-size: 24px;
    padding-left: 15px;
  }
  .toolItem {
    width: 100%;
    min-width: 500px;
    max-width: 700px;
    margin: 0 auto;
  }
}
</style>
