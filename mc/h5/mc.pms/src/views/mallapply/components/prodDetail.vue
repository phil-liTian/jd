<template>
  <div class="app-container">
    <div v-show="this.form.isEnable > 0" class="mg-edit-box wd-1000">
      <el-form ref="form" :model="form" label-width="230px" size="large">
        <el-form-item prop="orderType" label="使用状态">
          <span v-if="form.orderType == 1">试用</span>
          <span v-else>付费</span>
        </el-form-item>
        <el-form-item label="开通的产品">
          <div v-show="form.mallProdList && form.mallProdList.length > 0">
            <strong style="font-size: 18px">应用产品</strong>
            <el-table :data="form.mallProdList" border>
              <el-table-column prop="code" label="产品编号"> </el-table-column>
              <el-table-column prop="name" label="产品名称"> </el-table-column>
            </el-table>
          </div>
          <div v-show="form.projectProdList && form.projectProdList.length > 0">
            <strong style="font-size: 18px">数据产品</strong>
            <el-table :data="form.projectProdList" border>
              <el-table-column prop="code" label="产品编号"> </el-table-column>
              <el-table-column prop="name" label="产品名称"> </el-table-column>
            </el-table>
          </div>
        </el-form-item>

        <el-form-item v-if="form.orderType == 1" label="试用开始时间">
          <span>{{ form.startTime }}</span>
        </el-form-item>
        <el-form-item v-if="form.orderType == 2" prop="signType" label="签约类型">
          <span v-if="form.signType == 1">双签</span>
          <span v-if="form.signType == 2">无合同</span>
          <span v-if="form.signType == 3">无收入</span>
        </el-form-item>
          <el-form-item
            v-if="form.orderType == 2 && form.feeType == 0"
            label="附件"
          >
            <div>
              <p
                v-for="item in form.fileList"
                :key="item.id"
                @click="downHandle(item)"
                class="download-btn"
              >
                {{ item.name }}
              </p>
            </div>
          </el-form-item>
        <el-form-item
          v-if="form.orderType == 2 && form.signType == 1"
          prop="contractNo"
          label="合同编号"
        >
          <span>{{ form.contractNo }}</span>
        </el-form-item>
        <el-form-item v-show="stepnum != 2">
          <el-button type="primary" @click.prevent="goList">已知晓</el-button>
        </el-form-item>
      </el-form>
    </div>
  </div>
</template>

<script>
import { DownLoad } from "@/api/upload";
import { getMallProdApply } from "@/api/mallapply";
import delay from "../../maint/components/delay.vue";
export default {
  components: { delay },
  props: {
    stepnum: {
      type: Number | String,
      default: ""
    }
  },
  data() {
    return {
      id: 0,
      form: {
        isEnable: 1,
        orderType: 2,
        feeType:0,
        startTime: null,
        mallProdList: [],
        projectProdList: [],
        signType: 1,
        contractDays: null,
        contractNo: "",
        fileList: []
      }
    };
  },
  mounted() {
    this.id = this.$route.query.id;
    this.getDetail();
  },
  methods: {
    getDetail() {      
      if (this.id > 0) {
        getMallProdApply({ id: this.id }).then(res => {
          this.form.isApply = false;          
          if (res.m == 1 && res.d.bizCode == 1 && res.d.data) {            
            this.form.isEnable = res.d.data.isEnable;
            this.form.orderType = res.d.data.orderType;
            this.form.startTime = res.d.data.startTime;
            this.form.signType = res.d.data.signType;
            this.form.contractDays = res.d.data.contractDays;
            this.form.contractNo = res.d.data.contractNo;
            this.form.fileList = res.d.data.fileList;
            this.form.mallProdList = res.d.data.mallProdList;
            this.form.projectProdList = res.d.data.projectProdList;            
            this.$emit("handleMethod", res.d.data.isEnable == 1);
          }
        });
      }
    },
    downHandle({ url, name }) {
      DownLoad({
        url: url,
        params: { AuthType: 3 },
        responseType: "blob"
      }).then(res => {
        let url = window.URL.createObjectURL(new Blob([res.data]));
        let link = document.createElement("a");
        link.style.display = "none";
        link.href = url;
        link.download = name;
        document.body.appendChild(link);
        link.click();
      });
    },
    goList() {
      this.$router.push({
        name: "mallApplyList",
        query: { a: "1" }
      });
    }
  }
};
</script>
<style lang="scss" scoped>
.download-btn {
  color: #409eff;
  cursor: pointer;
  &:hover {
    text-decoration: underline;
  }
}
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
  width: 120px;
  height: 120px;
  line-height: 120px;
  text-align: center;
}
.avatar {
  width: 120px;
  height: 120px;
  display: block;
}
</style>