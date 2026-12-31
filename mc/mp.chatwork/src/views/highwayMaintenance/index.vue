<template>
  <div class="page-container pageManage">
    <div class="page-title">
      高速公路维护
    </div>
    <div class="page-content">
      <div class="form">
        <form-item
          v-for="item of formItemList"
          :key="item.key"
          v-model="form[item.key]"
          :label="item.label"
          :placeholder="item.placeholder"
          :type="item.type"
          :props="item.key"
          value-width="200"
          v-bind="getAdditionalProps(item)"
        />
      </div>
      <el-button
        class="el-button_default"
        icon="Search"
        round
        plain
        @click="queryHighways"
      >
        查询
      </el-button>
      <div class="add-block">
        <el-button
          v-if="hasPermissionMap.hw_add"
          plain
          type="primary"
          icon="Plus"
          @click="addHighway"
        >
          新增高速公路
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
          v-for="item of tableColumns"
          :key="item.key"
          :label="item.label"
          :width="item.width"
          :prop="item.key"
          :formatter="item.formatter"
        />
        <el-table-column
          fixed="right"
          width="200"
          label="操作"
        >
          <template #default="scope">
            <el-button
              v-if="hasPermissionMap.hw_edit"
              type="primary"
              link
              @click="edit(scope.row)"
            >
              编辑
            </el-button>
            <el-button
              v-if="hasPermissionMap.hw_toggle"
              type="primary"
              link
              @click="changeStatus(scope.row)"
            >
              {{ scope.row.bizStatus === 1 ? '禁用' : '启用' }}
            </el-button>
            <el-button
              v-if="hasPermissionMap.hw_del"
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
    @refresh="queryHighways"
  />
</template>

<script lang="ts" setup>
import { ref, reactive, onMounted } from 'vue'
import { ElMessageBox, ElMessage } from 'element-plus'
import formItem from '@/components/formItem/index.vue'
import AddDialog from './add.vue'
import { tableColumns, formItemList } from './options'
import { getAdditionalProps } from '@/components/formItem/utils'
import { getHighwayPage, changeHighwayStatus, type GetHighwayPageParams } from '@/api/highway'
import type { HighwayInfoDTO } from '@/api/types/highway'
import { usePagination } from '@/hooks/pagination'
import { usePermission } from '@/utils/permission'

interface State {
  list: HighwayInfoDTO[]
}
const form = reactive<GetHighwayPageParams>({
  highwayKey: '',
  highwayClassification: '',
  status: '',
})

const state = reactive<State>({
  list: [],
})
const addDialogRef = ref<InstanceType<typeof AddDialog> | null>(null)

const requiredPermissions = ['hw_add', 'hw_edit', 'hw_toggle', 'hw_del', 'hw_list']
const { hasPermissionMap } = usePermission(requiredPermissions)

const addHighway = () => {
  addDialogRef.value?.openDialog()
}

const queryHighways = async () => {
  if (!hasPermissionMap.hw_list) {
    ElMessage.error(`暂无权限`)
    return
  }
  try {
    const requestData = {
      prePageIndex: pagination.pageIndex.value,
      pageIndex: pagination.pageIndex.value,
      pageSize: pagination.pageSize.value,
      usePage: true,
      highwayKey: form.highwayKey,
      highwayClassification: form.highwayClassification ? Number(form.highwayClassification) : undefined,
      status: form.status ? Number(form.status) : undefined,
    }
    const response = await getHighwayPage(requestData)

    if (response.data) {
      state.list = response.data || []
      pagination.setTotal(response.totalCount || 0)
    } else {
      state.list = []
      pagination.setTotal(0)
    }
  } catch (error) {
    console.error('查询高速公路信息失败:', error)
  }
}
const pagination = usePagination(queryHighways)


const edit = (row: HighwayInfoDTO) => {
  addDialogRef.value?.openDialog(row)
}

const changeStatus = async (row: HighwayInfoDTO) => {
  try {
    const action = row.bizStatus === 1 ? '禁用' : '启用'
    await ElMessageBox.confirm(`确认${action}当前高速公路？`, '提示', {
      confirmButtonText: '确定',
      cancelButtonText: '取消',
      type: 'warning',
    })

    const response = await changeHighwayStatus({
      id: Number(row.id),
      status: row.bizStatus === 1 ? 2 : 1, // 切换状态
    })

    if (response) {
      ElMessage.success(`${action}成功`)
      queryHighways() // 刷新列表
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

const removeHandler = async (row: HighwayInfoDTO) => {
  try {
    await ElMessageBox.confirm('确认删除当前高速公路？', '提示', {
      confirmButtonText: '确定',
      cancelButtonText: '取消',
      type: 'warning',
    })

    const response = await changeHighwayStatus({
      id: Number(row.id),
      status: -1, // 删除状态
    })

    if (response) {
      ElMessage.success('删除成功')
      queryHighways() // 刷新列表
    } else {
      ElMessage.error('删除失败')
    }
  } catch (error) {
    console.error('删除失败:', error)
  }
}

onMounted(() => {
  queryHighways()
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
</style>
