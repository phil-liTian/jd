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
            style="width: 1200px; margin: 0 auto 50px"
            finish-status="success"
          >
            <el-step title="创建工单"></el-step>
            <el-step title="销管审核"></el-step>
            <el-step title="项目审核"></el-step>
            <el-step title="运营审核"></el-step>
            <el-step title="完成"></el-step>
          </el-steps>
          <Info
            v-if="curactive == 0 && infoActive == 'info'"
            @infoCurHandle="curHandle"
            @infoHandle="infoHandle"
            @applyIdHandle="applyIdHandle"
            :stepnum="2"
            :isEdit="true"
            :result="result"
          ></Info>
          <Product
            v-if="curactive == 0 && infoActive == 'product'"
            @infoCurHandle="curHandle"
            @infoHandle="infoHandle"
            :applyId="applyId"
          ></Product>
          <Step2
            v-if="curactive == 1"
            @curHandle="curHandle"
            :result="result"
            :curactive="curactive"
          ></Step2>
          <Step3
            v-if="curactive == 2"
            @curHandle="curHandle"
            :result="result"
            :curactive="curactive"
          ></Step3>
          <Step4
            v-if="curactive == 3"
            @curHandle="curHandle"
            :result="result"
            :curactive="curactive"
          ></Step4>
          <Over v-if="curactive == 4"></Over>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import Over from "@/components/Over";
import Info from "./components/info";
import Product from "./components/product";
import Step2 from "./components/step2";
import Step3 from "./components/step3";
import Step4 from "./components/step4";
import { getMallApplyDetail } from "@/api/mallapply";
import { parseFilePath } from "@/utils/img";
export default {
  components: {
    Over,
    Info,
    Product,
    Step2,
    Step3,
    Step4
  },
  data() {
    return {
      curactive: 0,
      infoActive: "info",
      result: {},
      applyId: 0
    };
  },
  created() {},
  mounted() {
    // 编辑/审核时会走这块逻辑
    if (this.$route.query.id != null) {
      this.id = this.$route.query.id;
      this.applyId = this.$route.query.id;
      this.curactive = +this.$route.query.curactive;
      this.getDetail();
    }
  },
  methods: {
    curHandle(val) {
      this.curactive = val;
    },
    infoHandle(val) {
      this.infoActive = val;
    },
    applyIdHandle(val) {
      this.applyId = val;
    },
    // 编辑/审核时会走这块逻辑
    async getDetail() {
      var req = {
        id: this.id
      };

      let res = await getMallApplyDetail(req);
      let data = res.d.data || {};

      // 这些值后端数据库默认值为0，为了不影响页面显示，此处做特殊处理
      if (data.mallProvinceId == 0) {
        data.mallProvinceId = null;
        data.mallCityId = null;
        data.mallDistrictId = null;
      }

      if (data.comProvinceId == 0) {
        data.comProvinceId = null;
        data.comCityId = null;
        data.comDistrictId = null;
      }

      if (data.mallLongitude == 0) {
        data.mallLongitude = null;
      }

      if (data.mallLatitude == 0) {
        data.mallLatitude = null;
      }

      if (data.signAreaId == 0) {
        data.signAreaId = null;
      }

      if (data.groupId == 0) {
        data.groupId = null;
      }

      if (data.crmType == 0) {
        data.crmType = null;
      }

      if (data.itemTypePrimaryId == 0) {
        data.itemTypePrimaryId = null;
      }

      if (data.itemTypeSecondId == 0) {
        data.itemTypeSecondId = null;
      }

      if(data.bizManagerId) {
        data.bizManagerVal = `${data.bizManagerId}__${data.bizManager}__${data.bizManagerName}`
      }

      if(data.projectManagerId) {
        data.projectManagerVal = `${data.projectManagerId}__${data.projectManager}__${data.projectManagerName}`
      }

      if(data.custManagerId) {
        data.custManagerVal = `${data.custManagerId}__${data.custManager}__${data.custManagerName}`
      }

      this.loadPhoto(data);
      this.result = { ...data };
    },
    loadPhoto(data) {
      if (data.comLogo) {
        let file = parseFilePath(data.comLogo);
        data.oriComLogo = `${file.prev}`;
      }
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