<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-edit-box">
          <el-form ref="form" :model="form" label-width="130px" size="large">
            <div class="mg-tit-bar-h2">
              <h2>From</h2>
            </div>
            <el-form-item
              label="数据来源"
              prop="DataSourceType"
              :rules="{ required: true, message: '请选择数据来源', trigger: 'blur' }"
            >
              <el-select
                v-model="form.DataSourceType"
                placeholder="请选择"
                @change="changeDataSourceType"
                style="width: 220px"
              >
                <el-option
                  v-for="item in dataSourceList"
                  :key="item.Value"
                  :label="item.Name"
                  :value="item.Value"
                >
                </el-option>
              </el-select>
            </el-form-item>

            <el-form-item
              label="数据表"
              prop="IsDataTable"
              :rules="{ required: true, message: '请选择数据表', trigger: 'change' }"
            >
                <el-checkbox
                  v-model="form.IsMember"
                  label="会员信息数据"
                  border
                  size="medium"
                  style="width: 220px"
                  @change="dataTableChange(form.IsMember, 1)" 
                ></el-checkbox>
                <el-checkbox
                  v-model="form.IsPoint"
                  label="积分明细记录"
                  border
                  size="medium"
                  style="width: 220px"
                  @change="dataTableChange(form.IsPoint, 2)" 
                ></el-checkbox>

                <!-- <el-checkbox
                  v-model="form.IsUpgrade"
                  label="升降级记录表"
                  border
                  size="medium"
                  style="width: 220px"
                  @change="dataTableChange(form.IsUpgrade, 3)" 
                ></el-checkbox> -->


            </el-form-item>

            <div class="mg-tit-bar-h2">
              <h2>To</h2>
            </div>
            <el-row>
              <el-col :span="5">
                <el-form-item
                  label="集团ID"
                  prop="GroupID"
                  :rules="{ required: false, message: '请输入集团ID', trigger: 'blur' }"
                >
                  <el-input v-model="form.GroupID" style="width: 220px"> </el-input>
                </el-form-item>
              </el-col>

              <el-col :span="5">
                <el-form-item
                  label="集团名称"
                  prop="GroupName"
                  :rules="{ required: false, message: '请输入集团名称', trigger: 'blur' }"
                >
                  <el-input v-model="form.GroupName" style="width: 220px"> </el-input>
                </el-form-item>
              </el-col>
            </el-row>

            <el-form-item>
              <el-button type="primary" @click="addMall" icon="el-icon-plus" size="small"
                >增加项目</el-button
              >
              <el-table :data="form.MallList" style="width: 50%" empty-text="暂未配置参数">
                <el-table-column label="项目ID">
                  <template slot-scope="{ row, $index }">
                    <el-form-item
                      :prop="'MallList[' + $index + '].MallID'"
                      :rules="{ required: true, message: '请输入项目ID', trigger: 'blur' }"
                      style="height: 55px"
                    >
                      <el-input v-model="row.MID" v-show="false"></el-input>
                      <el-input
                        v-model="row.MallID"
                        placeholder="请输入项目ID"
                        style="width: 220px"
                      ></el-input>
                    </el-form-item>
                  </template>
                </el-table-column>
                <el-table-column label="项目名称">
                  <template slot-scope="{ row, $index }">
                    <el-form-item
                      :prop="'MallList[' + $index + '].MallName'"
                      :rules="{ required: true, message: '请输入项目名称', trigger: 'blur' }"
                      style="height: 55px"
                    >
                      <el-input
                        v-model="row.MallName"
                        placeholder="请输入项目名称"
                        style="width: 220px"
                      ></el-input>
                    </el-form-item>
                  </template>
                </el-table-column>
                <el-table-column
                  prop="operation"
                  label="操作"
                  width="180"
                  fixed="right"
                  align="center"
                >
                  <template slot-scope="scope">
                    <el-button type="text" size="small" @click="delMall(scope.$index)"
                      >删除</el-button
                    >
                  </template>
                </el-table-column>
              </el-table>
            </el-form-item>

            <el-form-item
              label="CRM类型"
              prop="CRMType"
              :rules="{ required: true, message: '请选择CRM类型', trigger: 'Change' }"
            >
              <el-select v-model="form.CRMType" placeholder="请选择" @change="changeCRMType">
                <el-option
                  v-for="item in CRMTypeList"
                  :key="item.Value"
                  :label="item.Name"
                  :value="item.Value"
                  style="width: 220px"
                >
                </el-option>
              </el-select>
            </el-form-item>

            <div class="mg-tit-bar-h2">
              <h2>负责人&日期</h2>
            </div>

            <el-form-item
              label="负责人"
              prop="MigrationLeader"
              :rules="{ required: true, message: '请输入项目负责人', trigger: 'blur' }"
            >
              <el-input v-model="form.MigrationLeader" style="width: 220px" clearable> </el-input>
            </el-form-item>

            <el-form-item
              label="迁移日期"
              prop="TransferTime"
              :rules="{ required: true, message: '请选择迁移日期', trigger: 'blur' }"
            >
              <div class="block">
                <el-date-picker
                  v-model="form.TransferTime"
                  type="date"
                  value-format="yyyy-MM-dd"
                  placeholder="请选择日期"
                  style="width: 220px"
                >
                </el-date-picker>
              </div>
            </el-form-item>

            <el-form-item>
              <el-button type="primary" @click="onSubmit">保存</el-button>
              <el-button @click="Cancel">返回</el-button>
            </el-form-item>
          </el-form>
        </div>
      </div>
      <!-- <el-dialog :visible.sync="dialogVisible">
        <img width="100%" :src="dialogImageUrl" alt="" />
      </el-dialog> -->
    </div>
  </div>
</template>

<script>
import { GetProjectConfig,UpdateProjectConfig } from "@/api/npoi";
export default {
  components: {},
  data() {
    return {
      form: {
        PID: 0,
        IsMember: false,
        IsPoint: false,
        IsUpgrade: false,
        IsDataTable: null,
        GroupID: "",
        GroupName: "",
        MigrationLeader: "",
        TransferTime: "",
        MallList: []
      },
      mallList: [],
      dataTableList: [
        {
          Key: "IsMember",
          Value: false,
          Name: "会员信息数据"
        },
        {
          Key: "IsPoint",
          Value: false,
          Name: "积分明细记录"
        },
        // {
        //   Key: "IsUpgrade",
        //   Value: false,
        //   Name: "升降级记录表"
        // }
      ],
      dataSourceList: [
        {
          Value: 1,
          Name: "第三方"
        }
      ],
      CRMTypeList: [
        {
          Value: 1,
          Name: "猫酷私有化CRM"
        },
        {
          Value: 2,
          Name: "猫酷SaasCRM"
        }
      ]
    };
  },
  created() {},
  mounted() {
    this.form.PID = this.$route.query.id || "0";
    this.getProjectConfig(this.form.PID);
  },
  methods: {
    getProjectConfig(cid) {
      GetProjectConfig({ ID: cid }).then(response => {
        if (response.m == 1 && response.d != null) {
          this.form = response.d;
          if(this.form.IsMember || this.form.IsPoint || this.form.IsUpgrade){
            this.form.IsDataTable = true;
          }
        }
      });
    },
    dataTableChange(checkedAll, typeId) {
      if(this.form.IsMember || this.form.IsPoint || this.form.IsUpgrade){
         this.form.IsDataTable = true;
      }else{
         this.form.IsDataTable = null;
      }
    },
    changeDataSourceType(e) {},
    changeCRMType(e) {},
    addMall(index) {
      // var mall = this.form.MallList[index];
      this.form.MallList.push({ MID: 0, MallID: "", MallName: "" });
    },
    delMall(index, iidex) {
      // var provider = this.form.MallList[iidex];
      this.form.MallList.splice(index, 1);
    },
    onSubmit() {
      this.$refs["form"].validate(valid => {
        if (valid) {
          var postData = this.form;
          console.log(postData);

          UpdateProjectConfig(postData).then(response => {
            if (response.m == 1 && response.d) {
              this.$message({
                message: "保存成功",
                type: "success",
                onClose: () => {
                  this.$router.push(`/npoi/projectlist`);
                },
                duration: 700
              });
            }
          });
        }
      });
    },
    Cancel() {
      this.$router.go(-1);
    }
  },
  watch: {
    //   'form.Business':function(nv){
    //       console.log('初始化')
    //       this.form.ServiceProvider=null
    //   }
  }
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
.avatar-uploader .el-upload {
  border: 1px dashed #d9d9d9;
  border-radius: 6px;
  cursor: pointer;
  position: relative;
  overflow: hidden;
}
.avatar-uploader .el-upload:hover {
  border-color: #409eff;
}
.avatar-uploader-icon {
  font-size: 28px;
  color: #8c939d;
  width: 320px;
  height: 160px;
  line-height: 160px;
  text-align: center;
}
.avatar {
  width: 320px;
  height: 160px;
  display: block；;
}
</style>