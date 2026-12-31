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
            <el-form-item label="使用环境 :" prop="mallEntType">
              <span v-if="mallApplyDetail.mallEntType == 1">正式</span>
              <span v-if="mallApplyDetail.mallEntType == 2">测试</span>
            </el-form-item>
            <el-form-item label="创建人姓名 :" prop="applicantName">
              <span>{{ mallApplyDetail.applicantName }}</span>
            </el-form-item>
            <el-form-item label="项目名称 :" prop="mallName">
              <span>{{ mallApplyDetail.mallName }}</span>
            </el-form-item>
            <el-form-item label="英文名 :" prop="mallEnName">
              <span>{{ mallApplyDetail.mallEnName }}</span>
            </el-form-item>
            <el-form-item label="项目地址 :" prop="mallAddress">
              <span>{{ getAddress(mallApplyDetail) }}</span>
            </el-form-item>
            <el-form-item label="地图坐标 :" prop="jwd">
              <span v-if="mallApplyDetail.mallLongitude"
                >经度 :{{ mallApplyDetail.mallLongitude }} 纬度 :{{
                  mallApplyDetail.mallLatitude
                }}</span
              >
            </el-form-item>
            <el-form-item label="项目层级 :" prop="projectGroupType">
              <span v-if="mallApplyDetail.projectGroupType == 1">单项目</span>
              <span v-if="mallApplyDetail.projectGroupType == 2">集团项目</span>
            </el-form-item>
            <el-form-item
              label="所属集团 :"
              prop="groupName"
              v-if="mallApplyDetail.projectGroupType == 2"
            >
              <span>{{ mallApplyDetail.groupName }}</span>
            </el-form-item>
            <el-form-item label="项目logo :" prop="comLogo">
              <img :src="mallApplyDetail.oriComLogo" class="image" />
            </el-form-item>
            <el-form-item label="客服电话 :" prop="comPhone">
              {{ mallApplyDetail.comPhone }}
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
import { getMallDetail } from "@/api/mallmanage";
import { parseFilePath } from "@/utils/img";
export default {
  data() {
    return {
      mallApplyDetail: {}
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

      let res = await getMallDetail(req);
      this.mallApplyDetail = res.d.data || {};
      this.loadPhoto();
    },
    getAddress(data) {
      if (data.mallAddress) {
        return (
          data.mallProvince + " " + data.mallCity + " " + data.mallDistrict + " " + data.mallAddress
        );
      }
    },
    loadPhoto() {
      if (this.mallApplyDetail.comLogo) {
        let file = parseFilePath(this.mallApplyDetail.comLogo);
        this.mallApplyDetail.oriComLogo = `${file.prev}`;
      }
    },
    goBack() {
      this.$router.push({
        name: "malllist"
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
