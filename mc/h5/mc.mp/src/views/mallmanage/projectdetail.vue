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
            <el-form-item label="创建人姓名 :" prop="applicantName">
              <span>{{ projectApplyDetail.applicantName }}</span>
            </el-form-item>
            <el-form-item label="BI项目名称 :" prop="projectName">
              <span>{{ projectApplyDetail.projectName }}</span>
            </el-form-item>
            <el-form-item label="项目类型 :" prop="projectGroupType">
              <span v-if="projectApplyDetail.projectGroupType == 1">单项目</span>
              <span v-if="projectApplyDetail.projectGroupType == 2">多项目</span>
            </el-form-item>
            <el-form-item label="选择项目 :" prop="mallNames">
              <span v-for="item in projectApplyDetail.mallNames" :key="item">{{ item }}<br /></span>
            </el-form-item>
            <el-form-item label="英文名 :" prop="projectEnName">
              <span>{{ projectApplyDetail.projectEnName }}</span>
            </el-form-item>
            <el-form-item label="项目用途 :" prop="projectEntType">
              <span v-if="projectApplyDetail.projectEntType == 1">正式</span>
              <span v-if="projectApplyDetail.projectEntType == 3">测试</span>
            </el-form-item>
            <el-form-item label="数据统计开始时间 :" prop="projectStartDate">
              {{ projectApplyDetail.projectStartDate }}
            </el-form-item>
            <el-form-item label="城市：" prop="city" v-if="projectApplyDetail.city">
              {{ projectApplyDetail.city }}
            </el-form-item>
            <el-form-item>
              <el-button type="primary" @click.prevent="goBack">关闭</el-button>
            </el-form-item>
          </el-form>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import { getProjectDetail } from "@/api/mallmanage";
export default {
  data() {
    return {
      projectApplyDetail: {}
    };
  },
  created() {
    this.id = this.$route.query.id;
  },
  mounted() {
    this.getDetail();
  },
  methods: {
    async getDetail() {
      var req = {
        projectApplyId: this.id
      };

      let res = await getProjectDetail(req);
      this.projectApplyDetail = res.d.data || {};
    },
    goBack() {
      this.$router.push({
        name: "projectlist"
      });
    }
  }
};
</script>
<style lang="scss" scoped></style>
