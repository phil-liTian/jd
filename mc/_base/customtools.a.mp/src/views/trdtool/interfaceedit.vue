<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-edit-box">
          <el-form ref="form" :model="form" label-width="200px" size="large">
            <el-row>
              <el-col :span="10">
                <el-form-item
                  label="业务模块"
                  prop="Business"
                  :rules="{ required: false, message: '请输入业务模块', trigger: 'blur' }"
                >
                  <el-input v-model="provider.BusinessStr" :disabled="true"> </el-input>
                </el-form-item>
              </el-col>
              <el-col :span="10">
                <el-form-item
                  label="服务提供商"
                  prop="ServiceProvider"
                  :rules="{ required: false, message: '请输入服务提供商', trigger: 'blur' }"
                >
                  <el-input
                    v-model="provider.ServiceProviderStr"
                    style="width: 70%"
                    :disabled="true"
                  >
                  </el-input>
                  <el-input
                    v-model="provider.ServiceVersionStr"
                    style="width: 30%"
                    :disabled="true"
                  >
                  </el-input>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="10">
                <el-form-item
                  label="供应商"
                  prop="Supplier"
                  :rules="{ required: true, message: '请输入接口供应商', trigger: 'blur' }"
                >
                  <el-input v-model="form.Supplier" placeholder="请输入接口供应商"> </el-input>
                </el-form-item>
              </el-col>
              <el-col :span="10">
                <el-form-item
                  label="接口描述"
                  prop="Description"
                  :rules="{ required: true, message: '请输入接口描述', trigger: 'blur' }"
                >
                  <el-input v-model="form.Description" placeholder="请输入接口描述"> </el-input>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="10">
                <el-form-item
                  label="接口名称"
                  prop="MethodName"
                  :rules="{ required: true, message: '请输入接口名称', trigger: 'blur' }"
                >
                  <el-select
                    v-model="form.MethodName"
                    filterable
                    clearable
                    allow-create
                    default-first-option
                    placeholder="请选择"
                    style="width: 100%"
                  >
                    <el-option
                      v-for="item in methodNameList"
                      :key="item.Name"
                      :label="item.Name"
                      :value="item.Name"
                    >
                      <span style="float: left">{{ item.Name }}</span>
                      <span style="float: right; color: #8492a6; font-size: 13px">{{
                        item.Desc
                      }}</span>
                    </el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="10">
                <el-form-item
                  label="第三方接口名称"
                  prop="ThirdMethodName"
                  :rules="{ required: true, message: '请输入第三方接口名称', trigger: 'blur' }"
                >
                  <el-input v-model="form.ThirdMethodName" placeholder="请输入第三方接口名称">
                  </el-input>
                </el-form-item>
              </el-col>
            </el-row>

            <el-row>
              <el-col :span="10">
                <el-form-item
                  label="请求类型"
                  prop="InterfaceType"
                  :rules="{ required: true, message: '请求类型', trigger: 'blur' }"
                >
                  <el-select
                    size="medium"
                    v-model="form.InterfaceType"
                    placeholder="请选择"
                    style="width: 100%"
                  >
                    <el-option
                      v-for="item in httpMethodList"
                      :key="item.Value"
                      :label="item.Name"
                      :value="item.Value"
                    >
                    </el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="10">
                <el-form-item
                  label="内容类型"
                  prop="ContentType"
                  :rules="{ required: false, message: '请输入内容类型', trigger: 'blur' }"
                >
                  <el-select
                    v-model="form.ContentType"
                    filterable
                    clearable
                    allow-create
                    default-first-option
                    placeholder="请选择"
                    style="width: 100%"
                  >
                    <el-option
                      v-for="item in contentTypeList"
                      :key="item"
                      :label="item"
                      :value="item"
                    >
                    </el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="20">
                <el-form-item
                  label="接口地址"
                  prop="Url"
                  :rules="{ required: true, message: '请输入接口地址', trigger: 'blur' }"
                >
                  <el-input placeholder="请输入接口地址" v-model="form.Url">
                    <template slot="prepend">{domain}</template>
                  </el-input>
                </el-form-item>
              </el-col>
            </el-row>

            <el-row v-if="form.InterfaceType != 1">
              <el-col :span="20">
                <el-form-item
                  label="接口请求内容"
                  prop="WebServiceTemplate"
                  :rules="{ required: false, message: '请输入接口请求内容', trigger: 'blur' }"
                >
                  <el-input
                    v-model="form.WebServiceTemplate"
                    type="textarea"
                    :rows="10"
                    :autosize="{ minRows: 5, maxRows: 20 }"
                    placeholder="请输入接口请求内容"
                  >
                  </el-input>
                </el-form-item>
              </el-col>
            </el-row>
            <el-form-item prop="InterfaceArgs" label="接口请求参数">
              <el-button type="primary" @click="addParam" icon="el-icon-plus" size="small"
                >增加参数</el-button
              >
              <el-table :data="form.InterfaceArgs" style="width: 80%" empty-text="暂未配置参数">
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
                <el-table-column prop="PlaceHolder" label="占位标记">
                  <template slot-scope="{ row }">
                    <el-input v-model="row.PlaceHolder" placeholder="请输入占位标记"></el-input>
                  </template>
                </el-table-column>
                <el-table-column prop="Encoding" label="编码方式">
                  <template slot-scope="{ row }">
                    <el-input v-model="row.Encoding" placeholder="编码方式"></el-input>
                  </template>
                </el-table-column>
                <el-table-column prop="AutoProd" label="是否自动生成">
                  <template slot-scope="{ row }">
                    <el-switch v-model="row.AutoProd" active-color="#409EFF">
                    </el-switch>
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
            <el-row>
              <el-col :span="20">
                <el-form-item
                  label="超时时间"
                  prop="TimeOut"
                  :rules="{ required: true, message: '请输入超时时间', trigger: 'blur' }"
                >
                  <el-input type="number" v-model="form.TimeOut" placeholder="请输入超时时间">
                    <template slot="append">秒</template>
                  </el-input>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="20">
                <el-form-item
                  label="Http UserAgent"
                  prop="UserAgent"
                  :rules="{ required: false, message: '请输入Http UserAgent', trigger: 'blur' }"
                >
                  <el-input v-model="form.UserAgent" value="" placeholder="请输入Http UserAgent">
                  </el-input>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="20">
                <el-form-item
                  label="Http Headers"
                  prop="Headers"
                  :rules="{ required: false, message: '请输入Http Headers', trigger: 'blur' }"
                >
                  <el-input v-model="form.Headers" placeholder="请输入Http Headers"> </el-input>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="10">
                <el-form-item
                  label="接口请求编码"
                  prop="EncodingRequest"
                  :rules="{ required: false, message: '请输入接口请求编码', trigger: 'blur' }"
                >
                  <el-input v-model="form.EncodingRequest" placeholder="请输入接口请求编码">
                  </el-input>
                </el-form-item>
              </el-col>
              <el-col :span="10">
                <el-form-item
                  label="接口响应编码"
                  prop="EncodingResponse"
                  :rules="{ required: false, message: '请输入接口响应编码', trigger: 'blur' }"
                >
                  <el-input v-model="form.EncodingResponse" placeholder="请输入接口响应编码">
                  </el-input>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="10">
                <el-form-item label="是否判断返回结果" prop="IsValid">
                  <el-checkbox v-model="form.IsValid"></el-checkbox>
                </el-form-item>
              </el-col>
              <el-col :span="10" v-if="form.IsValid">
                <el-form-item
                  label="正确结果路径"
                  prop="TruePath"
                  :rules="{ required: false, message: '请输入正确结果路径', trigger: 'blur' }"
                >
                  <el-input v-model="form.TruePath" placeholder="请输入正确结果路径"> </el-input>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row v-if="form.IsValid">
              <el-col :span="10">
                <el-form-item
                  label="正确结果"
                  prop="TrueResult"
                  :rules="{ required: false, message: '请输入正确结果', trigger: 'blur' }"
                >
                  <el-input v-model="form.TrueResult" placeholder="请输入正确结果"> </el-input>
                </el-form-item>
              </el-col>
              <el-col :span="10">
                <el-form-item
                  label="正确结果包含"
                  prop="TrueContain"
                  :rules="{ required: false, message: '请输入正确结果包含', trigger: 'blur' }"
                >
                  <el-input v-model="form.TrueContain" placeholder="请输入正确结果包含"> </el-input>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row v-if="form.IsValid">
              <el-col :span="10">
                <el-form-item
                  label="错误结果包含"
                  prop="FalseContain"
                  :rules="{ required: false, message: '请输入错误结果包含', trigger: 'blur' }"
                >
                  <el-input v-model="form.FalseContain" placeholder="请输入错误结果包含">
                  </el-input>
                </el-form-item>
              </el-col>
              <el-col :span="10">
                <el-form-item
                  label="异常结果路径"
                  prop="ExceptionPath"
                  :rules="{ required: false, message: '请输入异常结果路径', trigger: 'blur' }"
                >
                  <el-input v-model="form.ExceptionPath" placeholder="请输入异常结果路径">
                  </el-input>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="10">
                <el-form-item
                  label="是否缓存"
                  prop="IsCache"
                  :rules="{ required: false, message: '是否缓存', trigger: 'blur' }"
                >
                  <el-checkbox v-model="form.IsCache"></el-checkbox>
                </el-form-item>
              </el-col>
              <el-col :span="10" v-if="form.IsCache">
                <el-form-item
                  label="缓存时间(秒)"
                  prop="CacheSeconds"
                  :rules="{ required: false, message: '请输入缓存时间', trigger: 'blur' }"
                >
                  <el-input v-model="form.CacheSeconds" placeholder="请输入缓存时间"> </el-input>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="10">
                <el-form-item
                  label="是否关闭日志"
                  prop="IsLog"
                  :rules="{ required: false, message: '是否关闭日志', trigger: 'blur' }"
                >
                  <el-checkbox v-model="form.IsLog"></el-checkbox>
                </el-form-item>
              </el-col>
              <el-col :span="10">
                <el-form-item
                  label="是否不发送预警短信"
                  prop="IsWarning"
                  :rules="{ required: false, message: '是否不发送预警短信', trigger: 'blur' }"
                >
                  <el-checkbox v-model="form.IsWarning"></el-checkbox>
                </el-form-item>
              </el-col>
            </el-row>
            <el-form-item>
              <el-button type="primary" @click="onSubmit">保存</el-button>
              <el-button @click="Cancel">返回</el-button>
            </el-form-item>
          </el-form>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import {
  GetHttpMethodType,
  SaveOrUpdateInterface,
  GetProviderDetail,
  GetInterface,
  GetMethodName
} from "@/api/thirdtool";

export default {
  data() {
    return {
      form: {
        ID: 0,
        Url: "",
        TimeOut: 3,
        ServiceProvider: null,
        Business: null,
        Supplier:null,
        InterfaceArgs: [],
        MethodList: [],
        MethodName:null,
        ThirdMethodName:null,
        InterfaceType:null,
        ContentType:null
      },
      provider: {
        ID: 0
      },
      httpMethodList: [],
      methodNameList: [],
      httpParaTypeList: [
        { Value: 0, Name: "UrlOrBody" },
        { Value: 1, Name: "Url" },
        { Value: 2, Name: "Body" },
        { Value: 3, Name: "Header" }
      ],
      contentTypeList: [
        "application/json;charset=utf-8",
        "text/xml;charset=utf-8",
        "application/x-www-form-urlencoded;charset=utf-8"
      ]
    };
  },
  created() {},
  mounted() {
    this.form.ID = this.$route.query.id || "0";
    this.provider.ID = this.$route.query.providerId || "0";
    this.initDate();

    if (parseInt(this.form.ID) > 0) {
      GetInterface({ ID: this.form.ID }).then(response => {
        if (response.m == 1) {
          this.form = response.d;
          if (parseInt(this.provider.ID) > 0) {
            GetProviderDetail({ ID: this.provider.ID }).then(response => {
              if (response.m == 1) {
                this.provider = response.d;
                this.form.Business = this.provider.Business;
                this.form.Supplier = this.provider.ServiceProviderStr;
                this.form.ServiceProviderID = this.provider.ID;
                this.form.ServiceProvider = this.provider.ServiceProvider;
                this.form.ServiceVersion = this.provider.ServiceVersion;
              }
            });
          }
        }
      });
    } else {
      if (parseInt(this.provider.ID) > 0) {
        GetProviderDetail({ ID: this.provider.ID }).then(response => {
          if (response.m == 1) {
            this.provider = response.d;
            this.form.Business = this.provider.Business;
            this.form.Supplier = this.provider.ServiceProviderStr;
            this.form.ServiceProviderID = this.provider.ID;
            this.form.ServiceProvider = this.provider.ServiceProvider;
            this.form.ServiceVersion = this.provider.ServiceVersion;
          }
        });
      }
    }
  },
  methods: {
    initDate() {
      GetHttpMethodType({}).then(response => {
        this.httpMethodList = response.d;
      });
      GetMethodName({}).then(response => {
        this.methodNameList = response.d;
      });
    },
    formatImgUrl(path, width, height) {
      return formatImgUrl(path, width, height);
    },
    addParam() {
      this.form.InterfaceArgs.push({ Name: "", Value: "", Encoding: "", PlaceHolder: "", Type: 0 });
    },
    delParam(index) {
      this.form.InterfaceArgs.splice(index, 1);
    },
    onSubmit() {
      this.$refs["form"].validate(valid => {
        if (valid) {
          var postData = this.form;
          console.log(postData);
          SaveOrUpdateInterface(postData).then(response => {
            if (response.m == 1 && response.d) {
              this.$message({
                message: "保存成功",
                type: "success",
                onClose: () => {
                  this.$router.push(`/trdtool/interfacelist?providerId=` + this.provider.ID);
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

<style>
</style>