<template>
  <div>
    <el-dialog :title="title" :visible.sync="dialogVisible" width="70%" :before-close="handleCancel">
      <div>
        <div class="s-title">
          <span class="mall-name">项目名称</span>
          <span class="select-num"
            >已选择<i>{{ selectData.length }}</i
            >家商户</span
          >
        </div>
        <div class="s-search">
          <div class="s-all">
            <el-checkbox :indeterminate="isIndeterminate" v-model="checkAll" @change="handleCheckAllChange">全部商户</el-checkbox>
          </div>

          <div ref="filterResult" class="s-search-control">
            <el-input
              @input="handleSearch"
              @focus="handleSearch"
              size="medium"
              placeholder="搜索选择商户"
              v-model="keyWords"
              suffix-icon="el-icon-search"
            ></el-input>
            <div v-if="showSearchBox" class="result-inner">
              <myScroll style="height: 300px;">
                <div class="result-list">
                  <p class="nodata-tips" v-if="!filterList.length">暂无数据</p>
                  <div v-else class="check-business-item" v-for="item in filterList" :key="item.ID">
                    <span class="label" :title="item.Name">{{ item.Name }}</span>
                    <div class="check-box">
                      <el-checkbox v-model="item.Selected" @change="handleFilterItemChange($event, item.CommercialTypeID)"></el-checkbox>
                    </div>
                  </div>
                </div>
              </myScroll>
              <div class="close-btn" @click="handleCloseSearch">关闭</div>
            </div>
          </div>
        </div>

        <div ref="scrollRef" class="s-result" style="height: 53vh;">
          <div v-for="item in shopList" :key="item.CommercialTypeID">
            <el-checkbox :label="item.SubCommercialTypeName" v-model="item.Selected" @change="handleSubItemChange($event, item)"></el-checkbox>
            <ul class="s-sub-group">
              <li
                v-for="item2 in item.List"
                class="s-item"
                :class="{ 's-item--active': item2.Selected, 's-item--disabled': item2.Disabled }"
                :key="item2.ID"
                @click="handleItemClick(item2, item, item2.Disabled)"
                :title="item2.Name"
              >
                {{ item2.Name }}
              </li>
            </ul>
          </div>
        </div>
      </div>
      <span slot="footer" class="dialog-footer">
        <el-button type="danger" @click="handleClear" v-if="showClear" icon="el-icon-delete" plain>删 除</el-button>
        <el-button @click="handleCancel">取 消</el-button>
        <el-button type="primary" @click="handleConfirm" v-if="showConfirmBtn">确 定</el-button>
      </span>
    </el-dialog>
  </div>
</template>

<script>
import { getShopList } from '@/api/pay'

export default {
  props: {
    title: {
      type: String,
      default: '适用商户选择',
    },
    mid: {
      type: [Number, String],
      default: 0,
    },
    data: {
      type: Array,
      default: () => {
        return []
      },
    },
    selected: {
      type: Array,
      default: () => {
        return []
      },
    },
    showConfirmBtn: {
      type: Boolean,
      default: true,
    },
    showClear: {
      type: Boolean,
      default: false,
    },
  },
  data() {
    return {
      keyWords: '',
      list: [],
      shopList: [],
      filterList: [],
      dialogVisible: false,
      checkAll: false,
      showSearchBox: false,
    }
  },
  created() {
    this.getShopData()
    document.addEventListener('click', e => {
      if (this.$refs.filterResult && !this.$refs.filterResult.contains(e.target)) this.showSearchBox = false
    })
  },
  computed: {
    selectData() {
      return this.shopList
        .reduce((result, item) => {
          return result.concat(item.List)
        }, [])
        .filter(item => item.Selected)
        .filter(item => !item.Disabled)
    },
    isIndeterminate() {
      return this.selectData.length > 0 && this.selectData.length < this.shopList.length
    },
    defaultShopList() {
      let shopList = _.cloneDeep(this.list)
      let selectedArr = this.selected.flat() // 已选中

      shopList.forEach(item => {
        item.List.forEach(item2 => {
          item2.Selected = this.data.some(item3 => item3 == item2.ID) // 当前选中
          if (!item2.Selected) {
            item2.Disabled = selectedArr.some(item3 => item3 == item2.ID)
          }
        })
        item.Selected = item.List.every(item2 => item2.Selected)
      })

      return shopList
    },
  },
  watch: {
    defaultShopList: {
      deep: true,
      immediate: true,
      handler(val) {
        this.shopList = val
      },
    },
  },
  methods: {
    handleCloseSearch() {
      this.showSearchBox = false
      this.filterList = []
    },
    handleSearch() {
      this.showSearchBox = this.keyWords !== ''
      this.filterList = this.shopList
        .reduce((result, item) => {
          return result.concat(item.List)
        }, [])
        .filter(item => {
          return item.Name.match(new RegExp(this.keyWords, 'gi'))
        })
    },
    show() {
      this.dialogVisible = !this.dialogVisible
      // 每次展示滚动条都返回顶部
      this.$nextTick(() => {
        this.$refs.scrollRef.scrollTo({
          top: 0,
        })
      })
    },
    handleFilterItemChange(val, typeId) {
      let item = this.shopList.find(item => item.CommercialTypeID == typeId)
      item.Selected = item.List.every(item => item.Selected)
      this.checkAll = this.shopList.every(item => item.Selected)
    },
    handleSubItemChange(val, item) {
      item.List.forEach(item => {
        item.Selected = val
      })
      this.checkAll = this.shopList.every(item => item.Selected)
    },
    handleItemClick(curItem, parentItem, disabled) {
      if (disabled) {
        return
      }
      curItem.Selected = !curItem.Selected
      parentItem.Selected = parentItem.List.every(item => item.Selected)
      this.checkAll = this.shopList.every(item => item.Selected)
    },
    handleCheckAllChange(val) {
      this.shopList.forEach(item => {
        item.Selected = val
        item.List.forEach(item2 => {
          item2.Selected = val
        })
      })
    },
    handleCancel() {
      this.keyWords = ''
      this.dialogVisible = !this.dialogVisible
    },
    handleClear() {
      this.handleCancel()
      this.$emit('select', [])
      this.$emit('select-info', [])
    },
    handleConfirm() {
      this.handleCancel()
      const targetSelectId = this.selectData.map(item => item.ID)
      const targetSelectIdAndName = this.selectData.map(item => {
        return {
          ID: item.ID,
          Name: item.Name,
        }
      })
      this.$emit('select', targetSelectId)
      this.$emit('select-info', targetSelectIdAndName)
    },
    async getShopData() {
      let res = await getShopList({
        MallID: this.mid,
      })
      if (res.m == 1) {
        let result = res.d
        let list = []
        result = result.filter(item => item.Status === 1) // 只显示正常的商户
        result.forEach(item => {
          let { ID, Name, CommercialTypeID, SubCommercialTypeName } = _.cloneDeep(item)
          let isSave = list.some(item2 => item2.CommercialTypeID == CommercialTypeID)
          if (!isSave) {
            let newItem = {
              CommercialTypeID,
              SubCommercialTypeName,
              List: [
                {
                  ID,
                  Name,
                  CommercialTypeID,
                  SubCommercialTypeName,
                },
              ],
            }
            list.push(newItem)
          } else {
            let filterItem = list.find(item2 => item2.CommercialTypeID == CommercialTypeID)
            filterItem.List.push(item)
          }
        })
        this.list = list
      }
    },
  },
}
</script>

<style lang="scss" scoped>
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
    content: '';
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

.s-result {
  overflow-y: auto;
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
.s-sub-group .s-item--disabled {
  background-color: #eee;
  border-color: #aaa;
  color: #aaa;
}
</style>
