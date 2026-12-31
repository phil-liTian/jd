<template>
  <el-dialog
    :v-bind:value="value"
    width="80%"
    title="选择业态"
    :visible.sync="dialogVisible"
    @close="btnCancel"
  >
    <div class="content">
      <div class="header">
        <el-checkbox v-model="checkedAll" class="checkedAll" @change="CheckAll"
          >全部业态</el-checkbox
        >
        <el-select
          clearable
          v-model="Searchkey"
          @change="Searchkeychange"
          class="Searchkey"
          filterable
          placeholder="搜索选择业态"
        >
          <el-option
            v-for="(item, index) in data"
            :key="index"
            :label="item.Name"
            :value="item"
          ></el-option>
        </el-select>
      </div>
      <div class="itemContent" :if="item.ID" v-for="(item, index) in data2" :key="index">
        <span>{{ item.Name }}</span>
        <br />

        <el-tooltip
          class="item"
          v-for="subitem in data.filter(x => {
            return x.ParentID == item.ID;
          })"
          :key="subitem.ID"
          effect="dark"
          :content="subitem.Name"
          placement="top-start"
        >
          <el-checkbox-button
            :class="{ disabled: subitem.disabled }"
            @change="subitemChecked(subitem)"
            v-model="subitem.checked"
            class="el-checkbox-button"
            >{{ subitem.Name }}
          </el-checkbox-button>
        </el-tooltip>
      </div>
    </div>
    <span slot="footer" class="dialog-title">
      <el-button @click="btnCancel">取 消</el-button>
      <el-button type="primary" @click="btnOk">确 定</el-button>
    </span>
  </el-dialog>
</template>

<script>
import { getMallCategoryListV2 } from "@/api/common";
export default {
  name: "select-category",
  data() {
    return {
      Searchkey: "",
      checkedAll: false,
      data2: [],
      data: [],
      dialogVisible: true,
      selectData: this.value,
      filterData: this.filterValue
    };
  },
  props: ["value", "filterValue"],
  watch: {
    value() {
      let that = this;
      this.selectData = that.value;
      this.initdata(() => {
        that.filterData.forEach(x => {
          if (x.ID == 0) {
            that.data = that.data.filter(item => item.ParentID != x.ParentID);
            that.data2 = this.data2.filter(item => item.ID != x.ParentID);
          } else {
            that.data = that.data.filter(item => item.ID != x.ID);
            if (that.data.filter(item => item.ParentID == x.ParentID).length == 1) {
              that.data = that.data.filter(item => item.ParentID != x.ParentID);
              that.data2 = this.data2.filter(item => item.ID != x.ParentID);
            }
          }
        });
        that.selectData.forEach(x => {
          that.data
            .filter(item => item.ID == x.ID && item.ParentID == x.ParentID)
            .forEach(item => {
              item.checked = true;
            });
        });
      });
    },
    filterValue() {
      let that = this;
      this.filterData = this.filterValue;
      this.initdata(() => {
        that.filterData.forEach(x => {
          if (x.ID == 0) {
            that.data = that.data.filter(item => item.ParentID != x.ParentID);
            that.data2 = this.data2.filter(item => item.ID != x.ParentID);
          } else {
            that.data = that.data.filter(item => item.ID != x.ID);
            if (that.data.filter(item => item.ParentID == x.ParentID).length == 1) {
              that.data = that.data.filter(item => item.ParentID != x.ParentID);
              that.data2 = this.data2.filter(item => item.ID != x.ParentID);
            }
          }
        });
        that.selectData.forEach(x => {
          that.data
            .filter(item => item.ID == x.ID && item.ParentID == x.ParentID)
            .forEach(item => {
              item.checked = true;
            });
        });
      });
    }
  },
  methods: {
    subitemChecked(v1) {
      if (v1.ID == 0) {
        this.data
          .filter(x => x.ParentID == v1.ParentID && x.ID != 0)
          .forEach(x => {
            x.checked = false;
            x.disabled = v1.checked;
          });
      } else if (v1.disabled) {
        return;
      }
    },
    btnCancel() {
      this.$emit("Close");
    },
    btnOk() {
      this.selectData = this.data.filter(x => x.checked);
      debugger;
      this.$emit("OK", this.selectData);
    },
    initdata(callback) {
      getMallCategoryListV2({}).then(response => {
        var dataRes = response.d.data || [];
        this.data2 =
          dataRes.filter(x => {
            return x.ParentID == 0;
          }) || [];
        var data =
          dataRes.filter(x => {
            return x.ParentID != 0;
          }) || [];
        console.log(this.data2);
        this.data2.forEach(x => {
          data.unshift({
            ParentID: x.ID,
            ParentName: x.Name,
            ID: 0,
            Name: `全部${x.Name}`
          });
        });
        console.log(data);
        data.forEach(item => {
          item.checked = false;
          item.disabled = false;
        });
        this.data = data;
        if (callback) {
          callback();
        }
      });
    },
    typeChange(checkedAll, parentID) {
      this.data
        .filter(x => {
          return x.ParentID == parentID;
        })
        .forEach(element => {
          element.checked = checkedAll;
        });
    },
    CheckAll(v1) {
      this.data2.forEach(x => (x.checkedAll = v1));
      this.data.forEach(x => (x.checked = v1));
    },
    Searchkeychange(v1) {
      v1.checked = true;
      this.Searchkey = v1.name;
    }
  },
  mounted: function () {
    let that = this;
    this.dialogVisible = true;
    this.initdata(() => {
      that.filterData.forEach(x => {
          if (x.ID == 0) {
            that.data = that.data.filter(item => item.ParentID != x.ParentID);
            that.data2 = this.data2.filter(item => item.ID != x.ParentID);
          } else {
            that.data = that.data.filter(item => item.ID != x.ID);
            if (that.data.filter(item => item.ParentID == x.ParentID).length == 1) {
              that.data = that.data.filter(item => item.ParentID != x.ParentID);
              that.data2 = this.data2.filter(item => item.ID != x.ParentID);
            }
          }
        });
      that.selectData.forEach(x => {
        that.data
          .filter(item => item.ID == x.ID && item.ParentID == x.ParentID)
          .forEach(item => {
            item.checked = true;
          });
      });
    });
  }
};
</script>
<style scoped>
.content {
  height: 600px;
  overflow-y: scroll;
}
.el-checkbox-button {
  margin: 20px 20px 20px 0;
}

.el-checkbox-button /deep/ .el-checkbox-button__inner {
  overflow: hidden;
  white-space: nowrap;
  text-overflow: ellipsis;
  width: 120px;
  display: inline-block;
  border: 1px solid #dcdfe6;
}
.el-checkbox-button.disabled /deep/ .el-checkbox-button__inner {
  background-color: #f2f2f2 !important;
}

.Searchkey {
  margin-left: 30%;
  width: 300px;
}

.itemContent {
  margin: 10px 2%;
}

.checkedAll {
  margin-left: 2%;
}

.header {
  margin-top: 10px;
}

.el-dialog__header {
  width: 100%;
}
</style>>
