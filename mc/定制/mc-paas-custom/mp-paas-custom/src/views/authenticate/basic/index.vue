<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">{{ title }}</div>
      <div class="mg-con-box">
        <el-tabs v-model="type">
          <el-tab-pane name="1" label="主页面配置" v-if="checkPermission('verifyConfigView')">
            <config ref="configRef" :configData="data"></config>
          </el-tab-pane>
          <el-tab-pane name="2" label="分享配置" v-if="checkPermission('verifyConfigView')">
            <share ref="shareRef" :configData="data"></share>
          </el-tab-pane>
          <el-tab-pane name="3" label="高级配置" v-if="checkPermission('verifyConfigAdvancedView')">
            <senior ref="seniorRef" :configData="data"></senior>
          </el-tab-pane>
        </el-tabs>
      </div>
    </div>
  </div>
</template>

<script lang="ts" setup>
import config from './components/config.vue'
import share from './components/share.vue'
import senior from './components/senior.vue'
import store from '@/stores'
import { verifyConfig } from '@/api/student'
const route = useRoute()
let mallId: number = store.getters.mallId
const title = ref(route.meta.title)
const router = useRoute()
const type = ref('1')
const configRef = ref()
const shareRef = ref()
const seniorRef = ref()
let data = reactive({})
const getConfig = async () => {
  const res: any = await verifyConfig({})
  let data = {}
  if (res.m === 1 && res.d.bizCode == 1) {
    const result = res.d.data ? res.d.data : {}
    data = Object.assign(data, result)
  }
  configRef.value.initData(data)
  shareRef.value.initData(data)
  seniorRef.value.initData(data)
}
onMounted(() => {
  // 初始进入后加载数据
  getConfig()
})

onActivated(() => {
  type.value = router.query.type ? Number(router.query.type) : '1'
})
</script>
<style></style>
