<template>
  <div class="app-container" v-loading="loading">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>

      <div class="mg-con-box">
        <el-form ref="formData" :model="formData" label-width="180px" v-if="!loading">
          <el-form-item
            label="失物/拾捡协议："
            prop="Agreement"
          >
            <quill-editor
              id="ydg01"
              ref="text"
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
            label="客服电话："
            prop="ServicePhone"
            class="wd-700"
            :rules="[{ required: true, message: '请填写客服电话', trigger: 'blur' }]"
          >
            <el-input v-model="formData.ServicePhone"></el-input>
          </el-form-item>
          <el-form-item
            label="客服台地点："
            prop="ServiceAddress"
            class="wd-700"
            :rules="[{ required: true, message: '请填写客服台地点', trigger: 'blur' }]"
          >
            <el-input v-model="formData.ServiceAddress"></el-input>
          </el-form-item>
          
          <el-form-item label="客服台地址外链：" prop="ServiceAddressSysID">
            <custom-system
              ref="serviceAddressSys"
              :sysId="formData.ServiceAddressSysID"
              v-model="formData.ServiceAddressSysID"
            ></custom-system>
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
              class="myQuillEditor wd-800 "
            />
            <!-- <el-input v-model="formData.WarmPrompt"></el-input> -->
          </el-form-item>
          <el-form-item  label="C端是否展示招领："
            prop="IsShowLostAndFound"
            class="wd-700">
            <el-switch
  v-model="formData.IsShowLostAndFound">
</el-switch>
          </el-form-item>
           <el-form-item  label="关联广播类型："
            prop="BroadcastCategoryId"
            class="wd-700">
               <el-select
            v-model="formData.BroadcastCategoryId"
            filterable
            clearable
            placeholder="请选择"
          >
            <el-option
              v-for="item in broadcastCategorys"
              :key="item.ID"
              :label="item.Name"
              :value="item.ID"
            >
            </el-option>
          </el-select>
          </el-form-item>
          <!-- <el-form-item
            label="物品类别："
            class="wd-700"
            prop="Categories"
            :rules="[{ validator: validateCategories, message: '请添加物品类别', trigger: 'blur' }]"
          >
            <el-button type="primary" size="small" icon="el-icon-plus" plain @click="addCategory()"
              >新增物品类别</el-button
            >
          </el-form-item> -->
          <!-- <el-form-item label="" v-if="formData.Categories && formData.Categories.length > 0">
            <el-table :data="formData.Categories" class="wd-700" border>
              <el-table-column type="index"></el-table-column>
              <el-table-column label="物品类别名" prop="Name">
                <template slot-scope="{ row, $index }">
                  <el-form-item
                    :rules="[{ required: true, message: '请填写物品类别名', trigger: 'change' }]"
                    label-width="0px"
                    :prop="'Categories[' + $index + '].Name'"
                  >
                    <el-input v-model="row.Name"></el-input>
                  </el-form-item>
                </template>
              </el-table-column>
              <el-table-column>
                <template slot-scope="{ $index }">
                  <el-button type="text" size="small" @click="delCategory($index)"
                    >删除</el-button
                  >
                </template>
              </el-table-column>
            </el-table>
          </el-form-item> -->

          <el-form-item style="margin-top: 20px">
            <el-button type="primary" @click="submitForm()">保存</el-button>
            <el-button @click="$router.go(-1)">取消</el-button>
          </el-form-item>
        </el-form>
      </div>
    </div>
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
        Type: 4,
        AdvertUrl: "",
        AdvertPhoto: "",
        Agreement: "",
        WarmPrompt: "",
        ServicePhone: "",
        AdvertSysFunctionID: "",
        Categories: [],
        IsShowLostAndFound:null,
        ServiceAddressSysID:""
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
      broadcastCategorys:[]
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  mounted() {
    this.getConfig();
    this.getBroadcastConfig();
  },
  methods: {
    validateCategories(rule, value, callback) {
      if (!this.formData.Categories || this.formData.Categories.length <= 0) {
        callback(new Error(rule.message));
      } else {
        callback();
      }
    },
    delCategory(index) {
      var categories = this.formData.Categories || [];
      categories.splice(index, 1);
      this.formData.Categories = categories;
    },
    addCategory() {
      var categories = this.formData.Categories || [];
      categories.push({
        ID: "",
        Name: ""
      });
      this.formData.Categories = categories;
    },
    getConfig() {
      this.loading = true;
      getServiceRegisterConfig({ Type: this.formData.Type, MallID: this.mallId }).then(res => {
        debugger
        if (res.m == 1) {
          if (res.d.bizCode == 1) {
            if (res.d.data) {
              this.formData = _.cloneDeep(res.d.data);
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
            var serviceAddressSysData = await this.$refs.serviceAddressSys.getSysfunctionData();
          this.formData.ServiceAddressUrl = serviceAddressSysData.Url;
          this.formData.ServiceAddressSysID = serviceAddressSysData.SysId;
          updateServiceRegisterConfig(this.formData).then(res => {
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
    },
    getBroadcastConfig() {
      this.loading = true;
      getServiceRegisterConfig({ Type: 3, MallID: this.mallId }).then(res => {
        if (res.m == 1) {
          if (res.d.bizCode == 1) {
            if (res.d.data) {
             // this.formData = _.cloneDeep(res.d.data);
                this.broadcastCategorys=res.d.data.Categories||[]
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
  }
};
</script>
<style lang="scss" scoped>
</style>