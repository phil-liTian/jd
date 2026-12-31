<template>
  <el-row justify="space-between" style="margin-bottom: 10px">
    <div>
      <el-button style="display: inline-block" class="addBtn" type="primary" link @click="handleAdd">+ 添加券</el-button>
      <el-select v-if="optionsType.length" style="width: 150px; margin-left: 10px" v-model="form.sendCouponsType" @change="handleChange">
        <el-option v-for="(item, index) in optionsType" :key="index" :label="item.label" :value="item.value"></el-option>
      </el-select>
      <el-popover placement="bottom-start" :width="200">
        <template #reference>
          <Icon style="display: inline-block; margin-left: 5px" id="icon-info"></Icon>
        </template>
        <template #default> 若同时发多种券且设置了券总张数限制，则系统会按券配置顺序循环发放，每次发放一张，发放总张数达到上限为止。 </template>
      </el-popover>
    </div>
    <el-button v-if="!isGroupProject" type="primary" link @click="handleSettingValue">券剩余量预警</el-button>
  </el-row>

  <div class="coupon-groups" v-if="form.couponList.length > 0">
    <div class="coupon-item" v-for="(item, index) in form.couponList" :key="index">
      <div class="title">
        <span class="name">{{ item.typeName ? '【' + item.typeName + '】' : '' }}{{ item.name }}</span>
        <template v-if="form.sendCouponsType === 1">
          <el-button type="primary" link v-if="index !== 0" @click="handleSort('up', index)">
            <el-icon class="sort-btn-icon"><i-ep-Top /></el-icon>
          </el-button>
          <el-button type="primary" link v-if="index !== form.couponList.length - 1" @click="handleSort('down', index)">
            <el-icon class="sort-btn-icon"><i-ep-Bottom /></el-icon>
          </el-button>
        </template>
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
        <div class="content-item">券编号：{{ item.ruleNo }}</div>
        <div class="content-item">
          可用库存：{{ item.storeOverCount
          }}<span v-if="getModeCouponNum(item) > 1" style="color: #f00">（该券已添加多个节点，当前可用库存仅做参考，请以实际为准）</span>
        </div>
        <div class="content-item">投放量：{{ item.lockCount }}</div>
        <div class="content-item">
          剩余量：<el-button @click="editData('lockCount', index)" style="font-size: 12px; vertical-align: baseline" type="primary" link
            >{{ item.couponsDosage }}<el-icon><i-ep-EditPen /></el-icon
          ></el-button>
        </div>
        <div class="content-item">
          每人每次发放：<el-button @click="editData('everyoneCount', index)" style="font-size: 12px; vertical-align: baseline" type="primary" link
            >{{ item.everyoneCount }}<el-icon><i-ep-EditPen /></el-icon
          ></el-button>
        </div>
        <div class="content-item" v-if="form.sendCouponsType === 2">
          随机发券概率：<el-button @click="editData('weight', index)" style="font-size: 12px; vertical-align: baseline" type="primary" link
            >{{ item.weight }}<el-icon><i-ep-EditPen /></el-icon
          ></el-button>
        </div>
        <!-- 多倍赠送 展示此配置 -->
        <div v-if="isSowOnceMaxPut" class="content-item">
          单笔消费最多发放：<el-select v-model="form.couponList[index].onceMaxPut" style="width: 100px">
            <el-option v-for="(item, index) in optionsMaxPut" :key="index" :value="item" :label="item" />
          </el-select>
        </div>
      </div>
    </div>
  </div>

  <div v-if="eventType === 2 || eventType === 3" style="margin-top: 10px; font-size: 14px">
    <div class="dis_flex">
      <el-checkbox v-model="hasCheck" label="发券张数限制" @change="handleCheckBox"></el-checkbox>&nbsp;
      <el-popover placement="bottom-start" content="发券张数限制针对配置的所有券的发送总张数进行限制">
        <template #reference>
          <Icon size="16" id="icon-info"></Icon>
        </template>
      </el-popover>
    </div>
    <template v-if="hasCheck">
      <div style="margin-top: 10px">
        每人
        <el-select v-model="form.limitCycle" style="width: 100px">
          <el-option v-for="(item, index) in optionsLimitCycle" :key="index" :label="item.label" :value="item.value"></el-option>
        </el-select>
        可发券 <el-input style="width: 60px" v-model.number="form.cycleLimitTimes" v-input.int clearable></el-input> 张
        <el-popover placement="bottom-start" content="单用户发券总张数限制,0表示不限制">
          <template #reference>
            <Icon id="icon-info"></Icon>
          </template>
        </el-popover>
      </div>
      <div style="margin-top: 10px">
        每人 活动期间 可发券 <el-input v-model.number="form.limitTimes" v-input.int style="width: 60px" clearable></el-input> 张
        <el-popover placement="bottom-start" content="单用户发券总张数限制,0表示不限制">
          <template #reference>
            <Icon id="icon-info"></Icon>
          </template>
        </el-popover>
      </div>
      <div style="margin-top: 10px">
        当前节点
        <el-select v-model="form.nodeLimitCycle" style="width: 100px">
          <el-option v-for="(item, index) in optionsNodeLimitCycle" :key="index" :label="item.label" :value="item.value"></el-option>
        </el-select>
        总共可发券 <el-input style="width: 60px" v-model.number="form.nodeCycleLimitTimes" v-input.int clearable></el-input> 张
        <el-popover placement="bottom-start" content="当前节点规定时间段内发券总张数限制,0表示不限制" width="150">
          <template #reference>
            <Icon id="icon-info"></Icon>
          </template>
        </el-popover>
      </div>
    </template>
  </div>

  <el-dialog v-model="showModel" title="剩余量预警设置" :append-to-body="true" width="400px" align-center style="max-width: 90%">
    <div class="">
      <div style="margin-bottom: 10px">
        <label>预警值：</label>
        <el-input v-model.number="warCouponsValue" v-input.int style="width: 200px" clearable></el-input>
      </div>
      <div class="ew-p">1）券剩余量总和若低于预警值，则进行预警提醒</div>
      <div class="ew-p">2）预警方式设置详见 <el-button type="primary" link @click="goEW">券库存预警方式</el-button></div>
    </div>
    <template #footer>
      <span class="dialog-footer">
        <el-button round @click="showModel = false">取消</el-button>
        <el-button round type="primary" @click="handleSaveValue">确定</el-button>
      </span>
    </template>
  </el-dialog>

  <Dialog ref="dialogRef" :select-data="form.couponsID" @confirm="handleSelect"></Dialog>

  <Edit ref="editRef"></Edit>
</template>

<script setup lang="ts">
import { storeToRefs } from 'pinia'
import useGlobalStore from '@/stores/global'
import Icon from '@/components/Icon.vue'
import Dialog from './Dialog/index.vue'
import { InfoFilled } from '@element-plus/icons-vue'
import Edit from './Edit/index.vue'
import _common from '../../DataFlow/utils/index'

const emit = defineEmits<{
  (e: 'update:modelValue', data: any): void
}>()

interface Props {
  guid: any
  modelValue: any
}

const props = withDefaults(defineProps<Props>(), {
  guid: '',
  modelValue: {},
})

const route = useRoute()
const router = useRouter()

const globalStore = useGlobalStore()
const { isGroupProject } = storeToRefs(globalStore)

const projectID = ref(Number(route.query.projectID) || 0)
const planID = ref(Number(route.query.planID) || 0)

const injectWorkflowDataSubmit = inject('workflowDataSubmit')
const workflowDataSubmit = computed(() => injectWorkflowDataSubmit.value)

const injectEventType = inject('eventType')
const eventType = computed(() => injectEventType.value)

const injectReadonly = inject('readonly')
const readonly = computed(() => injectReadonly.value)

const editRef = ref(null)

const hasCheck = ref(false)

const showModel = ref(false)

const lastSendCouponsType = ref(0)

const dialogRef = ref(null)

const optionsMaxPut = reactive([1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 20, 50, 100, 200])

const warCouponsValue = ref('')

// 消费满赠事件-单笔-多倍
const isSowOnceMaxPut = computed(() => {
  const parentIds = workflowDataSubmit.value.find((item: any) => item.id === props.guid)?.parentId
  const results = _common.getOnceMaxPutRuleNode(workflowDataSubmit.value, parentIds)
  const hasOnceMaxPutLimit = results.some((item: any) => item.isMatch)

  // 更新onceMaxPut数据
  if (form.value?.couponList?.length) {
    if (hasOnceMaxPutLimit) {
      form.value.couponList.forEach((item) => {
        if (item.onceMaxPut === 0) {
          console.log(`券${item.id}开启限制`)
          item.onceMaxPut = 200
        }
      })
    } else {
      form.value.couponList.forEach((item) => {
        if (item.onceMaxPut !== 0) {
          console.log(`券${item.id}关闭限制`)
          item.onceMaxPut = 0
        }
      })
    }
  }

  return hasOnceMaxPutLimit
})

const form = computed({
  get() {
    return props.modelValue
  },
  set(value) {
    emit('update:modelValue', value)
  },
})

watch(
  () => form.value.couponList,
  (value) => {
    if (value) {
      form.value.couponsID = value.map((item) => item.id)
      form.value.couponsEveryoneCountDic = Object.fromEntries(value.map(({ id, everyoneCount }) => [id, everyoneCount]))
      form.value.couponsLockCountDic = Object.fromEntries(value.map(({ id, lockCount }) => [id, lockCount]))
      form.value.couponsPutInDic = Object.fromEntries(value.map(({ id, putInID }) => [id, putInID]))
      form.value.couponsWeightDic = Object.fromEntries(value.map(({ id, weight }) => [id, weight]))
      form.value.couponsSortIdDic = Object.fromEntries(value.map(({ id, sortNum }) => [id, sortNum]))
    } else {
      form.value.couponsID = []
      form.value.couponsEveryoneCountDic = {}
      form.value.couponsLockCountDic = {}
      form.value.couponsPutInDic = {}
      form.value.couponsWeightDic = {}
      form.value.couponsSortIdDic = {}
    }
  },
  {
    deep: true,
    immediate: true,
  }
)

const optionsType = computed(() => {
  if (eventType.value === 1) {
    return []
  } else if (eventType.value === 2) {
    return [
      {
        label: '同时发所有券',
        value: 0,
      },
      {
        label: '按序发一种券',
        value: 1,
      },
      {
        label: '随机发一种券',
        value: 2,
      },
    ]
  } else if (eventType.value === 3) {
    return [
      {
        label: '同时发所有券',
        value: 0,
      },
      {
        label: '按序发一种券',
        value: 1,
      },
    ]
  }
})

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
const optionsNodeLimitCycle = reactive([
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
  {
    label: '有效期内',
    value: 'range',
  },
])

watch(
  () => form.value.sendCouponsType,
  (newVal, oldVal) => {
    if (oldVal !== undefined && newVal !== oldVal) {
      lastSendCouponsType.value = oldVal
    }
  },
  {
    immediate: true,
    deep: true,
  }
)

watch(
  () => form.value,
  (value) => {
    if (value?.cycleLimitTimes > 0 || value?.limitTimes > 0 || value?.nodeCycleLimitTimes > 0 || hasCheck.value) {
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

const handleDelete = (index: number) => {
  updateCouponData({
    type: 'deleteCoupons',
    data: {
      isUpdateCoupons: true,
      mkResource: {
        couponList: [form.value.couponList[index]],
      },
    },
    success: () => {
      form.value.couponList.splice(index, 1)
    },
    fail: () => {},
  })
}

const handleAdd = () => {
  dialogRef.value?.showData()
}

const handleSelect = (items: any[]) => {
  // 接收数组，批量处理添加券
  const newItems = items.map((e, index) => {
    const { id, typeName, mallOrShopName, ruleNo, name, storeOverCount } = e
    return {
      id,
      typeName,
      name,
      ruleNo,
      storeOverCount,
      mallOrShopName,
      couponsDosage: 0,
      lockCount: 0,
      everyoneCount: 1,
      onceMaxPut: isSowOnceMaxPut.value ? 200 : 0,
      putInID: 0,
      weight: 100,
      sortNum: form.value.couponList.length + index + 1,
    }
  })

  updateCouponData({
    type: 'addCoupon',
    data: {
      isUpdateCoupons: false,
      mkResource: {
        couponList: newItems,
      },
    },
    success: () => {
      form.value.couponList.push(...newItems)
    },
    fail: () => {},
  })
}

// 上移
function moveUp(arr, index) {
  if (index <= 0) {
    // 已经是第一个元素，无法上移
    return arr
  }

  const temp = arr[index]
  // 将当前元素与上一个元素交换
  arr[index] = arr[index - 1]
  arr[index - 1] = temp

  return arr
}

// 下移
function moveDown(arr, index) {
  if (index >= arr.length - 1) {
    // 已经是最后一个元素，无法下移
    return arr
  }

  const temp = arr[index]
  // 将当前元素与下一个元素交换
  arr[index] = arr[index + 1]
  arr[index + 1] = temp

  return arr
}

// 排序
const handleSort = (moveType: string, index: number) => {
  const copyCouponList = JSON.parse(JSON.stringify(form.value.couponList))

  let result = []
  if (moveType === 'up') {
    result = moveUp(copyCouponList, index)
  } else if (moveType === 'down') {
    result = moveDown(copyCouponList, index)
  }

  result.forEach((item, index) => {
    item.sortNum = index + 1
  })

  updateCouponData({
    type: 'moveCoupons',
    data: {
      isUpdateCoupons: true,
      mkResource: {
        couponList: result,
      },
    },
    success: () => {
      form.value.couponList = result
    },
    fail: () => {},
  })
}

const handleSettingValue = () => {
  warCouponsValue.value = form.value.warCouponsValue
  showModel.value = true
}

// 修改券库存预警值
const handleSaveValue = () => {
  updateCouponData({
    type: 'preservationWar',
    data: {
      couponWarNumber: warCouponsValue.value,
      isUpdateCoupons: true,
    },
    success: () => {
      form.value.warCouponsValue = warCouponsValue.value
      showModel.value = false
    },
    fail: () => {},
  })
}

const goEW = () => {
  let routeData = router.resolve({ name: 'couponInventoryAlert', query: { projectID: projectID.value } })
  window.open(routeData.href, '_blank')
}

const editData = (name, index) => {
  const copyData = JSON.parse(JSON.stringify(form.value.couponList[index]))

  editRef.value?.showData({
    name,
    data: copyData,
    success: (res) => {
      if (name === 'lockCount') {
        updateCouponData({
          type: 'updateCoupons',
          data: {
            isUpdateCoupons: true,
            mkResource: {
              couponList: [form.value.couponList[index]],
              operationSurplus: res.value,
              radioCoupons: res.type,
            },
          },
          success: (result: any) => {
            if (res.type === 1) {
              // 增加投放, 剩余数增加
              res.data.couponsDosage += res.value
            } else {
              // 减少投放, 剩余数减少
              if (res.value > res.data.couponsDosage) {
                res.data.couponsDosage = 0
              } else {
                res.data.couponsDosage -= res.value
              }
            }

            if (result) {
              // 从接口返回的参数
              if (!res.data.putInID) {
                res.data.putInID = result.newCoupons[0].putInID
              }
            }

            if (planID.value) {
              const findCouponItem = result?.newCoupons?.find((item) => item.ruleNo === res.data.ruleNo && item.id === res.data.id)
              if (findCouponItem) {
                console.log('修改后，可用库存:', findCouponItem.storeOverGount)
                form.value.couponList[index] = { ...res.data, storeOverCount: findCouponItem.storeOverGount }
              } else {
                form.value.couponList[index] = res.data
              }
            } else {
              form.value.couponList[index] = res.data
            }
            console.log('更新后的库存数据:', JSON.stringify(res.data, null, 2))
          },
          fail: () => {},
        })
      } else if (name === 'everyoneCount') {
        const totalCount = form.value.couponList.reduce((prev, cur, curIndex) => {
          let value = curIndex === index ? res.value : cur.everyoneCount
          return prev + value
        }, 0)
        if (totalCount > 36) {
          ElMessageBox.confirm(`所有券的每人每次发放累加不能超过36张`, '提示', {
            confirmButtonText: '我知道了',
            showCancelButton: false,
            roundButton: true,
            type: 'warning',
          }).then(async () => {})
          return
        }
        updateCouponData({
          type: 'putCoupons',
          data: {
            isUpdateCoupons: true,
            mkResource: {
              couponList: [form.value.couponList[index]],
              couponsEveryoneCount: res.value,
            },
          },
          success: () => {
            form.value.couponList[index] = res.data
          },
          fail: () => {},
        })
      } else if (name === 'weight') {
        updateCouponData({
          type: 'updateCouponsWeight',
          data: {
            isUpdateCoupons: true,
            mkResource: {
              couponList: [form.value.couponList[index]],
              weight: res.value,
            },
          },
          success: () => {
            form.value.couponList[index] = res.data
          },
          fail: () => {},
        })
      }
    },
  })
}

const handleChange = (value) => {
  updateCouponData({
    type: 'ruleCoupons',
    data: {
      isUpdateCoupons: true,
      mkResource: {
        sendCouponsType: value,
      },
    },
    success: () => {
      // do something
    },
    fail: () => {
      form.value.sendCouponsType = lastSendCouponsType.value
    },
  })
}

// 编辑状态下,更新券数据
const updateCouponData = async ({ type, data, success, fail }) => {
  if (!planID.value) {
    // 非编辑状态直接返回
    success()
    return
  }

  // 请求
  const params = {
    guid: props.guid,
    planID: planID.value,
    ...data,
  }

  let res: any = null
  if (type === 'addCoupon') {
    // 添加券
    res = await addCoupon(params)
  } else if (type === 'deleteCoupons') {
    // 删除券
    res = await deleteCoupons(params)
  } else if (type === 'moveCoupons') {
    // 移动券
    res = await moveCoupons(params)
  } else if (type === 'putCoupons') {
    // 更改每人发券张数
    res = await putCoupons(params)
  } else if (type === 'ruleCoupons') {
    // 更改发券规则
    res = await ruleCoupons(params)
  } else if (type === 'updateCoupons') {
    // 更新券 （剩余量）
    res = await updateCoupons(params)
  } else if (type === 'updateCouponsWeight') {
    // 更新券 随机发放概率
    res = await updateCouponsWeight(params)
  } else if (type === 'preservationWar') {
    // 修改券库存预警值
    res = await preservationWar(params)
  }

  if (res.bizCode === 1) {
    success(res.data)
    ElMessage.success('操作成功')
  } else {
    fail && fail()
    ElMessage.error(res.msg || '操作失败')
  }
}

const handleCheckBox = (value) => {
  if (!value) {
    form.value.limitCycle = 'day'
    form.value.cycleLimitTimes = 0
    form.value.limitTimes = 0
    form.value.nodeLimitCycle = 'day'
    form.value.nodeCycleLimitTimes = 0
  }
}

const getModeCouponNum = (e) => {
  let couponNum = 0
  for (let i = 0; i < workflowDataSubmit.value.length; i++) {
    const couponList = workflowDataSubmit.value[i]?.config?.marketingSceneResource?.couponResource?.couponList
    if (couponList?.length) {
      couponList.forEach((item: any) => {
        if (item.id === e.id && item.ruleNo === e.ruleNo) {
          couponNum++
        }
      })
    }
  }
  return couponNum
}
</script>

<style lang="scss" scoped></style>
