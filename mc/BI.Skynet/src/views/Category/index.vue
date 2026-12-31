<template>
  <div class="pageitem">
    <div class="pagebox">
      <div class="page-top-v2 dis_flex">
        <h2>分类管理</h2>
      </div>
      <div class="page-main">
        <el-tabs v-model="activeName" @tab-change="handleClick">
          <el-tab-pane label="事件分类" name="event"> <EventCategory v-if="activeName == 'event'" :key="keys[0] + 'event'" /></el-tab-pane>
          <el-tab-pane label="实体属性分类" name="entity"> <EntityCategory v-if="activeName == 'entity'" :key="keys[1] + 'entity'" /></el-tab-pane>
        </el-tabs>
      </div>
    </div>
  </div>
</template>

<script lang="ts">
import { defineComponent, ref, toRefs, reactive, onMounted } from 'vue'
import _ from 'lodash'
import commJS from '@/scripts/common'
import EventCategory from './event.vue'
import EntityCategory from './entity.vue'
export default defineComponent({
  name: 'Category',
  components: { EventCategory, EntityCategory },
  setup() {
    let activeName = ref('event')
    let keys = reactive([0, 0])
    let maxHeight = ref(0)
    let getMaxHeight = () => {
      let height = document.documentElement.clientHeight
      maxHeight.value = commJS._point('eventCategory_manage') ? height - 270 : height - 240
    }

    let handleClick = () => {
      if (activeName.value == 'event') {
        keys[0]++
      } else {
        keys[1]++
      }
    }

    onMounted(() => {
      getMaxHeight()
    })

    window.onresize = function () {
      getMaxHeight()
    }
    return {
      activeName,
      maxHeight,
      keys,
      handleClick,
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
