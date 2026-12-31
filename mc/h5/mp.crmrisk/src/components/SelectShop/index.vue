<template>
  <div>
    <el-dialog :title="title" :visible.sync="dialogVisible" width="70%" top="50px" :before-close="handleCancel">
      <div>
        <div class="s-title">
          <span class="mall-name">商场名称</span>
          <span class="select-num"
            >已选择<i>{{ totalSelectNum }}</i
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
                  <div v-else class="check-business-item" v-for="item in filterList" :key="item.id">
                    <span class="label" :title="item.name">{{ item.name }}</span>
                    <div class="check-box">
                      <el-checkbox v-model="item.Selected" @change="handleFilterItemChange($event, item.commercialTypeId)"></el-checkbox>
                    </div>
                  </div>
                </div>
              </myScroll>
              <div class="close-btn" @click="handleCloseSearch">关闭</div>
            </div>
          </div>
        </div>

        <myScroll class="s-result" style="height: 53vh;">
          <div v-for="item in shopList" :key="item.categoryCode">
            <el-checkbox :label="item.categoryName" v-model="item.Selected" @change="handleSubItemChange($event, item)"></el-checkbox>
            <ul class="s-sub-group">
              <li
                v-for="item2 in item.shops"
                class="s-item"
                :class="{ 's-item--active': item2.Selected }"
                :key="item2.id"
                @click="handleItemClick(item2, item)"
                :title="item2.name"
              >
                {{ item2.name }}
              </li>
            </ul>
          </div>
        </myScroll>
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
import { getShopList } from '@/api/rules'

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
      targetSelectId: [],
      targetSelectIdAndName: [],
      dialogVisible: false,
      checkAll: false,
      isIndeterminate: true,
      showSearchBox: false,
    }
  },
  watch: {
    'mid'(val) {
      if(val) {
        this.getShopData()
      }
    }
  },
  created() {
    this.getShopData()
    document.addEventListener('click', e => {
      if (this.$refs.filterResult && !this.$refs.filterResult.contains(e.target)) this.showSearchBox = false
    })
  },
  computed: {
    totalSelectNum() {
      let len
      let selectData = this.shopList
        .reduce((result, item) => {
          return result.concat(item.shops)
        }, [])
        .filter(item => item.Selected)

      this.targetSelectId = selectData.map(item => item.id)
      this.targetSelectIdAndName = selectData.map(item => {
        return {
          id: item.id,
          name: item.name,
        }
      })

      len = this.targetSelectId.length
      if (len > 0 && len < this.shopList.length) {
        this.isIndeterminate = true
      } else {
        this.isIndeterminate = false
      }
      return len
    },
  },
  methods: {
    initData() {
      let shopList = _.cloneDeep(this.list)
      shopList.forEach(item => {
        item.shops.forEach(item2 => {
          item2.Selected = this.data.some(item3 => item3 == item2.id)
        })
        item.Selected = item.shops.every(item2 => item2.Selected)
      })
      this.shopList = shopList
    },
    handleCloseSearch() {
      this.showSearchBox = false
      this.filterList = []
    },
    handleSearch() {
      this.showSearchBox = this.keyWords !== ''
      this.filterList = this.shopList
        .reduce((result, item) => {
          return result.concat(item.shops)
        }, [])
        .filter(item => {
          return item.name.match(new RegExp(this.keyWords, 'gi'))
        })
    },
    show() {
      this.$nextTick(() => {
        this.dialogVisible = !this.dialogVisible
        this.initData()
      })
    },
    handleFilterItemChange(val, typeId) {
      let item = this.shopList.find(item => item.categoryCode == typeId)
      item.Selected = item.shops.every(item => item.Selected)
      this.checkAll = this.shopList.every(item => item.Selected)
    },
    handleSubItemChange(val, item) {
      item.shops.forEach(item => {
        item.Selected = val
      })
      this.checkAll = this.shopList.every(item => item.Selected)
    },
    handleItemClick(curItem, parentItem) {
      curItem.Selected = !curItem.Selected
      parentItem.Selected = parentItem.shops.every(item => item.Selected)
      this.checkAll = this.shopList.every(item => item.Selected)
    },
    handleCheckAllChange(val) {
      this.isIndeterminate = false
      this.shopList.forEach(item => {
        item.Selected = val
        item.shops.forEach(item2 => {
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
      this.$emit('select', this.targetSelectId)
      this.$emit('select-info', this.targetSelectIdAndName)
    },
    async getShopData() {
      let res = await getShopList({
        projectId: this.mid
      })
      if (res.bizCode == 1) {
        this.list = res.data
      }else {
        this.$message.error(res.msg)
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
</style>
