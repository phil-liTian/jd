<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <customTable ref="customTab" v-model="searchData" :SearchFun="exchangeRecordList">
        <template #SearchContent>
          <el-form ref="form" label-width="110px" size="large">
            <el-row>
              <el-col :span="10">
                <el-form-item label="SLC卡号" prop="slcCardNo">
                  <el-input v-model="searchData.slcCardNo" autocomplete="off" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="7">
                <el-form-item label="手机号" prop="mobile">
                  <el-input v-model="searchData.mobile" autocomplete="off" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="7">
                <el-form-item label="会员卡号" prop="cardNo">
                  <el-input v-model="searchData.cardNo" autocomplete="off" clearable></el-input>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="10">
                <el-form-item label="兑换时间">
                  <custom-date-time
                    ref="customCreateTimeEnd"
                    v-model="searchData"
                    beginKey="createTimeStart"
                    endKey="createTimeEnd"
                  ></custom-date-time>
                </el-form-item>
              </el-col>
            </el-row>
          </el-form>
        </template>
        <template #ActionBtn>
            <el-button size="small" @click="Export()" type="primary">导 出</el-button>
        </template>
        <template #TableContent>
          <el-table-column prop="exchangeNo" label="兑换单号"></el-table-column>
          <el-table-column prop="mobile" label="手机号"></el-table-column>
          <el-table-column prop="cardNo" label="会员卡号"></el-table-column>
          <el-table-column prop="destUserId" label="SLC卡号"></el-table-column>
          <el-table-column prop="originPoints" label="原积分"></el-table-column>
          <el-table-column prop="destPoints" label="兑换积分"></el-table-column>
          <el-table-column prop="status" label="兑换状态">
            <template slot-scope="scope1">
              <span :class="`status${scope1.row.status}`">
                {{ BindStatus[scope1.row.status] }}</span>
            </template>
          </el-table-column>
          <el-table-column prop="createTime" label="兑换时间">
            <template slot-scope="scope1">
              {{ $moment(scope1.row.createTime).format("YYYY-MM-DD HH:mm:ss") }}
            </template>
          </el-table-column>
        </template>
      </customTable>
    </div>
  </div>
</template>
  
<script>
import customTable from "@/components/customTableV2";
import customDateTime from "@/components/customDateTimeV2";
import { exchangeRecordList,exchangeRecordExport } from "@/api/common";
import { mapGetters } from "vuex";
export default {
  components: {
    customTable,
    customDateTime
  },
  data() {
    return {
      searchData: {
        mobile:'',
        cardNo:null,
        status:null,
        slcCardNo:null,
        activiteStatus:null,
        bindTimeStart:null,
        bindTimeEnd:null
      },
      BindStatus: {
        0: "兑换中",
        1: "兑换成功",
        2: "兑换失败"
      }
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  methods: {
    exchangeRecordList: exchangeRecordList,
    Export:function(){
      exchangeRecordExport(this.searchData).then(res => {
        if (res.d && res.d.bizCode!=0) {
          this.$confirm("导出成功是否到下载中心下载?", "提示", {
            confirmButtonText: "确定",
            cancelButtonText: "取消",
            type: "warning"
          })
            .then(() => {
              let gourl = `${process.env.VUE_APP_DownloadCenter}?mallID=${this.mallId}`;
              window.open(gourl);
            })
            .catch(() => {});
        } else {
          this.$message.error(res.e||res.d.msg);
        }
      });
    }
  },
  mounted() {
  }
};
</script>
<style scoped>
.status2 {
  color: #ffb848;
}

.status1 {
  color: green;
}

.status0 {
  color: #f2a0c3;
}

</style>
  