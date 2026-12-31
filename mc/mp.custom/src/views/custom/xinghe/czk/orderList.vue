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
                <el-form-item label="提货卡类型">
                  <el-select v-model="searchData.cardType" clearable placeholder="类型" style="width: 100%">
                    <el-option v-for="item in cardTypes" :key="item.value" :label="item.label" :value="item.value">
                    </el-option>
                  </el-select>
                </el-form-item>
              </el-col>

              <el-col :span="8">
                <el-form-item label="提货卡ID">
                  <el-input placeholder="提货卡ID" v-model="searchData.cardActivityID" clearable></el-input>
                </el-form-item>
              </el-col>

            </el-row>
          </el-form>
        </template>

        <template #ActionBtn>
          <el-button plain size="small" v-if="checkPermission('XH_StoreCardOrder_Invoice')" @click="getInvoicingConfigInfo()" type="primary">发票配置</el-button>
          <!-- <el-button plain size="small" v-if="checkPermission('XH_StoreCardOrderExport')" @click="Export()" type="primary">订单导出</el-button> -->
          <el-button plain size="small" v-if="checkPermission('XH_StoreCardOrderExport')" @click="ExportV2()" type="primary">订单导出</el-button>
          <el-button plain size="small" v-if="checkPermission('XH_StoreCardOrder')" @click="gotoRefundOrderList()" type="primary">提货卡退款单</el-button>
          <el-button plain size="small" v-if="checkPermission('XH_StoreCardOrderReward')" @click="gotoOrderRewardList()" type="primary">奖励明细</el-button>
        </template>

        <template #TableContent>
          <!-- <el-table-column prop="id" width="70" label="ID"></el-table-column> -->
          <!-- <el-table-column prop="cardActivityID" width="80" label="提货卡ID"></el-table-column> -->
          <el-table-column prop="orderNo" width="160" label="订单编号"></el-table-column>
          <el-table-column prop="cardActivityTitle" width="140" label="提货卡活动"></el-table-column>
          <el-table-column prop="cardProductID" width="140" label="提货卡商品ID"></el-table-column>
          <el-table-column prop="cardName" width="140" label="提货卡名称"></el-table-column>
          <el-table-column prop="cardNo" width="140" label="猫酷会员卡号"></el-table-column>
          <el-table-column prop="mobile" width="120" label="会员手机号"></el-table-column>
          <el-table-column prop="cardTitle" width="120" label="会员卡等级"></el-table-column>
          <el-table-column prop="mallName" width="120" label="购卡项目"></el-table-column>
          <el-table-column prop="cardTypeStr" width="100" label="交易类型">
            <template slot-scope="{ row }">
              <el-tag v-if="row.cardType != null" effect="plain" :type=" cardTypeCssInit(row.cardType) ">{{
                cardTypeInit(row.cardType)
                }}</el-tag>
            </template>
          </el-table-column>
          <el-table-column prop="displayAmount" width="120" label="充值/购卡面额"></el-table-column>
          <el-table-column prop="num" width="160" label="购卡张数/充值次数"></el-table-column>
          <el-table-column prop="orderAmount" width="120" label="订单总金额"></el-table-column>
          <el-table-column prop="payAmount" width="100" label="实付金额">
            <template slot-scope="{ row }">
              <span> {{ row.payAmount }}</span>
            </template>
          </el-table-column>
          <el-table-column prop="rechargePromotion" width="120" label="充值优惠金额">
            <template slot-scope="{ row }">
              <span v-if="row.cardType != null && row.cardType == 0">{{ row.rechargePromotion}}</span>
            </template>
          </el-table-column>
          <el-table-column prop="purchasePromotion" width="120" label="购卡优惠金额">
            <template slot-scope="{ row }">
              <span v-if="row.cardType != null && row.cardType != 0">{{ row.purchasePromotion}}</span>
            </template>
          </el-table-column>
          <el-table-column prop="deductionAmount" width="120" label="充值/购卡权益抵扣金额"></el-table-column>
          <el-table-column prop="typeStr" width="120" label="抵扣类型"></el-table-column>
          <el-table-column prop="bonus" width="160" label="抵扣积分值"></el-table-column>
          <!-- <el-table-column prop="ruleID" width="160" label="抵扣券编号"></el-table-column> -->
          <el-table-column prop="name" width="160" label="抵扣券名称"></el-table-column>
          <el-table-column prop="count" width="160" label="抵扣券数量"></el-table-column>
          <el-table-column prop="payChannelStr" width="120" label="支付方式"></el-table-column>    
          <el-table-column prop="payOrderID" width="140" label="支付单ID"></el-table-column>     
          <el-table-column prop="paymentPlatformTradeNo" width="140" label="支付平台交易号"></el-table-column>     
          <el-table-column prop="payTime" width="160" label="支付时间"></el-table-column>
          <el-table-column prop="orderStatus" width="100" label="支付状态">
            <template slot-scope="{ row }">
              <el-tag v-if="row.orderStatus != null" :type="orderStatusCssInit(row.orderStatus)">{{ row.orderStatusStr }}</el-tag>
            </template>
          </el-table-column>
          <el-table-column prop="storeCardCodes" width="130" label="提货卡卡号">
            <template slot-scope="{ row }">
              <div v-html="row.storeCardCodes"></div>
            </template>
          </el-table-column>


         
          <!-- <el-table-column prop="shopTitle" width="120" label="适用商户">
            <template slot-scope="{ row }">
              <el-button type="text" size="small"
                @click="handleSelectShopData(row.shopInfoList)">{{ (row.shopInfoList != null && row.shopInfoList.length > 0) ?
                  row.shopInfoList.length + "个商户" : "" }}
              </el-button>
            </template>
          </el-table-column> -->
          <!-- <el-table-column prop="createTime" width="160" label="购买时间"></el-table-column> -->

          <el-table-column prop="invoiceStatus" width="100" label="开票状态">
            <template slot-scope="{ row }">
              <el-tag v-if="row.invoiceStatus != null" :type="invoiceStatusCssInit(row.invoiceStatus)">{{ row.invoiceStatusStr  }}</el-tag>
            </template>
          </el-table-column>
          <el-table-column prop="operation" width="160" label="操作" fixed="right">
            <template slot-scope="{ row }">
              <el-button type="text" size="small" @click="showLogs(row.id)">查看日志 </el-button>
              <el-button type="text" size="small" v-if="row.deductionStatus >= 0" @click="showDeductionLogs(row.id)">查看抵扣 </el-button>
              <el-button type="text" size="small" v-if="(row.rewardStatus == 1 || row.rewardStatus == 2) && (row.cardType ==1 || row.cardType == 2)" @click="showRewardLogs(row.id)">查看奖励 </el-button>
              <el-button type="text" size="small" v-if="checkPermission('XH_StoreCardOrderRefund') && row.orderStatus == 4"
                @click="storeFall(row.id, row.orderNo)">管理员退款
              </el-button>
              <!-- <el-button type="text" size="small" v-if="row.orderStatus == 4" @click="storeSaleQuery(row.id)">查询制卡进度
              </el-button> -->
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


    
    <el-dialog :visible.sync="dialogFormVisible" title="开票配置">
        <el-form :model="dialogForm" label-position="right" label-width="190px" ref="dialogForm" :rules="rules">
          <el-form-item label="是否支持开票：">
            不支持
            <el-switch v-model="dialogForm.support"/>
            支持
          </el-form-item>
          <el-form-item label="商品分类编码：" v-if="dialogForm.support" prop="goodsClassCode">
            <el-input v-model="dialogForm.goodsClassCode" placeholder="商品分类编码" autocomplete="off"
                      style="width: 70%"></el-input>
          </el-form-item>
          <el-form-item label="商品编码：" v-if="dialogForm.support" prop="goodsCode">
            <el-input v-model="dialogForm.goodsCode" placeholder="商品编码" autocomplete="off"
                      style="width: 70%"></el-input>
          </el-form-item>
          <el-form-item label="商品名称：" v-if="dialogForm.support" prop="goodsName">
            <el-input v-model="dialogForm.goodsName" placeholder="商品名称" autocomplete="off"
                      style="width: 70%"></el-input>
          </el-form-item>
          <el-form-item label="税率：" v-if="dialogForm.support" prop="rate">
            <el-input id="durationMonthId" placeholder="税率" type="number" min="0" v-model="dialogForm.rate"
                      style="width:50%"></el-input>
          </el-form-item>

          <el-form-item>
            <el-button type="primary" @click="saveConfig()">保存</el-button>
            <el-button @click="dialogFormVisible = false">取消</el-button>
          </el-form-item>
        </el-form>
      </el-dialog>

    <select-shop @OK="SelectShopOk" v-model="selectShop"></select-shop>

    
    
    <el-dialog title="抵扣记录" :visible.sync="dialogDeductionLogVisible">
      <el-table :data="deductionLogsData">
        <el-table-column property="createTime" label="操作时间" width="200">
          <template slot-scope="{ row }">
            {{ $moment(row.createTime).format("YYYY-MM-DD HH:mm:ss") }}
          </template>
        </el-table-column>
        <el-table-column property="status" label="状态" width="200">
          <template slot-scope="{ row }">
            {{ deductionLogStatusStrInit(row.status) }}
          </template>
        </el-table-column>
        <el-table-column property="remarks" label="操作内容">
          <template slot-scope="{ row }">
            <span v-if="row.type == 1"> 抵扣积分：{{ row.bonus }}</span>
            <span v-if="row.type == 2"> 抵扣券：{{ row.couponModels.map(item => item.name) }}</span>
          </template>
        </el-table-column>
      </el-table>
    </el-dialog>


    
    
    <el-dialog title="奖励记录" :visible.sync="dialogRewardLogVisible">
      <el-table :data="rewardLogsData">
        <el-table-column property="createTime" label="操作时间" width="200">
          <template slot-scope="{ row }">
            {{ $moment(row.createTime).format("YYYY-MM-DD HH:mm:ss") }}
          </template>
        </el-table-column>
        <el-table-column property="status" label="状态" width="200">
          <template slot-scope="{ row }">
            {{ deductionLogStatusStrInit(row.status) }}
          </template>
        </el-table-column>
        <el-table-column property="remarks" label="奖励内容">
          <template slot-scope="{ row }">
            <span v-if="row.type == 1"> 奖励积分：{{ row.bonus }}</span>
            <span v-if="row.type == 2"> 奖励券：{{ row.name }}</span>
            <span v-if="row.type == 3"> 奖励提货卡ID：{{ row.cardActID }}</span>
          </template>
        </el-table-column>
      </el-table>
    </el-dialog>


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
  GetOrderDeductionLogs,
  GetOrderRewardLogs,
  RefundByAdmin,
  GetInvoicingConfig,
  SaveInvoicingConfig,
  ExportStoredCardOrderListV2
} from "@/api/xingheCZK-api";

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
      rules: {
        goodsClassCode: [
          {
            required: true,
            message: '商品分类编码必填',
            trigger: 'blur',
          }
        ],
        goodsCode: [
          {
            required: true,
            message: '商品编码必填',
            trigger: 'blur',
          }
        ],
        goodsName: [
          {
            required: true,
            message: '商品名称必填',
            trigger: 'blur',
          }
        ],
        rate: [
          {
            required: true,
            message: '税率必填',
            trigger: 'blur',
          }
        ]
      },
      dialogFormVisible: false,
      dialogForm: {
        support: true,
        goodsClassCode: "",
        goodsCode: null,
        goodsName: "",
        rate: null,
        mallID: null
      },
      qryData: {
        mallID: null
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
          label: "支付成功，售卡失败"
        }
      ],
      cardTypes: [
        {
          value: 0,
          label: "主卡充值"
        },
        {
          value: 1,
          label: "通用提货卡"
        },
        {
          value: 2,
          label: "品类提货卡"
        }
      ],
      formData: {},
      dialogLogVisible: false,
      dialogDeductionLogVisible: false,
      dialogRewardLogVisible: false,
      logsData: [],
      deductionLogsData: [],
      rewardLogsData: [],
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
      window.location.href = `${process.env.VUE_APP_LOCAL}api/customv3/XingHe/ExportStoredCardOrderList?${parm}`;
    },
    ExportV2(){
      ExportStoredCardOrderListV2(this.searchData).then(res => {
        if (res.m == 1) {
          if (res.d.bizCode == 1) {
            this
              .$confirm("导出成功,请前往下载中心下载?", "提示", {
                confirmButtonText: "确定",
                cancelButtonText: "取消",
                type: "warning"
              })
              .then(() => {
                let gourl = process.env.VUE_APP_LOCAL + 'a/home/export/mlist?mallID=' + this.mallId + "&groupID=6";
                console.log(gourl)
                window.open(gourl);
              })
              .catch(() => { });

          } else {
            this.$message.error(res.d.msg);
          }
        } else {
          this.$message.error(res.e);
        }
      });
    },
    cardTypeInit(status) {
      if (status == 1) return "通用提货卡";
      else if (status == 2) return "品类提货卡";
      else if (status == 0 || status == 3) return "电子主卡充值";
      else return "";
    },
    cardTypeCssInit(status) {
      if (status == 1) return "success";
      else if (status == 0) return "info";
      else return "warning";
    },
    orderStatusCssInit(status) {
      if (status == 3) return "success";
      else if (status == 0) return "warning";
      else if (status == 4) return "danger";
      else return "info";
    },
    invoiceStatusCssInit(status) {
      if (status == 3) return "success";
      else if (status == 2) return "warning";
      else if (status == -1 ||status == -3 || status == -4) return "danger";
      else return "info";
    },
    deductionLogStatusStrInit(status){
      if (status == 1) return "成功";
      else if (status == 2) return "回退成功";
      else if (status == -1) return "失败";
      else if (status == -2) return "回退失败";
      else return "";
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
    showDeductionLogs(oid) {
      GetOrderDeductionLogs({ id: oid }).then(response => {
        if (response.m == 1 && response.d) {
          if (response.d.bizCode == 1) {
            this.deductionLogsData = response.d.data;
            this.dialogDeductionLogVisible = true;
          } else {
            this.$message.error(response.d.msg || "网络异常，请稍后重试");
          }
        } else {
          this.$message.error(response.e || "网络异常，请稍后重试");
        }
      });
    },
    showRewardLogs(oid) {
      GetOrderRewardLogs({ id: oid }).then(response => {
        if (response.m == 1 && response.d) {
          if (response.d.bizCode == 1) {
            this.rewardLogsData = response.d.data;
            this.dialogRewardLogVisible = true;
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
                    self.getStoredCardOrderList();
                    // window.location.reload();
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
    gotoRefundOrderList(){
      window.open(
                `${process.env.VUE_APP_LOCAL}a/custom/xinghe/czk/refundOrderList?mallid=${this.mallId}`
            );
    },
    gotoOrderRewardList(){
      window.open(
                `${process.env.VUE_APP_LOCAL}a/custom/xinghe/czk/orderRewardList?mallid=${this.mallId}`
            );
    },
    getInvoicingConfigInfo() {
      this.qryData.mallID = this.mallId;
      GetInvoicingConfig(this.qryData).then(res => {
        if (res.m == 1) {
          if (res.d.bizCode == 1) {
            this.dialogFormVisible = true;
            this.dialogForm = res.d.data;
          } else {
            this.$message.error(res.d.msg);
          }
        } else {
          this.$message.error(res.m);
        }
      })
    },
    saveConfig() {
      this.$refs.dialogForm.validate(valid => {
        if (valid) {
          this.$confirm("此操作将会设置发票配置信息, 是否确认?", "提示", {
            confirmButtonText: "确定",
            cancelButtonText: "取消",
            type: "warning"
          }).then(() => {
            this.dialogForm.mallID = this.mallId;
            SaveInvoicingConfig(this.dialogForm).then(res => {
              if (res.m == 1) {
                if (res.d.bizCode == 1) {
                  this.$message.success("保存成功");
                  this.dialogFormVisible = false;
                  this.$refs.customTab.getList();
                } else {
                  this.$message.error(res.d.msg);
                }
              } else {
                this.$message.error(res.m);
              }
            })
          }).catch(() => {
          });
        } else {
          return false;
        }
      });
    },
    storeSaleQuery(roid) {
      // StoreSaleQuery({ id: roid }).then(response => {
      //   if (response.m == 1) {
      //     if (response.d.bizCode == 1 && response.d.data) {
      //       self.$message({
      //         message: "制卡进度查询成功",
      //         type: "success",
      //         onClose: () => {
      //           window.location.reload();
      //         }
      //       });
      //     } else {
      //       self.$message.error(response.d.msg);
      //     }
      //   } else {
      //     self.$message.error(response.e);
      //   }
      // });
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