<template>
  <div>
    <el-form style="width: 100%">
      <el-form-item label="" style="width: 100%">
        <div>
          <ul class="tag-ul" v-if="form.sendEvents?.length">
            <li class="tag-li" v-for="(item, index) in form.sendEvents" :key="index">
              {{ getSendEventName(item) }}
              <span @click="handleDelete(index)">删除</span>
            </li>
          </ul>
          <!-- “退货退权益”、“退货退积分退还权益” 仅适用于常规的营销计划，不适用与规则引擎、营销插件 -->
          <template v-if="!['4', '5', '6', '11'].includes(atype) && form.sendEvents?.length === 1">
            <div class="dis_flex">
              <template v-if="form.sendEvents?.includes('GroupBuy')">
                <el-checkbox v-model="form.refund" @change="handleChangeRefund($event, 'refund')">退货退权益</el-checkbox>
              </template>
              <template v-if="form.sendEvents?.includes('ConsumeBonus')">
                <el-checkbox v-model="form.refund" @change="handleChangeRefund($event, 'refund')">退货退积分退还权益</el-checkbox>
                <el-popover placement="bottom-start" width="300">
                  <template #reference>
                    <Icon style="display: inline-block; margin-left: 5px" id="icon-info"></Icon>
                  </template>
                  <template #default>
                    1）退货退积分退还权益仅限近六个月发生的消费订单； <br />
                    2）基于 “ 消费每满 ” 规则发放的权益，退货退积分暂不支持退还部分权益。
                  </template>
                </el-popover>
              </template>
            </div>
            <div v-if="form.sendEvents?.includes('ConsumeBonus')" class="consumebonus-tip">
              1）项目如果在MP后台或通过接口退还权益，则此处无需勾选； <br />2）若多处执行权益退还，可能导致会员权益奖励积分被重复扣减。
            </div>
          </template>
        </div>
      </el-form-item>
    </el-form>
  </div>
  <el-button v-if="multiple || (!multiple && !form.sendEvents?.length)" type="primary" link @click="handleAdd" :disabled="readonly">+行为事件</el-button>
  <Event v-model="showModel" v-model:data="form.sendEvents" :multiple="multiple" :used="hasUseData"></Event>
</template>

<script setup lang="ts">
import { emitter } from '@/utils/eventBus'
import Event from '../../../Event/index.vue'
import useMarketStore from '@/stores/market'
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

const injectWorkflowDataSubmit = inject('workflowDataSubmit')
const workflowDataSubmit = computed(() => injectWorkflowDataSubmit.value)

const injectReadonly = inject('readonly')
const readonly = computed(() => injectReadonly.value)

const atype = ref(route.query.atype)
const showModel = ref(false)

const multiple = computed(() => {
  if (['4', '11'].includes(atype.value)) return false
  return true
})

const form = computed({
  get() {
    return props.modelValue
  },
  set(value) {
    emit('update:modelValue', value)
  },
})

const usedData = computed(() => {
  return workflowDataSubmit.value.filter((item) => item.type !== 0 && item.parentId?.includes(props.data.id))
})

const hasUseData = computed(() => {
  return usedData.value.length > 0
})

watch(
  () => form.value.sendEvents,
  (newVal, oldVal) => {
    // 同步更新根节点数据
    const d = workflowDataSubmit.value.find((item) => item.type === 'start')
    if (['11'].includes(atype.value)) {
      if (d?.config?.eventNotice) {
        d.config.eventNotice.sendEvents = newVal
      }
    } else {
      if (d?.config?.eventPlan) {
        d.config.eventPlan.sendEvents = newVal
        if (!['4', '5', '6', '11'].includes(atype.value)) {
          if (newVal.length > 1) {
            handleChangeRefund(false, 'refund')
          }
        }
      }
    }
  },
  { deep: true, immediate: true }
)

watch(
  () => form.value.sendEvents.length,
  (newValue, oldValue) => {
    if (oldValue !== undefined && newValue !== oldValue) {
      if (hasUseData.value) {
        emitter.emit('change', {
          data: { eventsData: form.value.sendEvents, type: usedData.value[0].type, needChange: !['4', '6', '11'].includes(atype.value) } || [],
          event: 'changeSendEvents',
        })
      }
    }
  },
  { deep: true, immediate: true }
)

const handleAdd = () => {
  showModel.value = true
}

const getSendEventName = (id) => {
  return marketStore.sendEvents.find((item) => item.id === id)?.name
}

const handleDelete = (index) => {
  if (readonly.value) return
  if (hasUseData.value) {
    ElMessageBox.confirm('营销画布中存在依赖于当前行为事件的配置信息，当前操作将会影响已配置的节点信息，是否继续？', '提示', {
      type: 'warning',
      confirmButtonText: '确定',
      cancelButtonText: '取消',
      roundButton: true,
    })
      .then(async () => {
        deleteData(index)
      })
      .catch((res) => {})
  } else {
    deleteData(index)
  }
}

const deleteData = (index: number) => {
  form.value.sendEvents.splice(index, 1)
  if (!form.value.sendEvents?.includes('GroupBuy') && !form.value.sendEvents?.includes('ConsumeBonus')) {
    handleChangeRefund(false, 'refund')
  }
}

const handleChangeRefund = (value: boolean, name?: string) => {
  if (name) {
    form.value[name] = value
  }
  emitter.emit('change', {
    data: { name, value },
    event: 'changeRefund',
  })
}

onMounted(() => {
  // 首次进入自动弹出选择事件弹窗
  nextTick(() => {
    if (!form.value.sendEvents?.length) {
      setTimeout(() => {
        showModel.value = true
      }, 350)
    }
  })
})
</script>

<style lang="scss" scoped>
.consumebonus-tip {
  font-size: 14px;
  color: #f00;
  line-height: 1.4;
  margin-left: 22px;
  word-break: break-all;
}
.tag-ul {
  .tag-li {
    display: inline-block;
    vertical-align: top;
    min-width: 90px;
    line-height: 28px;
    border-radius: 20px;
    background: #e9f3ff;
    border: 1px solid #cdd6e1;
    font-size: 14px;
    color: #666;
    position: relative;
    margin-bottom: 10px;
    margin-right: 10px;
    padding: 0 8px;
    overflow: hidden;
    text-overflow: ellipsis;
    white-space: nowrap;
    cursor: pointer;
    text-align: center;
    &:hover {
      > span {
        visibility: visible;
      }
    }
    > span {
      display: flex;
      align-items: center;
      justify-content: center;
      visibility: hidden;
      position: absolute;
      top: 0;
      left: 0;
      width: 100%;
      height: 100%;
      line-height: 32px;
      -moz-border-radius: 30px;
      border-radius: 30px;
      background: #929daa;
      border: 1px solid #929daa;
      color: #fff;
      i {
        margin: 0 5px;
      }
    }
  }
}
</style>
