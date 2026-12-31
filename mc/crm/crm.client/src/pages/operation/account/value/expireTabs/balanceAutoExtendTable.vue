<template>
  <div class="expire-config">
    <!-- 搜索区域 -->
    <div class="page-search">
      <div class="search-l">
        <el-input v-model="searchForm.vpcTitle" placeholder="请输入规则名称搜索" clearable />
        <el-select v-model="searchForm.versionStatus" placeholder="状态" clearable>
          <el-option v-for="item in STATUS_OPTIONS1" :key="item.value" :label="item.label" :value="item.value" />
        </el-select>
      </div>
      <div class="search-r">
        <el-button type="primary" @click="getList" icon="Search">查询</el-button>
        <el-button @click="handleReset" icon="Refresh">重置</el-button>
      </div>
    </div>

    <!-- 操作区域 -->
    <div class="action-section" style="margin-left: 0">
      <span>当账户余额发生过期时，如果满足下列规则，则会按照下列规则执行自动延期</span>
      <el-button v-if="checkPermission('ValuePostponeruleCreate')" type="primary" @click="addRule" icon="Plus">新建规则</el-button>
    </div>

    <!-- 表格区域 -->
    <div class="table-section" style="padding: 10px 0">
      <div class="table-container">
        <el-table :data="tableData" stripe border>
          <el-table-column label="规则名称/ID" width="250">
            <template v-slot="scope">
              <div>{{ scope.row.vpcTitle }}</div>
              <div>{{ scope.row.vpcId }}</div>
            </template>
          </el-table-column>
          <el-table-column prop="vpcPostponeTimeDsl" label="延期时间">
            <template v-slot="scope">
              <el-tag type="info" v-if="scope.row.vpcPostponeTimeDsl?.mode == 'PERMANENT_EFFECT'">永不过期</el-tag>
              <el-tag type="info" v-if="scope.row.vpcPostponeTimeDsl?.mode == 'RELATIVE'">{{ getExpireTimeDsl(scope.row.vpcPostponeTimeDsl) }}</el-tag>
            </template>
          </el-table-column>
          <el-table-column prop="versionStatus" label="版本状态">
            <template v-slot="scope">
              <el-tag size="small" :type="STATUS_TYPES[scope.row.versionStatus]">
                {{ STATUS_OPTIONS1.find((item) => item.value === scope.row.versionStatus)?.label }}
              </el-tag>
            </template>
          </el-table-column>
          <el-table-column prop="updateTime" label="有效期" width="200">
            <template #default="{ row }">
              <p>起：{{ row.vpcEffectiveTime }}</p>
              <p>止：{{ row.vpcExpireTime || '长期有效' }}</p>
            </template>
          </el-table-column>
          <el-table-column prop="updateTime" label="最后修改" width="200">
            <template #default="{ row }">
              <div>{{ row.updator }}</div>
              <p>{{ row.updateTime }}</p>
            </template>
          </el-table-column>
          <el-table-column prop="enableStatus" label="启用状态">
            <template #default="{ row }">
              <el-tag v-if="row.enableStatus === 0" size="small" type="success"> 启用 </el-tag>
              <el-tag v-if="row.enableStatus === 1" size="small" type="info"> 禁用 </el-tag>
            </template>
          </el-table-column>
          <el-table-column label="操作" fixed="right" width="280">
            <template #default="{ row }">
              <el-button v-if="checkPermission('ValuePostponeruleQuery')" type="primary" link @click="handleView(row)" icon="View">查看</el-button>
              <el-button v-if="checkPermission('ValuePostponeruleEdit')" type="primary" link @click="handleEdit(row)" icon="Edit">编辑</el-button>
              <el-button v-if="row.enableStatus === 0 && checkPermission('ValuePostponeruleStatus')" type="warning" link @click="handleEnable(row, 1)" icon="Lock">禁用</el-button>
              <el-button v-if="row.enableStatus === 1 && checkPermission('ValuePostponeruleStatus')" type="primary" link @click="handleEnable(row, 0)" icon="Unlock">启用</el-button>
              <el-button type="primary" v-if="[0].includes(row.versionStatus) && checkPermission('ValuePostponerulePublish')" link @click="handlePublish(row)" icon="Upload">上线</el-button>
              <el-button type="warning" link @click="handleDelete(row)" icon="Delete">删除</el-button>
            </template>
          </el-table-column>
        </el-table>
      </div>
    </div>

    <!-- 分页区域 -->
    <div class="pagination-section">
      <el-pagination v-model:page-size="pagging.pageSize" :total="pagging.totalCount" :page-sizes="[5, 10, 15, 20, 30, 50]" @size-change="handleSizeChange" @current-change="handleCurrentChange" />
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { ElMessage, ElMessageBox } from 'element-plus'
import { getLocalesKey } from '@/i18n'
import { postValuePostponeConfigPage, postValuePostponeConfigPublish, postValuePostponeConfigDelete, postValuePostponeConfigEnable } from '@/api/operation/account'
import storGlobal from '@/stores'
import { STATUS_OPTIONS1, STATUS_TYPES } from '@/scripts/staticData'
import datetimeJs from '@/components/dateTime/datetimeJs'
import checkPermission from '@/utils/permission'

const globalStore = storGlobal()
const router = useRouter()

let props = defineProps<{
  accountInfo: object
}>()

const loading = ref(false)
const pagging = ref({
  pageIndex: 1,
  pageSize: 10,
  totalCount: 0
})
const tableData = ref([])

const searchForm = ref({
  progId: props.accountInfo.parentId || props.accountInfo.id,
  accountSettingId: props.accountInfo.id,
  vpcTitle: '',
  versionStatus: ''
})

const getList = async () => {
  const param = { ...pagging.value, ...searchForm.value, langCode: getLocalesKey() }
  const res = await postValuePostponeConfigPage(param)
  tableData.value = res.data?.data || []
  pagging.value.totalCount = res.data?.totalCount || 0
}

const getExpireTimeDsl = (time) => {
  return datetimeJs.getShowTime({ activeDateType: time.defines ? 2 : 1, item: time.defines })
}

const handleSizeChange = (item) => {
  pagging.value.pageSize = item
  getList()
}
const handleCurrentChange = (item) => {
  pagging.value.pageIndex = item
  getList()
}

const handleReset = () => {
  searchForm.value = {
    progId: props.accountInfo.parentId || props.accountInfo.id,
    accountSettingId: props.accountInfo.id,
    vpcTitle: '',
    versionStatus: ''
  }
  getList()
}

const addRule = () => {
  router.push({
    path: '/operation/account/value/balanceAutoExtendAdd',
    query: { accountId: props.accountInfo.id }
  })
}
const handleView = (row) => {
  router.push({
    path: '/operation/account/value/balanceAutoExtendEdit',
    query: { id: row.id, accountId: row.accountSettingId, type: 'view' }
  })
}
const handleEdit = (row) => {
  router.push({
    path: '/operation/account/value/balanceAutoExtendEdit',
    query: { id: row.id, accountId: row.accountSettingId, type: 'edit' }
  })
}
const handlePublish = (row) => {
  postValuePostponeConfigPublish({ id: row.id, accountSettingId: row.accountSettingId }).then(() => {
    ElMessage.success('上线成功')
    getList()
  })
}
const handleDelete = (row) => {
  ElMessageBox.confirm(`确定要删除该规则 ${row.vpcTitle}？`, '确认')
    .then(() => {
      postValuePostponeConfigDelete({ id: row.id, accountSettingId: row.accountSettingId }).then(() => {
        ElMessage.success('删除成功')
        getList()
      })
    })
    .catch(() => {})
}
const handleEnable = (row, enable) => {
  const text = enable === 0 ? '启用' : '禁用'
  ElMessageBox.confirm(`确定要${text}该规则 ${row.vpcTitle}？`, '确认')
    .then(() => {
      postValuePostponeConfigEnable({ id: row.id, accountSettingId: row.accountSettingId, enableStatus: enable }).then(() => {
        ElMessage.success(`${text}成功`)
        getList()
      })
    })
    .catch(() => {})
}

onMounted(() => {
  getList()
})
</script>

<style lang="scss" scoped>
.page-search {
  display: flex;
  justify-content: space-between;
  border: 1px solid #e5e7ed;
  padding: 15px;
  margin-bottom: 10px;
  border-radius: 5px;
  .search-l {
    display: flex;
    .el-input {
      width: 200px;
      margin-right: 10px;
    }
    .el-select {
      width: 200px;
      display: inline-block;
      margin-right: 10px;
    }
  }
}
.action-section {
  display: flex;
  justify-content: space-between;
  span {
    color: orange;
    line-height: 30px;
  }
}
</style>