<template>
  <div>
    <el-dialog
      :title="dtitle"
      :visible.sync="dialogVisible"
      width="70%"
      :before-close="cancelHandle"
    >
      <div class="s-title">
        <span class="mall-name">{{ stitle }}</span>
        <span class="select-num">
          已选择
          <i> {{ selectAllNum }} </i>家业态
        </span>
      </div>
      <div class="s-search">
        <div class="s-all">
          <el-checkbox
            v-if="categoryList.length"
            v-model="checkAll"
            :indeterminate="isIndeterminate"
            @change="selectAllHandle"
          >
            全部业态
          </el-checkbox>
        </div>

        <div ref="filterResult" class="s-search-control">
          <el-input
            v-model="keyWords"
            size="medium"
            placeholder="搜索选择业态"
            suffix-icon="el-icon-search"
            @input="handleSearch"
            @focus="handleSearch"
          />
          <div v-if="showSearchBox" class="result-inner">
            <myScroll style="height: 300px">
              <div class="result-list">
                <p v-if="!filterList.length" class="nodata-tips">暂无数据</p>
                <div v-for="item in filterList" v-else :key="item.id" class="check-business-item">
                  <span class="label" :title="item.name">{{ item.name }}</span>
                  <div class="check-box">
                    <el-checkbox
                      v-model="item.selected"
                      @change="handleFilterItemChange($event, item.id)"
                    />
                  </div>
                </div>
              </div>
            </myScroll>
            <div class="close-btn" @click="handleCloseSearch">关闭</div>
          </div>
        </div>
      </div>
      <div class="s-result" style="height: 53vh;overflow-y:auto;">
        <div v-for="item in categoryList" :key="item.id">
          <!-- <el-checkbox
            v-model="item.selected"
            :label="item.name"
            @change="categoryClickHandle($event, item)"
          /> -->
          <div>{{ item.name }}</div>
          <ul class="s-sub-group">
            <li
              v-if="item.allChildren"
              class="s-item"
              :class="{
                's-item--active': item.selected
              }"
              @click="topAllCategoryClickHandle(item)"
            >
              全部{{ item.name }}
            </li>
            <li
              v-for="subCategory in item.subCategories"
              :key="subCategory.id"
              class="s-item"
              :class="{
                's-item--active': subCategory.selected,
                's-item-disable': subCategory.disable
              }"
              :title="subCategory.name"
              @click="subCategoryClickHandle(subCategory, item) && !subCategory.disable"
            >
              {{ subCategory.name }}
            </li>
          </ul>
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
      default: "适用业态选择"
    },
    stitle: {
      type: String,
      default: "业态名称"
    },
    // 是否显示倍率
    isShowMultiple: {
      type: Boolean,
      default: false
    },
    // 是否去掉已选中的数据
    isRemoveSelected: {
      type: Boolean,
      default: false
    }
  },
  data() {
    return {
      keyWords: "",
      categoryList: [],
      filterList: [],
      dialogVisible: false,
      checkAll: false,
      isIndeterminate: false,
      showSearchBox: false
    };
  },
  computed: {
    selectAllNum() {
      let num = 0;
      this.categoryList.forEach(top => {
        if (top.selected) {
          num++;
        } else {
          top.subCategories.forEach(sub => {
            if (sub.selected) {
              num++;
            }
          });
        }
      });
      return num;
    }
  },
  created() {
    document.addEventListener("click", e => {
      if (this.$refs.filterResult && !this.$refs.filterResult.contains(e.target)) {
        this.showSearchBox = false;
      }
    });
  },
  methods: {
    initData(isEdit) {
      this.checkAll = false;

      const { selectedids, alldata, isRemoveSelected, activeids } = this;

      let categoryList = _.cloneDeep(alldata);

      if (isRemoveSelected && selectedids.length) {
        categoryList.forEach(item => {
          item.subCategories = item.subCategories.filter(child => !selectedids.includes(child.id));
        });
        categoryList = categoryList.filter(item => item.subCategories.length);
      }

      this.isIndeterminate = !!activeids.length;

      categoryList.forEach(item => {
        item.selected = activeids.some(id => id == item.id);

        item.subCategories.forEach(child => {
          child.selected = !item.selected && activeids.some(activeid => activeid == child.id);
          child.disable = item.selected || item.disable || child.disable;
        });
      });
      this.categoryList = categoryList;
    },
    handleCloseSearch() {
      this.showSearchBox = false;
      this.filterList = [];
    },
    handleSearch() {
      this.showSearchBox = this.keyWords !== "";
      var filterTempList = this.categoryList
        .reduce((result, item) => {
          return result.concat(item.subCategories);
        }, [])
        .filter(item => {
          return item.name.match(new RegExp(this.keyWords, "gi"));
        });

      this.filterList = filterTempList.filter(item => !item.disable);
    },
    show(isEdit) {
      this.dialogVisible = !this.dialogVisible;
      this.$nextTick(() => {
        this.initData(isEdit);
      });
    },
    handleFilterItemChange(val, typeId) {
      // const item = this.categoryList.find(category => {
      //   return category.subCategories.find(item => item.id == typeId);
      // });
      // item.selected = item.subCategories.every(item => item.selected);
      this.checkAll = this.categoryList.every(item => item.selected);
      this.isIndeterminate = this.checkAll
        ? false
        : this.categoryList
            .reduce((result, item) => {
              return result.concat(item.subCategories);
            }, [])
            .some(item => item.selected);
    },
    categoryClickHandle(val, item) {
      item.subCategories
        .filter(t => !t.disable)
        .forEach(item => {
          item.selected = val;
        });
      this.checkAll = this.categoryList.every(item => item.selected);
      this.isIndeterminate = this.checkAll ? false : this.categoryList.some(item => item.selected);
    },
    subCategoryClickHandle(cur, parent) {
      if (cur.disable) {
        return;
      }
      cur.selected = !cur.selected;
      // parent.selected = parent.subCategories.every(item => item.selected);
      this.checkAll = this.categoryList.every(item => item.selected);
      this.isIndeterminate = this.checkAll
        ? false
        : this.categoryList
            .reduce((result, item) => {
              return result.concat(item.subCategories);
            }, [])
            .some(item => item.selected);
    },
    topAllCategoryClickHandle(topCategory) {
      topCategory.selected = !topCategory.selected;
      topCategory.subCategories.forEach(item => {
        item.disable = !item.disable;
        item.selected = false;
      });
    },
    selectAllHandle(checked) {
      this.categoryList.forEach(item => {
        item.selected = item.allChildren && checked;

        item.subCategories.forEach(subCategory => {
          if (item.allChildren) {
            subCategory.disable = checked;
            subCategory.selected = false;
          } else {
            subCategory.selected = checked;
          }
        });
      });
      this.isIndeterminate = false;
    },
    cancelHandle() {
      this.keyWords = "";
      this.dialogVisible = !this.dialogVisible;
    },
    confirmHandle() {
      const selecteddata = [];
      const selectedids = [];
      const selectednames = [];
      this.categoryList.forEach(item => {
        item = JSON.parse(JSON.stringify(item))
        if (!item.disable) {
          if (item.selected) {
            // item.subCategories = item.subCategories.filter(subItem => !subItem.disable);
            item.subCategories = [];
            selecteddata.push(item);
            selectedids.push(item.id);
            selectednames.push(item.name);
          } else {
            if (item.subCategories && item.subCategories.length > 0) {
              item.subCategories = item.subCategories.filter(
                subItem => subItem.selected && !subItem.disable
              );
              if (item.subCategories.length > 0) {
                selecteddata.push(item);
                item.subCategories.forEach(t => {
                  selectedids.push(t.id);
                  selectednames.push(t.name);
                });
              }
            }
          }
        }
      });

      if (selecteddata.length === 0) {
        this.$message.error("至少选择一种业态");
        return;
      }

      // const selectedids = selecteddata.map(item => item.id);
      // const selectednames = selecteddata.map(item => item.name);

      this.$emit("select", { selectedids, selectednames, selecteddata });
      this.cancelHandle();
    }
  }
};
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
  .s-item-disable {
    background-color: #ebebeb;
    cursor: not-allowed;
    color: #a6a6a6;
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
