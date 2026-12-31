<template>
  <div class="drawer-main">
    <div class="head-operat">
      <el-select size="large" clearable v-model="isVisible" filterable @change="filterEvents" placeholder="是否可见">
        <el-option label="可见" :value="true" key="1"> </el-option>
        <el-option label="不可见" :value="false" key="2"> </el-option>
      </el-select>
      <el-button type="primary" round size="large" @click="add">+新建自定义指标</el-button>
    </div>
    <el-table :data="showTableData" border style="width: 100%; margin-top: 16px">
      <el-table-column prop="name" label="指标名称" width="150">
        <template #default="scope">
          <div class="dis_flex">
            <el-icon class="el-icon-nocolor">
              <i v-if="scope.row.isVisible" class="iconfont icon-xianshi"></i>
              <i v-else class="iconfont icon-yincang"></i>
            </el-icon>
            <span>{{ scope.row.name }}</span>
          </div>
        </template>
      </el-table-column>
      <el-table-column prop="nameZh" label="中文描述" width="150"> </el-table-column>
      <el-table-column prop="expressionBiz" label="指标定义" min-width="300"> </el-table-column>
      <el-table-column prop="description" label="指标备注" min-width="300"> </el-table-column>
      <el-table-column prop="position" label="显示顺序" width="100"> </el-table-column>
      <el-table-column class-name="cell-edit" fixed="right" label="操作" width="100">
        <template #default="scope">
          <el-button type="text" @click="edit(scope.row)">编辑</el-button>
          <el-button :class="{ disabled_del: !scope.row.canDel }" type="text" @click="del(scope.row)">删除</el-button>
          <!-- <el-icon>
            <EditPen @click="edit(scope.row)" />
          </el-icon>
          <el-icon class="icon_i" @click="del(scope.row)">
            <Delete />
          </el-icon> -->
        </template>
      </el-table-column>
    </el-table>
  </div>
  <customDrawer v-if="customDrawerVisible" :condEvent="condEvent" :edititem="curitem" @close="customDrawerVisible = false" @submit="submit" />
</template>
<script lang="ts" setup>
import { defineComponent, reactive, ref, PropType, watch, computed, onMounted } from 'vue'
import _ from 'lodash'
import { useRouter, useRoute } from 'vue-router'
import { ElMessage, ElMessageBox } from 'element-plus'
import customDrawer from './customDrawer.vue'
import { getEventCustomMeasure, putMeasure, deleteMeasure } from '@/api/measure'
const props = defineProps<{
  condEvent: object
}>()

let route = useRoute()
let loading = ref(false)
let loadingText = ref('')
let tableData: any = ref([])
let showTableData: any = ref([])
const curitem = ref({})

const getlist = async () => {
  let res: any = await getEventCustomMeasure((props.condEvent as any).id)
  tableData.value = res
  filterList()
}
const filterList = () => {
  if (isVisible.value || isVisible.value === false) {
    showTableData.value = _.cloneDeep(tableData.value).filter((x) => x.isVisible == isVisible.value)
  } else {
    showTableData.value = _.cloneDeep(tableData.value)
  }
}

const isVisible = ref()
const filterEvents = () => {
  filterList()
}

const customDrawerVisible = ref(false)
const edit = (row: any) => {
  curitem.value = _.cloneDeep(row)
  customDrawerVisible.value = true
}
const del = (row: any) => {
  ElMessageBox.confirm(`确认删除自定义指标 ${row.name}`, '提示', {
    roundButton: true,
  })
    .then(() => {
      deleteMeasure({ id: row.id }).then(() => {
        getlist()
      })
    })
    .catch(() => {})
}
const add = () => {
  curitem.value = {}
  customDrawerVisible.value = true
}
const closeDrawer = () => {}
const submit = async () => {
  customDrawerVisible.value = false
  await getlist()
}

onMounted(async () => {
  await getlist()
  setTimeout(() => {
    loading.value = false
  }, 300)
})
</script>
<style scoped lang="scss">
.drawer-main {
  .head-operat {
    display: flex;
    justify-content: space-between;
  }
  .el-input {
    width: 400px;
  }
}
.el-icon-nocolor {
  margin-right: 5px;
  color: #909399;
}
.el-table {
  :deep(th.el-table__cell) {
    background-color: #f5f7fa !important;
  }
}
</style>
