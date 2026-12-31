<template>
  <div class="count-tag" v-if="showCountTag && atype !== '11'">
    <div class="count-tag-loading" v-if="isLoading">
      <span class="el-icon is-loading">
        <Icon id="icon-loading-s"></Icon>
      </span>
    </div>
    <template v-else>
      <span
        v-drag-prevent-click="{ update: handleDragState }"
        class="count-value"
        :class="{ 'count-value--click': props.type === 7 }"
        @click="handleGoStatistics"
      >
        {{ num }}人次
      </span>
      <span v-drag-prevent-click="{ update: handleDragState }" v-if="!readonly" class="count-refresh" @click="handleGetCount">
        <el-icon><i-ep-Refresh /></el-icon>刷新
      </span>
    </template>
  </div>
</template>

<script lang="ts" setup>
import Icon from '@/components/Icon.vue'
const route = useRoute()
const router = useRouter()
const planID = ref(Number(route.query.planID) || 0)
const projectID = ref(route.query.projectID)
const categoryID = ref(route.query.categoryID)
const subCategoryID = ref(route.query.subCategoryID)
const atype = ref(route.query.atype)
const query_atype = atype.value ? { atype: atype.value } : {}

const emit = defineEmits<{
  (e: 'change', data: any): void
}>()

interface Props {
  guid: any
  type: any
  isNewNode: boolean
  guidIndex?: number
}

const props = withDefaults(defineProps<Props>(), {
  guid: '',
  type: '',
  isNewNode: false,
  guidIndex: 1, // 默认为 true: 1, false: 0
})

const injectReadonly = inject('readonly')
const injectSummary = inject('summary')
const readonly = computed(() => injectReadonly.value)
const summary = computed(() => injectSummary.value)

const num = ref(0)
const isDragging = ref(false)
const isLoading = ref(false)

const showCountTag = computed(() => [0, 1, 2, 3, 4, 5, 7].includes(props.type) && planID.value && !props.isNewNode)

const handleGetCount = async () => {
  if (isLoading.value || isDragging.value) return
  isLoading.value = true

  const res: any = await getGuidsSummary({
    projectID: projectID.value,
    planID: planID.value,
    guid: props.guid,
    guidIndex: props.guidIndex,
  })
  if (res.bizCode === 1 && res.data) {
    num.value = res.data[0]?.triggerCount || 0
  }

  isLoading.value = false
}

const handleGoStatistics = () => {
  if (isDragging.value) return
  if (props.type === 7) {
    // 发资源节点,点击支持跳转营销统计页面
    if (['11'].includes(atype.value)) {
      const routeData = router.resolve({
        name: 'statisticsNotice',
        query: {
          projectID: projectID.value,
          noticeID: planID.value,
          categoryID: categoryID.value,
          subCategoryID: subCategoryID.value,
          guid: props.guid,
          ...query_atype,
        },
      })
      window.open(routeData.href, '_blank')
    } else {
      const routeData = router.resolve({
        name: 'statistics',
        query: {
          projectID: projectID.value,
          planID: planID.value,
          categoryID: categoryID.value,
          subCategoryID: subCategoryID.value,
          guid: props.guid,
          ...query_atype,
        },
      })
      window.open(routeData.href, '_blank')
    }
  }
}

const handleDragState = (value) => {
  isDragging.value = value
}

watch(
  () => summary.value,
  (value) => {
    if (value?.length) {
      // 首次进入 统一获取一次 根据获取到的数字匹配赋值
      num.value = value.find((item) => item.guid === props.guid && item.guidIndex === props.guidIndex)?.triggerCount || 0
    }
  },
  {
    deep: true,
    immediate: true,
  }
)

watch(
  () => num.value,
  (value) => {
    emit('change', value)
  },
  {
    immediate: true,
    deep: true,
  }
)

onMounted(() => {})
</script>

<style scoped lang="scss">
.count-tag {
  display: flex;
  position: relative;
  width: fit-content;
  z-index: 2;
  white-space: nowrap;
  &:hover {
    .count-refresh {
      display: flex;
    }
  }
  .count-tag-loading {
    margin-top: -1px;
    color: #555;
    background: #f4f4f4;
    border-radius: 100%;
  }
  .count-value {
    font-size: 12px;
    text-align: center;
    box-shadow: 0 1px 3px #cbcaca;
    font-weight: 500;
    padding: 1px 5px;
    background: rgba(#f4f4f4, 0.8);
    color: #000;
    &.count-value--click {
      color: #2384d8;
      cursor: pointer;
    }
  }
  .count-refresh {
    position: absolute;
    right: -42px;
    top: -2px;
    display: none;
    align-items: center;
    background: #ffffff;
    border: 1px solid #d9e0ed;
    border-radius: 20px;
    font-size: 12px;
    transform: scale(0.8);
    color: #7389a7;
    font-weight: 400;
    padding: 2px 5px;
    cursor: pointer;
    &:hover {
      display: flex;
    }
    .el-icon {
      line-height: 1;
      align-self: center;
    }
  }
}
</style>
