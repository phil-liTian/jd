<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-edit-box">
          <el-steps
            :active="curactive"
            style="width: 1000px; margin: 0 auto 50px"
            finish-status="success"
          >
            <el-step title="创建工单"></el-step>
            <el-step title="销管审核"></el-step>
            <el-step title="项目/运营审核"></el-step>
            <el-step title="完成"></el-step>
          </el-steps>
          <el-form
            v-if="curactive == 0"
            style="width: 1100px; margin: 0 auto"
            ref="form"
            :model="form"
            :rules="rules"
            label-width="230px"
            size="large"
          >
            <div class="mg-tit-bar">
              <h1>创建BI项目申请</h1>
            </div>
            <el-form-item label=""> </el-form-item>
            <el-form-item label="申请人姓名 " prop="applicantName">
              <el-input
                v-model="form.applicantName"
                clearable
                placeholder="请输入申请人姓名"
                class="wd-500"
                maxlength="30"
                show-word-limit
              ></el-input>
            </el-form-item>
            <el-form-item label="BI项目组名称 :" prop="applyName">
              <el-input
                v-model="form.applyName"
                clearable
                placeholder="请输入项目组名称"
                class="wd-500"
              ></el-input>
            </el-form-item>
            <el-form-item label="选择项目 :" prop="mallIds">
              <el-select
                v-model="form.mallIds"
                class="wd-500"
                clearable
                placeholder="请选择"
                :multiple="true"
                filterable
              >
                <el-option
                  v-for="item in mallList"
                  :key="item.id"
                  :label="'[' + item.id + ']' + item.name"
                  :value="item.id"
                />
              </el-select>
            </el-form-item>
            <el-form-item label="开通原因 :" prop="reasonTypeId">
              <el-select
                v-model="form.reasonTypeId"
                class="wd-500"
                clearable
                placeholder="请选择"
                @change="chooseOthers"
              >
                <el-option :value="1" label="项目创建时未同步开通"></el-option>
                <el-option :value="2" label="多商城BI数据统计"></el-option>
                <el-option :value="3" label="其他"></el-option>
              </el-select>
            </el-form-item>
            <el-form-item label="描述 :" prop="remark" v-show="showRemark">
              <el-input
                v-model="form.remark"
                clearable
                placeholder="请输入备注"
                class="wd-500"
              ></el-input>
            </el-form-item>
            <el-form-item>
              <el-button @click="goBack">取消</el-button>
              <el-button type="primary" @click.prevent="onSubmit(2)">保存BI项目组</el-button>
              <el-button type="primary" @click.prevent="onSubmit(1)">提交工单</el-button>
            </el-form-item>
          </el-form>
          <Over v-if="curactive == 3"></Over>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import Over from "@/components/Over";
import { applyProject, checkSameGroup } from "@/api/projectapply";
import { getMallBriList } from "@/api/service";
import { mapGetters } from "vuex";
import enumData from "@/utils/enum";
export default {
  components: {
    Over
  },
  data() {
    let checkRemark = (rule, value, callback) => {
      if (this.form.reasonTypeId == 3) {
        if (!value) {
          callback(new Error("请输入备注"));
        }
      }
      callback();
    };
    return {
      curactive: 0,
      showRemark: false,
      form: {
        mallIds: null,
        applyName: null,
        reasonTypeId: null,
        remark: null,
        tempStorage: null,
        applicantName: this.$store.getters.userInfo.NickName
      },
      mallList: [],
      showEnumData: "",
      rules: {
        applicantName: [{ required: true, message: "请输入申请人姓名", trigger: "change" }],
        applyName: [{ required: true, message: "请输入项目组名称", trigger: "blur" }],
        mallIds: [{ required: true, message: "请选择项目", trigger: "blur" }],
        reasonTypeId: [{ required: true, message: "请选择开通原因", trigger: "change" }],
        remark: [{ message: "", trigger: "blur", validator: checkRemark }]
      }
    };
  },
  created() {
    this.showEnumData = enumData;
  },
  mounted() {
    this.getMallList();
  },
  computed: {
    ...mapGetters(["userInfo"])
  },
  methods: {
    chooseOthers(value) {
      if (value == 3) {
        this.showRemark = true;
      } else {
        this.showRemark = false;
        this.form.remark = "";
      }
    },
    async getMallList() {
      let res = await getMallBriList();
      this.mallList = res.d.data || {};
    },
    // 提交工单
    async onSubmit(value) {
      this.form.tempStorage = value;
      this.$refs.form.validate(async valid => {
        if (!valid) {
          return;
        }
        // var sameGroup = false;
        // if (this.form.mallIds.length > 1) {
        //   await checkSameGroup({ mallIds: this.form.mallIds }).then(res => {
        //     sameGroup = res.m == 1 && res.data == null;
        //   });
        // }
        // if (sameGroup == true) {
        //   this.$confirm("所选项目不属于同一个MP集团，是否继续", "提示", {
        //     confirmButtonText: "确定",
        //     cancelButtonText: "取消",
        //     type: "warning"
        //   }).then(async () => {
        //     let res = await applyProject(this.form);
        //     this.resultCallback(res);
        //   });
        // } else {
        //   let res = await applyProject(this.form);
        //   this.resultCallback(res);
        // }
          let res = await applyProject(this.form);
          this.resultCallback(res);
      });
    },
    resultCallback(res, info) {
      let { bizCode, msg } = res.d || {};
      if (bizCode == 1) {
        this.$message.success(info == null ? "保存成功" : info);
        this.goBack();
      } else {
        this.$message.error(msg);
      }
    },
    goBack() {
      this.$router.push({
        name: "projectApplyList",
        query: { a: "2" }
      });
    }
  }
};
</script>
<style lang="scss" scoped>
::v-deep .avatar-uploader .el-upload {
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
  width: 200px;
  height: 200px;
  line-height: 200px;
  text-align: center;
}
.avatar {
  width: 200px;
  height: 200px;
  display: block;
}
</style>