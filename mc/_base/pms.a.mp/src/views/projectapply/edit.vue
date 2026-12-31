<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-edit-box">
          <el-form
            style="width: 1100px; margin: 0 auto"
            ref="form"
            :model="form"
            :rules="rules"
            label-width="230px"
            size="large"
          >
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
            <el-form-item label="BI项目组名称" prop="applyName">
              <el-input
                v-model="form.applyName"
                clearable
                placeholder="请输入项目组名称"
                class="wd-500"
                maxlength="30"
              ></el-input>
            </el-form-item>
            <el-form-item label="选择项目" prop="mallIds">
              <el-select
                v-model="form.mallIds"
                style="width: 60%"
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
            <el-form-item label="开通原因" prop="reasonTypeId">
              <el-select
                v-model="form.reasonTypeId"
                style="width: 60%"
                clearable
                placeholder="请选择"
                @change="chooseOthers"
              >
                <el-option :value="1" label="项目创建时为同步开通"></el-option>
                <el-option :value="2" label="多商城BI数据统计"></el-option>
                <el-option :value="3" label="其他"></el-option>
              </el-select>
            </el-form-item>
            <el-form-item label="描述" prop="remark" v-show="showRemark">
              <el-input
                v-model="form.remark"
                clearable
                placeholder="请输入备注"
                class="wd-500"
                maxlength="60"
              ></el-input>
            </el-form-item>
            <el-form-item>
              <el-button @click="goBack">取消</el-button>
              <el-button
                type="primary"
                v-show="form.approveStatus == 0"
                @click.prevent="onSubmit(2)"
                >保存BI项目</el-button
              >
              <el-button type="primary" @click.prevent="onSubmit(1)">提交工单</el-button>
            </el-form-item>
          </el-form>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import Over from "@/components/Over";
import { queryProjectDetail, applyProject,checkSameGroup } from "@/api/projectapply";
import { getMallBriList } from "@/api/service";
import enumData from "@/utils/enum";
import { mapGetters } from "vuex";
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
      showRemark: false,
      id: null,
      mallList: [],
      form: {
        approveStatus: "",
        applicantName: this.$store.getters.userInfo.NickName
      },
      showEnumData: "",
      rules: {
        applyName: [{ required: true, message: "请输入项目组名称", trigger: "blur" }],
        mallIds: [{ required: true, message: "请选择项目", trigger: "blur" }],
        reasonTypeId: [{ required: true, message: "请选择开通原因", trigger: "blur" }],
        remark: [{ message: "", trigger: "blur", validator: checkRemark }],
        applicantName: [{ required: true, message: "请输入申请人姓名", trigger: "change" }]
      }
    };
  },
  created() {
    this.showEnumData = enumData;
    this.id = this.$route.query.id;
  },
  mounted() {
    this.getDetail();
    this.getMallList();
  },
  computed: {
    ...mapGetters(["userInfo"])
  },
  methods: {
    async getMallList() {
      let res = await getMallBriList();
      this.mallList = res.d.data || {};
    },
    async getDetail() {
      var req = {
        id: this.id
      };

      let res = await queryProjectDetail(req);
      this.form = res.d.data || {};
      // map(Number)转为数字
      this.form.mallIds = this.form.mallIds.split(",").map(Number);
      this.showRemark = this.form.reasonTypeId == 3;
    },
    chooseOthers(value) {
      if (value == 3) {
        this.showRemark = true;
      } else {
        this.showRemark = false;
        this.form.remark = "";
      }
    },
    // 提交工单
    onSubmit(value) {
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