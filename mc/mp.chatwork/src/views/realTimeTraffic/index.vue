<template>
  <div class="page-container pageManage">
    <div class="page-title">
      路况信息维护
    </div>
    <div class="page-tabs-container">
      <el-tabs
        v-model="state.tabValue"
        @tab-change="changeTab"
      >
        <el-tab-pane
          v-for="item of tabList"
          :key="item.value"
          :label="item.label"
          :name="item.value"
        />
      </el-tabs>
    </div>
    <div class="page-content">
      <div class="form">
        <form-item
          v-for="item of formItemListBase"
          :key="item.key"
          v-model="form[item.key]"
          :label="item.label"
          :placeholder="item.placeholder"
          :type="item.type"
          :props="item.key"
          value-width="200"
          v-bind="getAdditionalProps(item)"
        />
        <template v-if="state.tabValue === 1">
          <form-item
            v-for="item of formItemList1"
            :key="item.key"
            v-model="form[item.key]"
            :label="item.label"
            :placeholder="item.placeholder"
            :type="item.type"
            :value-width="200"
            v-bind="getAdditionalProps(item)"
          />
        </template>
        <template v-else-if="state.tabValue === 2">
          <form-item
            v-for="item of formItemList2"
            :key="item.key"
            v-model="form[item.key]"
            :value-width="200"
            :label="item.label"
            :placeholder="item.placeholder"
            :type="item.type"
            v-bind="getAdditionalProps(item)"
          />
        </template>
        <template v-else-if="state.tabValue === 3">
          <form-item
            v-for="item of formItemList3"
            :key="item.key"
            v-model="form[item.key]"
            value-width="200"
            :label="item.label"
            :placeholder="item.placeholder"
            :type="item.type"
            v-bind="getAdditionalProps(item)"
          />
        </template>
      </div>
      <el-button
        class="el-button_default"
        icon="Search"
        round
        plain
        @click="queryRealTimeTraffic"
      >
        查询
      </el-button>
      <div class="add-block">
        <el-button
          v-if="hasPermissionMap['rt_add']"
          plain
          type="primary"
          icon="Plus"
          @click="addItem"
        >
          路况信息
        </el-button>
      </div>
    </div>
    <div class="page-table">
      <el-table
        center
        :data="state.list"
        highlight-current-row
      >
        <el-table-column
          v-for="item of state.tableColumns"
          :key="item.key"
          :label="item.label"
          :width="item.width"
          :formatter="item.formatter"
          :prop="item.key"
        />

        <el-table-column
          fixed="right"
          width="200"
          label="操作"
        >
          <template #default="scope">
            <el-button
              v-if="hasPermissionMap['rt_edit']"
              type="primary"
              link
              @click="edit(scope.row)"
            >
              编辑
            </el-button>
            <el-button
              v-if="hasPermissionMap['rt_toggle']"
              type="primary"
              link
              @click="changeStatus(scope.row)"
            >
              {{ scope.row.releaseStatus === 1 ? '下线' : '上线' }}
            </el-button>
            <el-button
              v-if="hasPermissionMap['rt_del']"
              type="primary"
              link
              @click="removeHandler(scope.row)"
            >
              删除
            </el-button>
          </template>
        </el-table-column>
      </el-table>
      <!-- 分页器 -->
      <div class="mg-pagination-box">
        <el-pagination
          :current-page="pagination.pageIndex.value"
          :page-size="pagination.pageSize.value"
          :page-sizes="[10, 20, 30, 50]"
          :total="pagination.total.value"
          layout="total, sizes, prev, pager, next, jumper"
          @size-change="pagination.setPageSize"
          @current-change="pagination.setPageIndex"
        />
      </div>
    </div>
  </div>
  <AddDialog
    ref="addDialogRef"
    :tab-value="state.tabValue"
    @refresh="queryRealTimeTraffic"
  />
</template>

<script lang="ts" setup>
import { ref, reactive, onMounted } from 'vue'
import { ElMessageBox, ElMessage } from 'element-plus'
import formItem from '@/components/formItem/index.vue'
import AddDialog from './add.vue'
import { tabList, formItemListBase, formItemList1, formItemList2, formItemList3, table1Columns, table2Columns, table3Columns } from './options'
import { getAdditionalProps } from '@/components/formItem/utils'
import { getRealTimeTrafficPageList, changeTrafficStatus, deleteRealTimeTraffic, type RealTimeTrafficDto } from '@/api/realTimeTraffic'
import { usePagination } from '@/hooks/pagination'
import type { TableColumn } from '@/types/table'
import { usePermission } from '@/utils/permission'

interface RealTimeTrafficForm {
  roadName: string
  roadConditionType: string | number
  publishStatus: string | number
  tollStation: string | number
  serviceStation: string | number
  [key: string]: string | number
}

const state = reactive<{
  tabValue: number
  list: RealTimeTrafficDto[]
  tableColumns: TableColumn<RealTimeTrafficDto>[]
}>({
  tabValue: 1,
  list: [],
  tableColumns: table1Columns,
})

const form = reactive<RealTimeTrafficForm>({
  roadName: '',
  roadConditionType: '',
  publishStatus: '',
  tollStation: '',
  serviceStation: '',
})

const addDialogRef = ref<InstanceType<typeof AddDialog> | null>(null)

const permissionPoints = ['rt_add', 'rt_edit', 'rt_toggle', 'rt_del', 'rt_list']
const { hasPermissionMap } = usePermission(permissionPoints)

const queryRealTimeTraffic = async () => {
  if (!hasPermissionMap['rt_list']) {
    ElMessage.error(`暂无权限`)
    return
  }
  try {
    const requestData = {
      prePageIndex: pagination.pageIndex.value,
      pageIndex: pagination.pageIndex.value,
      pageSize: pagination.pageSize.value,
      usePage: true,
      type: state.tabValue,
      expresswayName: form.roadName,
      roadConditionType: form.roadConditionType,
      releaseStatus: form.publishStatus,
      name: (form.tollStation as string) || (form.serviceStation as string),
    }
    const response = await getRealTimeTrafficPageList(requestData)

    state.list = response.data || []
    pagination.setTotal(response.totalCount)
  } catch (error) {
    console.error('查询路况信息失败:', error)
  }
}

const edit = (row: RealTimeTrafficDto) => {
  addDialogRef.value?.openDialog(row)
}

const changeStatus = async (row: RealTimeTrafficDto) => {
  try {
    const action = row.releaseStatus === 1 ? '下线' : '上线'
    await ElMessageBox.confirm(`确认${action}当前路况信息？`, '提示', {
      confirmButtonText: '确定',
      cancelButtonText: '取消',
      type: 'warning',
    })

    const response = await changeTrafficStatus({
      id: Number(row.id),
      trafficStatus: row.releaseStatus === 1 ? 2 : 1, // 切换状态
    })

    if (response) {
      ElMessage.success(`${action}成功`)
      queryRealTimeTraffic() // 刷新列表
    } else {
      ElMessage.error(`${action}失败`)
    }
  } catch (error) {
    if (error !== 'cancel') {
      console.error('修改状态失败:', error)
      ElMessage.error('操作失败')
    }
  }
}

const removeHandler = async (row: RealTimeTrafficDto) => {
  try {
    await ElMessageBox.confirm('确认删除当前路况信息？', '提示', {
      confirmButtonText: '确定',
      cancelButtonText: '取消',
      type: 'warning',
    })

    const response = await deleteRealTimeTraffic({
      id: row.id,
      trafficDeleteStatus: -1,
    })

    if (response) {
      ElMessage.success('删除成功')
      queryRealTimeTraffic() // 刷新列表
    } else {
      ElMessage.error('删除失败')
    }
  } catch (error) {
    console.error('删除失败:', error)
  }
}

const pagination = usePagination(queryRealTimeTraffic)

const changeTab = (value: string | number) => {
  state.tabValue = Number(value)
  const index = tabList.findIndex((n) => n.value === value)
  state.tableColumns = [table1Columns, table2Columns, table3Columns][index]
  Object.keys(form).forEach((key) => {
    form[key as keyof RealTimeTrafficForm] = ''
  })
  queryRealTimeTraffic()
}

const addItem = () => {
  addDialogRef.value?.openDialog()
}

onMounted(() => {
  queryRealTimeTraffic()
})
</script>

<style lang="scss" scoped>
@use '../../assets/style/common.scss' as *;

.form {
  padding-top: 30px;
  display: flex;
}

.el-button_default.el-button {
  color: #3a8ee6;
  border-color: #3a8ee6;
  outline: 0;
  margin-left: 170px;
}

.add-block {
  margin: 0 20px 20px 20px;
  padding-top: 20px;
  border-top: 1px solid #e4e7ed;
  margin-top: 20px;
}

.el-table {
}
</style>
