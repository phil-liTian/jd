<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="skin-lay">
        <el-radio-group v-model="formData.energySkinType" class="radio-lay">
          <el-radio :label="1">皮肤1</el-radio>
          <el-radio :label="2">皮肤2</el-radio>
          <el-radio :label="3">皮肤3</el-radio>
        </el-radio-group>
        <div class="img-lay">
          <el-image v-for="item in imgs" class="img" :key="item" :src="item"></el-image>
        </div>
      </div>
      <el-button
        type="primary"
        style="margin: 20px;"
        @click="updateSkinConfig"
        v-if="checkPermission('HJ_ENERGY_BASE_CONFIG_EDIT')"
        >保存</el-button
      >
    </div>
  </div>
</template>

<script>
import { UpdateSkinConfig } from "@/api/hj-energy-api";
export default {
  components: {},
  computed: {},
  props: ["config"],
  data() {
    return {
      imgs: [
        "https://i1.mallcoo.cn/sp_mall/7cw95685-ccd8-4253-bda8-7cc499e14ac0.png",
        "https://i1.mallcoo.cn/sp_mall/7ewe57ad-ad41-4dc9-9334-5bf07e2f9111.png",
        "https://i1.mallcoo.cn/sp_mall/70y2f02e-2776-47c5-b116-306349c853a5.png"
      ],
      formData: {
        energySkinType: ""
      }
    };
  },
  watch: {
    config(value) {
      this.formData.energySkinType = value.energySkinType ? value.energySkinType : "";
    }
  },
  methods: {
    updateSkinConfig() {
      UpdateSkinConfig(this.formData).then(res => {
        if (res.m == 1) {
          if (res.d.bizCode == 1 && res.d.data) {
            this.$message.success("保存成功");
          }
        } else {
          this.$message.error(res.e);
        }
      });
    }
  },
  mounted() {}
};
</script>
<style scoped>
.skin-lay {
  width: fit-content;
}
.radio-lay {
  display: flex;
  justify-content: space-around;
}
.img-lay {
  display: flex;
  width: 100%;
  margin: 20px 0;
  .img {
    width: 288px;
    height: 625px;
    margin-left: 20px;
  }
}
</style>
