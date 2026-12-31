<template>
  <div>
    <div class="coupon-groups" v-if="form.groupBuyList.length > 0">
      <div class="coupon-item" v-for="(item, index) in form.groupBuyList" :key="index">
        <div class="title">
          <span class="name">{{ item.name }}</span>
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
          <div class="content-item">营销活动ID：{{ item.id }}</div>
          <div class="content-item">营销活动规则：{{ item.typeName }}</div>
          <div class="content-item">活动标签名称：{{ item.tagName }}</div>
          <div class="content-item">活动商品数：{{ item.goodsNumber }}</div>
          <div class="content-item">
            每人团购机会：<el-input-number
              v-model="form.groupBuyList[index].gcount"
              :value-on-clear="1"
              :min="1"
              size="small"
              style="width: 100px"
            ></el-input-number>
            次
          </div>
        </div>
      </div>
    </div>

    <el-button v-if="form.groupBuyList.length === 0" style="margin-top: 10px" class="addBtn" type="primary" link @click="handleAdd">+ 团购活动</el-button>

    <div style="margin-top: 10px; font-size: 14px">
      <div class="dis_flex"><el-checkbox v-model="hasCheck" label="发放次数限制" @change="handleCheckBox"></el-checkbox></div>
      <template v-if="hasCheck">
        <div style="margin-top: 10px">
          每人
          <el-select v-model="form.limitCycle" style="width: 100px"
            ><el-option v-for="(item, index) in optionsLimitCycle" :key="index" :label="item.label" :value="item.value"></el-option
          ></el-select>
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
import Icon from '@/components/Icon.vue'
import { InfoFilled } from '@element-plus/icons-vue'
import Dialog from './Dialog/index.vue'

const emit = defineEmits<{
  (e: 'update:modelValue', data: any): void
}>()

interface Props {
  modelValue: any
}

const props = withDefaults(defineProps<Props>(), {
  modelValue: {},
})

const dialogRef = ref(null)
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
  form.value.groupBuyList.splice(index, 1)
}

const handleAdd = () => {
  dialogRef.value?.showData()
}

const handleSelect = (e: any) => {
  const { goodsNumber, id, name, tagName, typeName } = e
  form.value.groupBuyList.push({
    goodsNumber,
    id,
    name,
    tagName,
    typeName,
    gcount: 1,
  })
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
