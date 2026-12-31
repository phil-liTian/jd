<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-search-box">
        <el-form ref="searchDataRef" :model="searchData" label-width="130px" size="large" class="search-form">
          <el-row :gutter="24">
            <el-col :span="8">
              <el-form-item label="客户端类型">
                <el-select v-model="searchData.clientType" style="width: 80%" placeholder="请选择客户端类型" clearable>
                  <el-option label="微信小程序" :value="1" />
                  <el-option label="支付宝小程序" :value="2" />
                  <el-option label="抖音小程序" :value="3" />
                  <el-option label="H5" :value="4" />
                  <el-option label="其它" :value="99" />
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="应用ID">
                <el-input v-model="searchData.appId" style="width: 80%" placeholder="请输入应用ID" clearable></el-input>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="客户端版本号">
                <el-input v-model="searchData.clientVer" style="width: 80%" placeholder="请输入客户端版本号" clearable></el-input>
              </el-form-item>
            </el-col>
          </el-row>
          <el-row :gutter="24">
            <el-col :span="8">
              <el-form-item label="公钥">
                <el-input v-model="searchData.secretKeyPub" style="width: 80%" placeholder="请输入公钥" clearable></el-input>
              </el-form-item>
            </el-col>
          </el-row>

          <el-form-item>
            <el-button size="small" icon="search" round @click="searchFuc(searchDataRef)">查询</el-button>
            <el-button size="small" round @click="resetSearchData">重置</el-button>
          </el-form-item>
        </el-form>
      </div>

      <div class="mg-search-box">
        <el-form ref="searchDataRef" :model="searchData" label-width="130px" size="large" class="search-form">
          <el-form-item>
            <el-button size="small" round @click="addClick" v-if="checkPermission('businessConfigEdit')">新增</el-button>
          </el-form-item>
        </el-form>
      </div>

      <div class="mg-result-box">
        <el-table v-if="!table.emptyShow" v-loading="table.listLoading" :data="table.pageData">
          <el-table-column prop="id" label="ID" width="130" />
          <el-table-column prop="clientType" label="客户端类型" width="120">
            <template v-slot="scope">
              {{ getClientTypeLabel(Number(scope.row.clientType)) }}
            </template>
          </el-table-column>
          <el-table-column prop="appId" label="应用ID" width="200" />
          <el-table-column prop="clientVer" label="客户端版本号" width="150" />
          <el-table-column prop="secretKeyPub" label="公钥" width="300" show-overflow-tooltip />
          <el-table-column prop="secretKeyPri" label="私钥" width="300" show-overflow-tooltip />
          <el-table-column prop="updateTime" label="更新时间" width="180" />
          <el-table-column prop="updator" label="操作人" width="120" />
          <el-table-column label="操作" width="150" fixed="right">
            <template v-slot="scope">
              <el-button
                type="text"
                size="small"
                @click="editOrViewClick(scope.row)">
                {{ scope.row.online ? '查看' : '编辑' }}
              </el-button>
              <el-button
                type="text"
                size="small"
                @click="toggleOnlineStatus(scope.row)"
                :style="{ color: scope.row.online ? '#f56c6c' : '#67c23a' }">
                {{ scope.row.online ? '下线' : '上线' }}
              </el-button>
            </template>
          </el-table-column>
        </el-table>
        <EmptyArea v-if="table.emptyShow" />
      </div>
      <div class="mg-pagination-box">
        <Pagination
          v-if="table.total > 0"
          :total="table.total"
          :autoScroll="false"
          :page.sync="table.pageIndex"
          :limit.sync="table.pageSize"
          @pagination="paginationFuncOrder"
        />
      </div>
    </div>

    <!-- 上下线确认弹窗 -->
    <el-dialog
      :title="onlineStatusDialog.title"
      v-model="onlineStatusDialog.visible"
      width="400px"
      @close="onlineStatusDialog.visible = false">
      <div style="text-align: center; padding: 20px 0;">
        <i class="el-icon-warning" style="color: #e6a23c; font-size: 24px; margin-right: 10px;"></i>
        <span>{{ onlineStatusDialog.message }}</span>
      </div>
      <template #footer>
        <span class="dialog-footer">
          <el-button @click="onlineStatusDialog.visible = false">取消</el-button>
          <el-button type="primary" @click="confirmToggleStatus">确定</el-button>
        </span>
      </template>
    </el-dialog>
  </div>
</template>

<script lang="ts" setup>
import Pagination from '@/components/Pagination/index.vue'
import EmptyArea from '@/components/MP/empty.vue'
import { getSecretKeyListPage,getSecretKeyDetailById, onlineSecretKey, offlineSecretKey } from '@/api/intercept/secretKeyConfig'
import { onMounted, ref, reactive } from 'vue'
import checkPermission from '@/utils/permission'
import type { ElForm } from 'element-plus'
import { ElMessage, ElMessageBox } from 'element-plus'
import { useRouter, useRoute } from 'vue-router'

type FormInstance = InstanceType<typeof ElForm>
const searchDataRef = ref<FormInstance>()

const router = useRoute()
const use_Router = useRouter()

const searchFuc = async (formEl: FormInstance | undefined) => {
  if (!formEl) return
  await formEl.validate((valid, fields) => {
    if (valid) {
      console.log('success!')
      search()
    } else {
      console.log('error submit!', fields)
    }
  })
}

const searchData = reactive({
  clientType: null as number | null,
  appId: '',
  clientVer: '',
  secretKeyPub: '',
})

const onlineStatusDialog = reactive({
  visible: false,
  title: '',
  message: '',
  currentRow: null as any
})

const getClientTypeLabel = (clientType: string) => {
  const clientTypeMap: Record<number, string> = {
    1: '微信小程序',
    2: '支付宝小程序',
    3: '抖音小程序',
    4: 'H5',
    99: '其它'
  }
  return clientTypeMap[clientType] || `未知类型(${clientType})`
}

let table = reactive({
  pageIndex: 1,
  pageSize: 10,
  total: 0,
  pageData: [],
  listLoading: false,
  emptyShow: false,
})

const resetSearchData = () => {
  Object.assign(searchData, {
    clientType: '',
    appId: '',
    clientVer: '',
    secretKeyPub: '',
  })
  search()
}

const search = () => {
  table.pageIndex = 1
  table.listLoading = true
  getList()
}

const paginationFuncOrder = (e: any) => {
  table.pageIndex = e.page
  table.pageSize = e.limit
  table.listLoading = true
  getList()
}

//查询列表
const getList = async () => {
  table.emptyShow = false
  table.listLoading = true
  
  // 直接构建搜索参数，clientType已经是数字类型
  const searchParams: any = {
    pageSize: table.pageSize,
    pageIndex: table.pageIndex,
    appId: searchData.appId,
    clientVer: searchData.clientVer,
    secretKeyPub: searchData.secretKeyPub
  }
  
  // 只有选择了客户端类型时才添加该参数（已经是数字类型）
  if (searchData.clientType !== null) {
    searchParams.clientType = searchData.clientType
  }
  
  var res: any = await getSecretKeyListPage(searchParams)
  table.listLoading = false

  if (res.m == 1 && res.d.bizCode == 1) {
    table.pageData = res.d.data.data
    table.total = res.d.data.totalCount
  }
  table.emptyShow = !table.pageData.length
}

// 编辑或查看
const editOrViewClick = (row) => {
  // 跳转到新页面，通过readonly参数控制是否为查看模式
  const url = use_Router.resolve({
    path: '/a/pms2/intercept/secretKeyConfigEdit',
    query: {
      id: row.id,
      readonly: row.online ? '1' : '0', // online为true时是查看模式，为false时是编辑模式
    },
  }).href
  window.open(url, '_blank')
}

//新增
const addClick = () => {
  // 跳转到新页面
  const url = use_Router.resolve({
    path: '/a/pms2/intercept/secretKeyConfigEdit',
    query: {
      id: 0,
    },
  }).href
  window.open(url, '_blank')
}

// 切换上下线状态
const toggleOnlineStatus = (row) => {
  onlineStatusDialog.currentRow = row
  if (row.online) {
    onlineStatusDialog.title = '确认下线'
    onlineStatusDialog.message = '确定要下线该密钥配置吗？下线后将无法使用,所对应小程序版本将无法访问！'
  } else {
    onlineStatusDialog.title = '确认上线'
    onlineStatusDialog.message = '确定要上线该密钥配置吗？'
  }
  onlineStatusDialog.visible = true
}

// 确认切换状态
const confirmToggleStatus = async () => {
  if (!onlineStatusDialog.currentRow) return
  
  const row = onlineStatusDialog.currentRow
  const isOnline = row.online
  
  table.listLoading = true
  onlineStatusDialog.visible = false
  
  try {
    let res: any
    if (isOnline) {
      // 当前是在线状态，执行下线操作
      res = await offlineSecretKey({ id: row.id })
    } else {
      // 当前是离线状态，执行上线操作
      res = await onlineSecretKey({ id: row.id })
    }
    
    table.listLoading = false
    
    if (res.d.bizCode === 1) {
      ElMessage.success(isOnline ? '下线成功' : '上线成功')
      getList()
    } else {
      ElMessage.error(res.d.msg)
    }
  } catch (error) {
    table.listLoading = false
    ElMessage.error('操作失败')
  }
}

onMounted(() => {
  getList()
})
</script>