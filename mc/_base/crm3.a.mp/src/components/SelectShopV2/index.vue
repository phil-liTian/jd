<template>
  <div>
    <el-dialog :title="dtitle" :visible.sync="dialogVisible" width="70%" :before-close="cancelHandle">
      <div ref="filterResult" class="s-search-control">
        <el-input v-model="keyWords" size="medium" placeholder="搜索选择商户" suffix-icon="el-icon-search"
          @input="handleSearch" @focus="handleSearch" />
        <div v-if="showSearchBox" class="result-inner">
          <myScroll style="height: 300px">
            <div class="result-list">
              <p v-if="!filterList.length" class="nodata-tips">暂无数据</p>
              <div v-for="item in filterList" v-else :key="item.id" class="check-business-item">
                <span class="label" :title="item.name + '|' + item.parentName">{{ item.name }}{{ item.categoryId
                  }} ( {{ item.parentName }} )</span>
                <div class="check-box" v-if="activeName == 'yes'">
                  <el-checkbox v-model="item.selected"
                    :disabled='item.notShopIdsSelected || checkAll || item.parentProjectIdsSelected'
                    @change="handleFilterItemChange($event, item)" />
                </div>
                <div class="check-box" v-if="activeName == 'no'">
                  <el-checkbox v-model="item.notShopIdsSelected"
                    :disabled='item.selected || item.parentNotProjectIdsSelected || !item.parentProjectIdsSelected'
                    @change="handleFilterItemChange($event, item)" />
                </div>
              </div>
            </div>
          </myScroll>
          <div class="close-btn" @click="handleCloseSearch">关闭</div>
        </div>
      </div>
      <el-tabs v-model="activeName" @tab-click="tabHandleClick">
        <el-tab-pane label="参与项目/商户" name="yes"></el-tab-pane>
        <el-tab-pane label="不参与项目/商户" name="no"></el-tab-pane>
      </el-tabs>
      <div style="padding-left:10px">

        <div class="s-search" style="margin-left: 6px;" v-if="activeName == 'yes'">
          <div class="s-all">
            <el-checkbox v-if="shopList.length" v-model="checkAll" :indeterminate="isIndeterminate"
              @change="selectAllHandle">
              全选
              <el-tooltip class="item" effect="dark" placement="right">
                <div slot="content">不选择商户，默认为全部商户</div>
                <i class="el-icon-question" />
              </el-tooltip>
            </el-checkbox>
          </div>
        </div>
        <div class="s-result" style="height: 53vh;overflow-y:auto;">
          <div v-for="(item, index) in shopList" :key="item.projectId">
            <div class="expand-btn" :style="{ marginBottom: !item.expend ? '20px' : '0px' }">
              <i class="el-icon-caret-right icon_width" @click="expandClick(index)" v-if="!item.expend" />
              <i class="el-icon-caret-bottom icon_width" @click="expandClick(index)" v-if="item.expend" />
              <el-checkbox :indeterminate='item.indeterminate && !item.projectIdsSelected'
                :disabled='item.notProjectIdsSelected || checkAll' v-if="activeName == 'yes'"
                v-model="item.projectIdsSelected" :label="item.name" @change="categoryClickHandle($event, item)" />
              <el-checkbox :indeterminate='item.notIndeterminate && !item.notProjectIdsSelected'
                :disabled='(item.projectIdsSelected && !checkAll) || !checkAll' v-if="activeName == 'no'"
                v-model="item.notProjectIdsSelected" :label="item.name" @change="categoryClickHandle($event, item)" />
            </div>
            <ul class="s-sub-group" style="margin-left: 20px;" v-if="item.expend">
              <li v-for="shop in item.shops" :key="shop.id" class="s-item"
                :class="{ 's-item--active': activeName == 'yes' ? shop.selected : shop.notShopIdsSelected, 's-item--disabled': activeName == 'yes' ? (shop.notShopIdsSelected || checkAll || item.projectIdsSelected) : (shop.selected || item.notProjectIdsSelected || !item.projectIdsSelected) }"
                :title="shop.name" @click="shopClickHandle(shop, item)">
                {{ shop.name }}
              </li>
            </ul>
          </div>
        </div>
      </div>
      <span slot="footer" class="dialog-footer">
        <el-button @click="cancelHandle">取 消</el-button>
        <el-button type="primary" @click="confirmHandle">确 定</el-button>
      </span>
    </el-dialog>
  </div>
</template>

<script>
export default {
  props: {
    alldata: {
      type: Array,
      default: () => []
    },
    // 已选择过的商户
    selectedids: {
      type: Array,
      default: () => []
    },
    // 需要高亮的商户
    activeids: {
      type: Array,
      default: () => []
    },
    dtitle: {
      type: String,
      default: "适用商户选择"
    },
    stitle: {
      type: String,
      default: "商户名称"
    },
    // 是否去掉已选中的数据
    isRemoveSelected: {
      type: Boolean,
      default: false
    },
    selectTable: {
      type: Object,
      default: {}
    }
  },
  data () {
    return {
      keyWords: "",
      shopList: [],
      filterList: [],
      dialogVisible: false,
      checkAll: false,
      isIndeterminate: false,
      showSearchBox: false,
      form: {},
      rules: {},
      activeName: 'yes',
      notShopIds: [],
      notProjectIds: [],
      projectIds: [],
      shopIds: [],
    };
  },
  computed: {
    selectAllNum () {
      const selectData = this.shopList
        .reduce((result, item) => {
          return result.concat(item.shops);
        }, [])
        .filter(item => item.selected);

      return selectData.length;
    }
  },
  created () {
    document.addEventListener("click", e => {
      if (this.$refs.filterResult && !this.$refs.filterResult.contains(e.target)) {
        this.showSearchBox = false;
      }
    });
  },
  methods: {
    expandClick (indexId) {
      this.shopList = this.shopList.map((item, index) => {
        if (indexId == index) {
          item.expend = !item.expend;
        }
        return item;
      })
    },
    tabHandleClick (row) {
      console.log(row)
    },
    initData (isEdit) {
      this.checkAll = false;

      const { selectedids, alldata, isRemoveSelected, activeids, selectTable } = this;
      const shopList = _.cloneDeep(alldata);
      let { notShopIds, notProjectIds, projectIds, shopIds } = _.cloneDeep(selectTable)
      this.isIndeterminate = !!activeids.length;

      shopList.forEach(item => {
        item.name = item.projectName;
        item.shops.forEach(shop => {
          shop.selected = shopIds.some(activeid => activeid == shop.id); // 参与项目选中的shopIds
          shop.notShopIdsSelected = notShopIds.some(ids => ids == shop.id) // 不参与项目选中的shopIds
        });
        console.log(item, '每一个item')
        item.selected = item.shops.every(shop => shop.selected);
        item.projectIdsSelected = projectIds.some(ids => ids == item.projectId) // 参与项目选择
        item.notProjectIdsSelected = notProjectIds.some(ids => ids == item.projectId) // 不参与项目选择
        // 参与项目半选逻辑
        if (!item.projectIdsSelected) {
          item.indeterminate = item.shops.some(shop => shop.selected)
        }
        // 不参与项目半选逻辑
        if (!item.notProjectIdsSelected) {
          item.notIndeterminate = item.shops.some(shop => shop.notShopIdsSelected)
        }
      });

      this.shopList = shopList;
      this.checkAll = this.shopList.every(item => item.projectIdsSelected);
      this.isIndeterminate = !this.checkAll;
    },
    handleCloseSearch () {
      this.showSearchBox = false;
      this.filterList = [];
    },
    handleSearch () {
      this.showSearchBox = this.keyWords !== "";
      this.filterList = this.shopList
        .reduce((result, item) => {
          item.shops.forEach(shop => {
            shop.parentProjectIdsSelected = item.projectIdsSelected
            shop.parentNotProjectIdsSelected = item.notProjectIdsSelected
            shop.parentId = item.projectId
            shop.parentName = item.name
          })
          return result.concat(item.shops);
        }, [])
        .filter(item => {
          return item.name.match(new RegExp(this.keyWords, "gi"));
        });
    },
    show (isEdit) {
      this.dialogVisible = !this.dialogVisible;
      this.$nextTick(() => {
        this.initData(isEdit);
      });
    },
    handleFilterItemChange (val, cur) {
      console.log(this.shopList)
      const parentItem = this.shopList.find(item => item.projectId == cur.projectId);
      console.log(parentItem, cur, '>>>>>>handleFilterItemChange>>>>>')
      this.shopClickHandle(cur, parentItem)
    },
    categoryClickHandle (val, item) {
      if (this.activeName == 'yes' && !item.notProjectIdsSelected && !this.checkAll) {
        item.indeterminate = false
        item.shops.forEach(item => {
          if (val) {
            item.selected = false;
          } else {
            item.notShopIdsSelected = false;
          }
        });
      } else if (this.activeName == 'no' && (!item.projectIdsSelected || this.checkAll)) {
        item.notIndeterminate = false
        item.shops.forEach(item => {
          if (val) {
            item.notShopIdsSelected = false;
          }
        });
      }
      console.log(this.shopList, '>>>>>>>>>>>')
      this.checkAll = this.shopList.every(item => item.projectIdsSelected);
      console.log(this.checkAll, '>>>>>>>>>>>')
      this.isIndeterminate = this.checkAll ? false : this.shopList.some(item => item.projectIdsSelected);
    },
    shopClickHandle (cur, parent) {
      console.log(cur, parent, '>>>>>>>>>>>')
      if (this.activeName == 'yes' && !parent.projectIdsSelected && !cur.notShopIdsSelected && !this.checkAll) {
        cur.selected = !cur.selected;
        parent.projectIdsSelected = false
        parent.indeterminate = parent.shops.some(item => item.selected)
      } else if (this.activeName == 'no' && !cur.selected && !parent.notProjectIdsSelected && (this.checkAll || parent.projectIdsSelected)) {
        cur.notShopIdsSelected = !cur.notShopIdsSelected
        parent.notProjectIdsSelected = false
        parent.notIndeterminate = parent.shops.some(item => item.notShopIdsSelected)
      }

    },
    selectAllHandle (checked) {
      if (checked) {
        this.shopList.forEach(item => {
          item.projectIdsSelected = true;
          item.shops.forEach(shop => {
            shop.selected = false;
          });
        })
        this.isIndeterminate = false;
      } else {
        this.shopList.forEach(item => {
          item.projectIdsSelected = false;
          item.notProjectIdsSelected = false;
          item.indeterminate = false
          item.notIndeterminate = false
          item.shops.forEach(shop => {
            shop.selected = false;
            shop.notShopIdsSelected = false;
          });
        })
        this.isIndeterminate = false;
      }
    },
    cancelHandle () {
      this.keyWords = "";
      this.dialogVisible = !this.dialogVisible;
      this.activeName = 'yes'
    },
    confirmHandle () {
      let shopIds = this.shopList
        .reduce((result, item) => {
          return result.concat(item.shops);
        }, []).filter(item => item.selected).map(item => item.id);
      let notShopIds = this.shopList
        .reduce((result, item) => {
          return result.concat(item.shops);
        }, []).filter(item => item.notShopIdsSelected).map(item => item.id);
      let projectIds = this.shopList.filter(item => item.projectIdsSelected).map(item => item.projectId);
      let notProjectIds = this.shopList.filter(item => item.notProjectIdsSelected).map(item => item.projectId);
      console.log({ shopIds, notShopIds, projectIds, notProjectIds })
      this.$emit("select", { shopIds, notShopIds, projectIds, notProjectIds });
      this.activeName = 'no'
      this.cancelHandle();
    }
  }
};
</script>

<style lang="scss" scoped>
.expand-btn {
  // margin-left: -10px;
  margin-bottom: 20px;

  .icon_width {
    font-size: 20px;
    cursor: pointer;
  }

  display: flex;
  align-items: center;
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
  display: flex;
  justify-content: center;
  width: 100%;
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

    &--disabled {
      opacity: 0.5;
      cursor: not-allowed;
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
  z-index: 99;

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
