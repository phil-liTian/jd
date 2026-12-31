<template>
  <el-card  >
    <template #header>
      <span class="card-title">新增商品分组</span>
    </template>

    <el-form ref="formRef" :model="form" :rules="rules" label-width="140px" style="max-width: 800px">
      <el-form-item label="分类名称：" prop="name">
        <el-input v-model="form.name" :maxlength="4" show-word-limit placeholder="请输入分类名称" clearable style="width: 400px" />
        <span class="required-star">*</span>
      </el-form-item>

      <el-form-item label="排序：">
        <el-input-number v-model="form.rank" :min="0" :controls="false" style="width: 400px" />
        <el-col :span="24">
          <el-text type="danger">*必须为正整数，数字越大，显示越靠前</el-text>
        </el-col>
      </el-form-item>

      <el-form-item label="描述：">
        <el-input v-model="form.description" placeholder="请输入描述" clearable style="width: 400px" />
      </el-form-item>

      <el-form-item label="推荐位：">
        <div class="upload-container">
          <el-upload
            ref="uploadRef"
            class="avatar-uploader"
            :action="uploadUrl"
            :show-file-list="false"
            :on-success="handleUploadSuccess"
            :before-upload="beforeUpload"
            accept="image/png,image/jpeg,image/jpg"
          >
            <el-image v-if="form.picture" :src="pictureUrl" fit="cover" style="width: 262px; height: 100px" />
            <el-icon v-else class="avatar-uploader-icon" style="width: 262px; height: 100px; border: 1px dashed #d9d9d9"><Plus /></el-icon>
          </el-upload>
          <el-button v-if="form.picture" type="danger" size="small" style="margin-left: 10px" @click="handleDeletePicture">删除</el-button>
        </div>
        <el-col :span="24">
          <el-text type="danger">注意！图片尺寸限制：524*200；图片格式支持：PNG、JPG、JPEG；最大支持1M</el-text>
        </el-col>
      </el-form-item>

      <!-- 跳转链接配置 -->
      <el-form-item label="打开内容：">
        <div class="sysfunction-container">
          <!-- 系统功能跳转组件 -->
          <el-input v-model="sysfunctionUrl" placeholder="请配置跳转链接" style="width: 400px" />
        </div>
      </el-form-item>

      <el-form-item label-width="140px">
        <el-button type="primary" @click="handleSave">保存</el-button>
      </el-form-item>
    </el-form>
  </el-card>
</template>

<script setup lang="ts">
import { ref, reactive, computed, onMounted } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { ElMessage } from 'element-plus'
import { Plus } from '@element-plus/icons-vue'
import * as API from './api'
import type { CategoryForm } from './etypes'
import store from '@/store'
import checkPermission from '@/utils/permission'

defineOptions({
  name: 'CustomerCategoryAdd',
})

const router = useRouter()
const route = useRoute()

const formRef = ref()
const uploadRef = ref()

// 路由参数
const cType = computed(() => Number(route.query.ctype) || 1)
const parentId = computed(() => Number(route.query.parentid) || 0)
const mallId = computed(() => store.getters.mallId)
const groupId = computed(() => store.getters.groupId)
const isPCL = computed(() => store.getters.mallConfig?.IsPCL === 1)

// 上传相关
const uploadUrl = computed(() => `${store.getters.apiBaseUrl}/api/upload/image`)
const pictureUrl = computed(() => {
  if (!form.picture) return ''
  return `${store.getters.imgBaseUrl}/${form.picture}`
})

// 系统功能跳转
const sysfunctionUrl = ref('')

const form = reactive<CategoryForm>({
  id: 0,
  mallId: mallId.value,
  groupId: groupId.value,
  name: '',
  description: '',
  picture: '',
  rank: 0,
  status: 1,
  cType: cType.value,
  isParent: true,
  parentId: parentId.value,
  productSource: isPCL.value ? 4 : 1,
})

const rules = {
  name: [
    { required: true, message: '请输入分类名称', trigger: 'blur' },
    { min: 1, max: 4, message: '名称长度不能超过4个字符', trigger: 'blur' },
  ],
}

// 图片上传前校验
const beforeUpload = (file: File) => {
  const isImage = ['image/png', 'image/jpeg', 'image/jpg'].includes(file.type)
  if (!isImage) {
    ElMessage.error('只能上传PNG、JPG、JPEG格式的图片')
    return false
  }
  const isLt1M = file.size / 1024 / 1024 < 1
  if (!isLt1M) {
    ElMessage.error('图片大小不能超过1M')
    return false
  }

  // 校验图片尺寸 (524*200)
  return new Promise((resolve) => {
    const reader = new FileReader()
    reader.onload = (e) => {
      const img = new Image()
      img.onload = () => {
        if (img.width !== 524 || img.height !== 200) {
          ElMessage.error('图片尺寸必须是524*200')
          resolve(false)
        } else {
          resolve(true)
        }
      }
      img.src = e.target?.result as string
    }
    reader.readAsDataURL(file)
  })
}

// 图片上传成功
const handleUploadSuccess = (response: any) => {
  if (response.Code === 1 || response.err === '') {
    form.picture = response.filePath || response.Data?.filePath
    ElMessage.success('图片上传成功')
  } else {
    ElMessage.error(response.Message || response.err || '图片上传失败')
  }
}

// 删除图片
const handleDeletePicture = () => {
  form.picture = ''
}

// 保存
const handleSave = async () => {
  try {
    await formRef.value.validate()

    let res: any
    if (groupId.value > 0) {
      res = await API.CustomerCategoryAddUpdateGroupAPI(form)
    } else if (isPCL.value) {
      res = await API.CustomerCategoryAddUpdatePCLAPI(form)
    } else {
      res = await API.CustomerCategoryAddUpdateAPI(form)
    }

    if (res.Code === 1) {
      ElMessage.success('保存成功')
      router.back()
    } else {
      ElMessage.error(res.Message || '保存失败')
    }
  } catch (error: any) {
    ElMessage.error(error.message || '保存失败')
  }
}

onMounted(() => {
  form.cType = cType.value
  form.parentId = parentId.value
  form.isParent = cType.value === 1
})
</script>

<style scoped lang="scss">
.cardStyle {
  min-height: calc(100vh - 120px);
}

.card-title {
  font-size: 16px;
  font-weight: 500;
}

.required-star {
  color: #f56c6c;
  margin-left: 4px;
}

.upload-container {
  display: flex;
  align-items: center;
}

.avatar-uploader-icon {
  display: flex;
  align-items: center;
  justify-content: center;
  font-size: 28px;
  color: #8c939d;
  background-color: #fafafa;
}

.sysfunction-container {
  width: 400px;
}
</style>