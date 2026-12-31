<template>
  <el-dialog
    title="会员等级调整"
    v-model="dialogVisible"
    width="700px"
    @close="handleClose"
  >
    <el-form
      ref="formRef"
      :model="form"
      :rules="rules"
      label-width="100px"
      class="member-level-form"
    >
      <el-form-item label="会员卡号：">
        <span>{{ memberInfo?.CardNo || '-' }}</span>
      </el-form-item>
      <el-form-item label="手机号：">
        <span>{{ memberInfo?.Mobile || '-' }}</span>
      </el-form-item>
      <el-form-item label="当前积分：">
        <span>{{ memberInfo?.Bonus || '0' }}</span>
      </el-form-item>
      <el-form-item label="开卡日期：">
        <span>{{ memberInfo?.ApplyTime || '-' }}</span>
      </el-form-item>
      <el-form-item label="当前等级：">
        <span>{{ currentLevelTitle || '-' }}</span>
      </el-form-item>
      <el-form-item label="目标等级：" prop="level">
        <el-select v-model="form.level" placeholder="请选择会员等级" class="w-full">
          <el-option
            v-for="item in levelOptions"
            :key="item.value"
            :label="item.label"
            :value="item.value"
          />
        </el-select>
      </el-form-item>
      <el-form-item label="备注：" prop="remark">
        <template v-if="useRemarkSelect">
          <el-select v-model="form.remark" placeholder="请选择调整原因" class="w-full">
            <el-option
              v-for="item in remarkOptions"
              :key="item.value"
              :label="item.label"
              :value="item.value"
            />
          </el-select>
        </template>
        <template v-else>
          <el-input
            v-model="form.remark"
            type="textarea"
            :rows="3"
            placeholder="请输入调整原因"
          />
        </template>
      </el-form-item>
    </el-form>
    <template #footer>
      <span class="dialog-footer">
        <el-button @click="handleClose">取消</el-button>
        <el-button type="primary" @click="handleConfirm" :loading="loading">
          确定
        </el-button>
      </span>
    </template>
  </el-dialog>
</template>

<script setup lang="ts">
import { ref, reactive, computed, watch } from 'vue'
import type { FormRules } from 'element-plus'
import { GetGradeCommentConfigApi, MemberCardConfigGetApi } from '@/api/assist'
import { ElMessage } from 'element-plus'

interface FormInstance {
  validate: (callback: (valid: boolean) => void) => void;
  resetFields: () => void;
}

defineOptions({
  name: 'MemberLevelDialog'
})

interface GradeComment {
  ID: string;
  Comment: string;
}

interface GradeCommentConfig {
  IsOpenGradeComment: boolean;
  GradeCommentList: GradeComment[];
}

interface MemberInfo {
  userid?: string;
  CardNo?: string;
  Mobile?: string;
  Bonus?: number;
  ApplyTime?: string;
  CardTypeID?: string;
}

interface CardLevel {
  ID: string;
  Title: string;
}

const props = defineProps<{
  visible: boolean
  memberInfo?: MemberInfo
  mallID: string | number
}>()

const emit = defineEmits(['update:visible', 'success'])

const dialogVisible = computed({
  get: () => props.visible,
  set: (value) => emit('update:visible', value)
})

const loading = ref(false)
const formRef = ref<FormInstance>()

// 当前会员等级标题
const currentLevelTitle = ref('')

// 是否使用备注下拉框
const useRemarkSelect = ref(false)

// 备注选项
const remarkOptions = ref<{ label: string; value: string }[]>([])

// 会员等级选项
const levelOptions = ref<{ label: string; value: string }[]>([])

const form = reactive({
  level: '',
  remark: ''
})

const rules = computed(() => ({
 
}))

// 初始化数据
const initializeData = async () => {
  try {
    // 获取备注配置
    const gradeRes = await GetGradeCommentConfigApi({
      mallID: props.mallID
    })
    if (gradeRes) {
      // 设置是否使用备注下拉框
      useRemarkSelect.value = (gradeRes as any).IsOpenGradeComment || false
      
      // 设置备注选项
      if (useRemarkSelect.value) {
        remarkOptions.value = (gradeRes as any).GradeCommentList?.map((item: string) => ({
          label: item?.Comment,
          value: item?.ID
        })) || []
      }
    }

    // 获取会员卡等级列表
    const cardRes = await MemberCardConfigGetApi({
      mallID: props.mallID
    })

    if (cardRes) {
      levelOptions.value = (cardRes as any)?.map((item: any) => ({
        label: item.Title,
        value: item.ID
      })) || []

      // 设置当前等级标题
      if (props.memberInfo?.CardTypeID) {
        const currentLevel = (cardRes as any)?.find((item: any) =>
          item.ID === props.memberInfo?.CardTypeID
        )
        if (currentLevel) {
          currentLevelTitle.value = currentLevel.Title
        }
      }
    }
  } catch (error) {
    console.error('初始化数据失败:', error)
  }
}

// 监听 visible 变化，当弹窗打开时获取数据
watch(() => props.visible, (newVal) => {
  if (newVal) {
    initializeData()
  }
})

const handleClose = () => {
  formRef.value?.resetFields()
  dialogVisible.value = false
}

const handleConfirm = async () => {
  if (!formRef.value) return
  
  await formRef.value.validate(async (valid) => {
    if (valid) {
      loading.value = true
      try {
        // 调用会员等级调整接口
        const res =await ChangeCardTypeMApi({
          mallID: props.mallID,
          id: props.memberInfo?.userid,
          cardTypeID: form.level,
          remark: form.remark
        })
        if(res){
          ElMessage.success('会员等级调整成功')
          emit('success')
        }else{
          ElMessage.success(res?.e)
        }
        
        handleClose()
      } catch (error) {
        console.error('调整会员等级失败:', error)
      } finally {
        loading.value = false
      }
    }
  })
}
</script>

<style scoped>
.member-level-form {
  padding: 20px;
}
.w-full {
  width: 100%;
}
</style>