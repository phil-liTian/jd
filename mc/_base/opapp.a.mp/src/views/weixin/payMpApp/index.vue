<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar"><h1>支付公众账号</h1></div>
      <div class="mg-con-box">
        <el-form ref="form" label-width="100px" :inline="true" class="mg-search-box">
          <el-form-item label="AppID">
            <el-input v-model="searchData.appId" />
          </el-form-item>
          <el-form-item>
            <el-button type="primary" :icon="Search" @click="onSearch" round> 查询 </el-button>
          </el-form-item>
        </el-form>
        <el-divider />
        <div class="tool">
          <el-button type="primary" :icon="Plus" @click="showAuthDialog">绑定授权</el-button>
          <el-button type="primary" :icon="Refresh" @click="onSearch()">刷新</el-button>
        </div>
        <el-table :data="pager.data" stripe style="width: 100%">
          <el-table-column prop="appId" label="AppID" />
          <el-table-column prop="updateTime" label="最后修改">
            <template #default="scope">
              {{ scope.row.updateTime + ', ' + (scope.row.updator ? scope.row.updator : scope.row.creator || '') }}
            </template>
          </el-table-column>
          <el-table-column label="操作" header-align="center" width="200">
            <template #default="scope">
              <el-button size="small" :icon="Edit" @click="showAuthDialog">重新授权</el-button>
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
    <p style="text-align: center">你即将前往微信的页面进行公众号授权登录，请确认页面网址为 https://mp.weixin.qq.com</p>
    <template #footer>
      <span class="dialog-footer">
        <el-button type="info" @click="context.dialogVisible = false">取消</el-button>
        <el-button type="primary" @click="jumpToAuthUrl()">确认</el-button>
      </span>
    </template>
  </el-dialog>
</template>

<script lang="ts" setup>
import { ref } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { ElMessage, ElMessageBox, ElLoading } from 'element-plus'
import { Search, Plus, Edit, Delete, Refresh } from '@element-plus/icons-vue'
import Pagination from '@/components/pagination/index.vue' // Secondary package based on el-pagination
import { authUrl } from '@/api/weixin/mpApp'
import { getList } from '@/api/weixin/payMpApp'

const route = useRoute()
const router = useRouter()
const searchData: any = ref({ appId: '' })
const pager: any = ref({ totalCount: 0, pageIndex: 1, pageSize: 10 })
const context: any = ref({
  dialogVisible: false,
})

const onSearch = async () => {
  pager.value.listLoading = true
  const loading = ElLoading.service({ fullscreen: true, background: 'rgba(0, 0, 0, 0.8)' })
  searchData.value.pageIndex = pager.value.pageIndex
  searchData.value.pageSize = pager.value.pageSize
  let result: any = await getList(searchData.value.appId, searchData.value.pageIndex, searchData.value.pageSize)
  pager.value = result.data || []
  pager.value.listLoading = false
  loading.close()
}

const paginationFunc = (e: any) => {
  pager.value.pageIndex = e.page
  pager.value.pageSize = e.limit
  onSearch()
}

async function showAuthDialog() {
  context.value.dialogVisible = true
  const redirectUrl = encodeURIComponent(`${location.origin}${location.pathname}/authMiddle`)
  const result: any = await authUrl(0, 1, redirectUrl)
  if (result.bizCode == 1) {
    context.value.authUrl = result.data
  } else {
    ElMessageBox.alert(result.msg)
  }
}

function jumpToAuthUrl() {
  window.open(context.value.authUrl, '_blank')
}

onSearch()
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
