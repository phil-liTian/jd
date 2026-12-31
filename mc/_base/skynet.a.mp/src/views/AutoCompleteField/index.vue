<template>
  <div class="pageitem">
    <div class="pagebox">
      <div class="page-top-v2 dis_flex">
        <h2>字段联想管理</h2>
      </div>
      <div class="page-main">
        <el-tabs v-model="activeName" @tab-change="handleClick">
          <el-tab-pane label="事件属性" name="event">
            <EventFields v-if="activeName == 'event'" :key="keys[0]" />
          </el-tab-pane>
          <el-tab-pane label="实体属性" name="entity">
            <EntityFields v-if="activeName == 'entity'" :key="keys[1]" />
          </el-tab-pane>
        </el-tabs>
      </div>
    </div>
  </div>
</template>

<script lang="ts">
import { defineComponent, ref, toRefs, reactive, onMounted } from 'vue'
import _ from 'lodash'
import EventFields from './eventField.vue'
import EntityFields from './entityField.vue'
export default defineComponent({
  name: 'autoCompleteField',
  components: { EventFields, EntityFields },
  setup() {
    let activeName = ref('event')
    let keys = reactive([0, 0])

    let handleClick = () => {
      if (activeName.value == 'event') {
        keys[0]++
      } else {
        keys[1]++
      }
    }

    onMounted(() => {})

    return {
      activeName,
      keys,
      handleClick,
    }
  },
})
</script>

<style scoped lang="scss">
.pageitem {
  .page-main {
    background: #fff;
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
