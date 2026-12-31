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
                  <el-form-item label="会员卡号">
                    <el-input v-model="searchData.CardNo" clearable></el-input>
                  </el-form-item>
                </el-col>
              
                <el-col :span="8">
                  <el-form-item label="手机号">
                    <el-input v-model="searchData.Mobile" clearable></el-input>
                  </el-form-item>
                </el-col>
                <el-col :span="8">
                  <el-form-item label="激活时间">
                    <custom-date-time
                      ref="showTimeStr"
                      v-model="searchData"
                      beginKey="TimeStart"
                      endKey="TimeEnd"
                    ></custom-date-time>
                  </el-form-item>
                </el-col>
              </el-row>
              <el-row>
          
                <el-col :span="8">
                  <el-form-item label="激活商场">
                    <el-select v-model="searchData.BindMallId" placeholder="请选择" clearable>
                      <el-option label="全部" value=""> </el-option>
                      <el-option label="本商场" :value="mallId"> </el-option>
                    </el-select>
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
          <div class="mg-operation-box">
            <!-- <el-button plain size="small" @click="modifyVipBonus" type="primary">调整绿心</el-button>
            <el-button plain size="small" @click="exportData" type="primary">下载绿心明细</el-button> -->
          </div>
          <div class="mg-result-box">
            <el-table v-loading="table.listLoading" :data="tableData" ref="multipleTable" stripe>
              <el-table-column label="会员卡号" prop="CardNo" ></el-table-column>
              <el-table-column label="手机号" prop="Mobile" width="120"></el-table-column>
              <el-table-column label="激活时间" prop="UpdateTime">
                <template slot-scope="{ row }">
                  {{ `${$moment(row.CreateTime).format("YYYY-MM-DD HH:mm:ss")}` }}
                </template>
              </el-table-column>
              <el-table-column label="激活项目" prop="MallName" ></el-table-column>
              <el-table-column label="当前绿心值" prop="UsableIntegral" width="120"></el-table-column>
              <el-table-column label="历史获得总值" prop="Integral" width="120"></el-table-column>
              <el-table-column label="证书数量" prop="Certificate" width="120"></el-table-column>
              <el-table-column label="捐赠绿心累计值" prop="DonateIntegral" width="120"></el-table-column>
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
  import { getGreenUserPage } from "@/api/xtd-api";
  import { mapGetters } from "vuex";
  export default {
    components: { Pagination, customDateTime },
    data() {
      return {
        searchData: {
          pageIndex: 1,
          pageSize: 10,
          CardNo: "",
          Mobile: "",
          ShopName: "",
          TradeSerialNo: "",
          Status: ""
        },
        table: {
          pageIndex: 1,
          pageSize: 10,
          total: 0,
          listLoading: true
        },
        tableData: [],
        statusEnum: {
          "-2": "绿心已回滚",
          "-1": "失败",
          0: "正在处理",
          1: "正常积绿心"
        },
        typeEnum: {
          1: "消费绿心",
          2: "iTiandi积分兑换",
          3: "公益捐赠",
          4: "任务奖励",
          5: "礼品兑换",
          6: "活动扣减",
          7: "微信运动",
          8: "光盘打卡",
          9: "自带杯活动",
          10: "新能源缴费",
          11:"手动调整",
          12:"低碳打卡",
          13:"低碳答题",
          99: "其它"
        }
      };
    },
    computed: {
      ...mapGetters(["mallId"])
    },
    mounted() {
      this.getList();
    },
    methods: {
      getList(c) {
        if (c) {
          this.searchData.pageIndex = 1;
          this.searchData.pageSize = 10;
        }
  
        getGreenUserPage(this.searchData).then(response => {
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
  
  .demo-table-expand {
    font-size: 0;
  }
  
  .demo-table-expand /deep/ .el-form-item__label {
    width: 70px;
  }
  
  .demo-table-expand .el-form-item {
    margin-right: 0;
    margin-bottom: 0;
    width: 100%;
  }
  </style>
  