<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>
          {{ this.$route.meta.title }}
        </h1>
      </div>
      <customTable ref="customTab" v-model="searchData" :SearchFun="getMonthCarAuthList" :ResetFun="resetFun">
        <template #SearchContent>
          <el-form ref="form" label-width="170px" size="large">
            <el-row>
              <el-col :span="8">
                <el-form-item label="手机号">
                  <el-input placeholder="手机号" v-model="searchData.mobile" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="会员卡号">
                  <el-input placeholder="会员卡号" v-model="searchData.cardNo" clearable></el-input>
                </el-form-item>
              </el-col>
            </el-row>
          </el-form>
        </template>

        <template #ActionBtn>
          <el-button plain size="small" @click="Export()" type="primary">导出</el-button>
        </template>

        <template #TableContent>
          <el-table-column prop="userID" label="用户ID"/>
          <el-table-column prop="mobile" label="手机号"/>
          <el-table-column prop="cardNo" label="会员卡号"/>
          <el-table-column prop="nickName" label="用户昵称"/>
          <el-table-column prop="authTimeStr" label="授权时间"/>
        </template>

      </customTable>
    </div>
  </div>
</template>

<script>
import customTable from "@/components/customTableV2";
import { mapGetters } from "vuex";
import { getMonthCarAuthList } from "@/api/hjParkingRental";

export default {
  components: {
    customTable
  },

  data() {
    return {
      searchData: {
        mobile: "",
        cardNo: "",
      },
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  methods: {
    getMonthCarAuthList: getMonthCarAuthList,
    Export() {
      let data = { ...this.searchData };
      let dataList = Object.entries(data);
      let _resResult = dataList.map(item => {
        if (item[1]) {
          return item[0] + "=" + item[1];
        } else {
          return "";
        }
      });
      _resResult = _resResult.filter(item => item);
      let parm = _resResult.join("&");
      window.location.href = `${process.env.VUE_APP_LOCAL}api/customv3/HJCar/ExportMonthCarAuthList?${parm}`;
    },
    resetFun() {
      this.searchData = {
        mobile: "",
        cardNo: "",
      }
    },
  },
}
</script>

<style scoped></style>