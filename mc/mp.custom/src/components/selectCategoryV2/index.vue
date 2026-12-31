<template>
  <el-dialog
    :v-bind:value="value"
    width="80%"
    title="选择业态"
    :visible.sync="dialogVisible"
    @close="btnCancel"
  >
    <div class="content">
      <div class="itemContent">
        <el-checkbox-group v-model="checkedIds">
          <el-tooltip
            class="item"
            v-for="item in data2"
            :key="item.Name"
            effect="dark"
            :content="item.Name"
            placement="top-start"
          >
            <el-checkbox-button
              :class="{ disabled: item.disabled }"
              @change="itemChecked(item)"
              :label="item.ID"
              :value="item.ID"
              :disabled="item.disabled"
              class="el-checkbox-button"
              >{{ item.Name }}【{{item.ID}}】
            </el-checkbox-button>
          </el-tooltip>
        </el-checkbox-group>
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
      data2: [],
      data: [],
      dialogVisible: true,
      selectData: this.value,
      filterData: this.filterValue,
      // 选中项ID列表，用于checkbox-group控制选中态
      checkedIds:this.value
    };
  },
  props: ["value", "filterValue"],
  watch: {
    // value() {
    //   let that = this;
    //   this.selectData = that.value;
    //   this.initdata(() => {
    //     // 处理过滤逻辑 - 现在只处理一级业态
    //     that.filterData.forEach(x => {
    //       that.data2 = that.data2.filter(item => item.ID != x.ID);
    //     });

    //     // 设置已选择的业态
    //     that.selectData.forEach(x => {
    //       that.data2
    //         .filter(item => item.ID == x.ID)
    //         .forEach(item => {
    //           item.checked = true;
    //         });
    //     });
    //   });
    // },
    // filterValue() {
    //   let that = this;
    //   this.filterData = this.filterValue;
    //   this.initdata(() => {
    //     // 处理过滤逻辑 - 现在只处理一级业态
    //     that.filterData.forEach(x => {
    //       that.data2 = that.data2.filter(item => item.ID != x.ID);
    //     });

    //     // 设置已选择的业态
    //     that.selectData.forEach(x => {
    //       that.data2
    //         .filter(item => item.ID == x.ID)
    //         .forEach(item => {
    //           item.checked = true;
    //         });
    //     });
    //   });
    // }
  },
  methods: {
    itemChecked(v1) {
      // console.info(this.data2)
      // // 移除禁用逻辑，让checkbox正常工作
      // // v1.disabled=v1.checked
      // // 一级业态选择逻辑
      // console.log("一级业态选择:", v1.Name, v1.checked);
    },
    btnCancel() {
      this.$emit("Close");
    },
    btnOk() {
      // 根据checkedIds确定选中的一级业态
      this.selectData = this.data2.filter(x => this.checkedIds.includes(x.ID));
      console.log("选择:",this.selectData);
      this.$emit("OK", this.selectData);
    },
    initdata(callback) {
      getMallCategoryListV2({}).then(response => {
        var dataRes = response.d.data || [];
        this.data2 =
          dataRes.filter(x => {
            return x.ParentID == 0;
          }) || [];

        // 只为一级业态添加checked和disabled属性
        this.data2.forEach(item => {
          item.checked = false;
          item.disabled = false;
        });

        // 根据传入的初始值恢复选中态
        // this.checkedIds = (this.selectData || []);
        //  console.log("选中:", this.checkedIds );
        // console.log("一级业态数据:", this.data2);

        // 清空二级业态数据
        this.data = [];

        if (callback) {
          callback();
        }
      });
    }
  },
  mounted: function () {
    let that = this;
    this.dialogVisible = true;

    this.initdata(() => {
      console.log("================");
      console.log( that.selectData); console.log( that.filterData);
      // 处理过滤逻辑 - 现在只处理一级业态
      that.filterData.forEach(x => {
        that.data2 = that.data2.filter(item => item.ID != x);
      });
        
      // 设置已选择的业态
      that.selectData.forEach(x => {
        that.data2
          .filter(item => item.ID == x)
          .forEach(item => {
            console.log(item);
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

.itemContent {
  margin: 10px 2%;
}
</style>>
