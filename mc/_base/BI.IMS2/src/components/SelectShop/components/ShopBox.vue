<template>
  <div>
    <div ref="filterResult" class="s-search-control" @click.stop>
      <el-input @input="handleSearch" @focus="handleSearch" placeholder="搜索选择商户" v-model="keyWords" :suffix-icon="Search"></el-input>
      <div v-if="showSearchBox" class="result-inner">
        <div style="max-height: 300px; overflow-y: auto">
          <div class="result-list">
            <p class="nodata-tips" v-if="!filterList.length">暂无数据</p>
            <template v-else>
              <div class="check-business-item" v-for="item in filterList" :key="item.ID">
                <span class="label" :title="item.Name">{{ item.Name }}</span>
                <div class="check-box">
                  <el-checkbox v-if="props.multiple" v-model="item.Selected" @change="handleFilterItemChange(item)"></el-checkbox>
                  <el-radio :value="true" v-else v-model="item.Selected" @change="handleFilterItemChange(item)"></el-radio>
                </div>
              </div>
            </template>
          </div>
        </div>
        <div class="close-btn" @click="handleCloseSearch">关闭</div>
      </div>
    </div>
    <div class="s-search" v-if="props.multiple">
      <div class="s-all">
        <el-checkbox :indeterminate="isIndeterminate" v-model="checkAll" @change="handleCheckAllChange">全部商户</el-checkbox>
      </div>
    </div>
    <div v-loading="isLoading" class="s-result" style="height: 50vh; overflow-y: auto">
      <div v-for="item in shopList" :key="item.CommercialTypeID">
        <el-checkbox v-if="props.multiple" :label="item.CommercialTypeName" v-model="item.Selected" @change="handleSubItemChange($event, item)"></el-checkbox>
        <span style="font-size: 14px" v-else>{{ item.CommercialTypeName }}</span>
        <ul class="s-sub-group">
          <li
            v-for="item2 in item.List"
            class="s-item"
            :class="{ 's-item--active': item2.Selected }"
            :key="item2.ID"
            @click="handleItemClick(item2, item)"
            :title="item2.Name"
          >
            {{ item2.Name }}
          </li>
        </ul>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { storeToRefs } from 'pinia'
import useGlobalStore from '@/stores/global'
import { Search } from '@element-plus/icons-vue'
import _ from 'lodash'
import type { CheckboxValueType } from 'element-plus'

// 定义类型
interface ShopItem {
  ID: number | string
  Name: string
  CommercialTypeID: number | string
  CommercialTypeName: string
  Selected: boolean
}

interface ShopGroup {
  CommercialTypeID: number | string
  CommercialTypeName: string
  Selected: boolean
  List: ShopItem[]
}

interface SelectInfo {
  ID: number | string
  Name: string
}

// 添加 emit 定义
const emit = defineEmits<{
  (e: 'single-select', mallId: number | string): void
}>()

// 定义 props
const props = defineProps({
  title: {
    type: String,
    default: '适用商户选择',
  },
  mallId: {
    type: [Number, String],
    default: 0,
  },
  // 1: 正常, 0: 冻结, ''或不传(默认): 正常和冻结
  status: {
    type: [Number, String],
    default: 1,
  },
  data: {
    type: Array as () => (number | string)[],
    default: () => [],
  },
  showConfirmBtn: {
    type: Boolean,
    default: true,
  },
  showCancelBtn: {
    type: Boolean,
    default: true,
  },
  multiple: {
    type: Boolean,
    default: true,
  },
})

const globalStore = useGlobalStore()
const { isGroupProject } = storeToRefs(globalStore)

// 响应式状态
const keyWords = ref('')
const list = ref<ShopGroup[]>([])
const shopList = ref<ShopGroup[]>([])
const filterList = ref<ShopItem[]>([])
const targetSelectIdAndName = ref<SelectInfo[]>([])
const checkAll = ref(false)
const isIndeterminate = ref(true)
const showSearchBox = ref(false)
const filterResult = ref<HTMLElement | null>(null)
const isLoading = ref(false)

watchEffect(() => {
  let selectData = shopList.value
    .reduce((result: ShopItem[], item) => {
      return result.concat(item.List)
    }, [])
    .filter((item) => item.Selected)

  targetSelectIdAndName.value = selectData.map((item) => {
    return {
      ID: item.ID,
      Name: item.Name,
    }
  })

  if (props.multiple) {
    let len = targetSelectIdAndName.value.length
    const maxLen = shopList.value.reduce((result: ShopItem[], item) => {
      return result.concat(item.List)
    }, []).length
    if (len > 0 && len < maxLen) {
      isIndeterminate.value = true
    } else {
      isIndeterminate.value = false
    }
  }
})

const initData = () => {
  let shopListData = _.cloneDeep(list.value)
  shopListData.forEach((item) => {
    item.List.forEach((item2) => {
      item2.Selected = props.data.some((item3) => item3 == item2.ID)
    })
    item.Selected = item.List.every((item2) => item2.Selected)
  })
  shopList.value = shopListData
}

const handleCloseSearch = () => {
  showSearchBox.value = false
  filterList.value = []
}

const handleSearch = () => {
  // 确保搜索框显示
  showSearchBox.value = true
  if (keyWords.value) {
    filterList.value = shopList.value
      .reduce((result: ShopItem[], item) => {
        return result.concat(item.List)
      }, [])
      .filter((item) => {
        return !!item.Name && item.Name.toLowerCase().includes(keyWords.value.toLowerCase())
      })
  } else {
    filterList.value = []
  }
}

const handleFilterItemChange = (e: any) => {
  const { ID, CommercialTypeID } = e
  let targetItem = shopList.value.find((item) => item.CommercialTypeID == CommercialTypeID)
  if (targetItem) {
    if (props.multiple) {
      targetItem.Selected = targetItem.List.every((item) => item.Selected)
      checkAll.value = shopList.value.every((item) => item.Selected)
    } else {
      shopList.value.forEach((item) => {
        item.List.forEach((item2) => {
          if (item2.ID !== ID) {
            item2.Selected = false
          } else if (item2.Selected) {
            // 发射单选事件
            emit('single-select', props.mallId)
          }
        })
      })
    }
  }
}

const handleSubItemChange = (val: CheckboxValueType, item: ShopGroup) => {
  const isSelected = val as boolean
  item.List.forEach((subItem) => {
    subItem.Selected = isSelected
  })
  checkAll.value = shopList.value.every((item) => item.Selected)
}

// 修改 handleItemClick
const handleItemClick = (curItem: ShopItem, parentItem: ShopGroup) => {
  if (props.multiple) {
    curItem.Selected = !curItem.Selected
    parentItem.Selected = parentItem.List.every((item) => item.Selected)
    checkAll.value = shopList.value.every((item) => item.Selected)
  } else {
    shopList.value.forEach((item) => {
      item.List.forEach((item2) => {
        if (item2.ID === curItem.ID) {
          curItem.Selected = !curItem.Selected
          // 发射单选事件
          if (curItem.Selected) {
            emit('single-select', props.mallId)
          }
        } else {
          item2.Selected = false
        }
      })
    })
  }
}

const handleCheckAllChange = (val: CheckboxValueType) => {
  const isSelected = val as boolean
  isIndeterminate.value = false
  shopList.value.forEach((item) => {
    item.Selected = isSelected
    item.List.forEach((item2) => {
      item2.Selected = isSelected
    })
  })
}

const getData = async (mallId: any) => {
  isLoading.value = true
  try {
    const res: any = await getShopList({
      mallId,
      status: props.status,
    })
    if (res.bizCode === 1) {
      let result = res.data || []
      let listData: ShopGroup[] = []
      result.forEach((item: any) => {
        let { id: ID, name: Name, commercialTypeId: CommercialTypeID, commercialTypeName: CommercialTypeName } = _.cloneDeep(item)
        let isSave = listData.some((item2) => item2.CommercialTypeID == CommercialTypeID)
        if (!isSave) {
          let newItem: ShopGroup = {
            CommercialTypeID,
            CommercialTypeName,
            Selected: false,
            List: [
              {
                ID,
                Name: isGroupProject.value ? `${Name}(${mallId})` : Name,
                CommercialTypeID,
                CommercialTypeName,
                Selected: false,
              },
            ],
          }
          listData.push(newItem)
        } else {
          let filterItem = listData.find((item2) => item2.CommercialTypeID == CommercialTypeID)
          if (filterItem) {
            filterItem.List.push({
              ID,
              Name: isGroupProject.value ? `${Name}(${mallId})` : Name,
              CommercialTypeID,
              CommercialTypeName,
              Selected: false,
            })
          }
        }
      })
      list.value = listData
      initData()
    }
  } catch (error) {
    console.error('获取商户列表失败', error)
  }
  isLoading.value = false
}

// 点击外部关闭搜索框
const handleClickOutside = (e: MouseEvent) => {
  // 如果点击的是搜索框内部元素，不处理
  if (filterResult.value?.contains(e.target as Node)) return
  // 关闭搜索框
  showSearchBox.value = false
  filterList.value = []
}

const resetSelectData = () => {
  targetSelectIdAndName.value = []
  filterList.value = []
  keyWords.value = ''
  checkAll.value = false
  filterResult.value = null
  initData()
}

const getSelectData = () => {
  return targetSelectIdAndName.value
}

// 生命周期钩子
onMounted(() => {
  getData(props.mallId)
  nextTick(() => {
    document.addEventListener('click', handleClickOutside, true)
  })
})

onUnmounted(() => {
  document.removeEventListener('click', handleClickOutside, true)
})

defineExpose({
  resetSelectData,
  getSelectData,
})
</script>

<style lang="scss" scoped>
.s-group {
  position: relative;
}

.bg-layout {
  background-color: #fff;
}

.dialog-footer {
  padding: 10px 20px 20px;
  text-align: right;
  box-sizing: border-box;
}

.s-group {
  display: flex;
  font-size: 14px;

  .s-group-title {
    padding: 2px 5px;
  }

  .s-group-list {
    flex: 1;
    min-width: 0;
    display: flex;
    flex-wrap: wrap;
    max-height: 300px;
    overflow-y: auto;
    transition: max-height 0.3s ease-in-out;

    &--collapsed {
      max-height: 44px;
      overflow: hidden;
    }
  }

  .s-group-item {
    display: inline-block;
    margin-right: 15px;
    margin-bottom: 10px;
    padding: 2px 8px;
    border-radius: 4px;
    color: #000;
    cursor: pointer;

    &--active {
      color: #fff;
      background: var(--el-color-primary);

      .s-group-item_num {
        color: inherit;
      }
    }

    .s-group-item_num {
      color: var(--el-color-primary);
    }
  }

  .s-group-toggle {
    position: absolute;
    right: 0;
    top: 5px;
    cursor: pointer;
    color: var(--el-color-primary);
    font-size: 14px;
  }
}

.s-title {
  margin-top: 10px;

  .mall-name {
    font-size: 17px;
    font-weight: bold;
    margin-right: 10px;
  }

  .select-num {
    font-size: 14px;

    i {
      font-style: normal;
      color: var(--el-color-primary);
    }
  }
}

.s-search {
  text-align: center;
  margin-top: 15px;

  &::before,
  &::after {
    content: '';
    display: table;
  }

  &::after {
    clear: both;
  }

  .s-all {
    float: left;
    font-size: 14px;
  }
}

.s-search-control {
  position: relative;
  display: inline-block;
  width: 405px;
  max-width: 100%;
  margin: 0 auto;
}

.s-result {
  margin-top: 15px;
}

.s-sub-group {
  padding: 20px 0;

  .s-item {
    display: inline-block;
    border: 1px solid #e5e5e5;
    font-size: 14px;
    border-radius: 2px;
    width: 139px;
    height: 30px;
    line-height: 30px;
    padding: 0 5px;
    margin-right: 18px;
    margin-bottom: 12px;
    text-align: center;
    text-overflow: ellipsis;
    overflow: hidden;
    white-space: nowrap;
    cursor: pointer;
    user-select: none;

    &--active {
      background-color: #d9eeff;
      border-color: var(--el-color-primary);
      color: #3e8acc;
    }
  }
}

.result-inner {
  position: absolute;
  top: 100%;
  left: 0;
  width: 100%;
  background-color: #fff;
  box-shadow: 0 2px 5px 1px #ccc;
  z-index: 2;

  .result-list {
    padding: 10px 20px;
  }

  .nodata-tips {
    padding: 10px 0;
    text-align: center;
    font-size: 14px;
  }

  .check-business-item {
    &::before,
    &::after {
      content: '';
      display: table;
    }

    &::after {
      clear: both;
    }

    font-size: 14px;
    color: #666;
    padding: 5px 0;

    .label {
      float: left;
      max-width: calc(100% - 20px);
      text-align: left;
    }

    .check-box {
      float: right;
    }
  }

  .close-btn {
    background-color: #efefef;
    color: #999;
    font-size: 14px;
    text-align: center;
    height: 30px;
    line-height: 30px;
    cursor: pointer;
  }
}
</style>
