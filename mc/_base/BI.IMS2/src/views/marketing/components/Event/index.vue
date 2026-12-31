<template>
  <el-dialog
    class="el-dialog--event"
    v-model="showDrawer"
    :show-close="false"
    @close="handleClose"
    top="5vh"
    width="850"
    destroy-on-close
    style="max-width: 90%"
  >
    <template #header="{ close, titleId, titleClass }">
      <div class="">
        <el-input v-model.trim="searchValue" clearable placeholder="请输入关键字" :prefix-icon="Search" size="large"></el-input>
      </div>
    </template>

    <div class="el-dialog-body--event">
      <el-anchor
        :marker="false"
        :container="containerRef"
        direction="vertical"
        type="default"
        :offset="0"
        @click="handleClick"
        class="self-left-ul"
        @change="handleStepChange"
      >
        <el-anchor-link :href="'#selfItem' + item.id" v-for="(item, index) in filterList" :key="index">
          <div class="self-left-li" :class="{ active: activeIndex === index }" @click="handleClickItem(index)">
            {{ item.name }}
          </div>
        </el-anchor-link>
      </el-anchor>
      <div ref="containerRef" class="self-right-ul">
        <div :id="'selfItem' + item.id" class="self-right-li" v-for="(item, index) in filterList" :key="index">
          <div class="name">{{ item.name }}</div>
          <div class="self-right-sub-ul">
            <div
              class="self-right-sub-li"
              v-for="(item2, index2) in item.children"
              :key="index2"
              :class="{ active: hasSelected(item2.id) }"
              @click="handleClickTag(item2.id)"
            >
              <span class="name">{{ item2.name }}</span>
              <el-popover v-if="item2.desc" placement="bottom-start" :width="200" :content="item2.desc">
                <template #reference>
                  <Icon style="display: inline-block; margin-left: 10px" id="icon-info"></Icon>
                </template>
              </el-popover>
            </div>
          </div>
        </div>
      </div>
    </div>

    <template #footer>
      <span class="dialog-footer">
        <el-button round type="primary" @click="handleClose">确定</el-button>
      </span>
    </template>
  </el-dialog>
</template>

<script setup lang="ts">
import checkPermissionXK from '@/utils/permission_xk'

const emit = defineEmits<{
  (e: 'update:modelValue', data: boolean): void
  (e: 'update:data', data: any): void
  (e: 'change'): void
}>()

interface Props {
  data: any
  modelValue: boolean
  multiple?: boolean
  used?: boolean
  inSelect?: boolean
}

const props = withDefaults(defineProps<Props>(), {
  data: [],
  modelValue: false,
  multiple: false,
  used: false,
  inSelect: false,
})

import { Search } from '@element-plus/icons-vue'
import useMarketStore from '@/stores/market'
import { useRoute } from 'vue-router'
const marketStore = useMarketStore()
const route = useRoute()

const searchValue = ref('')
const list: any = ref([])
const activeIndex = ref(0)
const atype = ref(route.query.atype || '')
const containerRef = ref<HTMLElement | null>(null)
const showDrawer = ref(false)

watch(
  () => props.modelValue,
  (value) => {
    showDrawer.value = value
  },
  {
    immediate: true,
    deep: true,
  }
)

const sendEvents = computed({
  get() {
    return props.data
  },
  set(value) {
    emit('update:data', value)
  },
})

const filterList = computed(() => {
  activeIndex.value = 0
  if (searchValue.value === '') {
    return list.value
  } else {
    return list.value
      .filter((item) => item.children.some((item) => item.name.match(new RegExp(searchValue.value, 'gim'))))
      .map((item) => {
        return {
          id: item.id,
          name: item.name,
          children: item.children.filter((item) => item.name.match(new RegExp(searchValue.value, 'gim'))),
        }
      })
  }
})

const handleClick = (e: MouseEvent) => {
  e.preventDefault()
}

const handleClose = () => {
  emit('update:modelValue', false)
}

const handleStepChange = (e) => {
  const index = filterList.value.findIndex((item) => e.includes(item.id))
  activeIndex.value = index > -1 ? index : 0
}

const hasSelected = (id) => {
  return sendEvents.value.some((item) => item === id)
}

const changeData = (id) => {
  const index = sendEvents.value.findIndex((item) => item === id)
  if (index !== -1) {
    sendEvents.value.splice(index, 1)
  } else {
    if (!props.multiple) {
      // 分成两个场景
      if (props.inSelect) {
        // 下拉框场景 直接赋值 防止赋值异常
        sendEvents.value = [id]
      } else {
        // 注意：针对运营计划，如果弹窗没关闭，单选切换到其他事件，需要清空上一次的值，再重新赋值，防止监听length异常，导致下拉框默认的事件没有变更
        if (sendEvents.value.length) {
          sendEvents.value = []
        }
        nextTick(() => {
          sendEvents.value = [id]
        })
      }
    } else {
      sendEvents.value.push(id)
    }
  }
  emit('change')
}

const handleClickTag = (id) => {
  if (props.used && sendEvents.value.length) {
    ElMessageBox.confirm('营销画布中存在依赖于当前行为事件的配置信息，当前操作将会影响已配置的节点信息，是否继续？', '提示', {
      type: 'warning',
      confirmButtonText: '确定',
      cancelButtonText: '取消',
      roundButton: true,
    })
      .then(async () => {
        changeData(id)
      })
      .catch(() => {})
  } else {
    changeData(id)
  }
}

const handleClickItem = (index) => {
  activeIndex.value = index
}

const getChildrenData = (data, type) => {
  return data?.filter((item) => item.type == type) || []
}

const getTypeList = async () => {
  const res: any = await getEventTypeList()
  if (res.bizCode === 1 && res.data) {
    let sendEvents = marketStore.sendEvents
    // 若项目仅购买了 “ IMS_消费满赠 ” 产品，则 “ 营销计划 ” 模块只显示 “ CRM会员消费积分 ” 事件
    if (atype.value === '' && checkPermissionXK('YYSJims_Consumption') && !checkPermissionXK('YYsjims_All') && !checkPermissionXK('YYSJims_Automation')) {
      sendEvents = sendEvents.filter((item) => item.id === 'ConsumeBonus')
    }
    list.value = res.data
      .map((item) => {
        return {
          id: item.id,
          name: item.name,
          children: getChildrenData(sendEvents, item.id),
        }
      })
      .filter((item) => item.children?.length)
  }
}

const getData = () => {
  getTypeList()
}

onMounted(() => {
  getData()
})
</script>

<style lang="scss">
.el-dialog--event {
  padding: 0;
  .el-dialog__body {
    user-select: none;
    padding: 0;
  }
  .el-dialog__footer {
    padding-bottom: 10px;
    padding-top: 10px;
    padding-right: var(--el-dialog-padding-primary);
    border-top: 1px solid var(--el-border-color);
  }
}
.el-dialog-body--event {
  display: flex;
  height: 500px;
  .el-anchor__list {
    padding-left: 0 !important;
    .el-anchor__link {
      padding: 0 !important;
    }
  }
  .self-left-ul {
    width: 120px;
    overflow-y: auto;
    background-color: var(--el-color-primary-light-9);
    .self-left-li {
      padding-left: 20px;
      line-height: 36px;
      font-size: 14px;
      cursor: pointer;
      &.active {
        background: #fff;
      }
      &.active {
        &::before {
          display: inline-block;
          content: '';
          width: 4px;
          height: 20px;
          border-radius: 4px;
          position: absolute;
          left: 0;
          top: 50%;
          transform: translateY(-50%);
          background-color: var(--el-color-primary);
        }
      }
    }
  }

  @media screen and (max-width: 800px) {
    .self-right-sub-li {
      width: 50% !important;
    }
  }

  @media screen and (max-width: 450px) {
    .self-right-sub-li {
      width: 100% !important;
    }
  }

  .self-right-ul {
    flex: 1;
    overflow-y: auto;
    margin-left: 20px;
    padding-bottom: 20px;
    .self-right-li {
      margin-top: 5px;
      > .name {
        line-height: 32px;
        font-size: 14px;
        color: #303133;
        border-bottom: 1px solid #dcdfe6;
        margin-bottom: 5px;
        padding-left: 5px;
        padding-left: 5px;
      }
      .self-right-sub-ul {
        .self-right-sub-li {
          display: inline-flex;
          align-items: center;
          vertical-align: top;
          padding: 0 10px;
          width: 33.3333%;
          height: 32px;
          cursor: pointer;
          margin-bottom: 5px;
          &.active {
            color: var(--el-color-primary);
          }
          .name {
            font-size: 14px;
            font-weight: 400;
            display: inline-block;
            line-height: 1;
            overflow: hidden;
            text-overflow: ellipsis;
            white-space: nowrap;
            // max-width: calc(100% - 40px);
          }
        }
      }
    }
  }
}
</style>
