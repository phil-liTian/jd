<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-edit-box">
          <el-form ref="form" :model="form" label-width="130px" size="large">
            <el-form-item label="商场">
              <el-select v-model="form.MallID" placeholder="请选择" disabled style="width: 30%">
                <el-option
                  v-for="item in mallList"
                  :key="item.MallID"
                  :label="'[' + item.MallID + ']' + item.MallName"
                  :value="item.MallID"
                >
                </el-option>
              </el-select>
            </el-form-item>

            <el-form-item label="业务模块">
              <el-input v-model="form.BusinessStr" disabled style="width: 30%"></el-input>
            </el-form-item>

            <el-form-item label="服务商" prop="ServiceProvider">
              <el-select
                v-model="form.ServiceProvider"
                placeholder="请选择"
                clearable
                filterable
                @change="changeProvider"
                style="width: 30%"
              >
                <el-option
                  v-for="item in form.ProviderList"
                  :key="item.ServiceProvider"
                  :label="item.ServiceProviderStr + '(' + item.ServiceVersionStr + ')'"
                  :value="item.ServiceProvider"
                >
                </el-option>
              </el-select>
            </el-form-item>

            <el-form-item label="方法">
              <el-select
                v-model="form.Method"
                placeholder="请选择"
                clearable
                filterable
                @change="selectMethod"
                style="width: 30%"
              >
                <el-option
                  v-for="item in form.MethodList"
                  :key="item.MethodName"
                  :label="item.MethodName + '[' + item.Remark + ']'"
                  :value="item.MethodName"
                >
                </el-option>
              </el-select>
            </el-form-item>

            <el-form-item label="参数设定">
              <el-table :data="form.InterfaceArgs" style="width: 60%" empty-text="暂未配置参数">
                <el-table-column prop="Type" label="参数类型">
                  <template slot-scope="{ row }">
                    <el-select v-model="row.Type" placeholder="请选择">
                      <el-option
                        v-for="item in httpParaTypeList"
                        :key="item.Value"
                        :label="item.Name"
                        :value="item.Value"
                      >
                      </el-option>
                    </el-select>
                  </template>
                </el-table-column>
                <el-table-column prop="Name" label="参数名称">
                  <template slot-scope="{ row }">
                    <el-input v-model="row.Name" placeholder="请输入参数名称"></el-input>
                  </template>
                </el-table-column>
                <el-table-column prop="Value" label="参数值">
                  <template slot-scope="{ row }">
                    <el-input v-model="row.Value" placeholder="请输入参数值"></el-input>
                  </template>
                </el-table-column>

                <el-table-column
                  prop="operation"
                  label="操作"
                  width="80"
                  fixed="right"
                  align="center"
                >
                  <template slot-scope="scope">
                    <el-button type="text" size="medium" @click="delParam(scope.$index)"
                      >删除</el-button
                    >
                  </template>
                </el-table-column>
              </el-table>
            </el-form-item>

            <el-form-item>
              <el-button type="primary" :loading="invokeing" @click="onSubmit">执行调用</el-button>
              <span v-if="invokeMsgShow" style="padding-left:20px;color:red;font-size:20px;">{{invokeMsg}}</span>
            </el-form-item>
          </el-form>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import { GetMallOpenServiceByID, GetInterfaceTemplateByParam, InvokeMethod } from "@/api/thirdtool";
import { GetMallList } from "@/api/customtools";
export default {
  data() {
    return {
      form: {
        Pindex: 0,
        MethodList: [],
        ProviderList: [],
        ServiceProvider: null,
        Method: "",
        InterfaceArgs: []
      },
      mallList: [],
      httpParaTypeList: [
        { Value: 0, Name: "UrlOrBody" },
        { Value: 1, Name: "Url" },
        { Value: 2, Name: "Body" },
        { Value: 3, Name: "Header" }
      ],
      invokeMsg:'',
      invokeMsgShow:false,
      invokeing:false
    };
  },
  created() {},
  mounted() {
    this.form.ID = this.$route.query.id || "0";
    this.initDate();
    if (parseInt(this.form.ID) > 0) {
      GetMallOpenServiceByID({ ID: this.form.ID }).then(response => {
        if (response.m == 1) {
          this.form = {
            ...response.d,
            ...{ ServiceProvider: null, Method: null, InterfaceArgs: [] }
          };
          this.formatMethods(0);
        }
      });
    }
  },
  methods: {
    initDate() {
      GetMallList({}).then(response => {
        if (response.m == 1) {
          this.mallList = response.d;
        }
      });
    },
    delParam(index) {
      this.form.InterfaceArgs.splice(index, 1);
    },
    changeProvider(e) {
      this.form.Method = null;
      this.form.InterfaceArgs=[]
      var index = this.form.ProviderList.findIndex(item => {
        return item.ServiceProvider == e;
      });
      this.invokeMsgShow = false
      this.formatMethods(index);
    },
    selectMethod(e) {
      this.invokeMsgShow = false
      var selectProvider = this.form.ProviderList[this.form.Pindex];
      GetInterfaceTemplateByParam({
        Business: this.form.Business,
        ServiceProvider: selectProvider.ServiceProvider,
        ServiceVersion: selectProvider.ServiceVersion,
        Method: e
      }).then(response => {
        if (response.m == 1) {
          this.form.InterfaceArgs = response.d;
        }
      });
    },
    formatMethods(index) {
      this.form.Pindex = index;
      this.form.ServiceProvider = this.form.ProviderList[index].ServiceProvider;
      this.form.MethodList = this.form.ProviderList[index].Methods;
    },

    onSubmit() {
      this.$refs["form"].validate(valid => {
        if (valid) {
          this.invokeing=true
          InvokeMethod({InterfaceArgs:this.form.InterfaceArgs,MallID:this.form.MallID,Method:this.form.Method}).then(response => {
            if (response.m == 1) {
              this.$message({
                message: "执行成功",
                type: "success",
                duration: 700
              });
              this.invokeMsg='执行成功'
            }
            else{
              this.invokeMsg = '执行失败:'+response.e
            }
            this.invokeMsgShow = true
             this.invokeing=false
          });
        }
      });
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
<style>
</style>