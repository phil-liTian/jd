<template>
  <el-button style="margin: 20px 0" size="default" plain type="primary" :icon="Plus" @click="addMenu">添加菜单</el-button>
  <div class="draggable">
    <el-table
      v-show="tableData.data.length"
      :class="'dg-table-' + props.name"
      :data="tableData.data"
      :key="isUpdate"
      style="width: 900px; max-width: 100%; margin-bottom: 20px"
    >
      <el-table-column type="index" width="120" label="菜单序号"> </el-table-column>
      <el-table-column label="菜单类型">
        <template v-slot="scope">
          <span v-if="scope.row.menuType == 1">回复菜单</span>
          <span v-if="scope.row.menuType == 2">超链接菜单</span>
          <span v-if="scope.row.menuType == 3">小程序菜单</span>
        </template>
      </el-table-column>
      <el-table-column prop="text" label="菜单名称"> </el-table-column>
      <el-table-column label="操作" width="150px">
        <template v-slot="scope">
          <el-button link type="primary" size="small" @click="editMenu(scope.row, scope.$index)">编辑</el-button>
          <el-button link type="primary" size="small" @click="deleteMenu(scope.$index)">删除</el-button>
        </template>
      </el-table-column>
      <el-table-column label="拖拽排序" width="120px">
        <template v-slot="scope">
          <el-icon class="allow-drag-btn" :size="32" style="cursor: move"><Rank /></el-icon>
        </template>
      </el-table-column>
    </el-table>
  </div>

  <SelectMenuTypeModal ref="selectMenuTypeModalRef" @confirm="confirmMenu"></SelectMenuTypeModal>
</template>

<script lang="ts" setup>
import { ref, reactive, onMounted, nextTick, watch } from 'vue'
import { useRoute } from 'vue-router'
import { Plus, Rank } from '@element-plus/icons-vue'
import { ElLoading, ElMessage } from 'element-plus'
import SelectMenuTypeModal from '../SelectMenuTypeModal/index.vue'
import Sortable from 'sortablejs'

const selectMenuTypeModalRef = ref<InstanceType<typeof SelectMenuTypeModal> | null>(null)

interface Props {
  modelValue: any
  name: string
}

const props = withDefaults(defineProps<Props>(), {
  modelValue: [],
  name: '',
})

const emit = defineEmits<{
  (e: 'update:modelValue', value: any): void
}>()

const route = useRoute()
const mallID = ref(route.query.mallID || 0)
const tableData = reactive({
  data: [],
})
const editIndex = ref(0)
const isEdit = ref(false)
const isUpdate = ref(false)

watch(
  () => props.modelValue,
  (val) => {
    tableData.data = val || []
  },
  {
    deep: true,
    immediate: true,
  }
)

const addMenu = () => {
  isEdit.value = false
  editIndex.value = 0
  selectMenuTypeModalRef.value?.showData()
}

const editMenu = (row: any, index: number) => {
  const d = JSON.parse(JSON.stringify(row))
  isEdit.value = true
  editIndex.value = index
  selectMenuTypeModalRef.value?.showData(d)
}

const deleteMenu = (index: number) => {
  tableData.data.splice(index, 1)
  tableData.data.forEach((item: any, index: number) => {
    item.order = index
  })
  emit('update:modelValue', tableData.data)
}

const confirmMenu = (data: any) => {
  const d = JSON.parse(JSON.stringify(data))
  d.order = tableData.data.length
  if (isEdit.value) {
    tableData.data[editIndex.value] = d
  } else {
    tableData.data.push(d)
  }
  emit('update:modelValue', tableData.data)
}

const initTableDrag = async () => {
  const table: any = document.querySelector('.dg-table-' + props.name + ' .el-table__body-wrapper tbody')
  Sortable.create(table, {
    animation: 150,
    disabled: false,
    handle: '.dg-table-' + props.name + ' .allow-drag-btn',
    group: {
      pull: false,
      put: false,
    },
    onEnd: async ({ newIndex, oldIndex }) => {
      const currentRow = tableData.data.splice(oldIndex, 1)[0]
      tableData.data.splice(newIndex, 0, currentRow)
      tableData.data.forEach((item: any, index: number) => {
        item.order = index
      })
      isUpdate.value = !isUpdate.value // 触发table视图更新
      await nextTick()
      initTableDrag()
    },
  })
}

onMounted(async () => {
  await nextTick()
  initTableDrag()
})
</script>

<stype scope lang="scss"></stype>
