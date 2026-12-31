<template>
  <el-dialog
    class="addtagdialog el-dialog--medal"
    v-model="showDrawer"
    title="添加勋章"
    @close="handleClose"
    top="5vh"
    width="850"
    :show-close="false"
    style="max-width: 90%"
  >
    <el-form :model="searchForm" label-width="auto" style="margin-bottom: 20px">
      <el-form-item label="">
        <el-input v-model="searchForm.medalName" placeholder="请输入关键字" clearable :prefix-icon="Search" style="width: 320px; margin-right: 10px" />
      </el-form-item>
    </el-form>

    <el-scrollbar height="400px">
      <div class="tag-list" v-if="filterGroupList.length">
        <div class="tag-group" v-for="(item, index) in filterGroupList" :key="index">
          <h3>{{ item.categoryName }}</h3>
          <div class="tag-category">
            <div class="tag-tags" v-if="item.medalList?.length">
              <div
                class="tag-item"
                v-for="(subItem, subIndex) in item.medalList"
                :key="subIndex"
                :class="{ selected: isActive(subItem.medalId, 'selected'), active: isActive(subItem.medalId, 'active') }"
                @click="toggleSelectItem(subItem)"
              >
                <span>{{ subItem.medalName }}</span>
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
  medals: any
}

const props = withDefaults(defineProps<Props>(), {
  modelValue: false,
  medals: [],
})

const searchForm = reactive({
  medalName: '',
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
const filterGroupList = computed(() => {
  if (searchForm.medalName === '') {
    return defaultGroupList.value
  } else {
    const isMatchTagGroupName = (item) => item.medalList.some((item) => item.medalName.match(new RegExp(searchForm.medalName, 'gim')))
    return defaultGroupList.value
      .filter((item) => isMatchTagGroupName(item))
      .map((item) => {
        return {
          categoryId: item.categoryId,
          categoryName: item.categoryName,
          medalList: item.medalList.filter((item) => item.medalName.match(new RegExp(searchForm.medalName, 'gim'))),
        }
      })
  }
})

const isActive = (value: number, type: string) => {
  if (type === 'active') {
    return props.medals.map((item) => item.medalId).includes(value)
  } else if (type === 'selected') {
    return stagingTag.value.map((item) => item.medalId).includes(value)
  }
}

const handleClose = () => {
  searchForm.medalName = ''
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
  if (isActive(currentItem.medalId, 'active')) return
  if (isActive(currentItem.medalId, 'selected')) {
    const index = stagingTag.value.findIndex((item) => item.medalId === currentItem.medalId)
    stagingTag.value.splice(index, 1)
  } else {
    stagingTag.value.push(currentItem)
  }
}

const getData = () => {
  defaultGroupList.value = marketStore.medalData
}

onMounted(() => {
  getData()
})
</script>

<style lang="scss">
.el-dialog--medal {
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
  .tag-category {
    display: flex;
    label {
      flex-shrink: 0;
      width: 100px;
      line-height: 28px;
      padding-top: 5px;
    }
    .tag-tags {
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
