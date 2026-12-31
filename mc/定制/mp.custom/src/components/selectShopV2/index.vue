<template>
  <el-dialog
    :v-bind:value="value"
    width="80%"
    title="选择商户"
    :visible.sync="dialogVisible"
    @close="btnCancel"
  >
    <div class="content">
      <div class="header">
        <el-checkbox v-model="checkedAll" class="checkedAll" @change="CheckAll"
          >全部商户</el-checkbox
        >
        <el-select
          clearable
          v-model="Searchkey"
          @change="Searchkeychange"
          class="Searchkey"
          filterable
          placeholder="搜索选择商户"
        >
          <el-option
            v-for="(item, index) in data"
            :key="index"
            :label="item.name"
            :value="item"
          ></el-option>
        </el-select>
      </div>
      <div class="shopContent" :if="item.id" v-for="(item, index) in data2" :key="index">
        <el-checkbox @change="typeChange(item.checkedAll, item.id)" v-model="item.checkedAll">{{
          item.name
        }}</el-checkbox>
        <br />

        <el-tooltip
          class="item"
          v-for="subitem in data.filter(x => {
            return x.typeID == item.id;
          })"
          :key="subitem.id"
          effect="dark"
          :content="subitem.name"
          placement="top-start"
        >
          <el-checkbox-button
            @change="subitemChecked(subitem)"
            v-model="subitem.checked"
            class="el-checkbox-button"
            >{{ subitem.name }}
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
import { GetShops } from "@/api/shjl-api";
export default {
  name: "select-shop",
  data() {
    return {
      Searchkey: "",
      checkedAll: false,
      data2: [],
      data: [],
      dialogVisible: true,
      selectShop: this.value,
      filterData: this.filterValue
    };
  },
  props: ["value", "filterValue"],
  watch: {
    value() {
      let that = this;
      this.selectShop = that.value;
      this.initdata(() => {
        that.filterData.forEach(x => {
          var index = that.data.findIndex(item => item.id == x.id);
          if (index > -1) {
            that.data.splice(index, 1);
          }
        });
        that.selectShop.forEach(x => {
          that.data
            .filter(item => item.id == x.id)
            .forEach(item => {
              item.checked = true;
            });
        });
        that.data2.forEach(x => {
          if (
            that.data.filter(k => k.typeID == x.id && k.checked).length ==
            that.data.filter(k => k.typeID == x.id).length
          ) {
            x.checkedAll = true;
          }
        });
        if (that.data2.length == that.data2.filter(x => x.checkedAll).length) {
          that.checkedAll = true;
        }
      });
    },
    filterValue() {
      let that = this;
      this.filterData = that.filterValue;
      this.initdata(() => {
        that.filterData.forEach(x => {
          var index = that.data.findIndex(item => item.id == x.id);
          if (index > -1) {
            that.data.splice(index, 1);
          }
        });
        that.selectShop.forEach(x => {
          that.data
            .filter(item => item.id == x.id)
            .forEach(item => {
              item.checked = true;
            });
        });
        that.data2.forEach(x => {
          if (
            that.data.filter(k => k.typeID == x.id && k.checked).length ==
            that.data.filter(k => k.typeID == x.id).length
          ) {
            x.checkedAll = true;
          }
        });
        if (that.data2.length == that.data2.filter(x => x.checkedAll).length) {
          that.checkedAll = true;
        }
      });
    }
  },
  methods: {
    subitemChecked(v1) {
      if (
        this.data.filter(x => x.TypeID == v1.TypeID).length ==
        this.data.filter(x => x.TypeID == v1.TypeID && x.checked).length
      ) {
        this.data2
          .filter(x => x.id == v1.TypeID)
          .forEach(x => {
            x.checkedAll = v1.checked;
          });
      } else {
        this.data2
          .filter(x => x.id == v1.TypeID)
          .forEach(x => {
            x.checkedAll = false;
          });
      }
    },
    btnCancel() {
      this.$emit("Close");
    },
    btnOk() {
      this.data
        .filter(x => x.checked)
        .forEach(x => {
          if (this.selectShop.filter(k => k.id == x.id).length == 0) {
            this.selectShop.push(x);
          }
        });
      this.selectShop = this.data.filter(x => x.checked);
      this.$emit("OK", this.selectShop);
    },
    initdata(callback) {
      GetShops({}).then(response => {
        this.data2 = response.data.data2;
        response.data.data.forEach(item => {
          item.checked = false;
        });
        this.data = response.data.data;
        if (callback) {
          callback();
        }
      });
    },
    typeChange(checkedAll, typeId) {
      this.data
        .filter(x => {
          return x.typeID == typeId;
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
      debugger;
      that.filterData.forEach(x => {
        var index = that.data.findIndex(item => item.id == x.id);
        console.log(index, "324234");
        if (index > -1) {
          that.data.splice(index, 1);
        }
      });
      that.selectShop.forEach(x => {
        that.data
          .filter(item => item.id == x.id)
          .forEach(item => {
            item.checked = true;
          });
      });
      that.data2.forEach(x => {
        if (
          that.data.filter(k => k.typeID == x.id && k.checked).length ==
          that.data.filter(k => k.typeID == x.id).length
        ) {
          x.checkedAll = true;
        }
      });
      if (that.data2.length == that.data2.filter(x => x.checkedAll).length) {
        that.checkedAll = true;
      }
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
  width: 100px;
  display: inline-block;
  border: 1px solid #dcdfe6;
}

.Searchkey {
  margin-left: 30%;
  width: 300px;
}

.shopContent {
  margin: 2.5%;
}

.checkedAll {
  margin-left: 2%;
}

.header {
  margin-top: 30px;
}

.el-dialog__header {
  width: 100%;
}
</style>
