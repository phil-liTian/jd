<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <customTable ref="customTab" v-model="searchData" :SearchFun="slcBindCardList">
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
                <el-form-item label="创建时间">
                  <custom-date-time
                    ref="customBindEnd"
                    v-model="searchData"
                    beginKey="bindTimeStart"
                    endKey="bindTimeEnd"
                  ></custom-date-time>
                </el-form-item>
              </el-col>
              
              <el-col :span="7">
                <el-form-item label="绑定状态" prop="status">
                  <el-select style="width: 100%" v-model="searchData.status" clearable placeholder="全部">
                    <el-option label="未绑定" :value="0"> </el-option>
                    <el-option label="已绑定" :value="1"> </el-option>
                    <el-option label="已解绑" :value="2"> </el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="7">
                <el-form-item label="激活状态" prop="activiteStatus">
                  <el-select style="width: 100%" v-model="searchData.activiteStatus" clearable placeholder="全部">
                    <el-option label="未激活" :value="0"> </el-option>
                    <el-option label="已激活" :value="1"> </el-option>
                    <el-option label="已失效" :value="2"> </el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
          </el-form>
        </template>
        <template #ActionBtn>
            <el-button size="small" @click="Export()" type="primary">导 出</el-button>
        </template>
        <template #TableContent>
          <el-table-column prop="userName" width="100" label="用户名"></el-table-column>
          <el-table-column prop="mobile" width="110" label="手机号"></el-table-column>
          <el-table-column prop="cardNo" label="会员卡号" width="130"></el-table-column>
          <el-table-column prop="status" label="绑定状态" width="100">
            <template slot-scope="scope1">
              <span :class="`status${scope1.row.status}`">
                {{ BindStatus[scope1.row.status] }}</span>
            </template>
          </el-table-column>
          <el-table-column prop="activateStatus" label="激活状态" width="100">
            <template slot-scope="scope1">
              <span :class="`status${scope1.row.activateStatus}`">
                {{ ActiviteStatus[scope1.row.activateStatus] }}</span>
            </template>
          </el-table-column>
          <el-table-column prop="registerSLC" label="授权注册SLC会员" width="140">
            <template slot-scope="scope1">
              <span :class="`status status${scope1.row.registerSLC ? 1 : 0}`">
                {{ scope1.row.registerSLC ? '是' : '否' }}</span>
            </template>
          </el-table-column>
          <el-table-column prop="xgllMemberNo" label="SLC会员卡号" width="120"></el-table-column>
          <el-table-column prop="xgllMemberTier" label="SLC会员卡级别" width="120"></el-table-column>
          <el-table-column prop="isGradeChange" label="卡级是否调整" width="120">
            <template slot-scope="scope1">
              <span :class="`status${scope1.row.gradeChange ? 1 : 0}`">
                {{ scope1.row.gradeChange ? '是' : '否' }}</span>
            </template>
          </el-table-column>
          <el-table-column prop="firstName" label="姓" width="100"></el-table-column>
          <el-table-column prop="lastName" label="名" width="100"></el-table-column>
          <el-table-column prop="createTime" width="180" label="创建时间">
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
import { slcBindCardList,downloadSlcBindCard } from "@/api/xgll-api";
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
        0: "未绑定",
        1: "已绑定",
        2: "已解绑"
      },
      ActiviteStatus: {
        0: "未激活",
        1: "已激活",
        2: "已失效"
      }
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  methods: {
    slcBindCardList: slcBindCardList,
    Export:function(){
      downloadSlcBindCard(this.searchData).then(res => {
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
  