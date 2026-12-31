<template>
  <div class="">
    <component :is="rule"></component>
  </div>
</template>

<script>
import { mapGetters } from "vuex";
import { GetQualificationBaseInfo } from "@/api/pay";
import { param2Obj } from "@/utils";
import standard from "./components/standard.vue"; // 标准优惠规则
import tgl from "./components/tgl.vue"; // 太古里定制优惠规则
import ydg from "./components/ydg.vue"; // 颐堤港定制优惠规则

export default {
  components: {
    standard,
    tgl,
    ydg
  },
  data() {
    return {
      rule: ""
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  mounted() {
    this.getQualificationBaseInfo();
  },
  methods: {
    async getQualificationBaseInfo() {
      const { SceneID, BusiType } = param2Obj(location.href);
      try {
        const res = await GetQualificationBaseInfo({
          mallID: this.mallId,
          busiType: BusiType,
          sceneID: SceneID
        });
        if (res?.m === 1) {
          if (res.d?.BackUrl) {
            const { rule } = param2Obj(
              res.d.BackUrl.indexOf("?") > -1 ? res.d.BackUrl : "?" + res.d.BackUrl
            );
            if (rule) {
              this.rule = rule;
              return;
            }
          }
        }
        this.rule = "standard";
      } catch (e) {
        this.$message({
          type: "error",
          message: "请求异常，请刷新后重试",
          offset: 200,
          duration: 2000
        });
      }
    }
  }
};
</script>
<style lang="scss" scoped></style>
