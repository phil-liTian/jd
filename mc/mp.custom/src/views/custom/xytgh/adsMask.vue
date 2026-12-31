<template>
  <div class="app-container" v-loading="loading">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <el-form ref="ruleForm" :rules="rules" :model="formData" label-width="100px" v-if="!loading">
          <el-form-item label="广告标题" prop="Title" style="width: 700px">
            <el-input v-model="formData.Title"></el-input>
          </el-form-item>
          <el-form-item label="触发条件" prop="TriggerType">
            <el-select v-model="formData.TriggerType" placeholder="请选择" style="width: 600px">
              <el-option label="首次" :value="0"> </el-option>
              <el-option label="每天首次打开" :value="1"> </el-option>
              <el-option label="每次" :value="2"> </el-option>
            </el-select>
          </el-form-item>
          <el-form-item label="展示时间" prop="TimeData">
            <el-date-picker
              v-model="formData.TimeData"
              type="datetimerange"
              range-separator="至"
              start-placeholder="开始日期"
              end-placeholder="结束日期"
            >
            </el-date-picker>
          </el-form-item>
          <el-form-item label="图片" prop="Photo">
            <customUpload
              :height="388"
              :width="355"
              :ShowSty="{ width: 177, height: 194 }"
              fKey="Photo"
              v-model="formData"
              style="width: 600px"
            ></customUpload>
          </el-form-item>
          <el-form-item label="跳转链接" prop="SysfunctionID">
            <custom-system
              ref="editSys"
              :sysId="formData.SysfunctionID"
              v-model="formData.SysfunctionID"
            ></custom-system>
          </el-form-item>
          <el-form-item style="margin-top: 20px">
            <el-button type="primary" @click="submitForm()">保存</el-button>
            <el-button type="primary" @click="cancelForm()">取消</el-button>
          </el-form-item>
        </el-form>
      </div>
    </div>
  </div>
</template>
<script>
import { GetAdsMaskByMallID, UpdateAdsMask } from "@/api/xytgh-api";
import customUpload from "@/components/customUpload";
import customSystem from "@/components/custom-system";
import { mapGetters } from "vuex";
export default {
  components: {
    customUpload,
    customSystem
  },
  data() {
    return {
      formData: {
        ID: 0,
        Title: "",
        TriggerType: "",
        StartTime: "",
        EndTime: "",
        Photo: "",
        PhotoList: [],
        Url: "",
        SysfunctionID: "",
        TimeData: []
      },
      rules: {
        Title: [{ required: true, message: "请输入广告标题", trigger: "blur" }],
        TriggerType: [{ required: true, message: "请选择触发条件", trigger: "blur" }],
        TimeData: [{ required: true, message: "请选择展示时间", trigger: "change" }],
        Photo: [{ required: true, message: "请选择图片", trigger: "change" }],
        SysfunctionID: [{ required: true, message: "请选择跳转地址", trigger: "change" }]
      },
      loading: true
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  mounted() {
    this.getAdsMaskByMallID();
  },
  methods: {
    async submitForm() {
      var sysData =await  this.$refs.editSys.getSysfunctionData();
      this.formData.Url = sysData.Url;
      this.formData.SysfunctionID = sysData.SysId;
      this.$refs["ruleForm"].validate(valid => {
        if (valid) {
          this.loading = true;
          var postDate = this.formData;
          postDate.StartTime = this.formData.TimeData[0];
          postDate.EndTime = this.formData.TimeData[1];
          UpdateAdsMask(this.formData).then(response => {
            if (response.m == 1) {
              this.$message({
                message: "操作成功",
                type: "success",
                onClose: ()=>{
                    this.getAdsMaskByMallID()
                },duration:2000
              });
            } else {
              this.$message.error(response.e);
            }
          });
        } else {
          console.log("error submit!!");
          return false;
        }
      });
    },
    getAdsMaskByMallID() {
      GetAdsMaskByMallID({}).then(res => {
        if (res.m == 1) {
          if (res.d) {
              var data=res.d
              data.TimeData=[data.StartTime,data.EndTime]
            this.formData =data
          }

          this.loading = false;
        } else {
          this.$message({
            message: "获取数据失败",
            type: "error"
          });
        }
      });
    },
    cancelForm(){
        this.loading = true;
        this.getAdsMaskByMallID()
    }
  }
};
</script>