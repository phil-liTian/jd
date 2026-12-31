<template>
  <jt-page title="分类管理">
    <jt-form v-model:value="searchData" :col-props="{ span: 6 }" :form-items="cateSearchFormItems" @submit="fetchData" />

    <jt-table ref="tableRef" :transform-params="getParams" :transform-data-source="onTransformDatasource" :columns="columns" :api="lostRequest.requestGetLostPropertyList" @btn-click="handleBtnClick">
      <template #toolbar>
        <jt-button authCode="ct_add" type="primary" @click="handleAdd">
          <el-icon> <Plus /> </el-icon> 新增分类
        </jt-button>
      </template>
    </jt-table>

    <cate-add-dialog v-model:show="showAdd" :cart-data="editInfo" @get-data="fetchData" />
    <cate-move-dialog v-model:show="showMove" :origin-id="editInfo?.id" @remove="handleConfirmRemove" />
  </jt-page>
</template>

<script setup>
import { ref } from 'vue'
import { initCateColumns, cateSearchFormItems } from './data.config'
import lostRequest from '@/api/lostProperty'
import { useMessage } from '@/hooks/web/useMessage'
import CateAddDialog from './components/CateAddDialog.vue'
import CateMoveDialog from './components/CateMoveDialog.vue'

let _status
const CateStatusObj = { 1: '启用', 2: '停用', 3: '已删除' }
defineOptions({ name: 'CateManagement' })
const { createConfirm, ElMessage } = useMessage()
const showAdd = ref(false)
const showMove = ref(false)
const tableRef = ref(null)
const editInfo = ref({})
const searchData = ref({
  name: '',
  classifyStatus: '',
})

const columns = computed(() => {
  return initCateColumns()
})

const fetchData = () => {
  tableRef.value.fetchData()
}

const handleAdd = () => {
  editInfo.value = {}
  showAdd.value = true
}

const handleBtnClick = ({ item, row }) => {
  editInfo.value = row
  if (item.code === 'edit') {
    showAdd.value = true
  } else if (item.code === 'delete') {
    createConfirm({
      title: '提示',
      message: `确认删除当前物品分类【${row.name}】？`,
    }).then(() => {
      onUpdateStatus(row, 3)
    })
  } else {
    onUpdateStatus(row, item.code === 'disable' ? 2 : 1)
  }
}

const handleConfirmRemove = (targetData) => {
  onMove(targetData, _status)
}

const onMove = (row = {}, status) => {
  const data = {
    id: editInfo.value.id,
    status,
    targetId: row.targetId || '',
    targetName: row.targetName || '',
  }

  lostRequest.requestUpdateCateManagemenStatus(data).then(() => {
    tableRef.value.fetchData()
  })
  ElMessage.success(`${CateStatusObj[status]}成功`)
  showMove.value = false
}

const onUpdateStatus = async (row, status) => {
  if (status !== 1) {
    // 查询是否有关联订单
    const flag = await lostRequest.requestPostCheckCateHasOrder({
      id: row.id,
    })

    if (flag === 0) {
      // 没有关联的订单
      onMove(row, status)
    } else {
      _status = status
      showMove.value = true
    }
  } else {
    // 启用
    onMove(row, 1)
  }
}

const getParams = (params) => {
  return {
    ...params,
    ...searchData.value,
  }
}

const onTransformDatasource = (data) => {
  return data.map((item) => {
    return {
      ...item,
      weight: item.weight || '0',
      classifyStatusStr: CateStatusObj[item.classifyStatus || 1],
      // showBtns: item.classifyStatus === 1,
      showBtns: ['edit', { 1: 'disable', 2: 'enable' }[item.classifyStatus || 1], 'delete'],
    }
  })
}
</script>

<style scoped lang="scss">
.lost-register {
  padding: 20px;

  .btns {
    margin: 16px 0;
  }

  .form {
    .title {
      display: flex;
      align-items: center;
      margin-bottom: 15px;
      .icon {
        color: #e6a23c;
        font-size: 24px;
        margin-right: 15px;
      }
    }
  }
}
</style>
