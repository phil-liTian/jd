<template>
  <div>
    <div class="coupon-groups" v-if="form.reachedList.length > 0">
      <div class="coupon-item" v-for="(item, index) in form.reachedList" :key="index">
        <div class="title">
          <span class="name">{{ item.ibrname }}</span>
          <el-popover placement="bottom-start" content="复制满赠机会链接">
            <template #reference>
              <Icon size="16" id="icon-copy" style="cursor: pointer" @click="handleCopy(getItemUrl(item.ibrid))"></Icon>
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
          <div class="content-item">
            活动时间：<span style="display: inline-block; vertical-align: top">{{ item.enableBeginTime + ' ~ ' }}<br />{{ item.enableEndTime }}</span>
          </div>
          <div class="content-item">
            展示时间：<span style="display: inline-block; vertical-align: top">{{ item.showBeginTime + ' ~ ' }}<br />{{ item.showEndTime }}</span>
          </div>
          <div class="content-item">计算规则：{{ item.calcuRuleDesc }}</div>
          <div class="content-item">计算方式：{{ item.calcuWayDesc }}</div>
          <div class="content-item">
            每人每次发放：<el-input-number
              v-model="form.reachedList[index].count"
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

    <el-button style="margin-top: 10px" class="addBtn" type="primary" link @click="handleAdd">+ 满赠活动</el-button>
  </div>
  <Dialog ref="dialogRef" :select-data="form.reachedID" @confirm="handleSelect"></Dialog>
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

const route = useRoute()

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

const globalStore = useGlobalStore()
const { mallID } = storeToRefs(globalStore)

const injectReadonly = inject('readonly')
const readonly = computed(() => injectReadonly.value)

const pageUrl = ref(`${config.m}/a/incentive/${mallID.value}`)

const form = computed({
  get() {
    return props.modelValue
  },
  set(value) {
    emit('update:modelValue', value)
  },
})

watch(
  () => form.value.reachedList,
  (value) => {
    if (value) {
      form.value.reachedID = value.map((item) => item.ibrid)
      form.value.reachedCount = Object.fromEntries(value.map(({ ibrid, count }) => [ibrid, count]))
    } else {
      form.value.reachedID = []
      form.value.reachedCount = {}
    }
  },
  {
    immediate: true,
    deep: true,
  }
)

const handleDelete = (index: number) => {
  form.value.reachedList.splice(index, 1)
}

const handleAdd = () => {
  dialogRef.value?.showData()
}

const handleSelect = (e: any) => {
  const { calcuRuleDesc, calcuWayDesc, enableBeginTime, enableEndTime, ibrid, ibrname, showBeginTime, showEndTime } = e
  form.value.reachedList.push({
    calcuRuleDesc,
    calcuWayDesc,
    enableBeginTime,
    enableEndTime,
    ibrid,
    ibrname,
    showBeginTime,
    showEndTime,
    count: 1,
  })
}

const getItemUrl = (ibrid) => {
  return `${config.m}/a/incentive/${mallID.value}/IncentiveInfo/detail?ibrID=${ibrid}`
}

const handleCopy = async (url) => {
  try {
    await toClipboard(url)
    ElMessage.success(`复制成功！`)
  } catch (e: any) {
    ElMessage.warning('您的浏览器不支持复制：', e)
  }
}
</script>

<style lang="scss" scoped></style>
