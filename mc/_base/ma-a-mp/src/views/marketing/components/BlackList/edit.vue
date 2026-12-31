<template>
  <el-form-item v-if="!['4', '5', '6'].includes(atype) && list.length" label=" " style="width: 100%" class="form-item--custom">
    <div style="width: 100%">
      <div class="dis_flex">
        <el-switch v-model="openBlackList"></el-switch>
        <div style="margin-left: 10px">
          {{ openBlackList ? '关闭后，营销对象不会过滤' : '开启后，营销对象自动过滤' }}
          “<el-form style="display: inline-block"><el-button type="primary" size="large" link @click="gotoLink">黑名单</el-button></el-form
          >” 用户
        </div>
      </div>
      <!-- 标签 -->
      <Tag v-if="openBlackList" v-model="list" disabled can-search is-open></Tag>
    </div>
  </el-form-item>
</template>

<script setup lang="ts">
import Tag from '@/views/systemSetting/components/Tag/index.vue'
import useMarketStore from '@/stores/market'
const marketStore = useMarketStore()

const router = useRouter()
const route = useRoute()

const atype = ref(route.query.atype)
const projectID = ref(route.query.projectID)
const injectEventType = inject('eventType')
const eventType = computed(() => injectEventType.value)

interface Props {
  modelValue: boolean
}

const props = withDefaults(defineProps<Props>(), {
  modelValue: false,
})

const emit = defineEmits<{
  (e: 'update:modelValue', data: any): void
}>()

const openBlackList = computed({
  get() {
    return props.modelValue
  },
  set(value) {
    emit('update:modelValue', value)
  },
})

const list = computed(() => {
  const blackListItem: any = marketStore.blackListData.find((item: any) => item.type === eventType.value)
  return blackListItem?.targetTags || []
})

const gotoLink = () => {
  const routeData = router.resolve({
    name: 'blacklist',
    query: {
      projectID: projectID.value,
    },
  })
  window.open(routeData.href, '_blank')
}
</script>

<style lang="scss" scoped>
:deep(.form-item--custom) {
  .el-form-item__content {
    align-items: flex-start;
  }
}
:deep(.el-tag) {
  margin-bottom: 10px;
  border-radius: 20px;
  background: var(--el-color-primary-light-8);
  border: 1px solid var(--el-color-primary-light-5);
  font-size: 14px;
  color: #666;
  position: relative;
  min-width: 90px;
  height: 28px !important;
  line-height: 28px !important;
  > .el-tag__close {
    display: none;
    position: absolute;
    top: 0;
    left: 0;
    margin-left: 0;
    width: 100%;
    height: 100%;
    text-align: center;
    line-height: 100%;
    border-radius: 30px;
    background: #929daa;
    border: 1px solid #929daa;
    color: #fff;
    font-style: normal;
    svg {
      display: none;
    }
  }
}

.tag-join {
  display: inline-block;
  vertical-align: middle;
  margin: 0 15px 10px;
  line-height: 32px;
}
</style>
