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
          <i> {{ selectAllNum }} </i>个字段
        </span>
      </div>
      <div class="s-search">
        <div class="s-all">
          <el-checkbox
            v-if="fieldList.length"
            v-model="checkAll"
            :indeterminate="isIndeterminate"
            @change="selectAllHandle"
          >
            全部字段
          </el-checkbox>
        </div>
      </div>
      <div class="s-result" style="height: 53vh:overflow-y:auto;">
        <ul class="s-sub-group">
          <li
            v-for="field in fieldList"
            :key="field.id"
            class="s-item"
            :class="{ 's-item--active': field.selected }"
            :title="field.name"
            @click="shopClickHandle(field)"
          >
            {{ field.name }}
          </li>
        </ul>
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
      default: "字段名称"
    },
    multiple: {
      type: [String, Number],
      default: 1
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
      fieldList: [],
      filterList: [],
      dialogVisible: false,
      checkAll: false,
      isIndeterminate: false,
      showSearchBox: false,
      form: {
        multiple: "1"
      },
      rules: {
        
      }
    };
  },
  computed: {
    selectAllNum() {
      const selectData = this.fieldList.filter(item => item.selected);

      return selectData.length;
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
      let { multiple } = this;
      if (!isEdit) {
        multiple = 1;
      }

      let fieldList = _.cloneDeep(alldata);

      if (isRemoveSelected && selectedids.length) {
        fieldList.forEach(item => {
          item.shops = item.shops.filter(shop => !selectedids.includes(shop.id));
        });
        fieldList = fieldList.filter(item => item.shops.length);
      }

      this.isIndeterminate = !!activeids.length;

      fieldList.forEach(item => {
        item.selected = activeids.some(activeid => activeid == item.id);
      });

      this.fieldList = fieldList;
      this.form.multiple = multiple || 1;
    },
    handleCloseSearch() {
      this.showSearchBox = false;
      this.filterList = [];
    },
    handleSearch() {
      this.showSearchBox = this.keyWords !== "";
      this.filterList = this.fieldList
        .reduce((result, item) => {
          return result.concat(item.shops);
        }, [])
        .filter(item => {
          return item.name.match(new RegExp(this.keyWords, "gi"));
        });
    },
    show(isEdit) {
      this.dialogVisible = !this.dialogVisible;
      this.$nextTick(() => {
        this.initData(isEdit);
      });
    },
   
    shopClickHandle(cur) {
      cur.selected = !cur.selected;
      this.checkAll = this.fieldList.every(item => item.selected);
      this.isIndeterminate = this.checkAll
        ? false
        : this.fieldList.some(item => item.selected);
    },
    selectAllHandle(checked) {
      this.fieldList.forEach(item => {
        item.selected = checked;
      });
      this.isIndeterminate = false;
    },
    cancelHandle() {
      this.keyWords = "";
      this.form.multiple = "";
      this.dialogVisible = !this.dialogVisible;
    },
    confirmHandle() {
      const selecteddata = this.fieldList.filter(item => item.selected);

      // if (selecteddata.length === 0) {
      //   this.$message.error("至少选择一个字段");
      //   return;
      // }

      const selectedids = selecteddata.map(item => item.id);
      const selectednames = selecteddata.map(item => item.name);
      const { multiple } = this.form;

      this.$emit("select", { selectedids, selectednames, selecteddata, multiple });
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
