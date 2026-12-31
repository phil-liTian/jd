<template>
  <el-dialog v-model="dialogVisible" :title="title" width="90%" :before-close="handleClose">
    <el-form ref="formRef" :model="form" :rules="rules" label-width="120px">
      <el-form-item label="素材名称" prop="name">
        <el-input v-model="form.name" placeholder="不对外展示，仅用于内部区分素材名称，不超过15个汉字" clearable class="wd-400" maxlength="15"></el-input>
      </el-form-item>
      <el-form-item label="图片分类" prop="category">
        <div class="category">
          <div v-for="(item, index) in categorys" :key="index" :class="['category-item', { active: form.category === item.value }]" @click="form.category = item.value">
            <div class="item-pic">
              <img :src="require(`@/assets/images/poster/category-${index + 1}.png`)" />
            </div>
            <span class="item-text">{{ item.label }}</span>
            <el-icon class="item-icon"><CircleCheckFilled /></el-icon>
          </div>
        </div>
      </el-form-item>
    </el-form>
    <template #footer>
      <span class="dialog-footer">
        <el-button @click="handleClose">取消</el-button>
        <el-button type="primary" @click="handleSubmit">确认</el-button>
      </span>
    </template>
  </el-dialog>
</template>

<script lang="ts" setup>
import { computed, reactive, ref } from 'vue'
import { useRouter } from 'vue-router'
import { useStore } from 'vuex'
import { categorys } from '../util/index'
import { CircleCheckFilled } from '@element-plus/icons-vue'
import { uploadSuccess } from '@/utils'
import { addMaterialApi, authorizedCodeApi, useCertApi } from '@/api/wecom/content'
import { createTemplateEditor } from '@gaoding/editor-sdk';
import { ElMessage } from 'element-plus'

interface Props {
  mallId: number | string
  type: number
}
const props = withDefaults(defineProps<Props>(), {})
const emit = defineEmits<{
  (e: 'ok'): void
}>()

const router = useRouter()
const store = useStore()

// dialog显示隐藏
const dialogVisible = ref(false)
// dialog标题
const title = '开启设计'
// 表单ref
const formRef = ref()
// 表单对象
const form = reactive({
  name: '',
  category: undefined
})
// 表单校验规则
const rules = reactive({
  name: [{ required: true, message: '请填写素材名称', trigger: 'blur' }],
  category: [{ required: true, message: '请选择图片分类', trigger: 'change' }],
})

// 初始化稿定SDK
const initGaoding = () => {
  const editor = createTemplateEditor({
    appId: 'ERQZKK683882',
    async authorize() {
      const res: any = await authorizedCodeApi({ mallId: props.mallId })
      return res.data.code
    },
    async getUseRightCert(info: { appId: string; abilityCode: string; workId: string; }) {
      const para: any = {}
      para.mallId = props.mallId
      para.abilityCode = info.abilityCode
      para.worksId = info.workId
      const res: any = await useCertApi(para)
      return res.data.use_cert
    }
  });

  // 监听稿定点击保存按钮
  editor.onSave(async ({ files, workId, type, title }) => {
    const { name, category } = form
    // 关闭选择模板弹窗
    handleClose()
    // 关闭稿定编辑器
    editor.close();
    // 将文件存储到自己的文件服务器上
    const blob = files[0];
    const file = new File([blob], `${title}.${type}`, {
      type: blob.type,
      lastModified: Date.now()
    });
    const uploadRes = await uploadSuccess({ file }, { size: 10 })

    // 添加入库
    const para: any = {}
    para.mallId = props.mallId
    para.type = props.type
    para.name = name
    para.category = category
    para.gdid = workId
    para.content = uploadRes.path
    const addRes: any = await addMaterialApi(para)
    if (addRes.bizCode === 1) {
      emit('ok')
      ElMessage({
        type: 'success',
        message: '添加成功',
      })
    } else {
      ElMessage({
        type: 'error',
        message: addRes.msg,
      })
    }
  })

  return editor
}

/**
 * 打开弹窗
 */
const handleOpen = () => {
  dialogVisible.value = true
}

/**
 * 关闭弹窗
 */
const handleClose = () => {
  dialogVisible.value = false
  formRef.value.resetFields()
}

/**
 * 提交
 */
const handleSubmit = async () => {
  const valid = await formRef.value.validate()
  if (valid) {
    initGaoding().createDesign({
      // 模板分类ID
      categoryId: form.category,
      fileTypes: ['jpg', 'png', 'gif']
    })
  }
}

defineExpose({
  handleOpen,
})
</script>
<style scoped lang="scss">
.el-form {
  .el-form-item {
    &:last-child {
      margin-bottom: 0;
    }
  }
}
.category {
  .category-item {
    width: 192px;
    margin: 0 10px 10px 0;
    float: left;
    cursor: pointer;
    position: relative;
    &.active {
      .item-pic {
        border: 1px solid #0486FE;
      }
      .item-text {
        color: #0486FE;
      }
      .item-icon {
        display: block;
      }
    }
    .item-pic {
      box-sizing: border-box;
      display: flex;
      height: 150px;
      padding: 12px 20px;
      justify-content: center;
      align-items: center;
      background: #F5F5F5;
      border: 1px solid #F5F5F5;
      border-radius: 4px;
      img {
        display: block;
      }
    }
    .item-text {
      display: block;
      padding: 10px 0;
      text-align: center;
      line-height: 18px;
      font-size: 14px;
      color: #303133;
      font-weight: 500;
    }
    .item-icon {
      display: none;
      font-size: 18px;
      color: #0486FE;
      position: absolute;
      right: -3px;
      top: -3px;
    }
  }
}
</style>
