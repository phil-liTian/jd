<template>
  <el-dialog
    class="addtagdialog el-dialog--tag"
    v-model="showDrawer"
    title="添加标签"
    @close="handleClose"
    top="5vh"
    width="850"
    :show-close="false"
    style="max-width: 90%"
  >
    <el-form :model="searchForm" label-width="auto">
      <el-form-item label="">
        <el-input
          v-model="searchForm.tagGroupName"
          placeholder="请输入关键字"
          clearable
          :prefix-icon="Search"
          style="width: 320px; margin-right: 10px; max-width: 45%"
        />
        <el-select v-model="searchForm.groupName" placeholder="请选择分类" clearable style="width: 320px; max-width: 45%">
          <el-option v-for="item in filterGroupCategories" :key="item.label" :label="item.label" :value="item.value" />
        </el-select>
      </el-form-item>
    </el-form>

    <el-scrollbar height="400px">
      <div class="tag-list" v-if="filterGroupList.length">
        <div class="tag-group" v-for="(item, index) in filterGroupList" :key="index">
          <h3>{{ item.group }}</h3>
          <p v-if="item.isShowSubTitle" class="tag-subtitle">
            集团标签展示集团项目总人数，默认面向全部标签用户营销；如仅营销当前项目用户，请与当前项目标签组合并取交集（且）。
          </p>
          <div class="tag-category" v-for="(subItem, subIndex) in item.categories" :key="subIndex">
            <div class="tag-label">{{ subItem.category }}：</div>
            <div class="tag-tags" v-if="subItem.tags?.length">
              <div
                class="tag-item"
                :class="{ selected: isActive(item, 'selected'), active: isActive(item, 'active') }"
                v-for="(item, index) in subItem.tags"
                :key="index"
                @click="toggleSelectItem(item)"
              >
                <span>{{ item.value }}</span>
              </div>
            </div>
          </div>
        </div>
      </div>
    </el-scrollbar>

    <template #footer>
      <span class="dialog-footer">
        <el-button round @click="handleCancel">取消</el-button>
        <el-button round type="primary" @click="handleSubmit">确定</el-button>
      </span>
    </template>
  </el-dialog>
</template>

<script setup lang="ts">
import { Search } from '@element-plus/icons-vue'
import useMarketStore from '@/stores/market'
const marketStore = useMarketStore()

const emit = defineEmits<{
  (e: 'update:modelValue', data: boolean): void
  (e: 'confirm', data: any): void
}>()

interface Props {
  modelValue: boolean
  tags: any
}

const props = withDefaults(defineProps<Props>(), {
  modelValue: false,
  tags: [],
})

const searchForm = reactive({
  tagGroupName: '',
  groupName: '',
})

const defaultGroupList: any = ref([])
const stagingTag: any = ref([]) // 暂存每次选择的tag
const showDrawer = ref(false)

watch(
  () => props.modelValue,
  (value) => {
    showDrawer.value = value
    if (value) {
      stagingTag.value = []
    }
  },
  {
    immediate: true,
    deep: true,
  }
)

const filterGroupCategories = computed(() => {
  return defaultGroupList.value.map((item) => {
    return {
      label: item.group,
      value: item.group,
    }
  })
})

const filterGroupList = computed(() => {
  if (searchForm.tagGroupName === '' && searchForm.groupName === '') {
    return defaultGroupList.value
  } else {
    const isMatchGroupName = (item) => (!searchForm.groupName ? true : item.group === searchForm.groupName)
    const isMatchTagGroupName = (item) =>
      !searchForm.tagGroupName ? true : item.tags.some((item) => item.value.match(new RegExp(searchForm.tagGroupName, 'gim')))

    return defaultGroupList.value
      .filter((item) => isMatchGroupName(item) && item.categories.some((item) => isMatchTagGroupName(item)))
      .map((item) => {
        return {
          group: item.group,
          isShowSubTitle: item.isShowSubTitle || false,
          categories: item.categories
            .filter((item) => isMatchTagGroupName(item))
            .map((item) => {
              return {
                category: item.category,
                tags: item.tags.filter((item) => item.value.match(new RegExp(searchForm.tagGroupName, 'gim'))),
              }
            }),
        }
      })
  }
})

const isActive = (oItem: number, type: string) => {
  if (type === 'active') {
    return props.tags.some((item) => oItem.group === item.group && oItem.value === item.value)
  } else if (type === 'selected') {
    return stagingTag.value.some((item) => oItem.group === item.group && oItem.value === item.value)
  }
}

const handleClose = () => {
  searchForm.tagGroupName = ''
  searchForm.groupName = ''
  emit('update:modelValue', false)
}

const handleCancel = () => {
  emit('update:modelValue', false)
}
const handleSubmit = () => {
  emit('update:modelValue', false)
  emit('confirm', stagingTag.value)
}

const toggleSelectItem = (currentItem) => {
  if (isActive(currentItem, 'active')) return
  if (isActive(currentItem, 'selected')) {
    const index = stagingTag.value.findIndex((item) => item.value === currentItem.value)
    stagingTag.value.splice(index, 1)
  } else {
    stagingTag.value.push(currentItem)
  }
}

const formatTagData = (data) => {
  data.forEach((item) => {
    item.categories?.forEach((item2) => {
      item2.tags?.forEach((item3) => {
        if (item3.group !== item3.value) {
          item3.value = `${item3.group}:${item3.value}`
        }
      })
    })
  })
  return data
}

const getData = () => {
  // customs 自定义: value，defaults，thirdParties，groupProjectShares: group:value
  let { defaults = [], customs = [], thirdParties = [], groupProjectShares = [] } = marketStore.userTags
  if (defaults) {
    defaults = formatTagData(JSON.parse(JSON.stringify(defaults)))
  }
  if (thirdParties) {
    thirdParties = formatTagData(JSON.parse(JSON.stringify(thirdParties)))
  }
  if (groupProjectShares) {
    groupProjectShares = formatTagData(JSON.parse(JSON.stringify(groupProjectShares)))
    groupProjectShares.forEach((item) => (item.isShowSubTitle = true))
  }
  defaultGroupList.value = [...defaults, ...thirdParties, ...customs, ...(groupProjectShares || [])]
}

onMounted(() => {
  getData()
})
</script>

<style lang="scss">
.el-dialog--tag {
  padding: 0;
  .el-dialog__footer {
    padding-bottom: 10px;
    padding-top: 10px;
    padding-right: var(--el-dialog-padding-primary);
    border-top: 1px solid var(--el-border-color);
  }
}
</style>
<style lang="scss" scoped>
.tag-search {
  display: flex;
  align-items: center;
  .el-input {
    width: 180px;
    margin-left: 20px;
  }
  .el-select {
    margin-left: 10px;
  }
}
.tag-list {
  margin-top: 15px;
  user-select: none;
  .tag-group {
    margin-bottom: 20px;
  }
  h3 {
    font-size: 14px;
    color: var(--el-text-color-primary);
    font-weight: bold;
    margin-bottom: 10px;
    border-bottom: 1px solid var(--el-border-color-lighter);
  }
  .tag-subtitle {
    font-size: 12px;
    color: var(--el-color-danger);
    line-height: 18px;
    margin-bottom: 10px;
    margin-left: 30px;
  }
  .tag-category {
    .tag-label {
      line-height: 28px;
      margin-bottom: 10px;
      margin-left: 30px;
    }
    .tag-tags {
      margin-left: 30px;
    }
    .tag-item {
      display: inline-block;
      padding: 0 15px;
      line-height: 28px;
      background: #eee;
      border: 1px solid #ccc;
      border-radius: 60px;
      margin: 0 10px 10px 0;
      cursor: pointer;
      min-width: 90px;
      text-align: center;
      &.selected {
        background: #337ecc;
        border: 1px solid #a0cfff;
        color: #fff;
      }
      &.active {
        background: #d9ecff;
        border: 1px solid #a0cfff;
        color: #000;
      }
      span {
        white-space: nowrap;
      }
    }
  }
}
.addBtn {
  padding: 8px;
}
</style>
