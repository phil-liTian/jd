<template>
  <el-dialog
    title="适用业态选择"
    width="1000px"
    :visible.sync="show"
    destroy-on-close
    :before-close="beforeClose"
  >
    <div class="format-box">
      <div class="search">
        <el-input v-model="searchVal" placeholder="搜索选择业态" @input="filterList" />
      </div>
      <div class="content">
        <el-checkbox v-model="checkAll">全选</el-checkbox>
        <div class="list" v-for="item in tagList" :key="item.id">
          <div class="item-title">
            <el-checkbox v-model="item.itemAll" @change="v => itemAllChange(v, item)">
              {{ item.name }}
            </el-checkbox>
          </div>
          <div class="item-child-list">
            <div
              :class="[
                'child-tag',
                child.isSelected && 'selected',
                child.bizStatus !== 1 && 'disabled'
              ]"
              v-for="child in item.categorySimpleList"
              :key="child.id"
              @click="addData(child, item)"
            >
              {{ child.name }}
            </div>
          </div>
        </div>
      </div>
    </div>
    <span slot="footer" class="dialog-footer">
      <el-button @click="close">取 消</el-button>
      <el-button type="primary" @click="ok">确 定</el-button>
    </span>
  </el-dialog>
</template>
<script>
import { debounce } from "@/utils";
export default {
  data() {
    return {
      searchVal: "",
      rowList: Object.freeze([]),
      tagList: []
    };
  },
  props: {
    show: {
      type: Boolean,
      default: false
    },
    list: {
      type: Array,
      default: () => []
    },
    selectIds: {
      type: Object,
      default: () => ({})
    }
  },

  watch: {
    show(v) {
      if (v) {
        this.rowList = JSON.parse(JSON.stringify(this.list));
        this.tagList = this.rowList;
      }
    }
  },
  computed: {
    disabledItemAll() {
      return item => {
        let isDisabled = true;
        item.categorySimpleList.forEach(i => {
          if ((i.bizStatus == 1 && !i.isSelected) || this.selectIds[i.id]) {
            isDisabled = false;
          }
        });
        item.disabled = isDisabled;
        return isDisabled;
      };
    },
    disabledAll() {
      if (!this.rowList || this.rowList.length === 0) return true;
      return this.rowList.every(i => i.disabled === true);
    },
    checkAll: {
      get() {
        if (!this.rowList || this.rowList.length === 0) return false;
        return this.rowList.every(i => i.itemAll);
      },
      set(v) {
        this.rowList.forEach(item => {
          const selectable = item.categorySimpleList.filter(c => c.bizStatus == 1);
          selectable.forEach(child => {
            child.isSelected = v;
          });
          item.itemAll = v;
        });
      }
    }
  },
  methods: {
    itemAllChange(v, item) {
      item.categorySimpleList.forEach(child => {
        if (child.bizStatus !== 1) return;
        child.isSelected = v;
      });
    },
    ok() {
      this.$emit("ok", this.rowList);
      this.$emit("update:show", false);
    },
    close() {
      this.$emit("update:show", false);
    },
    addData(item, parent) {
      if (item.bizStatus !== 1) return;
      item.isSelected = !item.isSelected;
      const res = parent.categorySimpleList.filter(i => i.bizStatus == 1);
      if (res.length === 0) return (parent.itemAll = false);
      parent.itemAll = res.every(i => i.isSelected);
    },
    filterList: debounce(function (v) {
      const obj = {};
      this.tagList.forEach(item => {
        item.categorySimpleList.forEach(child => {
          obj[child.id] = child;
        });
      });
      this.rowList.forEach(item => {
        let allcount = 0;
        let currentCount = 0;
        item.categorySimpleList.forEach(child => {
          if (child.bizStatus === 1) {
            allcount++;
          }
          if (obj[child.id]) {
            child.isSelected = obj[child.id].isSelected;
          }
          child.isSelected && currentCount++;
        });
        item.itemAll = allcount === currentCount && allcount !== 0;
      });
      if (!v) {
        this.tagList = this.rowList;
        return;
      }
      const list = JSON.parse(JSON.stringify(this.rowList));
      this.tagList = list.filter(item => {
        item.categorySimpleList = item.categorySimpleList.filter(child => {
          return child.name.indexOf(v) >= 0;
        });
        return item.categorySimpleList.length > 0;
      });
      console.log(this.tagList, "this.tagList");
    }, 300),
    beforeClose() {
      this.tagList = [];
      this.searchVal = "";
      this.$emit("update:show", false);
    }
  },
  mounted() {}
};
</script>
<style lang="scss" scoped>
::v-deep .el-input {
  width: 400px;
}
.format-box {
  .search {
    display: flex;
    justify-content: center;
  }
  .content {
    max-height: 400px;
    overflow-y: auto;
    .list {
      .item-title {
        margin-left: 10px;
        margin-top: 10px;
      }
      .item-child-list {
        margin-left: 30px;
        margin-top: 10px;
        display: flex;
        gap: 10px;
        flex-wrap: wrap;
        .child-tag {
          padding: 8px 25px;
          text-align: center;
          border: 1px solid;
          cursor: pointer;
        }
        // .child-tag:hover {
        //   background-color: #dbf2fd;
        //   border-color: #1890ff;
        //   color: #409eff;
        // }
        .disabled {
          background-color: #f7f7f7;
          color: #aeaeae;
          border: 0px;
        }
        .selected {
          border-color: #1890ff;
          color: #409eff;
          background-color: #dbf2fd;
        }
      }
    }
  }
}
</style>
