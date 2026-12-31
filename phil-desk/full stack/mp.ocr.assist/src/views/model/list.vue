<template>
  <div class="page-main">
    <div class="page-content">
      <pageTitle/>
      <div class="pageManage">
        <div class="page-btns">
          <el-button v-if="hasUploadPermission" type="primary" :icon="Upload" @click="uploadState.dialogVisible = true">
            新增模型
          </el-button>
        </div>
        <!-- 表格区域 -->
        <div class="page-table">
          <div class="table-container">
            <el-table
              :data="tableData"
              style="width: 100%"
              v-loading="loading"
              element-loading-text="正在加载模型列表..."
              :row-style="rowStyle"
            >
              <el-table-column prop="modelName" label="模型名称" width="200" show-overflow-tooltip />
              <el-table-column prop="transition" label="映射关系" min-width="300">
                <template #default="scope">
                  <div class="transition-display">
                    <el-tag 
                      v-for="(value, key) in scope.row.transition" 
                      :key="key" 
                      size="small" 
                      class="transition-tag"
                      type="info"
                      style="margin-right: 8px"
                    >
                      {{ key }}: {{ value }}
                    </el-tag>
                  </div>
                </template>
              </el-table-column>
              <el-table-column prop="createTime" label="上传时间" width="160">
                <template #default="scope">
                  {{ formatDate(scope.row.createTime) }}
                </template>
              </el-table-column>
              <el-table-column label="操作" width="150" fixed="right">
                <template #default="scope">
                  <div class="table-btns">
                    <el-button
                      v-if="hasEditPermission"
                      type="primary"
                      size="small"
                      @click="editModel(scope.row)"
                    >
                      编辑
                    </el-button>
                    <el-button
                      v-if="hasDeletePermission"
                      type="danger"
                      size="small"
                      @click="deleteModelItem(scope.row)"
                    >
                      删除
                    </el-button>
                  </div>
                </template>
              </el-table-column>
            </el-table>
          </div>
          
          <!-- 分页 -->
          <el-pagination
            v-model:current-page="pageing.page"
            v-model:page-size="pageing.size"
            :page-sizes="pageing.sizes"
            :total="pageing.total"
            layout="total, sizes, prev, pager, next, jumper"
            @size-change="handleSizeChange"
            @current-change="handleCurrentChange"
            class="pagination"
          />
        </div>
      </div>
      
      <!-- 上传/编辑模型弹窗 -->
      <el-dialog
        v-model="uploadState.dialogVisible"
        :title="uploadState.isEdit ? '编辑模型' : '新增模型'"
        width="600px"
        @close="resetUploadForm"
      >
        <el-form
          ref="uploadFormRef"
          :model="uploadState.form"
          :rules="uploadRules"
          label-width="120px"
          size="default"
        >
          <el-form-item label="模型名称" prop="modelName">
            <el-input
              v-model="uploadState.form.modelName"
              placeholder="请输入模型名称"
              maxlength="50"
              show-word-limit
              :disabled="uploadState.isEdit"
            />
          </el-form-item>
          
          <el-form-item label="映射关系" prop="transition">
            <div class="transition-form">
              <div v-for="(item, index) in uploadState.form.transitionList" :key="index" class="transition-item"
                   style="margin-top: 5px;">
                <el-input
                  v-model="item.key"
                  placeholder="键"
                  style="width: 120px; margin-right: 10px;"
                />
                <el-input
                  v-model="item.value"
                  placeholder="值"
                  style="width: 200px; margin-right: 10px;"
                />
                <el-button 
                  type="danger" 
                  size="small" 
                  :icon="Delete"
                  @click="removeTransitionItem(index)"
                  :disabled="uploadState.form.transitionList.length <= 1"
                />
              </div>
              <el-button 
                type="primary" 
                size="small" 
                :icon="Plus"
                @click="addTransitionItem"
                style="margin-top: 10px;"
              >
                添加映射
              </el-button>
            </div>
          </el-form-item>
        </el-form>
        
        <template #footer>
          <span class="dialog-footer">
            <el-button @click="uploadState.dialogVisible = false">取消</el-button>
            <el-button type="primary" @click="handleUploadSubmit" :loading="uploadState.uploading">
              {{ uploadState.isEdit ? '更新' : '提交' }}
            </el-button>
          </span>
        </template>
      </el-dialog>
      
      
    </div>
  </div>
</template>

<script setup lang="ts">
import { onMounted, ref, reactive, computed } from 'vue'
import pageTitle from '@/components/pageTitle.vue'
import { useRouter } from 'vue-router'
import { Search, Upload, Delete, Plus } from '@element-plus/icons-vue'
import { uploadModel, getModelList as getModelListApi, deleteModel, updateModel } from '@/api/model'
import { ElMessage, ElMessageBox } from 'element-plus'
import storGlobal from '@/stores/global'

const router = useRouter()
const globalStore = storGlobal()

// 权限检查
const hasUploadPermission = computed(() => globalStore.checkPermission('MC_DETECT_MODEL'))
const hasEditPermission = computed(() => globalStore.checkPermission('MC_DETECT_MODEL'))
const hasDeletePermission = computed(() => globalStore.checkPermission('MC_DETECT_MODEL'))

// 映射关系表单项类型
interface TransitionItem {
  key: string
  value: string
}

// 初始搜索表单数据
const initialFormData = {
  modelName: ''
}

// 搜索表单数据
const formData = reactive({ ...initialFormData })

// 分页配置
const pageing = reactive({
  page: 1,
  size: 20,
  sizes: [10, 20, 50, 100],
  total: 0,
  lastId: 0,
  prePageIndex: 1,
})

// 上传状态管理
const uploadState = reactive({
  dialogVisible: false,
  uploading: false,
  isEdit: false,
  editId: null as number | null,
  form: {
    modelName: '',
    transitionList: [{ key: '', value: '' }] as TransitionItem[]
  }
})

// 上传表单校验规则
const uploadRules = reactive({
  modelName: [
    { required: true, message: '请输入模型名称', trigger: 'blur' },
    { min: 2, max: 50, message: '长度在 2 到 50 个字符', trigger: 'blur' }
  ],
  transition: [
    {
      validator: (rule: any, value: any, callback: any) => {
        if (uploadState.form.transitionList.length === 0) {
          callback(new Error('请至少添加一个映射关系'))
          return
        }
        
        for (const item of uploadState.form.transitionList) {
          if (item.key.trim() === '' || item.value.trim() === '') {
            callback(new Error('请完善所有映射关系的键值对'))
            return
          }
        }
        
        // 检查键是否重复
        const keys = uploadState.form.transitionList.map(item => item.key)
        const uniqueKeys = [...new Set(keys)]
        if (keys.length !== uniqueKeys.length) {
          callback(new Error('映射关系中的键不能重复'))
          return
        }
        
        callback()
      },
      trigger: 'change'
    }
  ]
})

// 表格数据相关
const tableData = ref([])
const loading = ref(false)
const uploadFormRef = ref<any>(null)

// 页面挂载时初始化
onMounted(() => {
  getModelList()
})

// 重置搜索表单
const resetSearchForm = () => {
  Object.assign(formData, initialFormData)
  getModelList()
}

// 获取模型列表
const getModelList = async () => {
  // 构造请求参数
  const requestParams = {
    pageIndex: pageing.page,
    pageSize: pageing.size,
    lastId: 0,
    prePageIndex: pageing.page > 1 ? pageing.page - 1 : 0,
    modelName: formData.modelName || undefined
  }

  try {
    loading.value = true
    const res: any = await getModelListApi(requestParams)

    const responseData = res.data || {}
    const list = responseData.data || []
    const total = responseData.totalCount || 0

    tableData.value = list
    pageing.total = total
  } catch (error) {
    console.error('获取模型列表失败:', error)
    ElMessage.error('获取数据失败，请重试')
  } finally {
    loading.value = false
  }
}

// 表格行样式
const rowStyle = () => {
  return {
    height: '60px'
  }
}

// 重置上传表单
const resetUploadForm = () => {
  uploadState.uploading = false
  uploadState.isEdit = false
  uploadState.editId = null
  uploadState.form = {
    modelName: '',
    transitionList: [{ key: '', value: '' }]
  }
  uploadFormRef.value?.resetFields()
}

// 提交上传
const handleUploadSubmit = async () => {
  if (!uploadFormRef.value) return

  try {
    // 表单校验
    await uploadFormRef.value.validate()

    uploadState.uploading = true
    
    // 将transitionList转换为Record<string, string>格式
    const transition: Record<string, string> = {}
    uploadState.form.transitionList.forEach(item => {
      if (item.key.trim() !== '' && item.value.trim() !== '') {
        transition[item.key] = item.value.trim()
      }
    })

    const uploadData = {
      modelName: uploadState.form.modelName,
      transition
    }

    // 调用上传接口
    let result
    if (uploadState.isEdit && uploadState.editId) {
      result = await updateModel({
        id: uploadState.editId,
        ...uploadData
      })
    } else {
      result = await uploadModel(uploadData)
    }

    if (result) {
      ElMessage.success(uploadState.isEdit ? '模型更新成功!' : '模型上传成功!')
      uploadState.dialogVisible = false
      resetUploadForm()
      await getModelList() // 重新获取列表
    } else {
      ElMessage.error(uploadState.isEdit ? '更新失败，请重试' : '上传失败，请重试')
    }
  } catch (error) {
    console.error('提交失败:', error)
    ElMessage.error('提交失败，请检查网络或联系管理员')
  } finally {
    uploadState.uploading = false
  }
}

// 日期格式化
const formatDate = (dateString: string) => {
  if (!dateString) return '-'
  const date = new Date(dateString)
  return date.toLocaleString('zh-CN', {
    year: 'numeric',
    month: '2-digit',
    day: '2-digit',
    hour: '2-digit',
    minute: '2-digit'
  })
}

// 编辑模型
const editModel = (row: any) => {
  uploadState.isEdit = true
  uploadState.editId = Number(row.id)
  uploadState.form.modelName = row.modelName
  
  // 将transition转换为transitionList格式
  uploadState.form.transitionList = Object.entries(row.transition || {}).map(([key, value]) => ({
    key: String(key),
    value: String(value)
  }))
  
  if (uploadState.form.transitionList.length === 0) {
    uploadState.form.transitionList = [{ key: '', value: '' }]
  }
  
  uploadState.dialogVisible = true
}

// 删除模型
const deleteModelItem = async (row: any) => {
  try {
    await ElMessageBox.confirm(
      `确定要删除模型 "${row.modelName}" 吗？此操作不可恢复。`,
      '确认删除',
      {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning',
      }
    )

    const result = await deleteModel(Number(row.id))
    if (result) {
      ElMessage.success('删除成功!')
      getModelList()
    } else {
      ElMessage.error('删除失败，请重试')
    }
  } catch (error) {
    if (error !== 'cancel') {
      console.error('删除模型失败:', error)
      ElMessage.error('删除失败，请检查网络或联系管理员')
    }
  }
}

// 添加映射项
const addTransitionItem = () => {
  uploadState.form.transitionList.push({ key: '', value: '' })
}

// 移除映射项
const removeTransitionItem = (index: number) => {
  if (uploadState.form.transitionList.length > 1) {
    uploadState.form.transitionList.splice(index, 1)
  }
}

// 分页大小变化
const handleSizeChange = (size: number) => {
  pageing.size = size
  getModelList()
}

// 页码变化
const handleCurrentChange = (page: number) => {
  pageing.page = page
  getModelList()
}
</script>

<style lang="scss" scoped>
.pageManage {
  padding-top: 60px;
}
.demo-form-inline {
  .el-form-item {
    margin-right: 10px;
  }
}
</style>
