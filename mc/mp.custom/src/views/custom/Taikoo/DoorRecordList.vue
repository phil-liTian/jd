<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>
          {{ this.$route.meta.title }}
        </h1>
      </div>
      <customTable ref="customTab" v-model="searchData" :SearchFun="getOpenRecordList" :ResetFun="resetFun">
        <template #SearchContent>
          <el-form ref="form" label-width="170px" size="large">
            <el-row>
              <el-col :span="8">
                <el-form-item label="用户手机号：">
                  <el-input placeholder="用户手机号" v-model="searchData.mobile" clearable style="width:300px"></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="状态：">
                  <el-select v-model="searchData.status" placeholder="请选择" style="width:300px">
                    <el-option label="成功" value="1"> </el-option>
                    <el-option label="失败" value="2"> </el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="记录时间">
                  <custom-date-time ref="custombeginEnd" v-model="searchData" beginKey="timeStart"
                    endKey="timeEnd"></custom-date-time>
                </el-form-item>
              </el-col>
            </el-row>
          </el-form>
        </template>

        <template #ActionBtn>
          <el-button plain size="small" @click="Export()" type="primary">导出</el-button>
        </template>

        <template #TableContent>
          <el-table-column prop="recordNo" label="记录编号"></el-table-column>
          <el-table-column prop="doorID" label="门ID"></el-table-column>
          <el-table-column prop="doorName" label="门名称"></el-table-column>
          <el-table-column prop="userID" label="用户ID"></el-table-column>
          <el-table-column prop="nickName" label="用户名"></el-table-column>
          <el-table-column prop="mobile" label="会员手机号"></el-table-column>
          <el-table-column prop="mallCardTitle" label="会员卡名称"></el-table-column>
          <el-table-column prop="bonus" label="使用积分"></el-table-column>
          <el-table-column prop="status" width="100" label="状态">
            <template slot-scope="{ row }">
              <el-tag :type="orderStatusCssInit(row.status)">{{ orderStatusStrInit(row.status) }}</el-tag>
            </template>
          </el-table-column>
          <el-table-column prop="createTime" width="160" label="创建时间"></el-table-column>
          <el-table-column prop="operation" width="160" label="操作" fixed="right">
            <template slot-scope="{ row }">
              <el-button type="text" size="small" @click="showLogs(row.id)">查看日志 </el-button>
            </template>
          </el-table-column>
        </template>
      </customTable>
    </div>

    <el-dialog title="日志记录" :visible.sync="dialogLogVisible">
      <el-table :data="logsData">
        <el-table-column property="operatorTime" label="操作时间" width="200">
          <template slot-scope="{ row }">
            {{ $moment(row.operatorTime).format("YYYY-MM-DD HH:mm:ss") }}
          </template>
        </el-table-column>
        <el-table-column property="operatorName" label="操作人" width="200"></el-table-column>
        <el-table-column property="remarks" label="操作内容"></el-table-column>
      </el-table>
    </el-dialog>


  </div>
</template>
<script>
import customTable from "@/components/customTableV2";
import customDateTime from "@/components/customDateTimeV2";

import { mapGetters } from "vuex";
import {
  GetOpenRecordList,
  GetRecordLogs
} from "@/api/taikoo-api";

export default {
  components: {
    customTable,
    customDateTime
  },
  data() {
    return {
      formData: {},
      dialogLogVisible: false,
      logsData: [],
      searchData: {
        mobile: "",
        status: null,
        startTime: "",
        endTime: ""
      }
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  mounted() {
  },
  methods: {
    getOpenRecordList: GetOpenRecordList,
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
      window.location.href = `${process.env.VUE_APP_LOCAL}api/customv3/Taikoo/DownloadRecord?${parm}`;
    },
    orderStatusCssInit(status) {
      if (status == 1) return "success";
      else return "danger";
    },
    orderStatusStrInit(status) {
      if (status == 1) return "开门成功";
      else return "失败";
    },
    showLogs(oid) {
      GetRecordLogs({ id: oid }).then(response => {
        if (response.m == 1 && response.d) {
          if (response.d.bizCode == 1) {
            this.logsData = response.d.data;
            this.dialogLogVisible = true;
          } else {
            this.$message.error(response.d.msg || "网络异常，请稍后重试");
          }
        } else {
          this.$message.error(response.e || "网络异常，请稍后重试");
        }
      });
    },
    resetFun() {
      this.searchData = {
        mobile: "",
        status: null,
        startTime: "",
        endTime: ""
      };
    }
  }
};
</script>
<style lang="scss" scoped></style>