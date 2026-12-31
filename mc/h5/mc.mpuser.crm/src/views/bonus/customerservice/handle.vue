<template>
  <div class="app-container">
    <div class="mmp-m-main pg-box">
      <page-head :name="`积分管理 - ${name}`" :link="-1"></page-head>
      <div class="m-tabs">
        <customer-service-public
          :type="2"
          @submit="updateCsBonus"
          :loading="loading"
          :message="message"
        ></customer-service-public>
      </div>
    </div>
  </div>
</template>

<script>
import { getBonusDetail, updateCsBonus } from "@/api/memberpool";
import customerServicePublic from "./components/public";
export default {
  name: "customer-service-handle",
  components: {
    customerServicePublic,
  },
  data() {
    return {
      name: "消费积分处理",
      loading: false,
      message: null,
    };
  },
  created() {
    this.getBonusDetail();
  },
  methods: {
    updateCsBonus(_data) {
      updateCsBonus({ ..._data, id: this.$route.query.id })
        .then((res) => {
          this.loading = false;
          if (res && res.bizCode == 1) {
            this.$message({
              message: "提交成功",
              type: "success",
            });
            setTimeout(() => {
              this.$router.go(-1);
            }, 500);
          } else {
            this.$message.error(res.msg);
          }
        })
        .catch((err) => {
          this.loading = false;
        });
    },
    getBonusDetail() {
      getBonusDetail({ id: this.$route.query.id })
        .then((res) => {
          if (res && res.bizCode == 1) {
            this.message = res.data;
          }
        })
        .catch((err) => {});
    },
  },
};
</script>

<style lang="scss" scoped>
.mmp-m-main {
  padding: 10px 20px;
  .m-title {
    display: flex;
    justify-content: space-between;
    strong {
      font-size: 18px;
      line-height: 46px;
    }
  }
  .m-tabs {
    margin-top: 20px;
  }
}
</style>