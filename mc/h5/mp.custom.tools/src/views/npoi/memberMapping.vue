<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box" v-loading="areaLoading" element-loading-text="保存中...">
        <div class="mg-edit-box">
          <el-form ref="form" :model="form" label-width="130px" size="large">
            <el-row>
              <div class="mg-tit-bar-h2">
                <h2>会员信息表字段</h2>
              </div>
            </el-row>
            <el-row>
              <el-table :data="tableData" stripe style="width: 100%" height="600">
                <el-table-column prop="Field" label="字段" width="180"> </el-table-column>
                <el-table-column prop="FieldDes" label="字段描述" width="180"> </el-table-column>
                <el-table-column prop="IsNotNull" label="必填" width="180"> </el-table-column>
                <el-table-column prop="Info" label="说明"> </el-table-column>
                <el-table-column prop="Type" label="关联来源" width="180">
                  <template slot-scope="{ row }">
                    <el-select v-model="row.Type" placeholder="请选择" style="width: 90%">
                      <el-option
                        v-for="item in dataTypeList"
                        :key="item.Value"
                        :label="item.Name"
                        :value="item.Value"
                        :disabled="row.IsNotNull == '是' && item.Value == '0' ? true : false"
                      >
                      </el-option>
                    </el-select>
                  </template>
                </el-table-column>
                <el-table-column prop="ColumnNo" label="关联内容" width="180">
                  <template slot-scope="{ row }">
                    <el-input
                      v-show="row.Type == '1'"
                      v-model="row.FixedValue"
                      placeholder="请输入固定值"
                      clearable
                      style="width: 90%"
                    >
                    </el-input>
                    <el-select
                      v-show="row.Type == '2'"
                      v-model="row.ColumnNo"
                      placeholder="请选择"
                      style="width: 90%"
                    >
                      <el-option
                        v-for="item in tableFieldList"
                        :key="item.ColumnNo"
                        :label="item.ColumnDes"
                        :value="item.ColumnNo"
                      >
                      </el-option>
                    </el-select>
                  </template>
                </el-table-column>
              </el-table>
            </el-row>
            <el-row>
              <el-form-item>
                <el-button style="margin: 20px" type="primary" @click="onSubmit">保存</el-button>
                <el-button style="margin: 20px" @click="Cancel">返回</el-button>
              </el-form-item>
            </el-row>
          </el-form>
        </div>
      </div>
    </div>
  </div>
</template>


<script>
import { GetMemberMappingField, GetMemberExcelHeader, UpdateMemberMappingField } from "@/api/npoi";
export default {
  components: {},
  data() {
    return {
      form: {
        PID: 0
      },
      areaLoading: false,
      tableData: [],
      tableFieldList: [],
      dataTypeList: [
        {
          Value: "2",
          Name: "来自表"
        },
        {
          Value: "1",
          Name: "固定值"
        },
        {
          Value: "0",
          Name: "为空"
        }
      ]
    };
  },
  created() {},
  mounted() {
    this.form.PID = this.$route.query.id || "0";
    this.GetMemberMappingField(this.form.PID);
    this.GetMemberExcelHeader(this.form.PID);
  },
  methods: {
    GetMemberMappingField(pid) {
      GetMemberMappingField({ ID: pid }).then(response => {
        if (response.m == 1 && response.d != null) {
          this.tableData = response.d;
        }
      });
    },
    GetMemberExcelHeader(pid) {
      GetMemberExcelHeader({ ID: pid }).then(response => {
        if (response.m == 1 && response.d != null) {
          this.tableFieldList = response.d;
        }
      });
    },
    onSubmit() {
      debugger;
      var valid = true;
      var message = "";
      for (let index in this.tableData) {
        var element = this.tableData[index];
        if (element.IsNotNull == "是") {
          message = `保存失败，必填项${element.Field}不能为空`;
          if (element.Type == "") {
            valid = false;
            break;
          }
          if (element.Type == "1" && element.FixedValue == "") {
            valid = false;
            break;
          }
          if (element.Type == "2" && element.ColumnNo == "") {
            valid = false;
            break;
          }
        }
      }
      if (!valid) {
        this.$message({
          message: message,
          type: "error",
          duration: 1000
        });
        return;
      }
      this.areaLoading = true;

      var postData = this.tableData;
      console.log(postData);
      UpdateMemberMappingField({ ID:this.form.PID, MappingFileList: postData })
        .then(response => {
          this.areaLoading = false;
          if (response.m == 1 && response.d) {
            this.$message({
              message: "保存成功",
              type: "success",
              onClose: () => {
                this.$router.push("/npoi/operationSteps?id=" + this.form.PID);
              },
              duration: 700
            });
          }
        })
        .catch(error => {
          this.areaLoading = false;
        });
    },
    Cancel() {
      this.$router.go(-1);
    }
  },
  watch: {}
};
</script>




<style scoped>
.mg-tit-bar-h2 {
  display: flex;
  justify-content: space-between;
  height: 35px;
  line-height: 35px;
  padding: 0px 20px;
  background-color: #eeeeee;
  margin-bottom: 10px;
}
.mg-tit-bar-h2 h2 {
  margin: 0px;
  font-size: 15px;
  color: #303133;
}
</style>