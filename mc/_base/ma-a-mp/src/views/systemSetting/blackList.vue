<template>
  <el-container>
    <el-main>
      <div class="blacklist-list">
        <el-row :gutter="24">
          <el-col :xs="24" :sm="12" :md="8" :lg="8" :xl="8" v-for="(item, index) in list" :key="index" style="margin-bottom: 20px" v-show="isShowConfig(item)">
            <div class="blacklist-item">
              <div class="blacklist-item-title">{{ getTitle(item) }}</div>
              <div class="blacklist-item-content">
                <Tag v-if="showTagBtn" v-model="list[index].targetTags" buttonText="+ 黑名单用户" :disabled="!checkPermission(26)"></Tag>
              </div>
            </div>
          </el-col>
        </el-row>
      </div>
      <el-button v-if="checkPermission(26)" type="primary" round :disabled="isSubmit" @click="handleSave">保存</el-button>
    </el-main>
  </el-container>
</template>
<script lang="ts" setup>
import Tag from './components/Tag/index.vue'
import useMarketStore from '@/stores/market'

const instance = getCurrentInstance()
const { $commonJS } = instance?.appContext.config.globalProperties

const route = useRoute()
const marketStore = useMarketStore()
const showTagBtn = ref(false)
const projectID = ref(route.query.projectID)

const list = ref([
  {
    type: 1,
    targetTags: [],
  },
  {
    type: 3,
    targetTags: [],
  },
  {
    type: 2,
    targetTags: [],
  },
])

// 过滤事件类型
const getTypeList = () => {
  const { defaultType_xk } = $commonJS.getPlanType()
  return defaultType_xk
}

const typeList = reactive(getTypeList())

const isShowConfig = (oItem) => typeList.find((item) => item.value === oItem.type)

const getTitle = (oItem) => typeList.find((item) => item.value === oItem.type)?.label || ''

const isSubmit = ref(false)

const getData = async () => {
  const res: any = await getBlackConfig()
  if (res.bizCode === 1 && res.data?.length) {
    list.value = res.data
  }
}

const handleSave = async () => {
  if (isSubmit.value) return
  isSubmit.value = true
  const res: any = await saveBlackConfig({
    blackConfigs: list.value,
    projectID: projectID.value,
  })
  if (res.bizCode === 1) {
    ElMessage.success('保存成功')
  } else {
    ElMessage.error(res?.msg)
  }
  isSubmit.value = false
}

onMounted(() => {
  Promise.all([marketStore.fetchTags()]).then(() => {
    showTagBtn.value = true
  })
  getData()
})
</script>
<style lang="scss" scoped>
.blacklist-list {
  .blacklist-item {
    height: 100%;
    border: 1px solid var(--el-border-color);
    &-title {
      padding: 9px 15px;
      font-size: var(--el-font-size-base);
      color: var(--el-text-color-regular);
      background: #f4f4f4;
    }
    &-content {
      padding: 20px 15px;
    }
  }
}
</style>
