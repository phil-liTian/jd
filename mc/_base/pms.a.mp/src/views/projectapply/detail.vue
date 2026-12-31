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
            label-width="230px"
            size="large"
          >
            <el-form-item label="申请人姓名 :" prop="applicantName">
              <span>{{ projectDetail.applicantName }}</span>
            </el-form-item>
            <el-form-item label="BI项目组名称 :" prop="applyName">
              <span>{{ projectDetail.applyName }}</span>
            </el-form-item>
            <el-form-item label="选择项目 :" prop="mallNames">
              <span v-for="item in projectDetail.mallNames" :key="item">{{ item }}<br /></span>
            </el-form-item>
            <el-form-item label="开通原因 :" prop="reasonTypeId">
              <span>{{ showEnumData.projectReasonType[projectDetail.reasonTypeId] }} </span>
            </el-form-item>
            <el-form-item label="描述 :" prop="remark" v-show="projectDetail.reasonTypeId == 3">
              <span>{{ projectDetail.remark }}</span>
            </el-form-item>
            <el-form-item label="项目名称 :" prop="projectName">
              <span>{{ projectDetail.projectName }}</span>
            </el-form-item>
            <el-form-item label="英文名称 :" prop="projectEnName">
              <span>{{ projectDetail.projectEnName }}</span>
            </el-form-item>
            <el-form-item label="项目类型 :" prop="projectGroupType">
              <span>{{ projectDetail.projectGroupType == 1 ? "单项目" : "集团项目" }}</span>
            </el-form-item>
            <el-form-item label="项目用途 :" prop="projectEntType">
              <span>{{ showEnumData.projectEntType[projectDetail.projectEntType] }} </span>
            </el-form-item>
            <el-form-item label="数据统计开始时间 :" prop="projectStartDate">
              <span>{{ projectDetail.projectStartDate }}</span>
            </el-form-item>
            <el-form-item>
              <el-button type="primary" @click.prevent="goBack">返回</el-button>
            </el-form-item>
          </el-form>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import Over from "@/components/Over";
import { queryProjectDetail } from "@/api/projectapply";
import { getMallBriList } from "@/api/service";
import enumData from "@/utils/enum";
export default {
  components: {
    Over
  },
  data() {
    return {
      showRemark: false,
      id: null,
      mallList: [],
      projectDetail: {},
      showEnumData: ""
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
      this.projectDetail = res.d.data || {};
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