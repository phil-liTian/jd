<template>
  <div>
    <!-- <span style="cursor: pointer; color: #4fb0ff" @click="dialogVisible = true">已选择{{ activeids.length }}商户，点击可查看，修改</span> -->
    <el-dialog :title="dtitle" v-model="dialogVisible" width="70%" :before-close="cancelHandle" destroy-on-close>
      <div class="s-title">
        <span class="mall-name">{{ stitle }}</span>
        <span class="select-num">
          已选择
          <i> {{ selectAllNum }} </i>家商户
        </span>
      </div>
      <div class="s-search">
        <div class="s-all">
          <el-checkbox v-if="shopList.length" v-model="checkAll" :indeterminate="isIndeterminate" @change="selectAllHandle"> 全部商户 </el-checkbox>
        </div>

        <div ref="filterResult" class="s-search-control">
          <el-input v-model="keyWords" placeholder="搜索选择商户" suffix-icon="el-icon-search" @input="handleSearch" @focus="handleSearch" />
          <div v-if="showSearchBox" class="result-inner">
            <div class="scroll-box">
              <div class="result-list">
                <p v-if="!filterList.length" class="nodata-tips">暂无数据</p>
                <div v-for="item in filterList" v-else :key="item.id" class="check-business-item">
                  <span class="label" :title="item.name">{{ item.name }}</span>
                  <div class="check-box">
                    <el-checkbox v-model="item.selected" @change="handleFilterItemChange($event, item.categoryId)" />
                  </div>
                </div>
              </div>
            </div>
            <div class="close-btn" @click="handleCloseSearch">关闭</div>
          </div>
        </div>
      </div>
      <div class="s-result" style="height: 53vh; overflow-y: auto">
        <div v-for="item in shopList" :key="item.CommercialTypeID">
          <el-checkbox v-model="item.selected" :label="item.name" @change="categoryClickHandle($event, item)" />
          <ul class="s-sub-group">
            <li v-for="shop in item.shops" :key="shop.id" class="s-item" :class="{ 's-item--active': shop.selected }" :title="shop.name" @click="shopClickHandle(shop, item)">
              {{ shop.name }}
            </li>
          </ul>
        </div>
      </div>
      <template #footer>
        <span class="dialog-footer">
          <el-button @click="cancelHandle">取 消</el-button>
          <el-button type="primary" @click="confirmHandle">确 定</el-button>
        </span>
      </template>
    </el-dialog>
  </div>
</template>

<script>
import { cloneDeep } from 'lodash'
export default {
  props: {
    alldata: {
      type: Array,
      default: () => [],
    },
    // 需要高亮的商户
    activeids: {
      type: Array,
      default: () => [],
    },
    dtitle: {
      type: String,
      default: '适用商户选择',
    },
    stitle: {
      type: String,
      default: '商户名称',
    },
  },
  data() {
    return {
      keyWords: '',
      shopList: [],
      filterList: [],
      dialogVisible: false,
      checkAll: false,
      isIndeterminate: false,
      showSearchBox: false,
    }
  },
  computed: {
    selectAllNum() {
      const selectData = this.shopList
        .reduce((result, item) => {
          return result.concat(item.shops)
        }, [])
        .filter((item) => item.selected)
      return selectData.length
    },
  },
  created() {
    document.addEventListener('click', (e) => {
      if (this.$refs.filterResult && !this.$refs.filterResult.contains(e.target)) {
        this.showSearchBox = false
      }
    })
  },
  mounted() {},
  methods: {
    show() {
      this.dialogVisible = true
      this.initData()
    },
    initData() {
      this.checkAll = false
      this.isIndeterminate = !!this.activeids.length
      const alldata = cloneDeep(this.alldata)
      alldata.forEach((item) => {
        item.name = item.name || item.categoryName
        item.shops.forEach((shop) => {
          shop.categoryId = item.id || item.categoryId
          shop.categoryName = item.name || item.categoryName
          shop.selected = this.activeids.some((activeid) => activeid == shop.id)
        })
        item.selected = item.shops.every((shop) => shop.selected)
      })
      this.shopList = alldata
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
        .filter((item) => {
          return item.name.match(new RegExp(this.keyWords, 'gi'))
        })
    },
    handleFilterItemChange(val, typeId) {
      const item = this.shopList.find((item) => item.categoryId == typeId)
      item.selected = item?.shops.every((item) => item.selected)
      this.checkAll = this.shopList.every((item) => item.selected)
      this.isIndeterminate = this.checkAll
        ? false
        : this.shopList
            .reduce((result, item) => {
              return result.concat(item.shops)
            }, [])
            .some((item) => item.selected)
    },
    categoryClickHandle(val, item) {
      item.shops.forEach((item) => {
        item.selected = val
      })
      this.checkAll = this.shopList.every((item) => item.selected)
      this.isIndeterminate = this.checkAll ? false : this.shopList.some((item) => item.selected)
    },
    shopClickHandle(cur, parent) {
      cur.selected = !cur.selected
      parent.selected = parent.shops.every((item) => item.selected)
      this.checkAll = this.shopList.every((item) => item.selected)
      this.isIndeterminate = this.checkAll
        ? false
        : this.shopList
            .reduce((result, item) => {
              return result.concat(item.shops)
            }, [])
            .some((item) => item.selected)
    },
    selectAllHandle(checked) {
      this.shopList.forEach((item) => {
        item.selected = checked
        item.shops.forEach((shop) => {
          shop.selected = checked
        })
      })
      this.isIndeterminate = false
    },
    cancelHandle() {
      this.keyWords = ''
      this.dialogVisible = !this.dialogVisible
    },
    confirmHandle() {
      const selecteddata = this.shopList
        .reduce((result, item) => {
          return result.concat(item.shops)
        }, [])
        .filter((item) => item.selected)

      if (selecteddata.length === 0) {
        this.$message.error('至少选择一家商户')
        return
      }
      const selectedids = selecteddata.map((item) => item.id)
      this.$emit('getShop', selectedids)
      this.cancelHandle()
    },
  },
}
</script>

<style lang="scss" scoped>
.scroll-box {
  overflow-y: auto;
  height: 300px;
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
  // #409eff     box-shadow: 0 0 0 1px #dcdfe6 inset !important;
  :deep(.el-input__wrapper) {
    // box-shadow: 0 0 0 1px var(--el-input-focus-border-color) inset;
    box-shadow: 0 0 0 1px #dcdfe6 inset;
  }
  :deep(.is-hover) {
    // box-shadow: 0 0 0 1px var(--el-input-focus-border-color) inset;
    box-shadow: 0 0 0 1px #409eff inset !important;
  }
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
