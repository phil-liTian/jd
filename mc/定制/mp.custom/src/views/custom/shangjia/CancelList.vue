<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>

      <customTable ref="customTab" v-model="searchData" :SearchFun="getCancelList" :ResetFun="resetFun">
        <template #SearchContent>
          <el-form ref="form" label-width="170px" size="large">
            <el-row>
              <el-col :span="8">
                <el-form-item label="券名称">
                  <el-input placeholder="券名称" v-model="searchData.couponName" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="券码">
                  <el-input placeholder="券码" v-model="searchData.vCode" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="手机号">
                  <el-input placeholder="手机号" v-model="searchData.mobile" clearable></el-input>
                </el-form-item>
              </el-col>
            </el-row>
          </el-form>
        </template>

        <template #ActionBtn>
          <el-button plain size="small" v-if="checkPermission('SJ_CancelByVCode')" @click="gotoCancel()" type="primary">作废券</el-button>
        </template>

        <template #TableContent>
          <el-table-column prop="recordNo" width="120" label="编号"></el-table-column>
          <el-table-column prop="couponName" label="券名称"></el-table-column>
          <el-table-column prop="vCode" label="券码"></el-table-column>
          <el-table-column prop="userID" label="用户ID"></el-table-column>
          <el-table-column prop="nickName" label="用户昵称"></el-table-column>
          <el-table-column prop="mobile" label="手机号"></el-table-column>
          <el-table-column prop="remark" width="200" label="作废原因"></el-table-column>
          <el-table-column prop="creator" width="150" label="操作人">
            <template slot-scope="{ row }">
              <span>{{ row.creator }}</span>
            </template>
          </el-table-column>
          <el-table-column prop="createTime" width="150" label="作废时间">
            <template slot-scope="{ row }">
              <span>{{ row.createTime }}</span>
            </template>
          </el-table-column>

        </template>
      </customTable>
    </div>
  </div>
</template>
  
  
<script>
import customTable from "@/components/customTableV2";

import { mapGetters } from "vuex";
import { GetCancelList } from "@/api/shangjia-api";

export default {
  components: {
    customTable
  },
  data() {
    return {
      searchData: {
        vCode: "",
        mobile: "",
        couponName: "",
      }
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  mounted() {

  },
  methods: {
    getCancelList: GetCancelList,
    resetFun() {
      this.searchData = {
        vCode: null,
        mobile: null,
        couponName: "",
      };
    },
    gotoCancel(){
      this.$router.push(`CancelCoupon?mallid=${this.mallId}`);
    },
  }
};
</script>
<style lang="scss" scoped></style>