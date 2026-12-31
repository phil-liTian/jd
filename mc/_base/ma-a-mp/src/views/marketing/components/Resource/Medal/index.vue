<template>
  <div>
    <div class="coupon-groups" v-if="form.medalList.length > 0">
      <div class="coupon-item" v-for="(item, index) in form.medalList" :key="index">
        <div class="title">
          <span class="name">{{ item.medalName }}</span>
          <el-popover placement="bottom-start" content="复制当前勋章链接">
            <template #reference>
              <Icon size="16" id="icon-copy" style="cursor: pointer" @click="handleCopy(pageUrl)"></Icon>
            </template>
          </el-popover>
          <el-popconfirm
            v-if="!readonly"
            confirm-button-text="确定"
            cancel-button-text="取消"
            :icon="InfoFilled"
            icon-color="#626AEF"
            title="是否确认删除?"
            @confirm="handleDelete(index)"
          >
            <template #reference>
              <Icon size="16" id="icon-delete" style="cursor: pointer"></Icon>
            </template>
          </el-popconfirm>
        </div>
        <div class="content">
          <div class="content-item">勋章ID：{{ item.medalID }}</div>
          <div class="content-item">
            有效时段：
            <template v-if="item.showStartTime && item.showEndTime">
              {{ item.showStartTime + '至' + item.showEndTime }}
            </template>
            <template v-if="item.showStartTime && !item.showEndTime">
              {{ item.showStartTime + '开始' }}
            </template>
          </div>
          <div class="content-item">每人获取勋章：{{ item.count }}</div>
        </div>
      </div>
    </div>

    <el-button v-if="form.medalList.length === 0" style="margin-top: 10px" class="addBtn" type="primary" link @click="handleAdd">+ 添加勋章</el-button>

    <div style="margin-top: 10px; font-size: 14px">
      <div class="dis_flex"><el-checkbox v-model="hasCheck" label="发放次数限制" @change="handleCheckBox"></el-checkbox></div>
      <template v-if="hasCheck">
        <div style="margin-top: 10px">
          每人
          <el-select v-model="form.limitCycle" style="width: 100px">
            <el-option v-for="(item, index) in optionsLimitCycle" :key="index" :label="item.label" :value="item.value"></el-option>
          </el-select>
          可发放 <el-input style="width: 60px" v-model.number="form.cycleLimitTimes" v-input.int clearable></el-input> 次
        </div>
        <div style="margin-top: 10px">
          每人 活动期间 可发放 <el-input v-model.number="form.limitTimes" v-input.int style="width: 60px" clearable></el-input> 次
        </div>
      </template>
    </div>
  </div>

  <Dialog ref="dialogRef" @confirm="handleSelect"></Dialog>
</template>

<script setup lang="ts">
import { storeToRefs } from 'pinia'
import Icon from '@/components/Icon.vue'
import { InfoFilled } from '@element-plus/icons-vue'
import Dialog from './Dialog/index.vue'
import useClipboard from 'vue-clipboard3'
import config from '@/utils/config'
import useGlobalStore from '@/stores/global'

const { toClipboard } = useClipboard()

const emit = defineEmits<{
  (e: 'update:modelValue', data: any): void
}>()

interface Props {
  modelValue: any
}

const props = withDefaults(defineProps<Props>(), {
  modelValue: {},
})

const globalStore = useGlobalStore()
const { mallID } = storeToRefs(globalStore)
const dialogRef = ref(null)
const pageUrl = ref(`${config.m}/a/medal/${mallID.value}/MissionList`)
const hasCheck = ref(false)

const injectReadonly = inject('readonly')
const readonly = computed(() => injectReadonly.value)

const form = computed({
  get() {
    return props.modelValue
  },
  set(value) {
    emit('update:modelValue', value)
  },
})

watch(
  () => form.value,
  (value) => {
    if (value?.cycleLimitTimes > 0 || value?.limitTimes > 0 || hasCheck.value) {
      hasCheck.value = true
    } else {
      hasCheck.value = false
    }
  },
  {
    immediate: true,
    deep: true,
  }
)

const optionsLimitCycle = reactive([
  {
    label: '每日',
    value: 'day',
  },
  {
    label: '每周',
    value: 'week',
  },
  {
    label: '每月',
    value: 'month',
  },
  {
    label: '每季度',
    value: 'season',
  },
  {
    label: '每年',
    value: 'year',
  },
])

const handleDelete = (index: number) => {
  form.value.medalList.splice(index, 1)
}

const handleAdd = () => {
  dialogRef.value?.showData()
}

const handleSelect = (e: any) => {
  const { id, name, showEndTime, showStartTime } = e
  form.value.medalList.push({
    medalID: id,
    medalName: name,
    showEndTime,
    showStartTime,
    count: 1,
    url: '',
  })
}

const handleCopy = async (url) => {
  try {
    await toClipboard(url)
    ElMessage.success(`复制成功！`)
  } catch (e: any) {
    ElMessage.warning('您的浏览器不支持复制：', e)
  }
}

const handleCheckBox = (value) => {
  if (!value) {
    form.value.limitCycle = 'day'
    form.value.cycleLimitTimes = 0
    form.value.limitTimes = 0
  }
}
</script>

<style lang="scss" scoped></style>
