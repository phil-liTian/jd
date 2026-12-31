<template>
  <el-card  >
    <h3>评论列表</h3>
    <el-divider />
    <!-- 搜索表单 -->
    <el-form ref="formRef" :model="searchForm" label-width="120px">
      <el-row :gutter="20">
        <el-col :span="8">
          <el-form-item label="商品名称" prop="ProductName">
            <el-input v-model="searchForm.ProductName" placeholder="输入商品名称" clearable />
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="订单编号" prop="OrderNo">
            <el-input v-model="searchForm.OrderNo" placeholder="请输入订单编号" clearable />
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="评论" prop="Content">
            <el-input v-model="searchForm.Content" placeholder="输入评论内容" clearable />
          </el-form-item>
        </el-col>
      </el-row>
      <el-row :gutter="20">
        <el-col :span="8">
          <el-form-item label="评论时间" prop="StartTime">
            <el-date-picker
              v-model="searchForm.StartTime"
              type="date"
              placeholder="开始时间"
              format="YYYY-MM-DD"
              value-format="YYYY-MM-DD"
              style="width: 100%"
            />
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="至" prop="EndTime" label-width="40px">
            <el-date-picker
              v-model="searchForm.EndTime"
              type="date"
              placeholder="结束时间"
              format="YYYY-MM-DD"
              value-format="YYYY-MM-DD"
              style="width: 100%"
            />
          </el-form-item>
        </el-col>
      </el-row>
      <el-form-item>
        <el-button round plain type="primary" :icon="Search" @click="handleSearch">查询</el-button>
        <el-button round plain type="primary" :icon="RefreshLeft" @click="handleReset">重置</el-button>
      </el-form-item>
      <el-divider />
      <el-form-item label-width="0">
        <el-button v-if="!shopId" type="primary" :icon="Setting" @click="configDialogVisible = true">配置</el-button>
        <el-button type="primary" :icon="Refresh" @click="handleRefresh">刷新</el-button>
      </el-form-item>
      <el-form-item label-width="0">
      <!-- 数据表格 -->
      <el-table :data="commentList" border stripe v-loading="loading">
        <el-table-column prop="RefName" label="商品" min-width="150" show-overflow-tooltip />
        <el-table-column label="订单号" min-width="240">
          <template #default="{ row }">
            <el-link type="primary" :underline="false" @click="handleGoToOrderDetail(row)">
              {{ row.OrderNo }}
            </el-link>
          </template>
        </el-table-column>
        <el-table-column prop="NickName" label="姓名" width="120" show-overflow-tooltip />
        <el-table-column prop="Content" label="评论" min-width="200">
          <template #default="{ row }">
            <el-tooltip placement="bottom" effect="light" :show-after="100">
              <template #content>
                <div style="background-color:#000;color:#fff;width:400px;max-height:500px;overflow-y:auto;white-space:pre-wrap;word-break:break-all;padding:12px">{{ row.Content }}</div>
              </template>
              <span class="content-ellipsis">{{ row.Content }}</span>
            </el-tooltip>
          </template>
        </el-table-column>
        <el-table-column label="评论图片" width="200">
          <template #default="{ row }">
            <div v-if="row.Images && row.Images.length > 0" class="image-list">
              <el-image
                v-for="(img, index) in row.Images"
                :key="index"
                :src="formatImgUrl(img, 700, 600)"
                :preview-src-list="row.Images.map((i: string) => formatImgUrl(i,700,600))"
                :initial-index="index"
                fit="cover"
                style="width: 80px; height: 80px; margin-right: 5px; cursor: pointer"
                :preview-teleported="true"
                hide-on-click-modal
              />
            </div>
            <span v-else>-</span>
          </template>
        </el-table-column>
        <el-table-column prop="Score" label="评分" width="80" align="center" />
        <el-table-column label="评论时间" width="180">
          <template #default="{ row }">
            {{ formatDate(row.CommentTime) }}
          </template>
        </el-table-column>
        <el-table-column label="操作" width="100" align="center" fixed="right">
          <template #default="{ row }">
            <el-button v-if="checkPermission('CommentDelete')" type="danger" plain size="small" :icon="Delete" @click="handleDelete(row)">
              删除
            </el-button>
          </template>
        </el-table-column>
      </el-table>
      </el-form-item>
      <el-form-item label-width="0">
        <tablepagination
          v-model:page="pagination.pageIndex"
          v-model:limit="pagination.pageSize"
          :total="pagination.total"
          @pagination="handlePagination"
        />
      </el-form-item>
    </el-form>

    <!-- 评论配置弹窗 -->
    <el-dialog v-model="configDialogVisible" title="评论配置" width="600px" :close-on-click-modal="false">
      <el-form :model="configForm" label-width="120px">
        <el-form-item label="隐藏评论">
          <el-switch v-model="configForm.IsHideCommont" />
          <el-text type="info" style="margin-left: 10px">开启后将隐藏C端评价入口的展示</el-text>
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button type="primary" @click="handleSaveConfig">确定</el-button>
        <el-button @click="configDialogVisible = false">取消</el-button>
      </template>
    </el-dialog>
  </el-card>
</template>

<script setup lang="ts">
import { ref, reactive, computed, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { ElMessage, ElMessageBox } from 'element-plus'
import { Search, Refresh, RefreshLeft, Setting, Delete } from '@element-plus/icons-vue'
import * as API from './api'
import type { CommentItem, CommentSearchForm } from './etypes'
import store from '@/store'
import { formatImgUrl } from '@/utils/img'
import  checkPermission  from '@/utils/permission'
import dayjs from 'dayjs'
import tablepagination from '@/components/Pagination/index.vue'
const route = useRoute()
const router = useRouter()

// 商户ID（从路由或store获取，默认为0表示全部）
const shopId = computed(() => store.getters.shopId || 0)

// 表单引用
const formRef = ref()

// 搜索表单
const searchForm = reactive<CommentSearchForm>({
  ProductName: '',
  OrderNo: '',
  Content: '',
  StartTime: '',
  EndTime: '',
  PageIndex: 1,
  PageSize: 20,
  MallID: store.getters.mallId,
  ShopID: shopId.value,
})

// 评论列表
const commentList = ref<CommentItem[]>([])
const loading = ref(false)

// 分页
const pagination = reactive({
  pageIndex: 1,
  pageSize: 20,
  total: 0,
})

// 配置弹窗
const configDialogVisible = ref(false)
const configForm = reactive({
  IsHideCommont: false,
  mallId: store.getters.mallId,
})

// 获取评论列表
const getCommentList = async () => {
  loading.value = true
  try {
    const params = {
      ...searchForm,
      MallID: store.getters.mallId,
      ShopID: shopId.value,
      PageIndex: pagination.pageIndex,
      PageSize: pagination.pageSize,
    }

    const res: any = await API.CommentsAPI(params)

    if (res.Code === 1) {
      const data = res.Data
      commentList.value = data.Comments || []
      // 处理图片数据
      if (data.DictImg) {
        commentList.value.forEach((comment: any) => {
          comment.Images =  data.DictImg[comment.ID] || []
        })
      } else {
        commentList.value.forEach((comment: any) => {
          comment.Images = []
        })
      }

      pagination.total = data.Count || 0
    } else {
      ElMessage.error(res.Message || '获取评论列表失败')
    }
  } catch (error: any) {
    ElMessage.error(error.message || '获取评论列表失败')
  } finally {
    loading.value = false
  }
}

// 搜索
const handleSearch = () => {
  pagination.pageIndex = 1
  getCommentList()
}

// 重置
const handleReset = () => {
  formRef.value?.resetFields()
  searchForm.ProductName = ''
  searchForm.OrderNo = ''
  searchForm.Content = ''
  searchForm.StartTime = ''
  searchForm.EndTime = ''
  pagination.pageIndex = 1
  getCommentList()
}

// 刷新
const handleRefresh = () => {
  getCommentList()
}

// 删除评论
const handleDelete = async (row: CommentItem) => {
  try {
    await ElMessageBox.confirm('确认删除该记录？', '提示', {
      confirmButtonText: '确定',
      cancelButtonText: '取消',
      type: 'warning',
    })

    const res: any = await API.CommentDeleteAPI(String(row.ID), store.getters.mallId)

    if (res.Code === 1) {
      ElMessage.success('删除成功')
      getCommentList()
    } else {
      ElMessage.error(res.Message || '删除失败')
    }
  } catch (error: any) {
    if (error !== 'cancel') {
      ElMessage.error(error.message || '删除失败')
    }
  }
}

// 保存配置
const handleSaveConfig = async () => {
  try {
    const res: any = await API.SetConfigAPI(store.getters.mallId, configForm.IsHideCommont)

    if (res.Code === 1) {
      ElMessage.success('保存成功')
      configDialogVisible.value = false
    } else {
      ElMessage.error(res.Message || '保存失败')
    }
  } catch (error: any) {
    ElMessage.error(error.message || '保存失败')
  }
}

// 跳转到订单详情
const handleGoToOrderDetail = (row: CommentItem) => {
  const query: any = { mallID: row.MallID, orderID: row.OrderID }
  if (row.ShopID) {
    query.shopID = row.ShopID
  }
  router.push({
    name: 'Order-OrderDetail' ,
    query,
  })
}

// 格式化日期
const formatDate = (date: string) => {
  if (!date) return ''
  return dayjs(date).format('YYYY-MM-DD HH:mm:ss')
}

// 分页变化
const handlePagination = (e: any) => {
  pagination.pageIndex = e.page
  pagination.pageSize = e.limit
  getCommentList()
}

// 初始化配置
const initConfig = () => {
  const mallConfig = store.getters.mallConfig
  if (mallConfig) {
    configForm.IsHideCommont = mallConfig.IsHideCommont || false
  }
}

// 初始化
onMounted(() => {
  initConfig()
  getCommentList()
})
</script>

<style scoped lang="scss">
.image-list {
  display: flex;
  flex-wrap: wrap;
  gap: 5px;
  padding: 12px 0;
}

.content-ellipsis {
  display: -webkit-box;
  -webkit-line-clamp: 3;
  -webkit-box-orient: vertical;
  overflow: hidden;
  text-overflow: ellipsis;
  cursor: pointer;
}
</style>