<template>
  <el-card  >
    <h3>拼团活动列表</h3>
    <el-divider />
    <el-form ref="formRef" :model="searchForm" label-width="120px">
      <el-row :gutter="20">
        <el-col :span="8">
          <el-form-item label="拼团活动名称" prop="Name">
            <el-input v-model="searchForm.Name" placeholder="请输入活动名称" clearable />
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="活动有效期" prop="DateRange">
            <el-date-picker v-model="searchForm.DateRange" type="daterange" range-separator="至" start-placeholder="开始日期"
              end-placeholder="结束日期" format="YYYY-MM-DD" value-format="YYYY-MM-DD" clearable style="width: 100%" />
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="当前状态" prop="LineStatus">
            <el-select v-model="searchForm.LineStatus" placeholder="全部" clearable style="width: 100%">
              <el-option label="全部" :value="-1" />
              <el-option label="已上线" :value="1" />
              <el-option label="已下线" :value="2" />
            </el-select>
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="拼团类型" prop="GAType">
            <el-select v-model="searchForm.GAType" placeholder="全部" clearable style="width: 100%">
              <el-option label="全部" :value="-1" />
              <el-option label="普通拼团" :value="1" />
              <el-option label="阶梯拼团" :value="2" />
            </el-select>
          </el-form-item>
        </el-col>
      </el-row>
      <el-form-item>
        <el-button round plain type="primary" icon="Search" @click="handleSearch">查询</el-button>
        <el-button round plain icon="RefreshLeft" type="primary" @click="handleReset">重置</el-button>
      </el-form-item>
      <el-divider></el-divider>
      <el-form-item label-width="0">
        <el-button type="primary" icon="Plus" @click="handleAdd">新增</el-button>
        <el-button type="primary" icon="Setting" @click="handleSetting">配置</el-button>
        <el-button type="primary" icon="Refresh" @click="getList">刷新</el-button>
        <el-button type="primary" icon="Download" @click="handleExport">导出Excel</el-button>
      </el-form-item>
      <el-form-item label-width="0">
        <el-table v-loading="loading" :data="tableData" border stripe style="width: 100%">
          <el-table-column label="活动有效期" min-width="300" align="center">
            <template #default="{ row }">
              {{ formatDateTime(row.STime) }} 至 {{ formatDateTime(row.ETime) }}
            </template>
          </el-table-column>
          <el-table-column prop="Name" label="活动名称" min-width="180" />
          <el-table-column prop="Rank" label="权重" width="100" align="center">
            <template #default="{ row }">
              <el-link type="primary" @click="handleChangeRank(row)">
                {{ row.Rank }}
              </el-link>
            </template>
          </el-table-column>
          <el-table-column prop="GroupOrderCount" label="成团订单数" width="120" align="center" />
          <el-table-column prop="GroupPeopleCount" label="成团总人数" width="120" align="center" />
          <el-table-column label="销售金额" width="120" align="center">
            <template #default="{ row }">
              {{ formatNumber(row.TotalPrice) }}
            </template>
          </el-table-column>
          <el-table-column label="消耗积分" width="120" align="center">
            <template #default="{ row }">
              {{ formatNumber(row.TotalPoints) }}
            </template>
          </el-table-column>
          <el-table-column label="拼团类型" width="120" align="center">
            <template #default="{ row }">
              {{ row.GAType === 1 ? '普通拼团' : '阶梯拼团' }}
            </template>
          </el-table-column>
          <el-table-column label="当前状态" width="100" align="center">
            <template #default="{ row }">
              {{ row.IsOnLine ? '已上线' : '已下线' }}
            </template>
          </el-table-column>
          <el-table-column label="操作" width="300" align="center" fixed="right">
            <template #default="{ row }">
              <el-space wrap style="margin: 10px 0;">
                <el-button icon="View" plain type="primary" size="small" v-if="row.IsOnLine" @click="handleView(row)">
                  查看
                </el-button>

                <el-button icon="Bottom" v-if="row.IsOnLine && checkPermission('GroupActivityEdit')" plain type="warning"
                  size="small" @click="handleOffline(row)">
                  下线
                </el-button>
                <template v-if="!row.IsOnLine && checkPermission('GroupActivityEdit')">
                  <el-button icon="Edit" plain type="primary" size="small" @click="handleEdit(row)">
                    编辑
                  </el-button>
                  <el-button ionc="Top" v-if="!row.IsOnLine" plain type="success" size="small" @click="handleOnline(row)">
                    上线
                  </el-button>
                  <el-button v-if="!row.IsOnLine" plain type="danger" size="small" icon="Delete"
                    @click="handleDelete(row)">
                    删除
                  </el-button>
                </template>
                <el-button icon="CopyDocument" plain type="primary" size="small" @click="handleCopyLink(row)">
                  复制活动链接
                </el-button>
              </el-space>
            </template>
          </el-table-column>
        </el-table>
      </el-form-item>
      <el-form-item label-width="0">
        <tablepagination v-model:page="pagination.pageIndex" v-model:limit="pagination.pageSize" :total="pagination.total"
          @pagination="getList" />
      </el-form-item>
    </el-form>
  </el-card>

  <el-dialog v-model="copyLinkDialogVisible" title="复制活动链接" width="600px" :close-on-click-modal="false">
    <div style="margin-bottom: 12px;">
      <span style="color: #f56c6c; font-size: 13px;">仅支持小程序跳转</span>
    </div>
    <el-input v-model="copyLinkUrl" readonly>
      <template #append>
        <el-button icon="CopyDocument" @click="handleDoCopyLink">复制</el-button>
      </template>
    </el-input>
    <template #footer>
      <el-button @click="copyLinkDialogVisible = false">关闭</el-button>
    </template>
  </el-dialog>

  <el-dialog v-model="rankDialogVisible" title="修改排序权重" width="40%" :close-on-click-modal="false">
    <el-form-item label="排序权重">
      <el-input-number v-model="rankValue" :min="0" :max="9999" controls-position="right" />
    </el-form-item>
    <template #footer>
      <el-button @click="rankDialogVisible = false">取消</el-button>
      <el-button type="primary" @click="handleSaveRank">确定</el-button>
    </template>
  </el-dialog>

  <el-dialog v-model="settingDialogVisible" title="拼团配置" width="50%" :close-on-click-modal="false">
    <el-form :model="settingForm" label-width="170px">
      <el-form-item label="C端首页展示">
        <el-switch v-model="settingForm.IsDisplayIndex" />
      </el-form-item>
      <el-form-item label="首页标题">
        <el-input v-model="settingForm.Title" placeholder="请输入首页标题" maxlength="6" show-word-limit />
      </el-form-item>
      <el-form-item label="首页副标题">
        <el-input v-model="settingForm.SubTitle" placeholder="请输入首页副标题" maxlength="8" show-word-limit />
      </el-form-item>
      <el-form-item label="拼团活动列表链接地址">
        <div>{{ groupListLink }}</div>
      </el-form-item>
    </el-form>
    <template #footer>
      <el-button @click="settingDialogVisible = false">取消</el-button>
      <el-button type="primary" @click="handleSaveSetting">确定</el-button>
    </template>
  </el-dialog>

</template>

<script setup lang="ts">
import { ref, reactive, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { ElMessage, ElMessageBox } from 'element-plus'
import { Search, RefreshLeft, Plus, Edit, Refresh, Download, Delete, View, CopyDocument, Setting } from '@element-plus/icons-vue'
import { GroupActivityGetListAPI, GroupActivityDeleteAPI, GroupActivityOnlineAPI, GroupActivityChangeRankAPI, GroupActivitySaveSettingAPI, GroupActivityGetSettingAPI, GroupActivityExportAPI } from '../api'
import type { GroupActivityModel, GroupSetting, SearchForm, PaginationParams } from '../etypes'
import dayjs from 'dayjs'
import store from '@/store'
import checkPermission from '@/utils/permission'
defineOptions({
  name: 'GroupActivityIndex'
})
import tablepagination from '@/components/Pagination/index.vue'
const router = useRouter()
const formRef = ref()

const loading = ref(false)
const tableData = ref<GroupActivityModel[]>([])
const rankDialogVisible = ref(false)
const rankValue = ref(0)
const currentActivityId = ref(0)
const settingDialogVisible = ref(false)
const groupListLink = ref('')
const copyLinkDialogVisible = ref(false)
const copyLinkUrl = ref('')

const searchForm = reactive<SearchForm>({
  Name: '',
  DateRange: [],
  StartTime: '',
  EndTime: '',
  LineStatus: -1,
  GAType: -1
})

const settingForm = reactive<GroupSetting>({
  ID: 0,
  IsDisplayIndex: false,
  Title: '',
  SubTitle: ''
})

const pagination = reactive({
  pageIndex: 1,
  pageSize: 10,
  total: 0
})

const formatDateTime = (dateStr: string) => {
  if (!dateStr) return ''
  return dayjs(dateStr).format('YYYY-MM-DD HH:mm')
}

const formatNumber = (num: number) => {
  if (num === undefined || num === null) return '0.00'
  return num.toFixed(2)
}

const getList = async () => {
  loading.value = true
  try {
    const mallId = store.getters.mallId
    const params: PaginationParams & SearchForm = {
      PageIndex: pagination.pageIndex,
      PageSize: pagination.pageSize,
      MallID: mallId,
      Name: searchForm.Name,
      StartTime: searchForm.DateRange && searchForm.DateRange.length > 0 ? searchForm.DateRange[0] + ' 00:00:00' : '',
      EndTime: searchForm.DateRange && searchForm.DateRange.length > 1 ? searchForm.DateRange[1] + ' 23:59:59' : '',
      LineStatus: searchForm.LineStatus,
      GAType: searchForm.GAType
    }
    const res: any = await GroupActivityGetListAPI(params)
    if (res.Code === 1) {
      tableData.value = res.Data || []
      pagination.total = res.Data2 || 0
    } else {
      ElMessage.error(res.Message || '获取列表失败')
    }
  } catch (error) {
    ElMessage.error('获取列表失败')
  } finally {
    loading.value = false
  }
}

const handleSearch = () => {
  pagination.pageIndex = 1
  getList()
}

const handleReset = () => {
  formRef.value?.resetFields()
  searchForm.Name = ''
  searchForm.DateRange = []
  searchForm.LineStatus = -1
  searchForm.GAType = -1
  pagination.pageIndex = 1
  getList()
}

const handleAdd = () => {
  const mallId = store.getters.mallId
  router.push({ name: 'GroupActivity-Edit', query: { mallID: mallId,id:0 } })
}

const handleView = (row: GroupActivityModel) => {
const mallId = store.getters.mallId
  router.push({
    name: 'GroupActivity-Edit',
    query: {
      mallID: mallId,
      id: row.ID,
      readonly:true
    }
  })}

const handleEdit = (row: GroupActivityModel) => {
  const mallId = store.getters.mallId
  router.push({
    name: 'GroupActivity-Edit',
    query: {
      mallID: mallId,
      id: row.ID
    }
  })
}

const handleOnline = async (row: GroupActivityModel) => {
  try {
    await ElMessageBox.confirm('确定需上线该拼团活动？', '提示', {
      confirmButtonText: '确定',
      cancelButtonText: '取消',
      type: 'warning'
    })
    const mallId = store.getters.mallId
    const res: any = await GroupActivityOnlineAPI({
      ID: row.ID,
      isOnline: true,
      mallId: mallId
    })
    if (res.Code === 1) {
      ElMessage.success('操作成功')
      getList()
    } else {
      ElMessage.error(res.Message || '操作失败')
    }
  } catch (error) {
    if (error !== 'cancel') {
      ElMessage.error('操作失败')
    }
  }
}

const handleOffline = async (row: GroupActivityModel) => {
  try {
    await ElMessageBox.confirm('确定需下线该拼团活动？', '提示', {
      confirmButtonText: '确定',
      cancelButtonText: '取消',
      type: 'warning'
    })
    const mallId = store.getters.mallId
    const res: any = await GroupActivityOnlineAPI({
      ID: row.ID,
      isOnline: false,
      mallId: mallId
    })
    if (res.Code === 1) {
      ElMessage.success('操作成功')
      getList()
    } else {
      ElMessage.error(res.Message || '操作失败')
    }
  } catch (error) {
    if (error !== 'cancel') {
      ElMessage.error('操作失败')
    }
  }
}

const handleDelete = async (row: GroupActivityModel) => {
  const message = row.GroupOrderCount > 0
    ? '该活动存在订单，确定删除？'
    : '确定删除该拼团活动？'
  try {
    await ElMessageBox.confirm(message, '提示', {
      confirmButtonText: '确定',
      cancelButtonText: '取消',
      type: 'warning'
    })
    const mallId = store.getters.mallId
    const res: any = await GroupActivityDeleteAPI({
      ID: row.ID,
      mallId: mallId
    })
    if (res.Code === 1) {
      ElMessage.success('删除成功')
      getList()
    } else {
      ElMessage.error(res.Message || '删除失败')
    }
  } catch (error) {
    if (error !== 'cancel') {
      ElMessage.error('操作失败')
    }
  }
}

const handleChangeRank = (row: GroupActivityModel) => {
  currentActivityId.value = row.ID
  rankValue.value = row.Rank
  rankDialogVisible.value = true
}

const handleSaveRank = async () => {
  if (rankValue.value < 0 || rankValue.value > 9999) {
    ElMessage.warning('权重必须大于等于0且小于等于9999')
    return
  }
  try {
    const mallId = store.getters.mallId
    const res: any = await GroupActivityChangeRankAPI({
      Id: currentActivityId.value,
      Rank: rankValue.value,
      mallId: mallId
    })
    if (res.Code === 1) {
      ElMessage.success('操作成功')
      rankDialogVisible.value = false
      getList()
    } else {
      ElMessage.error(res.Message || '操作失败')
    }
  } catch (error) {
    ElMessage.error('操作失败')
  }
}

const handleSetting = async () => {
  try {
    const mallId = store.getters.mallId
    const res: any = await GroupActivityGetSettingAPI({ mallId })
    if (res.Code === 1) {
      const setting = res.Data
      if (setting) {
        settingForm.ID = setting.ID || 0
        settingForm.IsDisplayIndex = setting.IsDisplayIndex || false
        settingForm.Title = setting.Title || ''
        settingForm.SubTitle = setting.SubTitle || ''
      }
      groupListLink.value = `${config.mdomain}/v/shopping/pintuan/activelist?mid=${mallId}`
      settingDialogVisible.value = true
    } else {
      ElMessage.error(res.Message || '获取配置失败')
    }
  } catch (error) {
    ElMessage.error('获取配置失败')
  }
}

const handleSaveSetting = async () => {
  try {
    const mallId = store.getters.mallId
    const res: any = await GroupActivitySaveSettingAPI({
      mallId: mallId,
      ID: settingForm.ID,
      IsDisplayIndex: settingForm.IsDisplayIndex,
      Title: settingForm.Title,
      SubTitle: settingForm.SubTitle
    })
    if (res.Code === 1) {
      ElMessage.success('操作成功')
      settingDialogVisible.value = false
    } else {
      ElMessage.error(res.Message || '操作失败')
    }
  } catch (error) {
    ElMessage.error('操作失败')
  }
}

const handleCopyLink = (row: GroupActivityModel) => {
  const mallId = store.getters.mallId
  copyLinkUrl.value = `${config.mdomain}/v/shopping/pintuan/activity?GAID=${row.ID}&mid=${mallId}`
  copyLinkDialogVisible.value = true
}

const handleDoCopyLink = () => {
  navigator.clipboard.writeText(copyLinkUrl.value).then(() => {
    ElMessage.success('复制成功')
  }).catch(() => {
    ElMessage.error('复制失败')
  })
}

const handleExport = async () => {
    const mallId = store.getters.mallId
    const params: PaginationParams & SearchForm = {
      PageIndex: 1,
      PageSize: 10,
      MallID: mallId,
      ...searchForm
    }
  const res: any = await GroupActivityExportAPI(params)
  handlerExportCommon(res)

}

onMounted(() => {
  getList()
})
</script>

<style scoped>
.app-container {
  padding: 20px;
}

.cardStyle {
  margin-bottom: 20px;
}

.search-form {
  margin-bottom: 10px;
}

.action-buttons {
  margin-bottom: 10px;
  display: flex;
  gap: 10px;
}
</style>
