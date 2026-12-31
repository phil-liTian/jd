<template>
  <div>
    <div class="bg-layout">
      <div class="s-title">
        <span class="mall-name">项目名称</span>
        <span class="select-num"
          >已选择<i>{{ totalSelectNum }}</i
          >家商户</span
        >
      </div>
      <div class="s-search">
        <div class="s-all">
          <el-checkbox
            :indeterminate="isIndeterminate"
            v-model="checkAll"
            @change="handleCheckAllChange"
            >全部商户</el-checkbox
          >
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
                    <el-checkbox
                      v-model="item.Selected"
                      @change="handleFilterItemChange(item.CommercialTypeID)"
                    ></el-checkbox>
                  </div>
                </div>
              </div>
            </myScroll>
            <div class="close-btn" @click="handleCloseSearch">关闭</div>
          </div>
        </div>
      </div>
      <myScroll class="s-result" style="height: 70vh;">
        <div v-for="item in shopList" :key="item.CommercialTypeID">
          <el-checkbox
            :label="item.CommercialTypeName"
            v-model="item.Selected"
            @change="handleSubItemChange($event, item)"
          ></el-checkbox>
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
      </myScroll>
      <div class="dialog-footer">
        <span slot="footer" class="dialog-footer">
          <el-button type="danger" @click="handleClear" v-if="showDeleteBtn" icon="el-icon-delete" plain
            >删 除</el-button
          >
          <el-button v-if="showCancelBtn" @click="handleCancel">取 消</el-button>
          <el-button type="primary" @click="handleConfirm" v-if="showConfirmBtn">确 定</el-button>
        </span>
      </div>
    </div>
  </div>
</template>

<script>
import { getShopList } from "@/api/pay";
export default {
  props: {
    title: {
      type: String,
      default: "适用商户选择"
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
  },
  data() {
    return {
      keyWords: "",
      list: [],
      shopList: [],
      filterList: [],
      targetSelectId: [],
      targetSelectIdAndName: [],
      dialogVisible: false,
      checkAll: false,
      isIndeterminate: true,
      showSearchBox: false
    };
  },
  created() {
    this.getShopData();
    document.addEventListener("click", e => {
      if (this.$refs.filterResult && !this.$refs.filterResult.contains(e.target))
        this.showSearchBox = false;
    });
  },
  computed: {
    totalSelectNum() {
      let len;
      let selectData = this.shopList
        .reduce((result, item) => {
          return result.concat(item.List);
        }, [])
        .filter(item => item.Selected);

      this.targetSelectId = selectData.map(item => item.ID);
      this.targetSelectIdAndName = selectData.map(item => {
        return {
          ID: item.ID,
          Name: item.Name
        };
      });

      len = this.targetSelectId.length;
      if (len > 0 && len < this.shopList.length) {
        this.isIndeterminate = true;
      } else {
        this.isIndeterminate = false;
      }
      return len;
    }
  },
  methods: {
    initData() {
      let shopList = _.cloneDeep(this.list);
      shopList.forEach(item => {
        item.List.forEach(item2 => {
          item2.Selected = this.data.some(item3 => item3 == item2.ID);
        });
        item.Selected = item.List.every(item2 => item2.Selected);
      });
      this.shopList = shopList;
    },
    handleCloseSearch() {
      this.showSearchBox = false;
      this.filterList = [];
    },
    handleSearch() {
      this.showSearchBox = this.keyWords !== "";
      this.filterList = this.shopList
        .reduce((result, item) => {
          return result.concat(item.List);
        }, [])
        .filter(item => {
          return !!item.Name && item.Name.match(new RegExp(this.keyWords, "gi"));
        });
    },
    handleFilterItemChange(typeId) {
      let item = this.shopList.find(item => item.CommercialTypeID == typeId);
      item.Selected = item.List.every(item => item.Selected);
      this.checkAll = this.shopList.every(item => item.Selected);
    },
    handleSubItemChange(val, item) {
      item.List.forEach(item => {
        item.Selected = val;
      });
      this.checkAll = this.shopList.every(item => item.Selected);
    },
    handleItemClick(curItem, parentItem) {
      curItem.Selected = !curItem.Selected;
      parentItem.Selected = parentItem.List.every(item => item.Selected);
      this.checkAll = this.shopList.every(item => item.Selected);
    },
    handleCheckAllChange(val) {
      this.isIndeterminate = false;
      this.shopList.forEach(item => {
        item.Selected = val;
        item.List.forEach(item2 => {
          item2.Selected = val;
        });
      });
    },
    handleCancel() {
      this.keyWords = "";
      this.$emit("select", { operationType: 'cancel', data: [] });
      this.$emit("select-info", { operationType: 'cancel', data: [] });
    },
    handleClear() {
      this.keyWords = "";
      this.$emit("select", { operationType: 'delete', data: [] });
      this.$emit("select-info", { operationType: 'delete', data: [] });
    },
    handleConfirm() {
      this.keyWords = "";
      this.$emit("select", { operationType: 'confirm', data: this.targetSelectId });
      this.$emit("select-info", {operationType: 'confirm', data: this.targetSelectIdAndName});
    },
    async getShopData() {
      if (!this.mid) return;
      let res = await getShopList({
        mallId: this.mid,
        status: this.status
      });
      if (res.m == 1) {
        if (res.d && res.d.bizCode && res.d.data) {
          let result = res.d.data || [];
          let list = [];
          result.forEach(item => {
            let {
              id: ID,
              name: Name,
              commercialTypeId: CommercialTypeID,
              commercialTypeName: CommercialTypeName
            } = _.cloneDeep(item);
            let isSave = list.some(item2 => item2.CommercialTypeID == CommercialTypeID);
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
              list.push(newItem);
            } else {
              let filterItem = list.find(item2 => item2.CommercialTypeID == CommercialTypeID);
              filterItem.List.push({
                ID,
                Name,
                CommercialTypeID,
                CommercialTypeName
              });
            }
          });
          this.list = list;
          this.initData();
        }
      }
    }
  }
};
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
