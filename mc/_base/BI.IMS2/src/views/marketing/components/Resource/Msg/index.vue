<template>
  <div>
    <div>
      <el-button type="primary" size="default" link @click="handleConfigMsg">消息配置</el-button>
      <template v-if="props.showInfo"
        >&nbsp;<el-popover placement="bottom-start" :width="200" content="若当前节点配置了发放权益，当任意一种权益发放失败时，则消息均不推送。">
          <template #reference><Icon size="16" id="icon-info"></Icon></template> </el-popover
      ></template>
    </div>
    <div v-if="form?.msg2ResourceList?.length" style="font-size: 14px">
      <div class="" style="color: #e6a23c">{{ form.msg2ResourceList.map((item) => item.name).join('、') }}</div>
      <template v-if="[2].includes(eventType) && !['11'].includes(atype)">
        <div class="dis_flex"><el-checkbox v-model="hasCheck" label="发消息次数限制" @change="handleCheckBox"></el-checkbox></div>
        <template v-if="hasCheck">
          <div style="margin-top: 10px">
            每人
            <el-select style="width: 100px" v-model="form.limitCycle">
              <el-option v-for="(item, index) in optionsLimitCycle" :key="index" :label="item.label" :value="item.value"></el-option>
            </el-select>
            可发放 <el-input style="width: 60px" v-model="form.cycleLimitTimes" clearable></el-input> 次 &nbsp;<el-popover
              placement="bottom-start"
              :width="200"
              content="0表示不限制"
            >
              <template #reference><Icon size="16" id="icon-info"></Icon></template>
            </el-popover>
          </div>
          <div style="margin-top: 10px">
            每人 活动期间 可发放 <el-input style="width: 60px" v-model="form.limitTimes" clearable></el-input> 次&nbsp;<el-popover
              placement="bottom-start"
              :width="200"
              content="0表示不限制"
            >
              <template #reference><Icon size="16" id="icon-info"></Icon></template>
            </el-popover>
          </div>
        </template>
      </template>
    </div>
  </div>

  <!-- 配置消息抽屉 -->
  <Msg ref="msgRef" :readonly="readonly" @confirm="handleConfirm"></Msg>
</template>

<script setup lang="ts">
import { emitter } from '@/utils/eventBus'
import Msg from '@/components/Msg/index.vue'

const emit = defineEmits<{
  (e: 'update:modelValue', data: any): void
  (e: 'change', data: any): void
}>()

interface Props {
  guid: any
  isGroupProject: any
  mallID: any
  showInfo?: boolean
  modelValue: any
}

const props = withDefaults(defineProps<Props>(), {
  guid: '',
  mallID: 0,
  isGroupProject: false,
  showInfo: true,
  modelValue: {},
})

const injectNextPlanID = inject('nextPlanID')
const nextPlanID = computed(() => injectNextPlanID.value)

const route = useRoute()
const planID = ref(Number(route.query.planID) || 0)
const atype = ref(route.query.atype || '')

const injectSendEvents = inject('sendEvents')
const sendEvents = computed(() => injectSendEvents.value)

const injectEventType = inject('eventType')
const eventType = computed(() => injectEventType.value)

const injectReadonly = inject('readonly')
const readonly = computed(() => injectReadonly.value)

const msgRef = ref(null)
const hasCheck = ref(false)
const optionsLimitCycle = reactive([
  {
    label: '每天',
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

const handleConfigMsg = async () => {
  if (eventType.value === 2 && !['11'].includes(atype.value) && !sendEvents.value.length) {
    ElMessage.error('请选择行为事件')
    return
  }
  let eventLabel = ''
  if (eventType.value === 1) {
    eventLabel = 'IMS_active'
  } else if (eventType.value === 2) {
    if (sendEvents.value.length > 1) {
      if (sendEvents.value.includes('ConsumeBonus')) {
        eventLabel = 'ConsumeBonus_ims'
      } else {
        eventLabel = sendEvents.value[sendEvents.value.length - 1] + '_ims'
      }
    } else {
      eventLabel = sendEvents.value[0] + '_ims'
    }
  } else if (eventType.value === 3) {
    eventLabel = 'IMS_timing'
  }

  // 如果是新增的营销计划，新获取营销数据ID
  if (planID.value === 0 && !nextPlanID.value) {
    let res: any = null
    if (['11'].includes(atype.value)) {
      res = await getNextNoticeID()
    } else {
      res = await getNextPlanID()
    }
    if (res.bizCode === 1 && res.data) {
      emitter.emit('change', { event: 'changeNextPlanID', data: res.data.routeID })
    }
  }

  if (nextPlanID.value) {
    msgRef.value?.getData({
      mallID: props.mallID,
      eventLabel,
      route: `${['11'].includes(atype.value) ? 'ims3_notice_' : ''}${nextPlanID.value}|${props.guid}${props.isGroupProject ? '|' + props.mallID : ''}`,
      msgData: form.value?.msg2ResourceList || [],
    })
  } else {
    if (['11'].includes(atype.value)) {
      ElMessage.error('运营计划ID生成失败')
    } else {
      ElMessage.error('营销计划ID生成失败')
    }
  }
}

const handleConfirm = (e) => {
  if (form.value) {
    if (!e.msg2ResourceList?.length) {
      form.value = null
    } else {
      form.value.msg2ResourceList = e.msg2ResourceList
    }
  } else {
    if (e.msg2ResourceList?.length) {
      // 设置默认值
      form.value = {
        cycleLimitTimes: 0,
        limitCycle: 'day',
        limitTimes: 0,
        msg2ResourceList: e.msg2ResourceList,
      }
    }
  }
  // 更新数据
  emit('change', { ...e, planID: planID.value || nextPlanID.value })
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
