<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1 style="font-size:18px">基础配置</h1>
      </div>
      <div class="mg-search-box">
        <el-form ref="form" :model="form" label-width="120px">
          <el-form-item label="提现说明设置：" label-width="170px" prop="withdrawalDescription">
            <el-input type="textarea" rows="8" maxlength="300" v-model="form.withdrawalDescription" placeholder="300个汉字以内" style="width:53%"></el-input>
          </el-form-item>
          <el-form-item label="金币兑换比例：" label-width="170px" prop="goldCoinsRatio">
            <el-input id="goldCoinsRatioId"
                      type="number" min="0"
                      v-model="form.goldCoinsRatio"
                      style="width:23%"
                      @change="handleChangeId()"
                      @keyup.native="UpNumber" @keydown.native="UpNumber"
            ></el-input>
            <span class="spanInput"> 金币兑换1元</span>
          </el-form-item>
          <el-form-item label-width="170px">
            <span class="spanInput">注意：电商类型任务需配置兑换比例，否则会导致商户接收任务奖励失败</span>
          </el-form-item>
        </el-form>
        <el-divider></el-divider>
        <div class="top20">
          <el-button type="primary" @click="saveConfig()" round>提 交</el-button>
          <el-button @click="baskList()" round>返 回</el-button>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import {
  updateBaseConfig,
  qryBaseConfig
} from "@/api/shjl-api";
import {mapGetters} from "vuex";

export default {
  components: {
  },
  data() {
    return {
      form: {
        goldCoinsRatio: null,
        withdrawalDescription: ""
      }
    }
  },
  methods: {
    UpNumber(e) {
      this.form.goldCoinsRatio = e.target.value.replace(/[^\d]/g, '')
    },
    saveConfig() {
      this.$refs.form.validate(valid => {
        if (valid) {
          updateBaseConfig(this.form).then(res => {
            if (res.m === 1) {
              if (res.d.bizCode === 1) {
                this.$message.success("提交成功");
                this.baskList();
              } else {
                this.$message.error(res.d.msg);
              }
            } else {
              this.$message.error(res.m);
            }
          });
        } else {
          return false;
        }
      });
    },
    getConfig() {
      qryBaseConfig(this.form).then(res => {
        if (res.m === 1) {
          if (res.d.bizCode === 1) {
            this.form.withdrawalDescription = res.d.data.withdrawalDescription;
            this.form.goldCoinsRatio = res.d.data.goldCoinsRatio;
          } else {
            this.$message.error(res.d.msg);
          }
        } else {
          this.$message.error(res.e);
        }
      })
    },
    handleChangeId() {
      var elementById = document.getElementById("goldCoinsRatioId");
      if (elementById.value < 0) {
        this.form.goldCoinsRatio = 0;
      }
    },
    baskList() {
      this.$router.push(`taskConfigList?mallID=${this.mallId}`);
    }
  },
  created() {
    this.getConfig()
  },
  computed: {
    ...mapGetters(["mallId"])
  },
};
</script>
<style scoped>
.mg-search-box {
  margin-left: 60px;
  width: 67%;
}

.top20 {
  margin-top: 20px;
  margin-left: 170px;
  margin-bottom: 20px;
}

.spanInput {
  font-size: 12.5px;
  color: #606266;
}
</style>