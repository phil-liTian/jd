<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>
          {{ this.$route.meta.title }}
        </h1>
      </div>

      <customTable ref="customTab" v-model="searchData" :SearchFun="getQueueList" :hasSearchBtn="true" :PageSize="30">
        <template #SearchContent>
          <el-form ref="form" label-width="170px" size="large">
            <el-row>
              <el-col :span="8">
                <el-form-item label="手机号">
                  <el-input placeholder="手机号" v-model="searchData.mobile" clearable></el-input>
                </el-form-item>

              </el-col>
              <el-col :span="8">
                <el-form-item label="排队时间">
                  <custom-date-time ref="custombeginEnd" v-model="searchData" beginKey="timeStart"
                    endKey="timeEnd"></custom-date-time>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="排队状态">
                  <el-select v-model="searchData.status" clearable style="width:100%">
                    <!-- <el-option :label="'已叫号'" :value="1"></el-option>
                    <el-option :label="'排队中'" :value="2"></el-option> -->
                    <el-option :label="'已过号'" :value="3"></el-option>
                    <el-option :label="'已入场'" :value="4"></el-option>
                    <el-option :label="'已取消'" :value="5"></el-option>
                    <el-option :label="'已关闭'" :value="6"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
          </el-form>
        </template>

        <template #ActionBtn>

          <!-- <el-button plain size="small" v-if="checkPermission('HJActivityBlacklist')" @click="exportBlacklist()"
            type="primary">导出</el-button> -->
          <el-button plain size="small" @click="gotoBlacklist()" type="primary">黑名单列表</el-button>
        </template>

        <template #TableContent>
          <el-table-column prop="recordNo" width="160" label="排队记录编号"></el-table-column>
          <el-table-column prop="signNo" width="160" label="排队号码"></el-table-column>
          <el-table-column prop="mobile" width="160" label="会员手机号"></el-table-column>
          <el-table-column prop="number" width="160" label="排队人数"></el-table-column>
          <el-table-column prop="sessionTime" width="160" label="场次信息"></el-table-column>
          <el-table-column prop="queueTime" width="160" label="排队时间"></el-table-column>
          <el-table-column prop="status" width="160" label="状态">
            <template slot-scope="{ row }">
              <el-tag v-if="row.status == 3 || row.status == 4 || row.status == 5 || row.status == 6"
                :type="orderStatusCssInit(row.status)">{{ orderStatusInit(row.status) }}</el-tag>
            </template>
          </el-table-column>

          <el-table-column prop="operation" label="操作" fixed="right">
            <template slot-scope="{ row }">

              <el-button type="text" size="small" @click="showLogs(row.ID)">查看日志 </el-button>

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
import moment from "moment";

import { mapGetters } from "vuex";
import {
  GetQueueList,
  GetQueueListV2,
  GetQueueLogs
} from "@/api/hjactivity-api";

export default {
  components: {
    customDateTime,
    customTable
  },
  data() {
    return {
      // queueConfig:{
      //   openQueue: false,
      //   endQueue: false,
      //   configNo: null,
      //   queueCount: 0,
      //   remainCount: 0
      // },
      queueMessage: "当前未开启排队，可直接参加活动",
      queueDes: "",
      searchData: {
        mobile: "",
        timeStart: moment(new Date()).add('month', -3).format('YYYY-MM-DD 00:00:00'),
        timeEnd: moment(new Date()).add('day', -1).format('YYYY-MM-DD 23:59:59'),
        status: null
      },
      queueConfig: null,
      dialogRules: {
        mobile: [
          {
            required: true,
            message: '请输入排队人手机号',
            trigger: 'blur',
          }
        ],
        number: [
          {
            required: true,
            message: '请输入排队人数',
            trigger: 'blur',
          }
        ]
      },
      dialogQueueConfig: false,
      dialogFormVisible: false,
      dialogForm: {
        mobile: null,
        number: null
      },
      logsData: [],
      dialogLogVisible: false,
      formData: {},
      refreshInterval: null

    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  mounted() {

  },
  methods: {
    getQueueList: GetQueueListV2,
    orderStatusInit(status) {
      if (status == 3) return "已过号";
      else if (status == 4) return "已入场";
      else if (status == 5) return "已取消";
      else if (status == 6) return "已关闭";
      else return "";
    },
    orderStatusCssInit(status) {
      if (status == 3) return "danger";
      else if (status == 5) return "warning";
      else if (status == 4) return "success";
      else return "info";
    },
    refreshQueueList() {
      this.$refs.customTab.getList();
    },

    showLogs(oid) {
      GetQueueLogs({ id: oid }).then(response => {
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
    gotoBlacklist() {
      window.open(
        `${process.env.VUE_APP_LOCAL}a/custom/hj/blacklistPage?mallid=${this.mallId}`
      );
    },
  }
};
</script>
<style lang="scss" scoped>
.portlet-title {
  margin-bottom: 10px;
  padding: 0 10px;
  background: #eee;
  color: #666;
  font-size: 16px;
  line-height: 40px;
}

.mg-tit-msg {
  display: flex;
  justify-content: space-between;
  height: 57px;
  line-height: 57px;
  padding: 0px 20px;
  background-color: #fff;
}
</style>