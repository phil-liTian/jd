<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">{{ title }}</div>
      <div class="mg-search-box">
        <el-form ref="searchFormRef" :model="searchForm" label-width="120px" size="large">
          <el-row :gutter="24">
            <el-col :span="7">
              <el-form-item label="展示标题:" prop="title">
                <el-input v-model="searchForm.title" clearable placeholder="展示标题" />
              </el-form-item>
            </el-col>
            <el-col :span="7">
              <el-form-item label="商户名称：" prop="shopName">
                <el-input v-model="searchForm.shopName" clearable placeholder="商户名称" />
              </el-form-item>
            </el-col>
          </el-row>
          <el-form-item>
            <el-button size="default" plain type="primary" @click="handleSearch">
              <el-icon><Search /></el-icon>查询</el-button
            >
          </el-form-item>
        </el-form>
      </div>
      <div class="mg-operation-box">
        <el-button plain type="primary" @click="add">新增</el-button>
      </div>
      <div class="mg-result-box">
        <el-table :data="recordDataList.data" ref="multipleTable" stripe>
          <el-table-column label="编号" prop="id" width="120"></el-table-column>
          <el-table-column label="商户名称" prop="shopName" width="140"></el-table-column>
          <el-table-column label="楼层铺位号" prop="shopDoorNo" min-width="160"></el-table-column>
          <el-table-column label="商户logo" prop="shopLogo" min-width="120">
            <template v-slot="scope">
              <img :src="formatImgUrl(scope.row.shopLogo)" v-if="scope.row.shopLogo" style="height: 60px" />
            </template>
          </el-table-column>
          <el-table-column label="展示标题" prop="title" min-width="160"></el-table-column>
          <el-table-column label="展示时间" min-width="160">
            <template v-slot="scope">
              {{ scope.row.showTimeStart }}<br />
              {{ scope.row.showTimeEnd }}
            </template>
          </el-table-column>
          <el-table-column label="展示图片" prop="photo" min-width="160">
            <template v-slot="scope">
              <img :src="formatImgUrl(scope.row.photo)" v-if="scope.row.photo" style="height: 60px" />
            </template>
          </el-table-column>
          <el-table-column label="最后编辑" prop="operatorTypeDesc" min-width="160">
            <template v-slot="scope">
              <template v-if="scope.row.updateTime"> {{ scope.row.updateTime }}, {{ scope.row.updater }} </template>
              <template v-else> {{ scope.row.createTime }}, {{ scope.row.creator }} </template>
            </template>
          </el-table-column>
          <el-table-column fixed="right" label="操作" min-width="120">
            <template v-slot="scope">
              <el-button link type="primary" size="small" @click="edit(scope.row.id)">编辑</el-button>
              <el-button link type="primary" size="small" @click="del(scope.row)"> 删除</el-button>
            </template>
          </el-table-column>
        </el-table>
      </div>
      <div class="mg-pagination-box">
        <Pagination
          v-if="recordDataList.totalCount > 0"
          :total="recordDataList.totalCount"
          :autoScroll="false"
          :page.sync="recordDataList.pageIndex"
          :limit.sync="recordDataList.pageSize"
          @pagination="paginationFuncOrder"
        />
      </div>
    </div>
  </div>
</template>
<script lang="ts" setup>
import { ElMessage, ElMessageBox } from 'element-plus'
import { Search } from '@element-plus/icons-vue'
import { getLongPicturePageList, updateLongPictureStatus } from '@/api/longPicture'
import { Upload } from '@element-plus/icons-vue'
import { uploadFile } from '@/utils/img'
import Pagination from '@/components/System/components/Pagination/index.vue'
import { formatImgUrl } from '@/utils/img'
import store from '@/stores'
import { onMounted } from 'vue'
import config from '@/utils/config'
const route = useRoute()
const router = useRouter()
let mallId: number = store.getters.mallId
const title = ref(route.meta.title) //edit add

let defaultTime = [new Date(2000, 1, 1, 0, 0, 0), new Date(2000, 1, 1, 23, 59, 59)]

const dialogAuthVisible = ref(false)
const dialogBatchAuthVisible = ref(false)

const uploadContractFileLimit = {
  type: 'excel',
  suffix: 'xlsx/xls',
}

const searchForm = ref({
  title: null,
  shopName: null,
})
const createTime = ref([])
const authForm = ref({
  cardNo: null,
  mobile: null,
  verifyStatus: null,
  verifyStatusColor: null,
  verifyStatusDesc: null,
  startTime: null,
  endTime: null,
  verifyBtDesc: '认证',
})
const batchAuthForm = ref({
  fileList: [],
  fileUrl: '',
})

const recordDataList = ref({
  data: [],
  pageIndex: 1,
  pageSize: 10,
  totalCount: 0,
})
const add = () => {
  router.push({
    name: 'longPicture-edit',
    query: {
      mallId: mallId,
    },
  })
}
const edit = (id: any) => {
  router.push({
    name: 'longPicture-edit',
    query: {
      mallId: mallId,
      id:id
    },
  })
}
const del = (row: any) => {
  ElMessageBox.confirm('确认要删除该条信息吗？', '提示', {
    confirmButtonText: '确定',
    cancelButtonText: '取消',
    type: 'warning',
  })
    .then(async () => {
      const res: any = await updateLongPictureStatus({ id: row.id, mallId: mallId, status: -1 })
      if (res.m === 1 && res.d.bizCode == 1) {
        ElMessage({
          message: '操作成功',
          type: 'success',
        })
      } else {
        ElMessage({
          message: '操作失败：' + (res.d?.msg || res.e),
          type: 'error',
        })
      }
    })
    .catch(() => {
      ElMessage({
        type: 'info',
        message: '已取消删除',
      })
    })
}
const paginationFuncOrder = (e: any) => {
  recordDataList.value.pageIndex = e.page
  recordDataList.value.pageSize = e.limit
  loadDataList()
}

let loadDataList = async () => {
  const res: any = await getLongPicturePageList({
    pageIndex: recordDataList.value.pageIndex,
    pageSize: recordDataList.value.pageSize,
    ...searchForm.value,
    mallId: mallId,
  })
  if (res.m === 1 && res.d.bizCode == 1) {
    const result = res.d.data ? res.d.data : {}
    recordDataList.value = Object.assign(recordDataList.value, {
      data: result.data,
      totalCount: result.totalCount ? result.totalCount : 0,
    })
  } else {
    recordDataList.value = Object.assign(recordDataList.value, {
      data: [],
      totalCount: 0,
      loading: false,
    })
  }
  console.log(recordDataList.value)
}

let handleSearch = async () => {
  recordDataList.value.pageIndex = 1
  await loadDataList()
}

onMounted(async () => {
  await loadDataList()
})
</script>
<style lang="scss">
.mt10 {
  margin-top: 16px;
}
</style>
