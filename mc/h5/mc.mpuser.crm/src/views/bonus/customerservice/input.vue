<template>
  <div class="app-container">
    <div class="mmp-m-main pg-box">
      <page-head :name="`积分管理 - ${name}`" :link="-1"></page-head>
      <div class="m-tabs">
        <customer-service-public :type="1" @submit="addCsBonus" :loading="loading"  ref="cComponent"></customer-service-public>
      </div>
    </div>
  </div>
</template>

<script>
import customerServicePublic from "./components/public";
import { addCsBonus } from "@/api/memberpool";

export default {
  name: "customer-service-input",
  components: {
    customerServicePublic,
  },
  data() {
    return {
      name: "消费积分录入",
      loading: false,
    };
  },
  methods: {
    addCsBonus(_data) {
      this.loading = true;
      addCsBonus(_data)
        .then((res) => {
          this.loading = false;
          if (res && (res.bizCode == 1 || res.bizCode == 3002)) {
            debugger;
            this.$message({
              message: res.bizCode == 3002 ? res.msg : "提交成功",
              type: "success",
              duration: 900,
              onClose: () => {
                this.$refs.cComponent.clearData();
                this.$refs.cComponent.getMessage();
                this.$router.go(-1);
              },
            });
          } else {
            this.$message.error(res.msg);
          }
        })
        .catch((err) => {
          this.loading = false;
        });
    },
  },
};
</script>

<style lang="scss" scoped>
.mmp-m-main {
  padding: 10px 0px;
  .m-tabs {
    margin-top: 20px;
    padding: 0 20px;
  }
}
</style>