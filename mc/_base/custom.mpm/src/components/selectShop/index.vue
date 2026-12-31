<template>
  <el-dialog v-bind:value="value" :visible.sync="value.dialogVisible" width="80%" title="选择商户">
    <div class="content">
      <div class="header">
        <el-checkbox v-model="checkedAll" class="checkedAll" @change="CheckAll">全部商户</el-checkbox>
        <el-select clearable v-model="Searchkey" @change="Searchkeychange" class="Searchkey" filterable
          placeholder="搜索选择商户">
          <el-option v-for="(item, index) in data" :key="index" :label="item.name" :value="item"></el-option>
        </el-select>
      </div>
      <div class="shopContent" v-if="item.id" v-for="(item, index) in data2" :key="index">
        <el-checkbox @change="typeChange(item.checkedAll, item.id)" v-model="item.checkedAll">{{
          item.name
        }}</el-checkbox>
        <br />

        <el-tooltip class="item" v-for="subitem in data.filter(x => {
          return x.typeID == item.id;
        })" :key="subitem.id" effect="dark" :content="subitem.name" placement="top-start">
          <el-checkbox-button @change="subitemChecked(subitem)" v-model="subitem.checked" class="el-checkbox-button">{{
            subitem.name }}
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
import { GetShops } from "@/api/point-api";
export default {
  name: "select-shop",
  data() {
    return {
      Searchkey: "",
      checkedAll: false,
      data2: [],
      data: []
    };
  },
  props: ["value"],
  computed: {
    dialogVisible() {
      return this.value.dialogVisible;
    }
  },
  watch: {
    value: {
      handler(newVal) {
        if (newVal.dialogVisible) {
          // 先重置所有选中状态
          this.checkedAll = false;
          this.data.forEach(item => {
            item.checked = false;
          });
          this.data2.forEach(x => {
            x.checkedAll = false;
          });
          
          // 重新获取数据并设置选中状态
          this.initdata(() => {
            // 设置新的选中状态
            newVal.SelectShop.forEach(x => {
              this.data
                .filter(item => item.id == x.ID)
                .forEach(item => {
                  item.checked = true;
                });
            });
            
            // 更新分类的全选状态
            this.data2.forEach(x => {
              if (
                this.data.filter(k => k.typeID == x.id && k.checked).length ==
                this.data.filter(k => k.typeID == x.id).length
              ) {
                x.checkedAll = true;
              }
            });
            
            // 更新全局全选状态
            if (this.data2.length == this.data2.filter(x => x.checkedAll).length) {
              this.checkedAll = true;
            }
          });
        }
      },
      deep: true
    }
  },
  methods: {
    subitemChecked(v1) {
      if (
        this.data.filter(x => x.typeID == v1.typeID).length ==
        this.data.filter(x => x.typeID == v1.typeID && x.checked).length
      ) {
        this.data2
          .filter(x => x.id == v1.typeID)
          .forEach(x => {
            x.checkedAll = v1.checked;
          });
      } else {
        this.data2
          .filter(x => x.id == v1.typeID)
          .forEach(x => {
            x.checkedAll = false;
          });
      }
    },
    btnCancel() {
      this.value.dialogVisible = false;
      this.$emit("Close");
    },
    btnOk() {
      this.data
        .filter(x => x.checked)
        .forEach(x => {
          console.info(this.value.SelectShop);
          if (this.value.SelectShop.filter(k => k.id == x.id).length == 0) {
            this.value.SelectShop.push(x);
          }
        });
      this.value.SelectShop = this.data.filter(x => x.checked);
      //增加typeName
      this.data2.forEach(x => {
        this.value.SelectShop
          .filter(item => item.typeID == x.id)
          .forEach(item => {
            item.typeName = x.name;
          });
      });


      this.$emit("OK");
      this.btnCancel();
    },
    initdata(callback) {
      GetShops({}).then(response => {
        this.data2 = response.d.data2;
        response.d.data.forEach(item => {
          item.checked = false;
        });
        this.data = response.d.data;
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
      this.Searchkey = v1.name
    }
  },
  mounted: function () { }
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
</style>>
