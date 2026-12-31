<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>
          {{ this.$route.meta.title }}
        </h1>
      </div>
      <customTable ref="customTab" v-model="searchData" :SearchFun="getStoredCardOrderList" :ResetFun="resetFun">
        <template #SearchContent>
          <el-form ref="form" label-width="170px" size="large">
            <el-row>
              <el-col :span="8">
                <el-form-item label="订单编号">
                  <el-input placeholder="订单编号" v-model="searchData.orderNo" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="用户手机号">
                  <el-input placeholder="用户手机号" v-model="searchData.mobile" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="状态">
                  <el-select v-model="searchData.orderStatus" clearable placeholder="状态" style="width: 100%">
                    <el-option v-for="item in statusTypes" :key="item.value" :label="item.label" :value="item.value">
                    </el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="8">
                <el-form-item label="购买时间">
                  <custom-date-time ref="custombeginEnd" v-model="searchData" beginKey="timeStart"
                    endKey="timeEnd"></custom-date-time>
                </el-form-item>
              </el-col>

              <el-col :span="8">
                <el-form-item label="储值卡类型">
                  <el-select v-model="searchData.cardType" clearable placeholder="类型" style="width: 100%">
                    <el-option v-for="item in cardTypes" :key="item.value" :label="item.label" :value="item.value">
                    </el-option>
                  </el-select>
                </el-form-item>
              </el-col>

              <el-col :span="8">
                <el-form-item label="储值卡ID">
                  <el-input placeholder="储值卡ID" v-model="searchData.cardActivityID" clearable></el-input>
                </el-form-item>
              </el-col>

            </el-row>
          </el-form>
        </template>

        <template #ActionBtn>
          <el-button plain size="small" @click="Export()" type="primary">导出</el-button>
        </template>

        <template #TableContent>
          <el-table-column prop="id" width="80" label="ID"></el-table-column>
          <el-table-column prop="cardActivityID" width="80" label="储值卡ID"></el-table-column>
          <el-table-column prop="orderNo" width="180" label="订单编号"></el-table-column>
          <el-table-column prop="payOrderID" width="150" label="交易单号"></el-table-column>
          <el-table-column prop="mobile" width="120" label="会员手机号"></el-table-column>
          <el-table-column prop="displayAmount" width="100" label="购买卡面额"></el-table-column>
          <el-table-column prop="num" width="80" label="张数"></el-table-column>
          <el-table-column prop="storeCardCodes" width="160" label="储值卡号">
            <template slot-scope="{ row }">
              <div v-html="row.storeCardCodes"></div>
            </template>
          </el-table-column>
          <el-table-column prop="payAmount" width="100" label="实付金额">
            <template slot-scope="{ row }">
              <span> {{ row.payAmount }} {{ row.cardType != 1 ? "元" : "积分" }}</span>
            </template>
          </el-table-column>
          <el-table-column prop="cardTitle" width="120" label="会员购卡等级"></el-table-column>
          <el-table-column prop="shopTitle" width="120" label="适用商户">
            <template slot-scope="{ row }">
              <el-button type="text" size="small"
                @click="handleSelectShopData(row.shopInfoList)">{{ (row.shopInfoList != null && row.shopInfoList.length > 0) ?
                  row.shopInfoList.length + "个商户" : "" }}
              </el-button>
            </template>
          </el-table-column>
        
          <el-table-column prop="cardTypeStr" width="100" label="储值卡类型"></el-table-column>
          <el-table-column prop="createTime" width="160" label="购买时间"></el-table-column>
          <el-table-column prop="payTime" width="160" label="支付时间"></el-table-column>
          <el-table-column prop="status" width="100" label="状态">
            <template slot-scope="{ row }">
              <el-tag :type="orderStatusCssInit(row.orderStatus)">{{ row.orderStatusStr }}</el-tag>
            </template>
          </el-table-column>
          <el-table-column prop="operation" width="160" label="操作" fixed="right">
            <template slot-scope="{ row }">
              <el-button type="text" size="small" @click="showLogs(row.id)">查看日志 </el-button>
              <el-button type="text" size="small" v-if="row.orderStatus == 4 && row.cardType != 1"
                @click="storeFall(row.id, row.orderNo)">管理员退款
              </el-button>
              <el-button type="text" size="small" v-if="row.orderStatus == 4" @click="storeSaleQuery(row.id)">查询制卡进度
              </el-button>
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


    <select-shop @OK="SelectShopOk" v-model="selectShop"></select-shop>


  </div>
</template>
<script>
import customTable from "@/components/customTableV2";
import customDateTime from "@/components/customDateTimeV2";
import selectShop from "@/components/selectShop";
import moment from "moment";

import { mapGetters } from "vuex";
import {
  GetStoredCardOrderList,
  GetStoredCardOrderLogs,
  RefundByAdmin,
  StoreSaleQuery
} from "@/api/jinguanghua-api";

export default {
  components: {
    customTable,
    selectShop,
    customDateTime
  },
  data() {
    return {
      selectShop: {
        dialogVisible: false,
        SelectShop: []
      },
      statusTypes: [
        {
          value: 1,
          label: "已完成"
        },
        {
          value: 2,
          label: "待支付"
        },
        {
          value: 3,
          label: "已取消"
        },
        {
          value: 4,
          label: "制卡中"
        }
      ],
      cardTypes: [
        {
          value: 0,
          label: "现金支付"
        },
        {
          value: 1,
          label: "积分支付"
        }
      ],
      formData: {},
      dialogLogVisible: false,
      logsData: [],
      searchData: {
        orderStatus: null,
        cardType: null,
        orderNo: "",
        mobile: "",
        timeStart: moment(new Date()).add('year', -1).add('day', 1).format('YYYY-MM-DD 00:00:00'),
        timeEnd: moment(new Date()).format('YYYY-MM-DD 23:59:59'),
        cardActivityID: null
      }
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  mounted() { 
    this.selectShop = {
      dialogVisible: false,
      SelectShop: []
    };
  },
  watch: {
    // 监听开始时间和结束时间的变化，校验时间跨度
    'searchData.timeStart': {
      handler() {
        this.validateDateRange()
      },
      immediate: false
    },
    'searchData.timeEnd': {
      handler() {
        this.validateDateRange()
      },
      immediate: false
    }
  },
  methods: {
    // 校验日期范围是否超过1年
    validateDateRange() {
      if (this.searchData.timeStart && this.searchData.timeEnd) {
        const startDate = moment(this.searchData.timeStart)
        const endDate = moment(this.searchData.timeEnd)
        
        // 计算时间差，单位为年
        const yearsDiff = endDate.diff(startDate, 'years', true)
        
        if (yearsDiff > 1) {
          this.$message.warning('查询时间范围不能超过1年，请重新选择日期范围')
          return false
        }
      }
      return true
    },
    getStoredCardOrderList: GetStoredCardOrderList,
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
      window.location.href = `${process.env.VUE_APP_LOCAL}api/customv3/JGH/ExportStoredCardOrderList?${parm}`;
    },
    orderStatusCssInit(status) {
      if (status == 3) return "success";
      else if (status == 0) return "warning";
      else if (status == 4) return "danger";
      else return "info";
    },
    showLogs(oid) {
      GetStoredCardOrderLogs({ id: oid }).then(response => {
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
    storeFall(roid, oNo) {
      var self = this;
      self
        .$confirm("此操作将会对该订单进行退款, 是否确认?", "提示", {
          confirmButtonText: "确定",
          cancelButtonText: "取消",
          type: "warning"
        })
        .then(() => {
          RefundByAdmin({ id: roid, type: 1, orderNo: oNo }).then(response => {
            if (response.m == 1) {
              if (response.d.bizCode == 1 && response.d.data) {
                self.$message({
                  message: "退款发起成功",
                  type: "success",
                  onClose: () => {
                    window.location.reload();
                  }
                });
              } else {
                self.$message.error(response.d.msg);
              }
            } else {
              self.$message.error(response.e);
            }
          });
        })
        .catch(() => { });
    },
    storeSaleQuery(roid) {
      StoreSaleQuery({ id: roid }).then(response => {
        if (response.m == 1) {
          if (response.d.bizCode == 1 && response.d.data) {
            self.$message({
              message: "制卡进度查询成功",
              type: "success",
              onClose: () => {
                window.location.reload();
              }
            });
          } else {
            self.$message.error(response.d.msg);
          }
        } else {
          self.$message.error(response.e);
        }
      });
    },
    SelectShopOk() {
      // this.searchData.shops = [];
      // this.searchData.shopTitles = [];
      // this.selectShop.SelectShop.forEach(x => {
      //   this.searchData.shops.push(x.id);
      //     this.searchData.shopTitles.push(x.name);
      // });
    },
    handleSelectShopData(shopList) {
      this.selectShop = {
              dialogVisible: true,
              SelectShop: this.createSelectShopId(shopList)
            };
    },
    createSelectShopId(shopInfoList) {
      let temp = [];
      for (let x of shopInfoList) {
        temp.push({ ID: x.id });
      }
      return temp;
    },
    resetFun() {
      this.searchData = {
        orderStatus: null,
        cardType: null,
        orderNo: "",
        mobile: "",
        timeStart: moment(new Date()).add('year', -1).add('day', 1).format('YYYY-MM-DD 00:00:00'),
        timeEnd: moment(new Date()).format('YYYY-MM-DD 23:59:59'),
        cardActivityID:null
      };
    }
  }
};
</script>
<style lang="scss" scoped></style>