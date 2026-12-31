<template>
  <div class="pageitem">
    <div class="pagebox">
      <div class="page-top-v2 dis_flex">
        <h2>指标管理</h2>
      </div>
      <div class="page-main">
        <el-tabs v-model="activeName">
          <el-tab-pane label="通用_实体指标" name="common_entity"> <CommonEntityMeasure v-if="activeName == 'common_entity'" /></el-tab-pane>
          <el-tab-pane label="通用_事件指标" name="common_event"> <CommonEventMeasure v-if="activeName == 'common_event'" /></el-tab-pane>
          <el-tab-pane label="事件指标" name="event"> <EventMeasure v-if="activeName == 'event'" /></el-tab-pane>
        </el-tabs>
      </div>
    </div>
  </div>
</template>

<script lang="ts">
import { defineComponent, ref, reactive, onMounted } from 'vue'
import CommonEntityMeasure from './common_entity/index.vue'
import CommonEventMeasure from './common_event/index.vue'
import EventMeasure from './event/index.vue'
export default defineComponent({
  name: 'MeasureManage',
  components: { CommonEntityMeasure, CommonEventMeasure, EventMeasure },
  setup() {
    let activeName = ref('event')
    return {
      activeName,
    }
  },
})
</script>

<style scoped lang="scss">
.pageitem {
  .page-main {
    height: 100%;
    padding: 15px;
    .page-content {
      height: calc(100% - 140px);
    }
  }
  .icon {
    margin: 0 5px;
    cursor: pointer;
    color: #409eff;
  }
}
</style>
