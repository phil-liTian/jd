<template>
  <el-form ref="ruleformRef" :model="form" label-width="auto" :rules="rulesformData" :disabled="readonly">
    <el-form-item label="节点编号：">
      <span class="text-color-regular">{{ props.data.id }}</span>
    </el-form-item>
    <el-form-item label="分群名称：" prop="marketingSceneResource.joinSegment.name">
      <el-input
        type="text"
        v-model="form.marketingSceneResource.joinSegment.name"
        clearable
        style="width: 300px"
        maxlength="30"
        placeholder="30个字以内"
      ></el-input>
    </el-form-item>
    <el-form-item label="分群人数：">
      <div style="width: 100%">
        <el-form>
          <el-button type="primary" link @click="gotoSegmentUrl">{{ totalNum }}人</el-button>
          <el-button v-if="form.marketingSceneResource.joinSegment.segmentID" type="primary" link style="margin-left: 0px">
            <el-icon @click="handleSearch" :class="{ 'is-loading': isLoading }"><i-ep-RefreshLeft /></el-icon>
          </el-button>
        </el-form>
        <div class="text-color-regular" style="line-height: 1.4">注：分群用户数据 T+1 自动更新</div>
      </div>
    </el-form-item>
  </el-form>
</template>

<script setup lang="ts">
import useMarketStore from '@/stores/market'

const rulesformData = reactive<FormRules<RuleForm>>({
  'marketingSceneResource.joinSegment.name': [{ required: true, message: '请输入分群名称', trigger: 'blur' }],
})

const marketStore = useMarketStore()

const emit = defineEmits<{
  (e: 'update:modelValue', data: any): void
}>()

interface Props {
  data: any
  modelValue: any
  isShow: boolean
}

const props = withDefaults(defineProps<Props>(), {
  data: {},
  modelValue: {},
  isShow: false,
})

const route = useRoute()
const projectID = ref(route.query.projectID)

const injectReadonly = inject('readonly')
const readonly = computed(() => injectReadonly.value)

const injectEventType = inject('eventType')
const eventType = computed(() => injectEventType.value)

const ruleformRef = ref(null)
const isLoading = ref(false)
const totalNum = ref(0)

const form = computed({
  get() {
    return props.modelValue
  },
  set(value) {
    emit('update:modelValue', value)
  },
})

const blackTags = computed(() => {
  const blackListItem: any = marketStore.blackListData.find((item: any) => item.type === eventType.value)
  return blackListItem?.targetTags || []
})

const handleSearch = async () => {
  const segmentID = form.value.marketingSceneResource.joinSegment.segmentID
  if (!segmentID) return
  isLoading.value = true
  const res: any = await getSegmentCountWithBlack({
    blackTags: blackTags.value,
    segmentID,
  })
  if (res.bizCode === 1) {
    totalNum.value = res.data || 0
  }
  isLoading.value = false
}

const gotoSegmentUrl = () => {
  const segmentID = form.value.marketingSceneResource.joinSegment.segmentID
  if (!segmentID || !totalNum.value) return
  // 跳转BI分群明细用户列表中转页
  window.open(`${config.bi}/v2/analysis/midUserList/${projectID.value}?bookmarkID=${segmentID}&actor=user`)
}

const submitForm = async (formEl: FormInstance | undefined, callback) => {
  if (!formEl) return
  await formEl.validate((valid, fields) => {
    if (valid) {
      console.log('submit!')
      callback && callback()
    } else {
      console.log('error submit!', fields)
    }
  })
}

const validateForm = (cb: any) => {
  submitForm(ruleformRef.value, cb)
}

watch(
  () => props.isShow,
  (value) => {
    if (value) {
      handleSearch()
    }
  },
  {
    immediate: true,
    deep: true,
  }
)

defineExpose({
  validateForm,
})
</script>

<style lang="scss" scoped></style>
