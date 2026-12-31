<template>
  <div class="copyproject">
    <div class="search">
      <el-input v-model="keywords" type="textarea" placeholder="请输入项目ID或名称关键字（支持批量搜索，每个项目一行）" :autosize="true" @input="onInput" />
    </div>
    <div class="checkbtns">
      <div class="btn-item">
        <el-checkbox v-model="checkAll" :indeterminate="isIndeterminate" @change="handleCheckAllChange" />
        <span>全选</span>
      </div>
    </div>
    <div class="projectlist" v-if="isMounted">
      <el-checkbox-group v-model="checkedCities" v-infinite-scroll="load" @change="handleCheckedCitiesChange">
        <el-checkbox v-for="item in showProjects" :key="item.projectID" :label="item.projectID" :disabled="item.disabled">
          {{ item.name }}（{{ item.projectID }}）
        </el-checkbox>
      </el-checkbox-group>
    </div>
  </div>
</template>

<script lang="ts" setup>
import { ref, reactive, computed, onMounted, watch } from 'vue'
import { useStore } from 'vuex'
import _ from 'lodash'
const store = useStore()

const props = defineProps<{
  activeIds: Array<number>
}>()

let projectList = _.cloneDeep(store.state.projectList)
let keywords = ref('')
let checkAll = ref(false)
let isIndeterminate = ref(false)
let checkedCities = ref([])
let filterProjects = ref([]) // 筛选后数据
let page = ref(1)

projectList = projectList.map((x) => {
  x.disabled = props.activeIds.includes(x.projectID)
  return x
})

const handleCheckAllChange = (val: boolean) => {
  checkedCities.value = val ? filterProjects.value.filter((x: { disabled: boolean }) => !x.disabled).map((x: { projectID: number }) => x.projectID) : []
  isIndeterminate.value = false
}
const handleCheckedCitiesChange = (checkarr: string[]) => {
  const checkedCount = checkarr.length
  checkAll.value = checkedCount === filterProjects.value.length
  isIndeterminate.value = checkedCount > 0 && checkedCount < filterProjects.value.length
}
const load = () => {
  if (showProjects.value.length < filterProjects.value.length) {
    page.value++
  }
}
const inputFilter = () => {
  checkedCities.value = []
  checkAll.value = false
  isIndeterminate.value = false

  let nameItems = (keywords.value || '').split('\n').filter((x) => x)
  filterProjects.value = projectList
  if (!nameItems.length) {
    filterProjects.value = projectList
  } else {
    filterProjects.value = projectList.filter((x) => {
      return nameItems.some((y) => x.name.includes(y) || String(x.projectID).includes(y))
    })
  }
  page.value = 1
}
inputFilter()
const onInput = _.debounce(
  () => {
    inputFilter()
  },
  500,
  {
    trailing: true,
  }
)

// 显示数据  加载完再渲染
const showProjects = computed(() => {
  return filterProjects.value.slice(0, page.value * 40)
})
const isMounted = ref(false)
onMounted(() => {
  isMounted.value = true
})

const exportCopyProject = () => {
  return checkedCities.value
}
defineExpose({
  exportCopyProject,
})
</script>

<style lang="scss" scoped>
.copyproject {
  .search {
    :deep(.el-textarea) {
      .el-textarea__inner {
        max-height: 100px;
        min-height: 40px !important;
        overflow-y: scroll;
      }
    }
  }
  .checkbtns {
    margin-top: 15px;
    display: flex;
    .btn-item {
      margin-right: 10px;
      display: flex;
      align-items: center;
      .el-checkbox {
        margin-right: 5px;
      }
    }
  }
  .projectlist {
    .el-checkbox-group {
      max-height: 300px;
      overflow-y: scroll;
      :deep(.el-checkbox) {
        width: calc(33.3% - 5px);
        margin-right: 5px;
        .el-checkbox__label {
          width: 100%;
          overflow: hidden;
          text-overflow: ellipsis;
          white-space: nowrap;
        }
      }
    }
  }
}
</style>
