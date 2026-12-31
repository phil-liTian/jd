<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ $route.meta.title }}</h1>
      </div>

      <customTable ref="customTab" v-model="searchData" :SearchFun="getTicketVerificationLogList" :ResetFun="resetFun" :PageSize="20">
        <template #SearchContent>
          <el-form ref="form" label-width="110px" size="large">
            <el-row>
              <el-col :span="8">
                <el-form-item label="订单号">
                  <el-input placeholder="请输入" v-model="searchData.orderNo" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="核销结果">
                  <el-select v-model="searchData.result" placeholder="请选择" clearable style="width: 100%">
                    <el-option label="成功" :value="1" />
                    <el-option label="失败" :value="0" />
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="核销时间">
                  <custom-datetime :value="searchData" beginKey="verifyTimeStart" endKey="verifyTimeEnd" :useTime="true" />
                </el-form-item>
              </el-col>
            </el-row>
          </el-form>
        </template>

        <template #TableContent>
          <el-table-column prop="orderNo" label="订单号" min-width="180" show-overflow-tooltip />
          <el-table-column prop="operatorName" label="核销操作人" min-width="120" show-overflow-tooltip />
          <el-table-column label="核销时间" min-width="160" align="center">
            <template slot-scope="scope">
              {{ scope.row.verifyTime ? formatTime(scope.row.verifyTime) : '-' }}
            </template>
          </el-table-column>
          <el-table-column label="核销结果" min-width="90" align="center">
            <template slot-scope="scope">
              <el-tag :type="scope.row.result === 1 ? 'success' : 'danger'" size="small">
                {{ scope.row.resultText }}
              </el-tag>
            </template>
          </el-table-column>
          <el-table-column prop="failReason" label="失败原因" min-width="180" show-overflow-tooltip>
            <template slot-scope="scope">
              {{ scope.row.failReason || '-' }}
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
import { getTicketVerificationLogList } from "@/api/njgh-api";

export default {
  name: 'NJGHTicketVerificationLog',
  components: {
    customTable,
    "custom-datetime": customDateTime
  },
  data() {
    return {
      searchData: {
        orderNo: "",
        result: null,
        verifyTimeStart: null,
        verifyTimeEnd: null,
        pageIndex: 1,
        pageSize: 20
      }
    };
  },
  methods: {
    getTicketVerificationLogList: getTicketVerificationLogList,
    resetFun() {
      this.searchData = {
        orderNo: "",
        result: null,
        verifyTimeStart: null,
        verifyTimeEnd: null,
        pageIndex: 1,
        pageSize: 20
      };
    },
    formatTime(time) {
      if (!time) return "-";
      if (typeof time === "string") return time;
      if (time instanceof Array && time.length >= 5) {
        const [y, m, d, h, mi] = time;
        return `${y}-${String(m).padStart(2, "0")}-${String(d).padStart(2, "0")} ${String(h).padStart(2, "0")}:${String(mi).padStart(2, "0")}`;
      }
      return String(time);
    }
  }
};
</script>