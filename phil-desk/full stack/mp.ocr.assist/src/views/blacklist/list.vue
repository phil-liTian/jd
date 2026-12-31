<template>
  <div class="page-main">
    <div class="page-content">
      <pageTitle />
      <div class="pageManage">
        <!-- 搜索区域 -->
        <div class="page-search">
          <el-form :inline="true" :model="queryForm" class="demo-form-inline" label-width="90px">
            <el-form-item label="ID">
              <el-input v-model="queryForm.id" placeholder="请输入ID" clearable @keyup.enter="handleQuery" class="form-control" />
            </el-form-item>
            <el-form-item label="项目ID" prop="mallId">
              <el-select v-model="queryForm.mallId" placeholder="输入请选择" clearable class="form-control" filterable>
                <el-option :label="item.label" :value="item.value" v-for="(item, index) in mallOptions" :key="index" />
              </el-select>
            </el-form-item>
            <el-form-item label="商户ID">
              <el-input v-model="queryForm.shopId" placeholder="请输入商户ID" clearable @keyup.enter="handleQuery" class="form-control" />
            </el-form-item>
            <el-form-item label="图片地址">
              <el-input v-model="queryForm.imageUrl" placeholder="请输入图片地址" clearable @keyup.enter="handleQuery" class="form-control" />
            </el-form-item>
            <el-form-item label="状态">
              <el-select v-model="queryForm.status" placeholder="请选择状态" class="form-control" clearable>
                <el-option label="正常" :value="1" />
                <el-option label="已加入黑名单" :value="2" />
                <el-option label="已移除黑名单" :value="3" />
              </el-select>
            </el-form-item>
          </el-form>
        </div>
        <div style="padding-left: 156px">
          <el-button round type="primary" plain :icon="Search" @click="handleQuery">查询</el-button>
          <el-button round @click="resetQuery">重置</el-button>
        </div>

        <!-- 按钮区域 -->
        <div class="page-btns">
          <el-button v-if="hasAddPermission" type="primary" :icon="Plus" @click="handleAdd">新增黑名单</el-button>
        </div>

        <!-- 表格区域 -->
        <div class="page-table">
          <div class="table-container">
            <el-table :data="tableData" style="width: 100%" v-loading="loading" :row-style="rowStyle">
              <el-table-column prop="id" label="ID" width="120" align="center" />
              <el-table-column prop="mallId" label="项目ID" width="120" align="center" />\
              <el-table-column prop="mallName" label="项目名称" width="180" align="center" show-overflow-tooltip />
              <el-table-column prop="shopId" label="商户ID" width="120" align="center" />
              <el-table-column prop="shopName" label="商户名称" width="180" align="center" show-overflow-tooltip />

              <el-table-column prop="status" label="状态" width="150" align="center">
                <template #default="scope">
                  {{ getStatusText(scope.row.status) }}
                </template>
              </el-table-column>
              <el-table-column prop="source" label="来源" width="150" align="center">
                <template #default="scope">
                  {{ getSourceText(scope.row.source) }}
                </template>
              </el-table-column>
              <el-table-column prop="similarityThreshold" label="相似度阈值" width="120" align="center" />
              <el-table-column prop="remark" label="备注" width="200" show-overflow-tooltip align="center" />
              <el-table-column prop="creator" label="创建人" width="150" align="center" />
              <el-table-column prop="createTime" label="创建时间" width="180" align="center">
                <template #default="scope">
                  {{ formatDate(scope.row.createTime) }}
                </template>
              </el-table-column>
              <el-table-column prop="updator" label="更新人" width="150" align="center" />
              <el-table-column prop="updateTime" label="更新时间" width="180" align="center">
                <template #default="scope">
                  {{ formatDate(scope.row.updateTime) }}
                </template>
              </el-table-column>
              <el-table-column label="操作" width="200" align="center" fixed="right">
                <template #default="scope">
                  <el-button type="primary" link @click="handleViewImage(scope.row)">
                    查看票据
                  </el-button>
                  <el-button v-if="scope.row.status === 2 && hasDeletePermission" type="primary" link
                    @click="handleStatusChange(scope.row, 3)">
                    移除黑名单
                  </el-button>
                  <el-button v-else-if="scope.row.status !== 2 && hasUpdatePermission" type="danger" link
                    @click="handleStatusChange(scope.row, 2)">
                    加入黑名单
                  </el-button>
                </template>
              </el-table-column>
            </el-table>
          </div>

          <!-- 分页 -->
          <el-pagination v-model:current-page="pageing.page" v-model:page-size="pageing.size"
            :page-sizes="pageing.sizes" :total="pageing.total" layout="total, sizes, prev, pager, next, jumper"
            @size-change="handleSizeChange" @current-change="handleCurrentChange" class="pagination" />
        </div>
      </div>
    </div>

    <!-- 新增弹窗 -->
    <el-dialog title="新增黑名单" v-model="dialogVisible" width="500px" @close="resetForm">
      <el-form :model="form" :rules="rules" ref="formRef" label-width="100px">
        <el-form-item label="商场ID" prop="mallId">
          <el-input v-model="form.mallId" placeholder="请输入商场ID" />
        </el-form-item>
        <el-form-item label="商户ID" prop="shopId">
          <el-input v-model="form.shopId" placeholder="请输入商户ID" />
        </el-form-item>
        <el-form-item label="图片地址" prop="imageUrl">
          <el-input v-model="form.imageUrl" placeholder="请输入图片地址" />
        </el-form-item>
        <el-form-item label="相似度阈值" prop="similarityThreshold">
          <el-input-number v-model="form.similarityThreshold" :precision="2" :step="0.1" :max="1" :min="0"
            style="width: 100%" />
        </el-form-item>
        <el-form-item label="备注" prop="remark">
          <el-input type="textarea" v-model="form.remark" placeholder="请输入备注" :rows="3" />
        </el-form-item>
      </el-form>
      <template #footer>
        <span class="dialog-footer">
          <el-button @click="dialogVisible = false">取消</el-button>
          <el-button type="primary" @click="submitForm" :loading="submitLoading">确定</el-button>
        </span>
      </template>
    </el-dialog>

    <!-- 查看票据弹窗 -->
    <el-dialog title="查看票据" v-model="imageDialogVisible" width="800px" align-center>
      <div style="height: 800px">
        <imageViewer :imageUrl="currentImageUrl" />
      </div>
    </el-dialog>
  </div>
</template>

<script setup lang="ts">
import { ref, reactive, onMounted, computed } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { Search, Plus } from '@element-plus/icons-vue'
import pageTitle from '@/components/pageTitle.vue'
import imageViewer from '@/components/imageViewer.vue'
import { queryBlacklist, addBlacklist, updateBlacklistStatus, removeBlacklist } from '@/api/blacklist'
import { getMallSimpleList } from '@/api/projects'
import dayjs from 'dayjs'
import storGlobal from '@/stores/global'

const globalStore = storGlobal()
// 查询表单
const queryForm = reactive({
  id: '',
  mallId: '',
  shopId: '',
  status: undefined as number | undefined,
  imageUrl: '',
})

// 分页信息
const pageing = reactive({
  page: 1,
  size: 20,
  sizes: [10, 20, 50, 100],
  total: 0,
  lastId: 0,
  prePageIndex: 1,
})

const loading = ref(false)
const tableData = ref([])

// 权限检查
const hasAddPermission = computed(() => globalStore.checkPermission('MC_RECEIPT_BLACKLIST_ADD'))
const hasUpdatePermission = computed(() => globalStore.checkPermission('MC_RECEIPT_BLACKLIST_UPDATE'))
const hasDeletePermission = computed(() => globalStore.checkPermission('MC_RECEIPT_BLACKLIST_DELETE'))

// 新增表单
const dialogVisible = ref(false)
const submitLoading = ref(false)
const formRef = ref()
const form = reactive({
  mallId: undefined as number | undefined,
  shopId: undefined as number | undefined,
  imageUrl: '',
  similarityThreshold: 0.0,
  remark: '',
})

// 查看图片
const imageDialogVisible = ref(false)
const currentImageUrl = ref('')

const rules = {
  mallId: [{ required: true, message: '请输入商场ID', trigger: 'blur' }],
  shopId: [{ required: true, message: '请输入商户ID', trigger: 'blur' }],
  imageUrl: [{ required: true, message: '请输入图片地址', trigger: 'blur' }]
}

// 获取列表数据
const getList = async () => {
  loading.value = true
  try {
    const params = {
      ...queryForm,
      pageIndex: pageing.page,
      pageSize: pageing.size,
      lastId: 0,
      prePageIndex: pageing.page > 1 ? pageing.page - 1 : 0
    }
    const res: any = await queryBlacklist(params)
    const responseData = res.data || {}
    const list = responseData.data || []
    const total = responseData.totalCount || 0

    tableData.value = list
    pageing.total = total
  } catch (error) {
    console.error('获取数据失败:', error)
    ElMessage.error('获取数据失败，请重试')
  } finally {
    loading.value = false
  }
}

const handleQuery = () => {
  pageing.page = 1
  getList()
}

const resetQuery = () => {
  queryForm.mallId = ''
  queryForm.shopId = ''
  queryForm.status = undefined
  handleQuery()
}

const handleSizeChange = (val: number) => {
  pageing.size = val
  getList()
}

const handleCurrentChange = (val: number) => {
  pageing.page = val
  getList()
}

// 新增相关
const handleAdd = () => {
  dialogVisible.value = true
}

const resetForm = () => {
  if (formRef.value) {
    formRef.value.resetFields()
  }
  form.mallId = undefined as number | undefined
  form.shopId = undefined as number | undefined
  form.imageUrl = ''
  form.similarityThreshold = 0.0
  form.remark = ''
}

const submitForm = async () => {
  if (!formRef.value) return
  await formRef.value.validate(async (valid: boolean) => {
    if (valid) {
      submitLoading.value = true
      try {
        const res: any = await addBlacklist(form)
        ElMessage.success('添加成功')
        dialogVisible.value = false
        getList()
      } catch (error) {
        console.error('添加失败:', error)
        ElMessage.error('添加失败，请重试')
      } finally {
        submitLoading.value = false
      }
    }
  })
}

const mallOptions = ref<any>([])
const getMallOptions = async (value) => {
  const res_malls = await getMallSimpleList({ searchKey: value })
  mallOptions.value = res_malls?.length
    ? res_malls.map((m) => {
      return {
        value: m.mallId,
        label: `[${m.mallId}]${m.mallName}`,
      }
    })
    : []
}

// 状态更新
const handleStatusChange = (row: any, newStatus: number) => {
  const actionText = newStatus === 2 ? '加入黑名单' : '移除黑名单'
  ElMessageBox.confirm(`确定要将该记录${actionText}吗？`, '提示', {
    confirmButtonText: '确定',
    cancelButtonText: '取消',
    type: 'warning'
  }).then(async () => {
    try {
      if (newStatus === 2) {
        // 加入黑名单
        await updateBlacklistStatus({
          id: row.id,
          status: newStatus
        })
      } else {
        // 移除黑名单
        await removeBlacklist({
          id: row.id,
          status: newStatus
        })
      }
      ElMessage.success('操作成功')
      getList()
    } catch (error) {
      console.error('操作失败:', error)
      ElMessage.error('操作失败，请重试')
    }
  })
}

// 查看图片
const handleViewImage = (row: any) => {
  currentImageUrl.value = row.imageUrl
  imageDialogVisible.value = true
}

// 辅助函数
const getStatusText = (status: number) => {
  const map: Record<number, string> = {
    1: '正常',
    2: '已加入黑名单',
    3: '已移除黑名单'
  }
  return map[status] || '未知'
}

const getSourceText = (source: number) => {
  const map: Record<number, string> = {
    1: '人工添加',
    2: '系统自动识别',
    3: '审核添加'
  }
  return map[source] || '未知'
}

const formatDate = (date: string) => {
  if (!date) return '-'
  return dayjs(date).format('YYYY-MM-DD HH:mm:ss')
}

// 表格行样式
const rowStyle = ({ row, rowIndex }: { row: any, rowIndex: number }) => {
  return { height: '60px' }
}

onMounted(() => {
  getList()
  getMallOptions()
})
</script>

<style lang="scss" scoped>
.pageManage {
  padding-top: 60px;
}

.demo-form-inline {
  .el-form-item {
    margin-right: 10px;
    --font-size: 14px;
    --el-form-label-font-size: var(--font-size);
    height: 30px;
    width: calc(33.33% - 10px);
    display: inline-flex;
    vertical-align: middle;
    margin-bottom: 18px;
  }

  .form-control {
    width: 270px;
    height: 30px;
  }
}
</style>