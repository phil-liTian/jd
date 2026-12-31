<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-edit-box">
          <el-form ref="form" :model="form" label-width="130px" size="large">
            <el-form-item
              label="业务模块"
              prop="Business"
              :rules="{ required: true, message: '请选择业务编码', trigger: 'blur' }"
            >
              <el-select v-model="form.Business" placeholder="请选择" @change="changeBusiness" :disabled="form.IsInterFace">
                <el-option
                  v-for="item in businessList"
                  :key="item.Value"
                  :label="item.Name"
                  :value="item.Value"
                >
                </el-option>
              </el-select>
            </el-form-item>

            <el-form-item
              v-if="form.Business"
              label="服务商"
              prop="ServiceProviderCode"
              :rules="{ required: true, message: '请选择服务商', trigger: 'change' }"
            >
              <el-select
                v-model="form.ServiceProviderCode"
                placeholder="请选择"
                style="width: 200px"
                filterable
                clearable
                allow-create
                @change="selectProviderChange($event)"
                :disabled="form.IsInterFace"
              >
                <el-option
                  v-for="item in selectProviderList"
                  :key="item.Value"
                  :label="item.Name"
                  :value="item.Value"
                >
                </el-option>
              </el-select>
              <el-select v-model="form.ServiceVersion" placeholder="请选择版本" style="width: 80px" :disabled="form.IsInterFace">
                <el-option
                  v-for="item in versionList"
                  :key="item.Value"
                  :label="item.Name"
                  :value="item.Value"
                >
                </el-option>
              </el-select>
            </el-form-item>

            <el-form-item
              v-if="form.Business"
              label="服务商编码"
              prop="ServiceProvider"
              :rules="{ required: true, message: '请填写服务商编码', trigger: 'change' }"
            >
               <el-input v-model="form.ServiceProvider" style="width: 20%"  :disabled="form.ServiceProvider==form.ServiceProviderCode||form.IsInterFace"></el-input>
            </el-form-item>
            <el-form-item label="处理类名" prop="ProcessingClassName"  :rules="{ required: true, message: '请输入处理类名', trigger: 'blur' }">
              <el-input v-model="form.ProcessingClassName" style="width: 60%" ></el-input>
            </el-form-item>
            <el-form-item
              label="版本示意图"
              prop="VerDiagram"
              :rules="{ required: true, message: '请输入服务根地址', trigger: 'change' }"
            >
              <el-upload
                class="avatar-uploader"
                :show-file-list="false"
                action="#"
                :http-request="
                  obj => {
                    return handleVerSuccess(obj);
                  }
                "
              >
                <div v-if="form.VerDiagram">
                  <img :src="form.VerDiagram" class="avatar"/>
                    <span @click.stop="handlePictureCardPreview(form.VerDiagram)" style="position:absolute;right:30px;bottom:10px;"
                      class="el-upload-list__item-preview"
                    >
                      <i class="el-icon-zoom-in" style="font-size: 28px;"></i>
                    </span>
                </div>

                <i v-else class="el-icon-plus avatar-uploader-icon"></i>
              </el-upload>
            </el-form-item>
            <el-form-item label="已应用项目" prop="mallIDList">
              <el-select
                placeholder="请选择"
                @change="addMall"
                v-model="mallIDList"
                clearable
                filterable
                multiple
                style="width: 50%"
              >
                <el-option
                  v-for="item in mallList"
                  :key="item.MallID"
                  :label="'[' + item.MallID + ']' + item.MallName"
                  :value="item.MallID"
                >
                </el-option>
              </el-select>
            </el-form-item>

            <el-form-item
              label="服务地址"
              prop="BaseUrl"
              :rules="{ required: true, message: '请输入服务根地址', trigger: 'change' }"
            >
              <el-input v-model="form.BaseUrl" style="width: 60%"></el-input>
            </el-form-item>

            <el-form-item label="参数设定">
              <el-button type="primary" @click="addParam" icon="el-icon-plus" size="small"
                >增加参数</el-button
              >
              <el-table :data="form.ParamList" style="width: 60%" empty-text="暂未配置参数">
                <el-table-column prop="Name" label="参数名称">
                  <template slot-scope="{ row }">
                    <el-input v-model="row.Name" placeholder="请输入参数名称"></el-input>
                  </template>
                </el-table-column>
                <el-table-column prop="Key" label="参数变量">
                  <template slot-scope="{ row }">
                    <el-input v-model="row.Key" placeholder="请输入参数变量"></el-input>
                  </template>
                </el-table-column>
                <el-table-column prop="Value" label="参数值(默认值)">
                  <template slot-scope="{ row }">
                    <el-input v-model="row.Value" placeholder="请输入参数值"></el-input>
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
                    <el-button type="text" size="small" @click="delParam(scope.$index)"
                      >删除</el-button
                    >
                  </template>
                </el-table-column>
              </el-table>
            </el-form-item>

            <el-form-item label="接口映射" v-if="form.Business != 100">
              <el-button type="primary" @click="addMethod" icon="el-icon-plus" size="small"
                >增加接口映射</el-button
              >
              <el-table :data="form.MethodList" style="width: 60%" empty-text="暂未配置接口映射">
                <el-table-column prop="ThirdMethodName" label="第三方接口名称">
                  <template slot-scope="{ row }">
                    <el-input
                      v-model="row.ThirdMethodName"
                      placeholder="请输入第三方接口名称"
                    ></el-input>
                  </template>
                </el-table-column>
                <el-table-column prop="MethodName" label="接口平台接口名称">
                  <template slot-scope="{ row }">
                    <el-input v-model="row.MethodName" placeholder="请输入接口名称"></el-input>
                  </template>
                </el-table-column>
                <el-table-column prop="Remark" label="接口说明">
                  <template slot-scope="{ row }">
                    <el-input v-model="row.Remark" placeholder="请输入接口说明"></el-input>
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
                    <el-button type="text" size="small" @click="delMethod(scope.$index)"
                      >删除</el-button
                    >
                  </template>
                </el-table-column>
              </el-table>
            </el-form-item>

            <el-form-item label="服务商说明">
              <quill-editor class="wd-800" style="width: 60%" v-model="form.Remark"></quill-editor>
            </el-form-item>
            <el-form-item>
              <el-button type="primary" @click="onSubmit">保存</el-button>
              <el-button @click="Cancel">返回</el-button>
            </el-form-item>
          </el-form>
        </div>
      </div>
      <el-dialog :visible.sync="dialogVisible">
        <img width="100%" :src="dialogImageUrl" alt="" />
      </el-dialog>
    </div>
  </div>
</template>

<script>
import {
  SaveOrUpdate,
  GetBusinessList,
  GetLittleProviderList,
  GetServiceVersionList,
  GetServiceProvider
} from "@/api/thirdtool";
import { uploadSuccess } from "@/utils";
import QuillEditor from "@/components/QuillEditor";
import customUpload from "@/components/customUpload";
import { GetMallList } from "@/api/customtools";
export default {
  components: {
    QuillEditor,
    customUpload
  },
  data() {
    return {
      form: {
        ID: 0,
        ServiceProviderCode:null,
        ServiceProvider: null,
        Business: null,
        ServiceVersion: 1,
        BaseUrl: null,
        ParamList: [],
        MethodList: [],
        Malls: [],
        VerDiagram: "",
        ProcessingClassName:""
      },
      mallIDList: [],
      businessList: [],
      selectProviderList: [],
      providerList: [],
      versionList: [],
      mallList: [],
      dialogImageUrl: "",
      dialogVisible: false
    };
  },
  created() {}, 
  mounted() {
    this.form.ID = this.$route.query.id || "0";
    this.initDate();
    if (parseInt(this.form.ID) > 0) {
      GetServiceProvider({ ID: this.form.ID }).then(response => {
        if (response.m == 1) {
          var data=response.d;
          data.ServiceProviderCode=data.ServiceProvider
          this.form = data
          if (this.form.Malls.length > 0) {
            this.mallIDList = this.form.Malls.map(value => value.MallID);
          } else {
            this.mallIDList = [];
          }
          GetLittleProviderList({Business:data.Business}).then(response => {
            this.providerList = this.selectProviderList = response.d;
          });
          console.log(this.form ,"this.form ")
        }
      });
    }
  },
  methods: {
    initDate() {
      GetBusinessList({}).then(response => {
        this.businessList = response.d;
      });
      GetLittleProviderList({}).then(response => {
        this.providerList = this.selectProviderList = response.d;
      });
      GetServiceVersionList({}).then(response => {
        this.versionList = response.d;
      });
      GetMallList({}).then(response => {
        if (response.m == 1) {
          this.mallList = response.d;
        }
      });
    },
    formatImgUrl(path, width, height) {
      return formatImgUrl(path, width, height);
    },
    addParam() {
      this.form.ParamList.push({ Name: "", Key: "", Value: "" });
    },
    delParam(index) {
      this.form.ParamList.splice(index, 1);
    },
    addMall(e) {
      this.mallIDList = e;
    },
    setMall() {
      if (this.mallIDList.length > 0) {
        this.form.Malls = [];
        this.mallIDList.forEach(element => {
          this.mallList.forEach(m => {
            if (element == m.MallID) {
              this.form.Malls.push({ MallID: m.MallID, MallName: m.MallName });
            }
          });
        });
      }
    },
    addMethod() {
      this.form.MethodList.push({ ThirdMethodName: "", MethodName: "", Remark: "" });
    },
    delMethod(index) {
      this.form.MethodList.splice(index, 1);
    },
    changeBusiness(e) {
      GetLittleProviderList({Business:e}).then(response => {
        this.providerList = this.selectProviderList = response.d;
      });
      this.form.ServiceProvider = null;
      this.form.ServiceProviderName="";
      this.form.ServiceProviderCode = null;
    },
    onSubmit() {
      this.$refs["form"].validate(valid => {
        if (valid) {
          this.setMall();
          var postData = this.form;
          SaveOrUpdate(postData).then(response => {
            if (response.m == 1 && response.d) {
              this.$message({
                message: "保存成功",
                type: "success",
                onClose: () => {
                  this.$router.push(`/trdtool/providerlist`);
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
    },
    async handleVerSuccess(obj) {
      try {
        let res = await uploadSuccess(obj, {});
        this.form.VerDiagram = res.prev;
        this.verDiagramShows = [res.prev];
        return true;
      } catch (err) {
        this.$message({ message: err, type: "warning" });
      }
    },
    handlePictureCardPreview(url) {
      this.dialogImageUrl = url;
      this.dialogVisible = true;
    },
    selectProviderChange(val){
       var provider=this.providerList.find(item=>item.Value==val)
       if(provider){
           this.form.ServiceProvider=provider.Value
           this.form.ServiceProviderName=provider.Name
       }else{
        this.form.ServiceProvider=""
           this.form.ServiceProviderName=val
       }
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
  display: block；
}
</style>