<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <customTable ref="customTab" v-model="searchData" :SearchFun="getBonusChangeRecordList">
        <template #SearchContent>
          <el-form ref="form" label-width="110px" size="large">
            <el-row>
              <el-col :span="6">
                <el-form-item label="手机号" prop="mobile">
                  <el-input v-model="searchData.mobile" autocomplete="off" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="6">
                <el-form-item label="会员卡号" prop="cardNo">
                  <el-input v-model="searchData.cardNo" autocomplete="off" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="6">
                <el-form-item label="批次号" prop="batchNo">
                  <el-input v-model="searchData.batchNo" autocomplete="off" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="6">
                <el-form-item label="执行状态" prop="status">
                  <el-select
                v-model="searchData.status"
                filterable
                clearable
                placeholder="请选择"
              >
                <el-option label="未执行" :value="0"> </el-option>
                <el-option label="执行成功" :value="1"> </el-option>
                <el-option label="执行失败" :value="-1"> </el-option>
              </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="6">
                <el-form-item label="导入时间">
                  <custom-date-time
                    ref="customCreateTimeEnd"
                    :width="340"
                    v-model="searchData"
                    beginKey="startTime"
                    endKey="endTime"
                  ></custom-date-time>
                </el-form-item>
              </el-col>
            </el-row>
          </el-form>
        </template>
        <template #ActionBtn>
            
        </template>
        <template #TableContent>
          <el-table-column prop="batchNo" label="批次号"></el-table-column>
          <el-table-column prop="businessNo" label="单号"></el-table-column>
          <el-table-column prop="mobile" label="手机号"></el-table-column>
          <el-table-column prop="cardNo" label="会员卡号"></el-table-column>
          <el-table-column prop="bonus" label="积分"></el-table-column>
          <el-table-column prop="reason" label="积分原因"></el-table-column>
          <el-table-column prop="execStatus" label="执行状态">
            <template slot-scope="scope1">
              <span :class="`status${scope1.row.execStatus}`">
                {{ ExecStatus[scope1.row.execStatus+1] }}</span>
            </template>
          </el-table-column>
          <el-table-column prop="remark" label="执行结果"></el-table-column>
          <el-table-column prop="createTime" label="执行时间">
            <template slot-scope="scope1">
              {{ $moment(scope1.row.updateTime).format("YYYY-MM-DD HH:mm:ss") }}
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
import { getBonusChangeRecordList } from "@/api/common";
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
        startTime:null,
        batchNo:null,
        endTime:null,
        status:null
      },
      ExecStatus: {
        1: "未执行",
        2: "执行成功",
        0: "执行失败"
      }
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  methods: {
    getBonusChangeRecordList: getBonusChangeRecordList
  },
  mounted() {
    this.searchData.batchNo = this.$route.query.batchNo || "";
  }
};
</script>
<style scoped>
.status-1 {
  color: #f2a0c3;
}

.status1 {
  color: green;
}

.status0 {
  color: #ffb848;
}

</style>
  