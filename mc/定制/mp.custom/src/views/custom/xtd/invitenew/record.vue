<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-search-box">
          <el-form ref="form" label-width="170px" size="large">
            <el-row>
              <el-col :span="8">
                <el-form-item label="分享人">
                  <el-input v-model="searchData.Sharer" clearable placeholder="分享人卡号，手机号，用户ID,昵称"></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="领取人">
                  <el-input v-model="searchData.Receiver" clearable placeholder="领取人卡号，手机号，用户ID,昵称"></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="状态">
                  <el-select v-model="searchData.ReceiverStatus" placeholder="请选择" clearable>
                    <el-option label="已领取" :value="1"> </el-option>
                    <el-option label="待领取" :value="0"> </el-option>
                  </el-select>
                </el-form-item>
              </el-col>
     
            </el-row>
            <el-row>
                <el-col :span="8">
                <el-form-item label="领取时间">
                  <custom-date-time ref="receiveTime" v-model="searchData" beginKey="ReceiveTimeStart" endKey="ReceiveTimeEnd">
                  </custom-date-time>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="核销时间">
                  <custom-date-time ref="useTime" v-model="searchData" beginKey="UseTimeStart" endKey="UseTimeEnd">
                  </custom-date-time>
                </el-form-item>
              </el-col>
            </el-row>
            <el-form-item>
              <el-button size="small" icon="el-icon-search" round @click="getList(1)"
                >查询</el-button
              >
            </el-form-item>
          </el-form>
        </div>
        <!-- <div class="mg-operation-box">
          <el-button size="small" type="primary" plain @click="addActivity()">新增活动</el-button>
          <el-button size="small" type="primary" plain @click="donationRecord()"
            >领取记录</el-button
          >
          <el-button size="small" type="primary" plain @click="donationRecord()"
            >奖励记录</el-button
          >
        </div> -->
        <div class="mg-result-box">
          <el-table v-loading="table.listLoading" :data="tableData" ref="multipleTable" stripe>
            <el-table-column prop="ID" label="记录ID" width="80" align="center"></el-table-column>
            <el-table-column prop="ShopName" label="商户名称"> </el-table-column>
            <el-table-column prop="CouponName" label="券名称"> </el-table-column>
            <el-table-column prop="SharerMobile" label="分享人手机号"> </el-table-column>
            <el-table-column prop="SharerNickName" label="分享人昵称"> </el-table-column>
            <el-table-column prop="ReceiverMobile" label="领取人手机号"> </el-table-column>
            <el-table-column prop="ReceiverNickName" label="领取人昵称"> </el-table-column>
            <el-table-column label="领取时间" width="250" prop="ReceiveTime" > 
                <template slot-scope="{ row }">
                {{ row.ReceiverStatus==1 ? row.ReceiveTime : "待领取" }}
              </template>
            </el-table-column>
            <el-table-column prop="UseTime" label="核销时间" width="250">
              <template slot-scope="{ row }">
                {{ row.HasUse ? row.UseTime : "未核销" }}
              </template>
            </el-table-column>
          </el-table>
        </div>
        <div class="mg-pagination-box">
          <pagination
            v-show="table.total > 0"
            :total="table.total"
            :page.sync="table.pageIndex"
            :limit.sync="table.pageSize"
            @pagination="paginationFunc"
          />
        </div>
      </div>
    </div>
  </div>
</template>
  
  <script>
import Pagination from "@/components/Pagination";
import customDateTime from "@/components/customDateTimeV2";
import { getInviteNewRecordList } from "@/api/xtd-api";
import { mapGetters } from "vuex";
export default {
  components: { Pagination, customDateTime },
  data() {
    return {
      searchData: {
        pageIndex: 1,
        pageSize: 10,
        UseTimeStart: "",
        UseTimeEnd: "",
        ReceiveTimeStart: "",
        ReceiveTimeEnd: "",
        Receiver: "",
        Sharer: "",
        ReceiverStatus: "",
        ActivityId: ""
      },
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 0,
        listLoading: true
      },
      tableData: [],
      statusEnum: {
        1: "已领取",
        0: "待领取"
      }
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  mounted() {
    this.searchData.ActivityId = this.$route.query.id || "";
    if (!this.searchData.ActivityId) {
      this.$message.error("参数异常");
      this.$router.go(-1);
      return;
    }
    this.getList();
  },
  methods: {
    getList(c) {
      if (c) {
        this.searchData.pageIndex = 1;
        this.searchData.pageSize = 10;
      }

      getInviteNewRecordList(this.searchData).then(response => {
        if (response.m == 1 && response.d) {
          if (response.d.bizCode == 1) {
            this.tableData = response.d.data.data;
            this.table.total = response.d.data.totalCount;
            if (c) {
              this.table.pageIndex = 1;
              this.table.pageSize = 10;
            }
          } else {
            this.$message.error(response.d.msg || "网络异常，请稍后重试");
          }
        } else {
          this.$message.error(response.e || "网络异常，请稍后重试");
        }
        this.table.listLoading = false;
      });
    },
    paginationFunc(e) {
      this.table.pageIndex = e.page;
      this.table.pageSize = e.limit;
      this.table.listLoading = true;
      this.searchData.pageIndex = this.table.pageIndex;
      this.searchData.pageSize = this.table.pageSize;
      this.getList();
    }
  }
};
</script>
  <style scoped>
.top20 {
  margin-top: 20px;
}
.max {
  width: 100%;
}
.tiaozhengtip {
  margin-top: 10px;
  margin-left: 10px;
}
.upload-demo {
  display: inline-block;
  margin-left: 10px;
}
</style>
  