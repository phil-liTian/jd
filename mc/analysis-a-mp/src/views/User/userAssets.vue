<template>
  <div class="assets-info" v-loading="keepLoading" :element-loading-spinner="'cardloading loading'" element-loading-background="rgba(0, 0, 0, 0)">
    <div class="title">
      <h3>
        用户资产
      </h3>
    </div>
    <div class="content">
      <el-button type="primary"><i class="iconfont iconkaquan"></i> {{ couponCount }} 张券</el-button>
      <el-button type="primary"><i class="iconfont iconjifen"></i> {{ memberCardBonus }} 积分</el-button>
    </div>
  </div>
</template>

<script>
import _ from 'lodash'
import dayjs from 'dayjs'
import { getCouponCount, getUserProperty, getUserPropertyExtend, getLabelSummary } from '@/api/bi'

export default {
  data() {
    return {
      keepLoading: false,
      couponCount: 0,
      memberCardBonus: 0,
    }
  },
  methods: {
    async getUserProperty() {
      let userID = this.$route.query.userID
      if (!userID) return

      let { properties, memberCardBonus } = (await getUserProperty({ userID: userID })).data
      this.memberCardBonus = memberCardBonus
      let uid = properties.find(x => x.code == '_uid')
      if (uid) {
        let couponCount = await getCouponCount({ userID: uid.value })
        this.couponCount = couponCount.data
      }
    },
  },
  created() {
    this.getUserProperty()
  },
}
</script>

<style lang="scss" scoped>
.assets-info {
  padding-bottom: 15px;
  padding: 0 20px;
  .title {
    color: #929daa;
    margin-bottom: 15px;
    display: flex;
    justify-content: space-between;
    h3 {
      display: inline-block;
      color: #244159;
      font-size: 16px;
    }
    .title-r {
      display: flex;
      .title-item {
        height: 24px;
        line-height: 24px;
        padding: 0 10px;
        margin-right: 10px;
        background: rgba(95, 153, 255, 0.2);
        color: #5f99ff;
        font-weight: bold;
        border-radius: 10px;
        &:nth-of-type(2) {
          background: rgba(255, 133, 0, 0.2);
          color: #ff8500;
        }
      }
    }
  }
  .assets-tab {
    position: relative;
    margin-bottom: 20px;
    .el-select {
      margin-left: 15px;
    }
    .more-btn {
      position: absolute;
      right: 20px;
      top: 7px;
      color: #5f99ff;
      cursor: pointer;
    }
  }
  .content {
    display: flex;
    flex-wrap: wrap;
    gap: 10px;
    padding-bottom: 10px;
    .card-item {
      width: calc(25% - 10px);
      padding: 20px 0 20px 20px;
      background: rgba(95, 153, 255, 0.1);
      border-radius: 10px;
      display: flex;
      flex-direction: column;
      position: relative;
      overflow: hidden;
      &.one-item {
        background: rgb(0, 189, 145, 0.1);
        .tips {
          width: 50px;
          background: #00bc8f;
        }
      }
      .tips {
        position: absolute;
        top: 0;
        right: 0;
        width: 40px;
        height: 20px;
        border-radius: 5px;
        background: #5f99ff;
        border-radius: 0px 10px 0px 10px;
        display: flex;
        align-items: center;
        justify-content: center;
        font-size: 12px;
        color: #fff;
      }
      h3 {
        color: #244159;
        font-size: 18px;
      }
      p {
        color: #7b829d;
        font-size: 14px;
        margin: 10px 0;
      }
      .card-foot {
        color: #7b829d;
      }
    }
    .el-button {
      padding: 0;
      width: 120px;
      border: none;
      height: 32px;
      line-height: 32px;
      border-radius: 16px;
      cursor: auto;
      &:nth-of-type(1) {
        background: rgba(95, 153, 255, 0.2);
        color: #5f99ff;
      }
      &:nth-of-type(2) {
        background: rgba(255, 133, 0, 0.2);
        color: #ff8500;
      }
    }
  }
}
</style>
