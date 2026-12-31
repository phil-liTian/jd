<template>
  <div>
    <div class="bg-layout">
      <div class="s-title">
        <span class="mall-name"></span>
        <span class="select-num">已选择<i>{{ totalSelectNum }}</i>家商户</span>
      </div>
      <div class="s-search">
        <div class="s-all">
          <el-checkbox :indeterminate="isIndeterminate" v-model="checkAll"
            @change="handleCheckAllChange">全部商户</el-checkbox>
        </div>

        <div ref="filterResult" class="s-search-control">
          <el-input @input="handleSearch" @focus="handleSearch" size="medium" placeholder="搜索选择商户" v-model="keyWords"
            suffix-icon="el-icon-search"></el-input>
          <div v-if="showSearchBox" class="result-inner">
            <div style="height: 300px;">
              <div class="result-list">
                <p class="nodata-tips" v-if="!filterList.length">暂无数据</p>
                <div v-else class="check-business-item" v-for="item in filterList" :key="item.ID">
                  <span class="label" :title="item.Name">{{ item.Name }}</span>
                  <div class="check-box">
                    <el-checkbox v-model="item.Selected"
                      @change="handleFilterItemChange(item.CommercialTypeID)"></el-checkbox>
                  </div>
                </div>
              </div>
            </div>
            <div class="close-btn" @click="handleCloseSearch">关闭</div>
          </div>
        </div>
      </div>
      <div class="s-result" style="height: 60vh;overflow-y: scroll;">
        <div v-for="item in shopList" :key="item.CommercialTypeID">
          <el-checkbox :label="item.CommercialTypeName" v-model="item.Selected"
            @change="handleSubItemChange($event, item)"></el-checkbox>
          <ul class="s-sub-group">
            <li v-for="item2 in item.List" class="s-item" :class="{ 's-item--active': item2.Selected }" :key="item2.ID"
              @click="handleItemClick(item2, item)" :title="item2.Name">
              {{ item2.Name }}
            </li>
          </ul>
        </div>
      </div>
      <div class="dialog-footer">
        <span slot="footer" class="dialog-footer">
          <el-button type="danger" @click="handleClear" v-if="showDeleteBtn" icon="el-icon-delete" plain>删 除</el-button>
          <el-button v-if="showCancelBtn" @click="handleCancel">取 消</el-button>
          <el-button type="primary" @click="handleConfirm" v-if="showConfirmBtn">确 定</el-button>
        </span>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { getSimList } from "@/api/projects"
import { defineProps, ref, computed, onMounted } from 'vue'

const emits = defineEmits(['select', 'select-info'])
const props = defineProps({
  title: {
    type: String,
    default: '适用商户选择',
  },
  mid: {
    type: [Number, String],
    default: 0
  },
  // 1: 正常, 0: 冻结, ''或不传(默认): 正常和冻结
  status: {
    type: [Number, String],
    default: ""
  },
  data: {
    type: Array,
    default: () => {
      return [];
    }
  },
  showConfirmBtn: {
    type: Boolean,
    default: true
  },
  showCancelBtn: {
    type: Boolean,
    default: true,
  },
  showDeleteBtn: {
    type: Boolean,
    default: false
  },
})
const keyWords = ref('')
const list = ref([])
const shopList = ref([])
const filterList = ref([])
const targetSelectId = ref([])
const targetSelectIdAndName = ref([])
const dialogVisible = ref(false)
const checkAll = ref(false)
const isIndeterminate = ref(true)
const showSearchBox = ref(false)

const totalSelectNum = computed(() => {
  let len;
  let selectData = shopList.value
    .reduce((result, item) => {
      return result.concat(item.List);
    }, [])
    .filter(item => item.Selected);

  targetSelectId.value = selectData.map(item => item.ID);
  targetSelectIdAndName.value = selectData.map(item => {
    return {
      ID: item.ID,
      Name: item.Name
    };
  });

  len = targetSelectId.value.length;
  if (len > 0 && len < shopList.value.length) {
    isIndeterminate.value = true;
  } else {
    isIndeterminate.value = false;
  }
  return len;
})
const initData = () => {
  let _shopList = JSON.parse(JSON.stringify(list.value));
  _shopList.forEach(item => {
    item.List.forEach(item2 => {
      item2.Selected = props.data.some(item3 => item3 == item2.ID);
    });
    item.Selected = item.List.every(item2 => item2.Selected);
  });
  shopList.value = _shopList;
}
const handleCloseSearch = () => {
  showSearchBox.value = false;
  filterList.value = [];
}
const handleSearch = () => {
  showSearchBox.value = keyWords.value !== "";
  filterList.value = shopList.value
    .reduce((result, item) => {
      return result.concat(item.List);
    }, [])
    .filter(item => {
      return !!item.Name && item.Name.match(new RegExp(keyWords.value, "gi"));
    });
}
const handleFilterItemChange = (typeId) => {
  let item: any = shopList.value.find(item => item.CommercialTypeID == typeId);
  item.Selected = item.List.every(item => item.Selected);
  checkAll.value = shopList.value.every(item => item.Selected);
}
const handleSubItemChange = (val, item) => {
  item.List.forEach(item => {
    item.Selected = val;
  });
  checkAll.value = shopList.value.every(item => item.Selected);
}
const handleItemClick = (curItem, parentItem) => {
  curItem.Selected = !curItem.Selected;
  parentItem.Selected = parentItem.List.every(item => item.Selected);
  checkAll.value = shopList.value.every(item => item.Selected);
}
const handleCheckAllChange = (val) => {
  isIndeterminate.value = false;
  shopList.value.forEach(item => {
    item.Selected = val;
    item.List.forEach(item2 => {
      item2.Selected = val;
    });
  });
}
const handleCancel = () => {
  keyWords.value = "";
  emits("select", { operationType: 'cancel', data: [] });
  emits("select-info", { operationType: 'cancel', data: [] });
}
const handleClear = () => {
  keyWords.value = "";
  emits("select", { operationType: 'delete', data: [] });
  emits("select-info", { operationType: 'delete', data: [] });
}
const handleConfirm = () => {
  keyWords.value = "";
  emits("select", { operationType: 'confirm', data: targetSelectId.value });
  emits("select-info", { operationType: 'confirm', data: targetSelectIdAndName.value });
}
const getData = () => {
  return targetSelectId.value
}
const getShopData = async () => {
  if (!props.mid) return;
  let res = await getSimList({
    mallId: props.mid,
  });
  if (res) {
      let result = res || [];
      let _list: any = [];
      result.forEach(item => {
        let {
          id: ID,
          name: Name,
          commercialTypeId: CommercialTypeID,
          commercialTypeName: CommercialTypeName
        } = item;
        let isSave = _list.some(item2 => item2.CommercialTypeID == CommercialTypeID);
        if (!isSave) {
          let newItem = {
            CommercialTypeID,
            CommercialTypeName,
            List: [
              {
                ID,
                Name,
                CommercialTypeID,
                CommercialTypeName
              }
            ]
          };
          _list.push(newItem);
        } else {
          let filterItem = _list.find(item2 => item2.CommercialTypeID == CommercialTypeID);
          filterItem.List.push({
            ID,
            Name,
            CommercialTypeID,
            CommercialTypeName
          });
        }
      });
      list.value = _list;
      initData();
  }
}
const filterResult = ref('')

defineExpose({
  getData
})
onMounted(() => {
  getShopData();
  document.addEventListener("click", e => {
    if (filterResult.value && !filterResult.value.contains(e.target))
      showSearchBox.value = false;
  });
})
</script>

<style lang="scss" scoped>
.bg-layout {
  background-color: #fff;
}

.dialog-footer {
  padding: 10px 20px 20px;
  text-align: right;
  box-sizing: border-box;
  height: 9.5vh;
}

.s-title {
  .mall-name {
    font-size: 17px;
    font-weight: bold;
    margin-right: 10px;
  }

  .select-num {
    font-size: 14px;

    i {
      font-style: normal;
      color: #3d95e1;
    }
  }
}

.s-search {
  text-align: center;
  padding: 20px 0;

  &::before,
  &::after {
    content: "";
    display: table;
  }

  &::after {
    clear: both;
  }

  .s-all {
    float: left;
    padding: 8px 0;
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

.s-sub-group {
  padding: 20px 0;

  .s-item {
    display: inline-block;
    border: 1px solid #e5e5e5;
    font-size: 12px;
    border-radius: 2px;
    width: 120px;
    height: 26px;
    line-height: 24px;
    padding: 0 5px;
    margin-right: 18px;
    margin-bottom: 12px;
    text-align: center;
    text-overflow: ellipsis;
    overflow: hidden;
    white-space: nowrap;
    cursor: pointer;

    &--active {
      background-color: #d9eeff;
      border-color: #3e8acc;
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
      content: "";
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
