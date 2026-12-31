<template>
  <div class="app-container" v-loading="loading">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>

      <div class="mg-con-box">
        <el-form ref="formData" :model="formData" label-width="180px" v-if="!loading">
          <el-form-item
            label="广播类型："
            prop="Categories"
            class="wd-700"
            :rules="[{ validator: validateCategories, message: '请添加广播类型', trigger: 'blur' }]"
          >
            <el-button type="primary" size="small" icon="el-icon-plus" plain @click="addCategory()"
              >新增广播类型</el-button
            >
          </el-form-item>
          <el-form-item
            label=""
            v-if="formData.Categories && formData.Categories.length > 0"
            class="wd-700"
          >
            <el-table :data="formData.Categories" border>
              <el-table-column
                type="index"
                label="序号"
                width="100"
                align="center"
              ></el-table-column>
              <el-table-column label="标题" prop="Name"></el-table-column>
              <el-table-column label="操作" width="150" align="center">
                <template slot-scope="{ $index }">
                  <el-button type="text" size="small" @click="editCategory($index)">编辑</el-button>
                  <el-button type="text" size="small" @click="delCategory($index)">删除</el-button>
                </template>
              </el-table-column>
            </el-table>
          </el-form-item>
           <el-form-item
            label="广播次数限制："
            prop="LimitBroadcastsNumber"
            class="wd-700"
          >
            <el-input-number v-model="formData.LimitBroadcastsNumber"></el-input-number>
          </el-form-item>
          <el-form-item
            label="客服电话："
            prop="ServicePhone"
            class="wd-700"
            :rules="[{ required: true, message: '请填写客服电话', trigger: 'blur' }]"
          >
            <el-input v-model="formData.ServicePhone"></el-input>
          </el-form-item>
          <el-form-item
            label="温馨提示："
            prop="WarmPrompt"
            class="wd-700"
            :rules="[{ required: true, message: '请填写温馨提示', trigger: 'blur' }]"
          >
            <quill-editor
              id="warmPrompt"
              ref="text"
              :value="formData.WarmPrompt"
              :toolbarMode="6"
              v-model="formData.WarmPrompt"
              :height="100"
              class="myQuillEditor wd-800"
            />
            <!-- <el-input v-model="formData.WarmPrompt"></el-input> -->
          </el-form-item>
          <el-form-item label="广播服务协议：" prop="Agreement">
            <quill-editor
              id="ydg01"
              ref="agreement"
              :value="formData.Agreement"
              v-model="formData.Agreement"
              class="myQuillEditor wd-800"
            />
          </el-form-item>
          <el-form-item label="广告位：" prop="AdvertPhoto">
            <custom-upload
              :height="348"
              :width="464"
              :check="false"
              :ShowSty="{
                width: 150,
                height: 140
              }"
              fKey="AdvertPhoto"
              v-model="formData"
            ></custom-upload>
            <span
              class="el-upload__tip"
              style="color: #f56c6c; background-color: #fef0f0; padding: 10px; border-radius: 4px"
              >建议上传尺寸为464PX*368PX的图片</span
            >
          </el-form-item>

          <el-form-item label="广告位链接：" prop="AdvertSysFunctionID">
            <custom-system
              ref="editSys"
              :sysId="formData.AdvertSysFunctionID"
              v-model="formData.AdvertSysFunctionID"
            ></custom-system>
          </el-form-item>
              <el-form-item
            label="广播类型："
            prop="RejectReasons"
            class="wd-700"
          >
            <el-button type="primary" size="small" icon="el-icon-plus" plain @click="addRejectReasons()"
              >新增驳回原因</el-button
            >
          </el-form-item>
          <el-form-item
            label=""
            v-if="formData.RejectReasons && formData.RejectReasons.length > 0"
            class="wd-700"
          >
            <el-table :data="formData.RejectReasons" border>
              <el-table-column
                type="index"
                label="序号"
                width="100"
                align="center"
              ></el-table-column>
              <el-table-column label="标题" prop="驳回原因">
                <template slot-scope="{row,$index }">
                  <el-form-item :prop="'RejectReasons[' + $index + '].key'"  :rules="[{ required: true, message: '请填写驳回原因', trigger: 'blur' }]">
                        <el-input v-model="row.key"></el-input>
                  </el-form-item>
                </template>

              </el-table-column>
              <el-table-column label="操作" width="150" align="center">
                <template slot-scope="{ $index }">
                  <!-- <el-button type="text" size="small" @click="editCategory($index)">编辑</el-button> -->
                  <el-button type="text" size="small" @click="formData.RejectReasons.splice($index, 1)">删除</el-button>
                </template>
              </el-table-column>
            </el-table>
          </el-form-item>
          <el-form-item style="margin-top: 20px">
            <el-button type="primary" @click="submitForm()">保存</el-button>
            <el-button @click="$router.go(-1)">取消</el-button>
          </el-form-item>
        </el-form>
      </div>
    </div>
    <el-dialog
      :title="dialogTitle"
      :visible.sync="isShowEditDialog"
      width="60%"
      v-if="isShowEditDialog"
    >
      <el-form :model="dialogFormData" label-width="180px" ref="dialogFormData">
        <el-form-item label="标题：" prop="Name" class="wd-700">
          <el-input v-model="dialogFormData.Name"></el-input>
        </el-form-item>
        <el-form-item label="广播模板：" prop="Template" class="wd-700">
          <el-input
            v-model="dialogFormData.Template"
            type="textarea"
            :rows="4"
            @input="templatechange"
          ></el-input>
        </el-form-item>
        <el-form-item
          label="模板参数："
          v-if="dialogFormData.VariableParameters && dialogFormData.VariableParameters.length > 0"
          class="wd-700"
        >
          <el-table :data="dialogFormData.VariableParameters" ref="categoryTable" stripe border>
            <el-table-column label="" width="80">
              <template slot-scope="{ $index }">
                {{ `变量${$index + 1}` }}
              </template>
            </el-table-column>
            <el-table-column label="前端展示名称">
              <template slot-scope="{ row, $index }">
                <el-form-item
                  :prop="'VariableParameters[' + $index + '].FieldDesc'"
                  :rules="[{ required: true, message: '请填写前端展示名称', trigger: 'blur' }]"
                  label-width="0px"
                >
                  <el-input v-model="row.FieldDesc"></el-input>
                </el-form-item>
              </template>
            </el-table-column>
            <el-table-column label="前端提示">
              <template slot-scope="{ row, $index }">
                <el-form-item
                  :prop="'VariableParameters[' + $index + '].PlaceHolder'"
                  :rules="[{ required: true, message: '请填写前端提示', trigger: 'blur' }]"
                  label-width="0px"
                >
                  <el-input v-model="row.PlaceHolder"></el-input>
                </el-form-item>
              </template>
            </el-table-column>
          </el-table>
        </el-form-item>
      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button @click="isShowEditDialog = false">取 消</el-button>
        <el-button type="primary" @click="saveCategory">确 定</el-button>
      </div>
    </el-dialog>
  </div>
</template>
<script>
import QuillEditor from "@/components/QuillEditor";
import customSystem from "@/components/custom-system";
import customUpload from "@/components/customUpload";
import { mapGetters } from "vuex";
import { updateServiceRegisterConfig, getServiceRegisterConfig } from "@/api/hj-api";

export default {
  components: {
    QuillEditor,
    customSystem,
    customUpload
  },
  data() {
    return {
      fileList: [],
      formData: {
        ID: 0,
        Type: 3,
        AdvertUrl: "",
        AdvertPhoto: "",
        Agreement: "",
        WarmPrompt: "",
        ServicePhone: "",
        AdvertSysFunctionID: "",
        Categories: [],
        RejectReasons:[],
      },
      dialogFormData: {
        ID: "",
        Index: 0,
        Name: "",
        Template: "",
        Parameters: [],
        VariableParameters: []
      },
      loading: true,
      dialogTitle: "新增广播类型",
      isShowEditDialog: false
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  mounted() {
    this.getConfig();
  },
  methods: {
    addRejectReasons(){
       this.formData.RejectReasons=this.formData.RejectReasons||[],
        this.formData.RejectReasons.push({key:""})
        console.log(this.formData.RejectReasons)
    },
    validateCategories(rule, value, callback) {
      if (!this.formData.Categories || this.formData.Categories.length <= 0) {
        callback(new Error(rule.message));
      } else {
        callback();
      }
    },
    templatechange(val) {
      if (val) {
        var parameters = val.split("XXX");
        var parametersCount = parameters.length - 1;
        var VariableParameters = this.dialogFormData.VariableParameters;
        if (VariableParameters.length > parametersCount) {
          var index = VariableParameters.length - parametersCount;
          VariableParameters.split(parametersCount - 1, index);
        } else if (VariableParameters.length < parametersCount) {
          var index = parametersCount - VariableParameters.length;
          for (let i = 0; i < index; i++) {
            VariableParameters.push({
              FieldDesc: "",
              PlaceHolder: ""
            });
          }
        }
        this.dialogFormData.VariableParameters = VariableParameters;
      }
    },
    addCategory() {
      //var index = this.formData.Categories == null ? 0 : this.formData.Categories.length;
      this.dialogFormData = _.cloneDeep({
        ID: "",
        Index: -1,
        Name: "",
        Template: "",
        Parameters: [],
        VariableParameters: []
      });
      this.isShowEditDialog = true;
    },
    saveCategory() {
      this.$refs.dialogFormData.validate(async valid => {
        if (valid) {
          var Parameters = [];
          var constantParameters = this.dialogFormData.Template.split("XXX");
          var variableParameters = this.dialogFormData.VariableParameters;
          for (let i = 0; i < constantParameters.length; i++) {
            if (constantParameters[i]) {
              Parameters.push({ FieldType: 1, PlaceHolder: constantParameters[i] });
            }
            if (variableParameters.length > i) {
              Parameters.push({ FieldType: 2, ...variableParameters[i] });
            }
          }
          var categories = this.formData.Categories || [];
          if (this.dialogFormData.Index == -1) {
            categories.push({
              ID: this.dialogFormData.ID,
              Name: this.dialogFormData.Name,
              Template: this.dialogFormData.Template,
              Parameters: Parameters
            });
          } else {
            categories[this.dialogFormData.Index] = _.cloneDeep({
              ID: this.dialogFormData.ID,
              Name: this.dialogFormData.Name,
              Template: this.dialogFormData.Template,
              Parameters: Parameters
            });
          }
          this.formData.Categories = categories;
          this.isShowEditDialog = false;
        }
      });
    },
    editCategory(index) {
      var category = this.formData.Categories[index];
      if (category) {
        this.dialogFormData = _.cloneDeep({
          ID: category.ID,
          Index: index,
          Name: category.Name,
          Template: category.Template,
          Parameters: category.Parameters || [],
          VariableParameters: category.Parameters
            ? category.Parameters.filter(item => item.FieldType == 2) || []
            : []
        });
      }
      this.dialogTitle = "编辑广播类型";
      this.isShowEditDialog = true;
    },
    delCategory(index) {
      var categories = this.formData.Categories || [];
      categories.splice(index, 1);
      this.formData.Categories = categories;
    },
    getConfig() {
      this.loading = true;
      getServiceRegisterConfig({ Type: this.formData.Type, MallID: this.mallId }).then(res => {
        if (res.m == 1) {
          if (res.d.bizCode == 1) {
            if (res.d.data) {
              var  data=res.d.data
               data.RejectReasons= data.RejectReasons||[]
              data.RejectReasons=data.RejectReasons.map(function(item){
                   return {
                      key:item
                   }
              })
              this.formData = _.cloneDeep(data);
            }
            this.loading = false;
          } else {
            this.$message.error(res.d.msg);
          }
        } else {
          this.$message.error(res.m);
        }
      });
    },
    async submitForm() {
      this.$refs.formData.validate(async valid => {
        if (valid) {
          var sysData = await this.$refs.editSys.getSysfunctionData();
          this.formData.AdvertUrl = sysData.Url;
          this.formData.AdvertSysFunctionID = sysData.SysId;
            var  data=this.formData
            data.RejectReasons= data.RejectReasons||[]
            data.RejectReasons=data.RejectReasons.map(x=>x.key)
          updateServiceRegisterConfig(data).then(res => {
            if (res.m == 1) {
              if (res.d.bizCode == 1) {
                this.$message.success("保存成功");
                this.getConfig();
              } else {
                this.$message.error(res.d.msg);
              }
            } else {
              this.$message.error(res.m);
            }
          });
        }
      });
    }
  }
};
</script>
<style lang="scss" scoped>
</style>