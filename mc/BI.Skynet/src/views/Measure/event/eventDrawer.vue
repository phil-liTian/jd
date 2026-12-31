<template>
  <el-drawer v-model="drawer" direction="rtl" @close="cancel" size="65%" :append-to-body="true" :destroy-on-close="true">
    <template #header>
      <el-text class="drawer-title">{{ drawerTitle }}</el-text>
    </template>
    <el-tabs v-model="activeName">
      <el-tab-pane label="通用固定指标" name="fixed">
        <FixedMeasure v-if="activeName == 'fixed'" :condEvent="selectedEvent" ref="fixedMeasureRef"
      /></el-tab-pane>
      <el-tab-pane label="自定义指标" name="custom">
        <CustomMeasure v-if="activeName == 'custom'" :condEvent="selectedEvent" ref="customMeasureRef"
      /></el-tab-pane>
    </el-tabs>
    <div class="footbtns">
      <!-- <el-button class="cancel" round @click="cancel">取 消</el-button>
      <el-button type="primary" round @click="submit">保 存</el-button> -->
    </div>
  </el-drawer>
</template>
<script lang="ts">
import { defineComponent, ref, reactive, onMounted, onUnmounted } from 'vue'
import FixedMeasure from './fixed.vue'
import CustomMeasure from './custom.vue'
import bus from '@/utils/mittbus'
export default defineComponent({
  name: 'Measuredrawer',
  components: { FixedMeasure, CustomMeasure },
  setup() {
    let activeName = ref('fixed')
    let selectedEvent = ref()
    let drawer = ref(false)
    let drawerTitle = ref('')
    let fixedMeasureRef = ref()

    const cancel = () => {
      drawer.value = false
    }

    const submit = () => {
      if (fixedMeasureRef.value.valdiate()) {
        fixedMeasureRef.value.submit()
        drawer.value = false
      }
    }

    onMounted(async () => {
      bus.on('onEventMeasureDrawer', (event: any) => {
        console.log(event)
        selectedEvent.value = event
        drawerTitle.value = `事件指标管理(${event.nameZh})`
        drawer.value = true
      })
    })

    onUnmounted(() => {
      console.log('unmounted')
      bus.off('onEventMeasureDrawer')
      drawer.value = false
    })

    return {
      drawer,
      activeName,
      drawerTitle,
      fixedMeasureRef,
      selectedEvent,
      cancel,
      submit,
    }
  },
})
</script>

<style scoped lang="scss">
.pageitem {
  .page-main {
    height: 100%;
    background: #fff;
    padding: 15px;
    padding-top: 70px;
    .page-content {
      height: calc(100% - 140px);
    }
    .page-search-c {
      align-items: center;
      justify-content: flex-end;
      display: flex;
      margin-bottom: 16px;
      .el-select {
        max-width: 200px;
        margin-right: 10px;
      }
      .el-input {
        max-width: 200px;
        margin-right: 10px;
      }
    }
  }
  .icon {
    margin: 0 5px;
    cursor: pointer;
    color: #409eff;
  }
}
</style>
