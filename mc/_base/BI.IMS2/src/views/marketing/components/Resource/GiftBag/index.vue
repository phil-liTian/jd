<template>
  <div>
    <!-- 已选择的礼包列表 -->
    <div class="coupon-groups" v-if="form.giftBagList.length > 0">
      <div class="coupon-item" v-for="(item, index) in form.giftBagList" :key="index">
        <div class="title">
          <span class="name">{{ item.name }}</span>
          <el-popover placement="bottom-start" content="复制当前礼包链接">
            <template #reference>
              <Icon size="16" id="icon-copy" style="cursor: pointer" @click="handleCopy(frontReceiveUrl(item.id))"></Icon>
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
          <div class="content-item">礼包ID：{{ item.id }}</div>
          <div class="content-item">礼包编号：{{ item.ruleNo }}</div>
          <div class="content-item">
            领取有效期：
            <span v-if="item.startTime && item.endTime"> {{ item.startTime }} 至 {{ item.endTime }} </span>
            <span v-else>无</span>
          </div>
          <div class="content-item">
            <div style="color: #f00">套餐大礼包必须在有效期内且「已上线」状态，否则 MA 会推送失败。</div>
          </div>
          <div class="content-item">
            每人每次发放：
            <el-input-number v-model="form.giftBagList[index].count" :value-on-clear="1" :min="1" size="small" style="width: 100px" />
            个
          </div>
        </div>
      </div>
    </div>

    <!-- 添加按钮 -->
    <el-button v-if="form.giftBagList.length === 0" style="margin-top: 10px" class="addBtn" type="primary" link @click="handleAdd"> + 套餐大礼包 </el-button>

    <!-- 发放次数限制 -->
    <div style="margin-top: 10px; font-size: 14px">
      <div class="dis_flex">
        <el-checkbox v-model="hasCheck" label="发放次数限制" @change="handleCheckBox"></el-checkbox>
      </div>
      <template v-if="hasCheck">
        <div style="margin-top: 10px">
          每人
          <el-select v-model="form.limitCycle" style="width: 100px">
            <el-option v-for="(item, index) in optionsLimitCycle" :key="index" :label="item.label" :value="item.value" />
          </el-select>
          可发放
          <el-input style="width: 60px" v-model.number="form.cycleLimitTimes" v-input.int clearable />
          次
        </div>
        <div style="margin-top: 10px">
          每人 活动期间 可发放
          <el-input v-model.number="form.limitTimes" v-input.int style="width: 60px" clearable />
          次
        </div>
      </template>
    </div>
    <!-- 选择弹窗 -->
    <Dialog ref="dialogRef" @confirm="handleSelect" />
  </div>
</template>

<script setup lang="ts">
import Icon from '@/components/Icon.vue'
import { ref, computed, inject, watch, reactive } from 'vue'
import { ElMessage } from 'element-plus'
import { InfoFilled } from '@element-plus/icons-vue'
import Dialog from './Dialog/index.vue'
import config from '@/utils/config'
import useClipboard from 'vue-clipboard3'
import { storeToRefs } from 'pinia'
import useGlobalStore from '@/stores/global'

const emit = defineEmits<{
  (e: 'update:modelValue', data: any): void
}>()

interface giftBagItem {
  id: number
  ruleNo: string
  name: string
  startTime?: string
  endTime?: string
  count: number
}

interface Props {
  modelValue: {
    giftBagList: giftBagItem[]
    limitCycle?: string
    cycleLimitTimes?: number
    limitTimes?: number
  }
}

const props = withDefaults(defineProps<Props>(), {
  modelValue: () => ({
    giftBagList: [],
    limitCycle: 'day',
    cycleLimitTimes: 0,
    limitTimes: 0,
  }),
})

const dialogRef = ref<any>(null)
const hasCheck = ref(false)

const injectReadonly = inject('readonly')
const readonly = computed(() => injectReadonly?.value)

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
  { label: '每日', value: 'day' },
  { label: '每周', value: 'week' },
  { label: '每月', value: 'month' },
  { label: '每季度', value: 'season' },
  { label: '每年', value: 'year' },
])

const globalStore = useGlobalStore()
const { mallID } = storeToRefs(globalStore)
const { toClipboard } = useClipboard()

// 复制链接
const handleCopy = async (url: string) => {
  try {
    await toClipboard(url)
    ElMessage.success('复制成功！')
  } catch (e: any) {
    ElMessage.warning('您的浏览器不支持复制：' + e?.message || '')
  }
}

// 前端已领链接
const frontReceiveUrl = (pkgId: number) => {
  return `${config.m}/a/giftbag/${mallID.value}/giftbag/index?id=${pkgId}`
}

const handleDelete = (index: number) => {
  form.value.giftBagList.splice(index, 1)
}

const handleAdd = () => {
  dialogRef.value?.showData()
}

// 选择结果
const handleSelect = (e: any) => {
  const { id, name, ruleNo, startTime, endTime } = e
  form.value.giftBagList.push({
    id,
    ruleNo,
    name,
    startTime,
    endTime,
    count: 1,
  })
}

// 限制勾选
const handleCheckBox = (value: boolean) => {
  if (!value) {
    form.value.limitCycle = 'day'
    form.value.cycleLimitTimes = 0
    form.value.limitTimes = 0
  }
}
</script>

<style lang="scss" scoped>
// .coupon-packages {
//   .package-item {
//     border: 1px solid #ebeef5;
//     border-radius: 6px;
//     padding: 12px;
//     margin-bottom: 10px;
//     .title {
//       display: flex;
//       justify-content: space-between;
//       align-items: center;
//       .name {
//         font-size: 14px;
//         font-weight: 600;
//       }
//     }
//     .content {
//       margin-top: 10px;
//       .content-item {
//         margin-bottom: 8px;
//       }
//     }
//   }
// }
</style>
