<template>
  <el-card style="margin: 12px">
    <h3>基础配置</h3>
    <el-divider />
    <el-form ref="ruleFormRef" :model="formData" :rules="rules" label-width="120px">
      <!-- AI助手名称 -->
      <el-form-item prop="assistantName">
        <template #label>
          <span class="required-label">AI助手名称</span>
        </template>
        <el-input v-model="formData.assistantName" :maxlength="10" show-word-limit style="width: 460px" placeholder="请输入AI助手名称" clearable />
      </el-form-item>

      <!-- AI助手IP（头像） -->
      <el-form-item prop="avatarUrl">
        <template #label>
          <span class="required-label">AI助手IP：</span>
        </template>
        <div class="avatar-upload-wrap">
          <el-upload :show-file-list="false" :before-upload="beforeAvatarUpload" :http-request="handleAvatarUpload" accept="image/*">
            <div class="avatar-preview" v-if="formData.avatarUrl">
              <img :src="formData.avatarUrl" class="avatar-img" />
              <div class="avatar-mask">
                <el-icon :size="20" color="#fff"><Edit /></el-icon>
              </div>
            </div>
            <div v-else class="avatar-placeholder">
              <el-icon v-if="!avatarUploading" :size="30" color="#c0c4cc"><Plus /></el-icon>
              <el-icon v-else :size="30" color="#409eff" class="is-loading"><Loading /></el-icon>
            </div>
          </el-upload>
          <div class="upload-tip">
            <el-tag type="warning" effect="plain" style="margin-right: 8px; font-weight: bold">注意！</el-tag>
            仅支持上传图片，且不可超过10MB
          </div>
        </div>
      </el-form-item>

      <!-- 欢迎语 -->
      <el-form-item prop="welcomeText">
        <template #label>
          <span class="required-label">欢迎语：</span>
        </template>
        <el-input v-model="formData.welcomeText" :maxlength="100" show-word-limit style="width: 460px" placeholder="请输入欢迎语" clearable />
      </el-form-item>

      <!-- 常用问题 -->
      <el-form-item prop="questions">
        <template #label>
          <span class="required-label">常用问题：</span>
        </template>
        <div class="questions-wrap">
          <el-button type="primary" plain style="margin-bottom: 12px" @click="handleAddQuestion">新建</el-button>
          <div v-if="formData.questions.length > 0">
            <!-- 表头 -->
            <div class="question-header">
              <span class="col-drag"></span>
              <span class="col-question"><span class="required-star">*</span> 问题</span>
              <span class="col-type">类型（选填）</span>
              <span class="col-preview">类型样式预览</span>
              <span class="col-action"></span>
            </div>
            <!-- 列表行 -->
            <div v-for="(item, index) in formData.questions" :key="item.id" class="question-row" draggable="true" @dragstart="onDragStart(index)" @dragover.prevent @drop="onDrop(index)">
              <span class="col-drag">
                <el-icon color="#c0c4cc"><Grid /></el-icon>
              </span>
              <span class="col-question">
                <el-input v-model="item.question" :maxlength="100" show-word-limit placeholder="请输入问题" size="default" />
              </span>
              <span class="col-type">
                <el-input v-model="item.type" :maxlength="5" show-word-limit placeholder="请输入类型" size="default" />
              </span>
              <span class="col-preview">
                <template v-if="item.type">
                  <span
                    class="type-tag"
                    :style="{
                      color: item.color,
                      borderColor: item.color,
                    }"
                    >{{ item.type }}</span
                  >
                  <el-color-picker v-model="item.color" size="small" />
                </template>
              </span>
              <span class="col-action">
                <el-icon color="#909399" style="cursor: pointer" @click="handleRemoveQuestion(index)"><Close /></el-icon>
              </span>
            </div>
          </div>
        </div>
      </el-form-item>

      <!-- 常用功能 -->
      <el-form-item prop="features">
        <template #label>
          <span>常用功能：</span>
        </template>
        <div class="questions-wrap">
          <el-button type="primary" plain style="margin-bottom: 12px" @click="handleAddFeature">新增</el-button>
          <div v-if="formData.features.length > 0">
            <!-- 表头 -->
            <div class="question-header">
              <span class="col-drag"></span>
              <span class="feat-col-name">功能名称</span>
              <span class="feat-col-type">类型</span>
              <span class="feat-col-content">内容</span>
              <span class="feat-col-action">操作</span>
            </div>
            <!-- 列表行 -->
            <div v-for="(item, index) in formData.features" :key="item.id" class="question-row" draggable="true" @dragstart="onDragStartFeature(index)" @dragover.prevent @drop="onDropFeature(index)">
              <span class="col-drag">
                <el-icon color="#c0c4cc"><Grid /></el-icon>
              </span>
              <span class="feat-col-name">{{ item.name }}</span>
              <span class="feat-col-type">{{ item.type === '0' ? '问题' : item.type === '1' ? '自定义链接' : item.type }}</span>
              <span class="feat-col-content">{{ item.content }}</span>
              <span class="feat-col-action">
                <el-button type="primary" link @click="handleEditFeature(index)">编辑</el-button>
                <el-button type="danger" link @click="handleRemoveFeature(index)">删除</el-button>
              </span>
            </div>
          </div>
        </div>
      </el-form-item>

      <!-- 操作按钮 -->
      <el-form-item label-width="0" style="margin-top: 20px; padding-left: 120px">
        <el-button type="primary" round @click="handleSubmit">保存</el-button>
        <el-button round @click="handleReset">重置</el-button>
      </el-form-item>
    </el-form>
  </el-card>

  <!-- 常用功能 新增/编辑 弹窗 -->
  <el-dialog v-model="featureDialog.visible" :title="featureDialog.isEdit ? '编辑功能' : '新增功能'" width="480px" destroy-on-close>
    <el-form ref="featureFormRef" :model="featureDialog.form" label-width="90px">
      <el-form-item label="功能名称" prop="name" :rules="[{ required: true, message: '请输入功能名称', trigger: 'blur' }]">
        <el-input v-model="featureDialog.form.name" :maxlength="10" show-word-limit placeholder="请输入功能名称" clearable />
      </el-form-item>
      <el-form-item label="类型" prop="type" :rules="[{ required: true, message: '请选择类型', trigger: 'change' }]">
        <el-radio-group v-model="featureDialog.form.type">
          <el-radio value="0">问题</el-radio>
          <el-radio value="1">自定义链接</el-radio>
        </el-radio-group>
      </el-form-item>
      <el-form-item label="内容" prop="content" :rules="[{ required: true, message: '请输入内容', trigger: 'blur' }]">
        <el-input v-model="featureDialog.form.content" :maxlength="100" show-word-limit placeholder="请输入内容" clearable />
      </el-form-item>
    </el-form>
    <template #footer>
      <el-button @click="featureDialog.visible = false">取消</el-button>
      <el-button type="primary" @click="handleFeatureConfirm">确定</el-button>
    </template>
  </el-dialog>
</template>

<script lang="ts" setup>
import type { FormInstance, FormRules } from 'element-plus'
import { uploadSuccess } from '@/utils/img'
import { getBasicConfigurationApi, saveOrUpdateConfigurationApi } from '@/api/assistant'

const ruleFormRef = ref<FormInstance>()
const avatarUploading = ref(false)

const PRESET_COLORS = ['#409EFF', '#67C23A', '#E6A23C', '#F56C6C', '#909399', '#9B59B6', '#1ABC9C']

interface QuestionItem {
  id: number
  question: string
  type: string
  color: string
}

interface FeatureItem {
  id: number
  name: string
  type: string
  content: string
}

let questionIdSeed = 1
let featureIdSeed = 1

const formData = ref<any>({
  assistantName: '',
  avatarUrl: '',
  welcomeText: '',
  questions: [] as QuestionItem[],
  features: [] as FeatureItem[],
})

const rules = reactive<FormRules>({
  assistantName: [{ required: true, trigger: 'blur', message: '请输入AI助手名称' }],
  avatarUrl: [{ required: true, message: '请上传AI助手IP图片', trigger: 'change' }],
  welcomeText: [{ required: true, trigger: 'blur', message: '请输入欢迎语' }],
  questions: [
    {
      required: true,
      trigger: 'change',
      validator: (_rule: any, value: any[], callback: any) => {
        if (!value || value.length === 0) {
          return callback(new Error('请至少添加一个常用问题'))
        }
        const hasEmpty = value.some((item) => !item.question?.trim())
        if (hasEmpty) {
          return callback(new Error('请填写所有问题内容'))
        }
        callback()
      },
    },
  ],
})

// 上传图片 - before-upload 校验
const beforeAvatarUpload = (file: File) => {
  const isValidType = file.type.startsWith('image/')
  const isValidSize = file.size <= 10 * 1024 * 1024
  if (!isValidType) {
    ElMessage.error('请上传图片格式文件')
    return false
  }
  if (!isValidSize) {
    ElMessage.error('图片不可超过 10MB')
    return false
  }
  return true
}

// 上传图片 - 自定义上传（参考 chatwork 的 handleImageUpload）
const handleAvatarUpload = async (options: any) => {
  avatarUploading.value = true
  try {
    const res = await uploadSuccess(options, {})
    formData.value.avatarUrl = res.fullPath
    ruleFormRef.value?.validateField('avatarUrl')
  } catch (error) {
    ElMessage.error('图片上传失败，请重试')
  } finally {
    avatarUploading.value = false
  }
}

// 新增问题
const handleAddQuestion = () => {
  formData.value.questions.push({
    id: questionIdSeed++,
    question: '',
    type: '',
    color: PRESET_COLORS[formData.value.questions.length % PRESET_COLORS.length],
  })
  nextTick(() => ruleFormRef.value?.validateField('questions'))
}

// 删除问题
const handleRemoveQuestion = (index: number) => {
  formData.value.questions.splice(index, 1)
  nextTick(() => ruleFormRef.value?.validateField('questions'))
}

// 拖拽排序
const dragIndex = ref(-1)
const onDragStart = (index: number) => {
  dragIndex.value = index
}
const onDrop = (index: number) => {
  if (dragIndex.value === -1 || dragIndex.value === index) return
  const list = formData.value.questions
  const item = list.splice(dragIndex.value, 1)[0]
  list.splice(index, 0, item)
  dragIndex.value = -1
}

// 常用功能
const featureFormRef = ref<FormInstance>()
const featureDialog = ref({
  visible: false,
  isEdit: false,
  editIndex: -1,
  form: { name: '', type: '', content: '' },
})

const handleAddFeature = () => {
  featureDialog.value.isEdit = false
  featureDialog.value.editIndex = -1
  featureDialog.value.form = { name: '', type: '', content: '' }
  featureDialog.value.visible = true
}

const handleEditFeature = (index: number) => {
  const item = formData.value.features[index]
  featureDialog.value.isEdit = true
  featureDialog.value.editIndex = index
  featureDialog.value.form = { name: item.name, type: item.type, content: item.content }
  featureDialog.value.visible = true
}

const handleRemoveFeature = (index: number) => {
  formData.value.features.splice(index, 1)
}

const handleFeatureConfirm = async () => {
  if (!featureFormRef.value) return
  await featureFormRef.value.validate((valid) => {
    if (valid) {
      const { form, isEdit, editIndex } = featureDialog.value
      if (isEdit && editIndex >= 0) {
        formData.value.features[editIndex] = { ...formData.value.features[editIndex], ...form }
      } else {
        formData.value.features.push({ id: featureIdSeed++, ...form })
      }
      featureDialog.value.visible = false
    }
  })
}

// 功能拖拽排序
const featureDragIndex = ref(-1)
const onDragStartFeature = (index: number) => {
  featureDragIndex.value = index
}
const onDropFeature = (index: number) => {
  if (featureDragIndex.value === -1 || featureDragIndex.value === index) return
  const list = formData.value.features
  const item = list.splice(featureDragIndex.value, 1)[0]
  list.splice(index, 0, item)
  featureDragIndex.value = -1
}

// 获取基础配置
const fetchConfig = async () => {
  try {
    const res: any = await getBasicConfigurationApi({
      appCode: 3,
    })
    const data = res?.d?.data
    if (!data) return
    formData.value.assistantName = data.assistantName || ''
    formData.value.avatarUrl = data.assistantIp || ''
    formData.value.welcomeText = data.welcomeMessage || ''
    formData.value.questions = (data.frequentlyAskedQuestions || []).map((item: any) => ({
      id: questionIdSeed++,
      question: item.name || '',
      type: item.questionType || '',
      color: item.colorValue || PRESET_COLORS[0],
    }))
    formData.value.features = (data.commonFunctions || []).map((item: any) => ({
      id: featureIdSeed++,
      name: item.name || '',
      type: String(item.functionType ?? ''),
      content: item.description || '',
    }))
  } catch (e) {
    console.error('获取基础配置失败', e)
  }
}

// 提交
const handleSubmit = async () => {
  if (!ruleFormRef.value) return
  await ruleFormRef.value.validate(async (valid) => {
    if (valid) {
      const params = {
        appCode: 3,
        assistantIp: formData.value.avatarUrl,
        assistantName: formData.value.assistantName,
        welcomeMessage: formData.value.welcomeText,
        enabled: true,
        frequentlyAskedQuestions: formData.value.questions.map((item: QuestionItem) => ({
          name: item.question,
          questionType: item.type,
          colorValue: item.color,
        })),
        commonFunctions: formData.value.features.map((item: FeatureItem) => ({
          name: item.name,
          functionType: Number(item.type) || 0,
          description: item.content,
        })),
      }
      try {
        const res: any = await saveOrUpdateConfigurationApi(params)
        if (res?.d?.bizCode === 1) {
          ElMessage.success('保存成功')
          fetchConfig()
        } else {
          ElMessage.error(res?.data?.msg || '保存失败')
        }
      } catch (e) {
        ElMessage.error('保存失败，请重试')
      }
    }
  })
}

// 重置
const handleReset = () => {
  fetchConfig()
}

onMounted(() => {
  fetchConfig()
})
</script>

<style scoped lang="scss">
.required-label {
}

.avatar-upload-wrap {
  display: flex;
  flex-direction: column;
  gap: 10px;

  .avatar-preview {
    position: relative;
    width: 140px;
    height: 140px;
    border-radius: 4px;
    overflow: hidden;
    cursor: pointer;

    .avatar-img {
      width: 100%;
      height: 100%;
      object-fit: cover;
    }

    .avatar-mask {
      position: absolute;
      inset: 0;
      background: rgba(0, 0, 0, 0.4);
      display: flex;
      align-items: center;
      justify-content: center;
      opacity: 0;
      transition: opacity 0.2s;
    }

    &:hover .avatar-mask {
      opacity: 1;
    }
  }

  .avatar-placeholder {
    width: 140px;
    height: 140px;
    border: 1px dashed #dcdfe6;
    border-radius: 4px;
    display: flex;
    align-items: center;
    justify-content: center;
    cursor: pointer;
    background: #fafafa;
    transition: border-color 0.2s;

    &:hover {
      border-color: #409eff;
    }
  }

  .upload-tip {
    font-size: 13px;
    color: #606266;
    display: flex;
    align-items: center;
    background: #fdf6ec;
    padding: 6px 12px;
    border-radius: 4px;
    width: fit-content;
  }
}

.questions-wrap {
  width: 820px;

  .question-header {
    display: flex;
    align-items: center;
    padding: 6px 0;
    font-size: 13px;
    color: #606266;
    border-bottom: 1px solid #ebeef5;
    margin-bottom: 4px;
  }

  .question-row {
    display: flex;
    align-items: center;
    padding: 8px 0;
    border-bottom: 1px solid #f5f7fa;
    transition: background 0.15s;

    &:hover {
      background: #f5f7fa;
    }
  }

  .col-drag {
    width: 28px;
    cursor: grab;
    display: flex;
    align-items: center;
    justify-content: center;
    flex-shrink: 0;
  }

  .col-question {
    flex: 0 0 300px;
    padding-right: 12px;

    .required-star {
      color: #f56c6c;
      margin-right: 2px;
    }
  }

  .col-type {
    flex: 0 0 200px;
    padding-right: 12px;
  }

  .col-preview {
    flex: 0 0 220px;
    display: flex;
    align-items: center;
    gap: 6px;

    .type-tag {
      display: inline-block;
      padding: 1px 3.75px;
      background: #fff;
      border: 1px solid;
      border-radius: 4px;
      font-family: PingFangSC-Regular, PingFang SC, sans-serif;
      font-size: 11.25px;
      line-height: 18.75px;
      font-weight: 400;
      text-align: left;
      white-space: nowrap;
    }
  }

  .col-action {
    flex: 1;
    display: flex;
    align-items: center;
    justify-content: center;
  }

  .feat-col-name {
    flex: 0 0 180px;
    padding-right: 12px;
    font-size: 13px;
    color: #303133;
  }

  .feat-col-type {
    flex: 0 0 120px;
    padding-right: 12px;
    font-size: 13px;
    color: #303133;
  }

  .feat-col-content {
    flex: 1;
    padding-right: 12px;
    font-size: 13px;
    color: #303133;
  }

  .feat-col-action {
    flex: 0 0 120px;
    display: flex;
    align-items: center;
    gap: 4px;
  }
}
</style>
