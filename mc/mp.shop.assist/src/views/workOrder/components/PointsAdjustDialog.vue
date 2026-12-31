<template>
  <el-dialog
    title="积分调整"
    v-model="dialogVisible"
    width="700px"
    @close="handleClose"
  >
    <el-form
      ref="formRef"
      :model="form"
      :rules="rules"
      label-width="100px"
      class="points-adjust-form"
    >
      <el-form-item label="会员卡号：">
        <span>{{ memberInfo?.CardNo || '-' }}</span>
      </el-form-item>
      <el-form-item label="当前积分：">
        <span>{{ memberInfo?.Bonus || '0' }}</span>
      </el-form-item>
      <el-form-item label="积分时间：" prop="pointsTime">
        <el-date-picker
          v-model="form.pointsTime"
          type="datetime"
          placeholder="请选择积分时间"
          format="YYYY-MM-DD HH:mm:ss"
          value-format="YYYY-MM-DD HH:mm:ss"
          class="w-full"
        />
      </el-form-item>
      <el-form-item label="积分调整：" prop="adjustType">
        <el-radio-group v-model="form.adjustType" class="adjust-type">
          <el-radio :label="1">增加</el-radio>
          <el-radio :label="2">减少</el-radio>
        </el-radio-group>
        <el-input
          v-model.number="form.points"
          type="number"
          class="points-input"
          placeholder="请输入积分"
          :min="1"
          @input="handlePointsInput"
        />
      </el-form-item>
      <el-form-item label="备注：">
        <el-select 
          v-model="form.remark" 
          placeholder="请选择备注（选填）" 
          class="w-full"
          clearable
        >
          <el-option
            v-for="item in remarkOptions"
            :key="item.value"
            :label="item.label"
            :value="item.value"
          />
        </el-select>
      </el-form-item>
      <el-form-item label="客服备注：">
        <el-select 
          v-model="form.serviceRemark" 
          placeholder="请选择客服备注（选填）" 
          class="w-full"
          clearable
        >
          <el-option
            v-for="item in serviceRemarkOptions"
            :key="item.value"
            :label="item.label"
            :value="item.value"
          />
        </el-select>
      </el-form-item>
      <el-form-item label="操作人账号：">
        <span>{{ memberInfo?.Updator || '-' }}</span>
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
import type { FormRules, FormItemRule } from 'element-plus'
import { ElMessage } from 'element-plus'
import { DoUserBonusAddApi, BonusRemarkConfigGetApi } from '@/api/assist'
import { useRoute } from 'vue-router'

interface FormInstance {
  validate: (callback: (valid: boolean) => void) => void;
  resetFields: () => void;
}

const route = useRoute()

defineOptions({
  name: 'PointsAdjustDialog'
})

interface MemberInfo {
  CardNo?: string
  Bonus?: number
  Updator?: string
}

const props = defineProps<{
  visible: boolean
  memberInfo?: MemberInfo
}>()

const emit = defineEmits(['update:visible', 'success'])

const dialogVisible = computed({
  get: () => props.visible,
  set: (value) => emit('update:visible', value)
})

// 计算调整后的最终积分
const calculateFinalPoints = computed(() => {
  const currentPoints = props.memberInfo?.Bonus || 0
  const adjustPoints = form.points || 0
  return form.adjustType === 1 
    ? currentPoints + adjustPoints 
    : Math.max(0, currentPoints - adjustPoints)
})

const loading = ref(false)
const formRef = ref<FormInstance>()

interface FormState {
  adjustType: number;
  points: number;
  pointsTime: string;
  remark: number | undefined;
  serviceRemark: number | undefined;
}

const form = reactive<FormState>({
  adjustType: 1,
  points: 0,
  pointsTime: '',
  remark: undefined,
  serviceRemark: undefined
})

const rules = {
  adjustType: [{ required: true, message: '请选择调整类型', trigger: 'change' }],
  points: [
    { required: true, message: '请输入积分', trigger: 'blur' },
    { type: 'number', min: 1, message: '积分必须大于0', trigger: 'blur' }
  ],
  pointsTime: [{ required: true, message: '请选择积分时间', trigger: 'change' }]
}

// 备注选项
const remarkOptions = ref<Array<{ label: string; value: number }>>([])
const serviceRemarkOptions = ref<Array<{ label: string; value: number }>>([])

// 获取备注配置
const getRemarkConfig = async () => {
  try {
    const res = await BonusRemarkConfigGetApi({
      mallID: route.query.mallID
    })
    if (res) {
      // 客服备注
      serviceRemarkOptions.value = (res as any).BonusKfRemarkList?.filter((item: any) => item.IsDisplay === 1)
        .map((item: any) => ({
          label: item.Content,
          value: item.Content
        })) || []
      
      // 备注
      remarkOptions.value = (res as any).BonusRemarkList?.filter((item: any) => item.IsDisplay === 1)
        .map((item: any) => ({
          label: item.Content,
          value: item.Content
        })) || []
      form.CreateTime = res.CreateTime
    }
  } catch (error) {
    console.error('获取备注配置失败:', error)
  }
}

// 初始化表单时设置当前时间
const initForm = () => {
  form.pointsTime = new Date().toISOString().slice(0, 19).replace('T', ' ')
  form.adjustType = 1
  form.points = 0
  form.remark = undefined
  form.serviceRemark = undefined
  
  // 清空选项缓存
  remarkOptions.value = []
  serviceRemarkOptions.value = []
}

// 监听弹框显示状态，当打开时初始化表单
watch(() => props.visible, async (newVal) => {
  if (newVal) {
    initForm()
    await getRemarkConfig()
  }
})

const handlePointsInput = (value: string | number) => {
  const numValue = Number(value)
  if (isNaN(numValue) || numValue < 1) {
    form.points = 0
  } else {
    form.points = Math.floor(numValue) // 确保积分为整数
  }
}

const handleClose = () => {
  // 先重置数据
  form.remark = undefined
  form.serviceRemark = undefined
  // 然后重置表单
  formRef.value?.resetFields()
  initForm()
  dialogVisible.value = false
  // 强制刷新备注选项
  remarkOptions.value = []
  serviceRemarkOptions.value = []
}

const handleConfirm = async () => {
  if (!formRef.value) return
  
  await formRef.value.validate(async (valid) => {
    if (valid) {

      loading.value = true
      try {
        const adjustedPoints = form.adjustType === 1 ? form.points : -form.points
        const params = {
          mallID: route.query.mallID as string,
          bonus: adjustedPoints,
          bonusTime: form.pointsTime,
          desc: form.remark || '',
          kfDesc: form.serviceRemark || '',
          userID:props.memberInfo.userid,
        }
        
        const res = await DoUserBonusAddApi(params)
        if(res){
          ElMessage.success('积分调整成功')
          emit('success')
        }else{
          ElMessage.error(res?.e)
        }
        handleClose()
      } catch (error) {
        console.error('调整积分失败:', error)
      } finally {
        loading.value = false
      }
    }
  })
}
</script>

<style scoped>
.points-adjust-form {
  padding: 20px;
}
.w-full {
  width: 100%;
}
.adjust-type {
  margin-right: 15px;
}
.points-input {
  width: 150px;
  margin-left: 10px;
}
</style>