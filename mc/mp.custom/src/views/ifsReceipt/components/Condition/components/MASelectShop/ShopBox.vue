<template>
  <div>
    <div ref="filterResult" class="s-search-control" @click.stop>
      <el-input
        @input="handleSearch"
        @focus="handleSearch"
        placeholder="搜索选择商户"
        v-model="keyWords"
        prefix-icon="el-icon-search"
      />
      <div v-if="showSearchBox" class="result-inner">
        <div style="max-height: 300px; overflow-y: auto">
          <div class="result-list">
            <p class="nodata-tips" v-if="!filterList.length">暂无数据</p>
            <template v-else>
              <div class="check-business-item" v-for="item in filterList" :key="item.ID">
                <span class="label" :title="item.Name">{{ item.Name }}</span>
                <div class="check-box">
                  <el-checkbox
                    v-if="multiple"
                    v-model="item.Selected"
                    @change="handleFilterItemChange(item)"
                  ></el-checkbox>
                  <el-radio
                    v-else
                    v-model="item.Selected"
                    :label="true"
                    @change="handleFilterItemChange(item)"
                  ></el-radio>
                </div>
              </div>
            </template>
          </div>
        </div>
        <div class="close-btn" @click="handleCloseSearch">关闭</div>
      </div>
    </div>
    <div class="s-search" v-if="multiple">
      <div class="s-all">
        <el-checkbox
          :indeterminate="isIndeterminate"
          v-model="checkAll"
          @change="handleCheckAllChange"
          >全部商户</el-checkbox
        >
      </div>
    </div>
    <div v-loading="isLoading" class="s-result" style="height: 50vh; overflow-y: auto">
      <div v-for="item in shopList" :key="item.CommercialTypeID">
        <el-checkbox
          v-if="multiple"
          v-model="item.Selected"
          @change="handleSubItemChange($event, item)"
        >
          {{ item.CommercialTypeName }}
        </el-checkbox>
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

<script>
import { getShopList } from "@/api/ifsReceipt-api";
import _ from "lodash";

export default {
  name: "ShopBox",
  props: {
    title: {
      type: String,
      default: "适用商户选择"
    },
    mallId: {
      type: [Number, String],
      default: 0
    },
    status: {
      type: [Number, String],
      default: 1
    },
    data: {
      type: Array,
      default: () => []
    },
    showConfirmBtn: {
      type: Boolean,
      default: true
    },
    showCancelBtn: {
      type: Boolean,
      default: true
    },
    multiple: {
      type: Boolean,
      default: true
    }
  },
  data() {
    return {
      keyWords: "",
      list: [],
      shopList: [],
      filterList: [],
      targetSelectIdAndName: [],
      checkAll: false,
      isIndeterminate: true,
      showSearchBox: false,
      isLoading: false
    };
  },
  watch: {
    shopList: {
      handler() {
        this.updateTargetSelectData();
      },
      deep: true
    }
  },
  mounted() {
    this.getData(this.mallId);
    this.$nextTick(() => {
      document.addEventListener("click", this.handleClickOutside, true);
    });
  },
  beforeDestroy() {
    document.removeEventListener("click", this.handleClickOutside, true);
  },
  methods: {
    updateTargetSelectData() {
      const selectData = this.shopList
        .reduce((result, item) => {
          return result.concat(item.List);
        }, [])
        .filter(item => item.Selected);

      this.targetSelectIdAndName = selectData.map(item => ({
        ID: item.ID,
        Name: item.Name
      }));

      if (this.multiple) {
        const len = this.targetSelectIdAndName.length;
        const maxLen = this.shopList.reduce((result, item) => {
          return result.concat(item.List);
        }, []).length;

        if (len > 0 && len < maxLen) {
          this.isIndeterminate = true;
        } else {
          this.isIndeterminate = false;
        }
      }
    },

    initData() {
      const shopListData = _.cloneDeep(this.list);
      shopListData.forEach(item => {
        item.List.forEach(item2 => {
          item2.Selected = this.data.some(item3 => item3 == item2.ID);
        });
        item.Selected = item.List.every(item2 => item2.Selected);
      });
      this.shopList = shopListData;
    },

    handleCloseSearch() {
      this.showSearchBox = false;
      this.filterList = [];
    },

    handleSearch() {
      this.showSearchBox = true;
      if (this.keyWords) {
        this.filterList = this.shopList
          .reduce((result, item) => {
            return result.concat(item.List);
          }, [])
          .filter(item => {
            return !!item.Name && item.Name.toLowerCase().includes(this.keyWords.toLowerCase());
          });
      } else {
        this.filterList = [];
      }
    },

    handleFilterItemChange(e) {
      const { ID, CommercialTypeID } = e;
      const targetItem = this.shopList.find(item => item.CommercialTypeID == CommercialTypeID);
      if (targetItem) {
        if (this.multiple) {
          targetItem.Selected = targetItem.List.every(item => item.Selected);
          this.checkAll = this.shopList.every(item => item.Selected);
        } else {
          this.shopList.forEach(item => {
            item.List.forEach(item2 => {
              if (item2.ID !== ID) {
                item2.Selected = false;
              } else if (item2.Selected) {
                this.$emit("single-select", this.mallId);
              }
            });
          });
        }
      }
    },

    handleSubItemChange(val, item) {
      const isSelected = val;
      item.List.forEach(subItem => {
        subItem.Selected = isSelected;
      });
      this.checkAll = this.shopList.every(item => item.Selected);
    },

    handleItemClick(curItem, parentItem) {
      if (this.multiple) {
        curItem.Selected = !curItem.Selected;
        parentItem.Selected = parentItem.List.every(item => item.Selected);
        this.checkAll = this.shopList.every(item => item.Selected);
      } else {
        this.shopList.forEach(item => {
          item.List.forEach(item2 => {
            if (item2.ID === curItem.ID) {
              curItem.Selected = !curItem.Selected;
              if (curItem.Selected) {
                this.$emit("single-select", this.mallId);
              }
            } else {
              item2.Selected = false;
            }
          });
        });
      }
    },

    handleCheckAllChange(val) {
      const isSelected = val;
      this.isIndeterminate = false;
      this.shopList.forEach(item => {
        item.Selected = isSelected;
        item.List.forEach(item2 => {
          item2.Selected = isSelected;
        });
      });
    },

    async getData(mallId) {
      this.isLoading = true;
      try {
        // 模拟API调用 - 实际项目中需要替换为真实的getShopList API
        const res = await getShopList({
          mallId,
          status: this.status
        });
        if (res.m === 1 && res.d?.bizCode === 1) {
          const result = res.d.data || [];
          const listData = [];

          result.forEach(item => {
            const {
              id: ID,
              name: Name,
              commercialTypeId: CommercialTypeID,
              commercialTypeName: CommercialTypeName
            } = _.cloneDeep(item);

            const isSave = listData.some(item2 => item2.CommercialTypeID == CommercialTypeID);

            if (!isSave) {
              const newItem = {
                CommercialTypeID,
                CommercialTypeName,
                Selected: false,
                List: [
                  {
                    ID,
                    Name: this.isGroupProject ? `${Name}(${mallId})` : Name,
                    CommercialTypeID,
                    CommercialTypeName,
                    Selected: false
                  }
                ]
              };
              listData.push(newItem);
            } else {
              const filterItem = listData.find(item2 => item2.CommercialTypeID == CommercialTypeID);
              if (filterItem) {
                filterItem.List.push({
                  ID,
                  Name: this.isGroupProject ? `${Name}(${mallId})` : Name,
                  CommercialTypeID,
                  CommercialTypeName,
                  Selected: false
                });
              }
            }
          });

          this.list = listData;
          this.initData();
        }
      } catch (error) {
        console.error("获取商户列表失败", error);
      }
      this.isLoading = false;
    },

    handleClickOutside(e) {
      if (this.$refs.filterResult?.contains(e.target)) return;
      this.showSearchBox = false;
      this.filterList = [];
    },

    resetSelectData() {
      this.targetSelectIdAndName = [];
      this.filterList = [];
      this.keyWords = "";
      this.checkAll = false;
      this.initData();
    },

    getSelectData() {
      return this.targetSelectIdAndName;
    }
  },
  computed: {
    isGroupProject() {
      // 从全局store获取是否为集团项目
      return this.$store.getters.isGroupProject || false;
    }
  }
};
</script>

<style lang="scss" scoped>
.s-search-control {
  position: relative;
  display: inline-block;
  width: 405px;
  max-width: 100%;
  margin: 0 auto;
}

.result-inner {
  position: absolute;
  top: 100%;
  left: 0;
  right: 0;
  background: white;
  border: 1px solid #dcdfe6;
  border-radius: 4px;
  box-shadow: 0 2px 12px 0 rgba(0, 0, 0, 0.1);
  z-index: 1000;
}

.result-list {
  padding: 8px 0;
}

.check-business-item {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: 8px 16px;

  &:hover {
    background-color: #f5f7fa;
  }
}

.label {
  flex: 1;
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
}

.check-box {
  margin-left: 8px;
}

.close-btn {
  padding: 8px 16px;
  text-align: center;
  border-top: 1px solid #ebeef5;
  cursor: pointer;
  color: #409eff;

  &:hover {
    background-color: #f5f7fa;
  }
}

.nodata-tips {
  text-align: center;
  color: #909399;
  padding: 16px;
  margin: 0;
}

.s-search {
  margin-bottom: 16px;
}

.s-all {
  padding: 8px 0;
}

.s-result {
  padding: 16px 0;
}

.s-sub-group {
  list-style: none;
  padding: 0;
  display: flex;
  flex-wrap: wrap;
  padding: 20px 0;
  margin: 0;
  gap: 8px;
}

.s-item {
  width: 139px;
  padding: 6px 12px;
  border: 1px solid #dcdfe6;
  border-radius: 4px;
  cursor: pointer;
  transition: all 0.2s;
  font-size: 14px;
  text-overflow: ellipsis;
  overflow: hidden;
  white-space: nowrap;
  text-align: center;
  &:hover {
    border-color: #409eff;
    background-color: #f0f9ff;
  }

  &--active {
    border-color: #409eff;
    background-color: #ecf5ff;
    color: #409eff;
  }
}
</style>
