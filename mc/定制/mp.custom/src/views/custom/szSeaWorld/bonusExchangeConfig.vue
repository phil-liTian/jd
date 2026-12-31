<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1 style="font-size:18px">基础配置</h1>
      </div>
      <div class="mg-search-box">
        <el-form ref="form" :model="form" label-width="120px">
          <el-form-item label="兑换规则：" label-width="170px" prop="goldCoinsRatio">
            <span class="spanInput"> 每消耗 </span>
            <el-input id="trdPointInputId" type="number" min="1" v-model="form.trdPoint" style="width:100px"
              @change.native="handleChangeId" @keyup.native="UpNumber" @keydown.native="UpNumber"></el-input>
            <span class="spanInput"> 荟豆 </span>
            <span class="spanInput"> 获得积分 </span>
            <el-input id="bonusInputId" type="number" min="1" v-model="form.bonus" style="width:100px"
              @change.native="handleChangeId" @keyup.native="UpNumber" @keydown.native="UpNumber"></el-input>
          </el-form-item>
        </el-form>
        <el-divider></el-divider>
        <div class="top20">
          <el-button type="primary" @click="saveConfig()" round>保 存</el-button>
          <!-- <el-button @click="baskList()" round>返 回</el-button> -->
        </div>
      </div>
    </div>
  </div>
</template>

<script>

import { getBonusExchangeConfig, saveBonusExchangeConfig } from "@/api/szSeaWorld-api";

import { mapGetters } from "vuex";

export default {
  components: {
  },
  data() {
    return {
      form: {
        trdPoint: 1,
        bonus: 1,
      }
    }
  },
  methods: {
    UpNumber(e) {
      e.target.value = e.target.value.replace(/[^\d]/g, '').replace(/\*[.]\*/g, '')
    },
    saveConfig() {
      this.$refs.form.validate(valid => {
        if (valid) {
          //save
          saveBonusExchangeConfig(this.form).then(res => {
            if (res.m === 1) {
              this.$message.success("操作成功");
            } else {
              this.$message.error(res.e);
            }
          })
        } else {
          return false;
        }
      });
    },
    getConfig() {
      getBonusExchangeConfig({}).then(res => {
        console.log(res);
        if (res.d != null) {
          this.form.trdPoint = res.d.TrdPoint;
          this.form.bonus = res.d.Bonus;
        }
      });
    },
    handleChangeId(e) {
      if (e.target.valueAsNumber < 1) {
        e.target.value = 1;
      }
      //console.log(e);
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