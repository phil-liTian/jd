<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar"><h1>支付宝第三方授权</h1></div>
      <div class="mg-con-box">
        <el-form ref="form" label-width="auto" :inline="true" class="mg-search-box">
          <el-row>
            <el-form-item label="商场">
              <el-select v-model="searchData.mallId" placeholder="请选择" filterable clearable>
                <el-option v-for="mall in malls" clearable :key="mall.id" :label="`[${mall.id}]${mall.name}`" :value="mall.id" />
              </el-select>
            </el-form-item>
            <el-form-item label="关键字">
              <el-input
                v-model="searchData.keyword"
                placeholder="商场PID/商场AppID/商圈MallID/商圈MallName"
                @keyup.enter="onSearch"
                style="width: 350px"
                clearable
              />
            </el-form-item>
            <el-form-item label="状态">
              <el-select v-model="searchData.status" placeholder="请选择" clearable>
                <el-option v-for="item in statusList" clearable :key="item.value" :label="item.label" :value="item.value" />
              </el-select>
            </el-form-item>
          </el-row>
          <el-row>
            <el-form-item label="服务商账号">
              <el-input v-model="searchData.isvAccount" placeholder="服务商账号" @keyup.enter="onSearch" clearable />
            </el-form-item>
          </el-row>
          <el-row>
            <el-form-item label="商场应用授权业务" style="padding-left: 5px">
              <el-checkbox-group v-model="searchData.appTypes">
                <el-checkbox v-for="item in context.appTypes" :label="item.appType" name="appTypes">{{ item.appTypeName }}</el-checkbox>
              </el-checkbox-group>
            </el-form-item>
            <el-form-item>
              <el-button type="primary" plain :icon="Search" @click="onSearch" round> 查询 </el-button>
            </el-form-item>
          </el-row>
        </el-form>

        <el-divider />
        <div class="tool">
          <el-button type="primary" plain @click="showAuthDialog">获取新授权地址</el-button>
          <el-button type="primary" plain :icon="Refresh" @click="onSearch()">刷新</el-button>
        </div>
        <el-table :data="pager.data" stripe style="width: 100%">
          <el-table-column prop="id" label="编号" fixed width="60" />
          <el-table-column prop="isvAccount" label="服务商账号" width="180" />
          <el-table-column prop="isvAppId" label="服务商APPID" width="200" />
          <el-table-column prop="mallInfos" label="支付宝MallID" width="120">
            <template #default="scope">
              {{ getAlipayMallId(scope.row) }}
            </template>
          </el-table-column>
          <el-table-column prop="mallInfos" label="支付宝MallName" width="150">
            <template #default="scope">
              {{ getAlipayMallName(scope.row) }}
            </template>
          </el-table-column>
          <el-table-column prop="authPid" label="商场支付宝账号" width="200" />
          <el-table-column prop="authAppId" label="商场AppID" width="200" />
          <el-table-column prop="appAuthToken" label="商场应用授权token" width="200" />
          <el-table-column prop="mallInfos" label="MallID" width="100">
            <template #default="scope">
              {{ getMallId(scope.row) }}
            </template>
          </el-table-column>
          <el-table-column prop="appTypeNames" label="商场应用授权业务" width="200" />
          <el-table-column prop="aliMallId" label="口碑商圈MallID" width="150" />
          <el-table-column prop="aliMallName" label="口碑商圈MallName" width="150" />
          <el-table-column prop="alipayPublickKey" label="商圈公钥" width="100" />
          <el-table-column prop="remark" label="备注" width="200" />
          <el-table-column prop="updateTime" label="修改时间" width="300">
            <template #default="scope">
              {{ `${scope.row.updateTime} ，${scope.row.updator || ''}` }}
            </template>
          </el-table-column>
          <el-table-column prop="status" label="状态" width="100">
            <template #default="scope">
              <el-tag :type="getStatusTextType(scope.row.actived, scope.row.status)" effect="light">{{
                getStatusLabel(scope.row.actived, scope.row.status)
              }}</el-tag>
            </template>
          </el-table-column>
          <el-table-column label="操作" fixed="right" header-align="center" width="200">
            <template #default="scope">
              <el-button plain size="small" :icon="Edit" @click="onEdit(scope.row)">编辑</el-button>
              <el-button size="small" :icon="Edit" @click="onChangeStatus(scope.row, 0)" v-show="scope.row.actived && scope.row.status == 1">停用</el-button>
              <el-button size="small" :icon="Edit" @click="onChangeStatus(scope.row, 1)" v-show="scope.row.status == 0">启用</el-button>
            </template>
          </el-table-column>
        </el-table>
        <div class="mg-pagination-box">
          <pagination
            v-show="pager.totalCount > 0"
            :total="pager.totalCount"
            :page.sync="pager.pageIndex"
            :limit.sync="pager.pageSize"
            @pagination="paginationFunc"
          />
        </div>
      </div>
    </div>
  </div>

  <el-dialog v-model="context.dialogVisible" title="提示" width="30%">
    <p>新主体授权地址：</p>
    <el-text>{{ context.authUrl }}</el-text>
    <template #footer>
      <span class="dialog-footer">
        <el-button type="primary" @click="context.dialogVisible = false">确定</el-button>
      </span>
    </template>
  </el-dialog>
</template>

<script lang="ts" setup>
import { ref } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { ElMessage, ElMessageBox, ElLoading } from 'element-plus'
import { Search, Plus, Edit, Delete, Refresh, DocumentDelete } from '@element-plus/icons-vue'
import Pagination from '@/components/pagination/index.vue' // Secondary package based on el-pagination
import { authUrl, get, getList, getMalls, getAllAppTypeModels, save, changeStatus } from '@/api/alipay/app'

const route = useRoute()
const router = useRouter()
const searchData: any = ref({})
const pager: any = ref({ totalCount: 0, pageIndex: 1, pageSize: 10 })
const malls: any = ref([])
const context: any = ref({
  dialogVisible: false,
  authUrl: '',
  appTypes: [],
})
const statusList = [
  { value: -2, label: '未激活' },
  { value: 1, label: '启用' },
  { value: 0, label: '停用' },
]

const init = async () => {
  initAuthUrl()
  initMalls()
  initAppTypes()
  onSearch()
}

const initAuthUrl = async () => {
  const result: any = await authUrl(process.env.VUE_APP_ALIPAY_AUTH_REDIRECT_URL)
  if (result.bizCode == 1) {
    context.value.authUrl = result.data
  } else {
    ElMessageBox.alert(result.msg)
  }
}

const initMalls = async () => {
  const res: any = await getMalls()
  malls.value = res.data || []
}

const initAppTypes = async () => {
  const res: any = await getAllAppTypeModels()
  context.value.appTypes = res.data || []
}

const onSearch = async () => {
  pager.value.listLoading = true
  const loading = ElLoading.service({ fullscreen: true, background: 'rgba(0, 0, 0, 0.8)' })
  searchData.value.pageIndex = pager.value.pageIndex
  searchData.value.pageSize = pager.value.pageSize
  let result: any = await getList(searchData.value)
  pager.value = result.data || []
  pager.value.listLoading = false
  loading.close()
}
init()

const paginationFunc = (e: any) => {
  pager.value.pageIndex = e.page
  pager.value.pageSize = e.limit
  onSearch()
}

async function showAuthDialog() {
  context.value.dialogVisible = true
}

//#region show info
const getFirstMallInfo = (row: any) => {
  return row.mallInfos && row.mallInfos.length > 0 && row.mallInfos[0] ? row.mallInfos[0] : null
}
const getDescSuffix = (row: any) => {
  return row.mallInfos && row.mallInfos.length > 1 ? ',...' : ''
}

const getMallId = (row: any) => {
  const mallId = getFirstMallInfo(row)?.mallId || ''
  return mallId + getDescSuffix(row)
}

const getAlipayMallId = (row: any) => {
  const alipayMallId = getFirstMallInfo(row)?.alipayMallId || ''
  return alipayMallId + getDescSuffix(row)
}

const getAlipayMallName = (row: any) => {
  const alipayMallName = getFirstMallInfo(row)?.alipayMallName || ''
  return alipayMallName + getDescSuffix(row)
}

const getStatusTextType = (actived: any, status: any) => {
  if (!actived) {
    return 'warning'
  }
  return status == 1 ? 'success' : status == 0 ? 'warning' : ''
}

const getStatusLabel = (actived: any, status: any) => {
  if (!actived) {
    return '未激活'
  }
  return statusList.find((t) => t.value == status)?.label
}
//#endregion show info

const onEdit = (row: any) => {
  router.push({
    name: 'alipayAppEdit',
    query: { id: row.id },
  })
}

const onChangeStatus = async (row: any, toStatus: any) => {
  const action = statusList.find((t) => t.value == toStatus)?.label
  if (action == null) {
    return
  }

  ElMessageBox.confirm('确定' + action + '该记录吗？', '提示', {
    confirmButtonText: '确定',
    showCancelButton: false,
    type: 'warning',
  }).then(() => {
    changeStatus(row.id, row.authAppId, toStatus)
      .then((res: any) => {
        if (res.bizCode == 1) {
          ElMessage.success(action + '成功')
        } else {
          ElMessage.error(action + '失败，详情：' + res.msg)
        }
      })
      .catch(() => {})
      .finally(() => {
        onSearch()
      })
  })
}
</script>

<style scoped>
.title {
  text-align: left;
  margin-bottom: 10px;
  font-size: larger;
  font-weight: bold;
}

.tool {
  text-align: left;
  margin-bottom: 10px;
}
</style>
