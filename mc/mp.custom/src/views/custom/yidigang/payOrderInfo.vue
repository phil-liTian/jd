<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <customTable ref="customTab" v-model="searchData" :SearchFun="qryPayOrderInfoPage">
        <template #SearchContent>
          <el-form ref="form" label-width="170px" size="large">
            <el-row>
              <el-col :span="8">
                <el-form-item label="订单编号">
                  <el-input placeholder="订单编号" v-model="searchData.orderNum" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="会员卡号">
                  <el-input placeholder="会员卡号" v-model="searchData.memberCard" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="会员手机号">
                  <el-input placeholder="会员手机号" v-model="searchData.phone" clearable></el-input>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="8">
                <el-form-item label="车牌号">
                  <el-input placeholder="车牌号" v-model="searchData.carNum" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="月租类型">
                  <el-select :style="{ width: '100%' }" v-model="searchData.priceType" value-key="id" filterable
                    clearable="" reserve-keyword placeholder="月租类型" style="width: 70%">
                    <el-option v-for="item in YDGUserTypes" :key="item.id" :label="item.typeName" :value="item.id">
                    </el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="支付状态">
                  <el-select v-model="searchData.payStatus" clearable placeholder="支付状态" style="width:100%">
                    <el-option v-for="item in payStatusAll" :key="item.value" :label="item.label" :value="item.value">
                    </el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="8">
                <el-form-item label="生效时间">
                  <custom-date-time ref="custombeginEnd" v-model="searchData" beginKey="effectTimeStart"
                    endKey="effectTimeEnd"></custom-date-time>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="失效时间">
                  <custom-date-time ref="custombeginEnd" v-model="searchData" beginKey="invalidTimeStart"
                    endKey="invalidTimeEnd"></custom-date-time>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="支付时间">
                  <custom-date-time ref="custombeginEnd" v-model="searchData" beginKey="payTimeStart"
                    endKey="payTimeEnd"></custom-date-time>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="8">
                <el-form-item label="车牌更新时间">
                  <custom-date-time ref="custombeginEnd" v-model="searchData" beginKey="carNumChangeTimeStart"
                    endKey="carNumChangeTimeEnd"></custom-date-time>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="楼栋" prop="buildId">
                  <el-select v-model="searchData.buildId" placeholder="请输入关键词" filterable clearable style="width: 100%">
                    <el-option v-for="item in building" :key="item.buildId" :label="item.buildName" :value="item.buildId">
                    </el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
          </el-form>
        </template>

        <template #ActionBtn>
          <el-button plain size="small" @click="Export()" type="primary">导出</el-button>
          <el-button plain size="small" @click="qryInvoicingConfigInfo()" type="primary">发票配置</el-button>
        </template>

        <template #TableContent>
          <el-table-column prop="orderNum" width="160" label="订单编号"></el-table-column>
          <el-table-column prop="memberCard" width="150" label="会员卡号"></el-table-column>
          <el-table-column prop="phone" width="110" label="会员手机号"></el-table-column>
          <el-table-column prop="carNumOne" width="110" label="车牌号1"></el-table-column>
          <el-table-column prop="carNumTwo" width="110" label="车牌号2"></el-table-column>
          <el-table-column prop="tJD_cardId" width="110" label="卡id"></el-table-column>
          <el-table-column prop="priceTypeStr" width="100" label="月租类型"></el-table-column>
          <el-table-column prop="buildName" width="100" label="楼栋"></el-table-column>
          <el-table-column prop="company" width="100" label="公司"></el-table-column>
          <el-table-column prop="durationStr" width="80" label="时长"></el-table-column>
          <el-table-column prop="totalAmount" width="120" label="订单总金额">
            <template slot-scope="scope">
              <span>
                {{ scope.row.totalAmount }}元
              </span>
            </template>
          </el-table-column>
          <el-table-column prop="effectTimeStr" width="180" label="生效时间"></el-table-column>
          <el-table-column prop="invalidTimeStr" width="180" label="失效时间"></el-table-column>
          <el-table-column prop="payTypeStr" width="180" label="支付方式"></el-table-column>
          <el-table-column prop="payTimeStr" width="180" label="支付时间"></el-table-column>
          <el-table-column prop="payStatusStr" label="支付状态"></el-table-column>
          <el-table-column prop="carNumChangeTimeStr" width="180" label="车牌更新时间"></el-table-column>
          <el-table-column prop="payOrderStatus" label="订单状态"></el-table-column>
          <el-table-column fixed="right" label="操作" width="100">
            <template slot-scope="scope">
              <el-button v-if="scope.row.payStatus === 3 && checkPermission('updateValidityPeriod')"
                @click="changeTime(scope.row)" type="text" size="small">修改有效期</el-button>
            </template>
          </el-table-column>
        </template>
      </customTable>

      <el-dialog :visible.sync="dialogFormVisible" title="开票配置">
        <el-form :model="dialogForm" label-position="right" label-width="190px" ref="dialogForm" :rules="rules">
          <el-form-item label="是否支持开票：">
            不支持
            <el-switch v-model="dialogForm.support" />
            支持
          </el-form-item>
          <el-form-item label="商品分类编码：" v-if="dialogForm.support" prop="goodsClassCode">
            <el-input v-model="dialogForm.goodsClassCode" placeholder="商品分类编码" autocomplete="off"
              style="width: 70%"></el-input>
          </el-form-item>
          <el-form-item label="商品编码：" v-if="dialogForm.support" prop="goodsCode">
            <el-input v-model="dialogForm.goodsCode" placeholder="商品编码" autocomplete="off" style="width: 70%"></el-input>
          </el-form-item>
          <el-form-item label="商品名称：" v-if="dialogForm.support" prop="goodsName">
            <el-input v-model="dialogForm.goodsName" placeholder="商品名称" autocomplete="off" style="width: 70%"></el-input>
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
      <el-dialog :visible.sync="changeTimeDialog" title="修改订单有效期">
        <el-form :model="changeTimeRow" label-position="right" label-width="190px">

          <el-form-item label="订单时间">
            <custom-date-time v-model="changeTimeRow" beginKey="effectTimeStr" endKey="invalidTimeStr"></custom-date-time>
          </el-form-item>
          <el-form-item>
            <el-button type="primary" @click="savechangeTime()">保存</el-button>
            <el-button @click="changeTimeDialog = false;">取消</el-button>
          </el-form-item>
        </el-form>
      </el-dialog>

    </div>
  </div>
</template>

<script>
import customTable from "@/components/customTableV2";
import customDateTime from "@/components/customDateTimeV2";
import {
  qryPayOrderInfoPage,
  qryInvoicingConfig,
  saveInvoicingConfig,
  getYDGUserTypes,
  changeOrderTime
} from "@/api/yidifangCompany";
import { BuildMap } from "./buildMap"

import { mapGetters } from "vuex";
export default {
  components: {
    customTable,
    customDateTime
  },
  mounted: function () {
    getYDGUserTypes(this.searchydguserType).then(res => {
      this.YDGUserTypes = res.d.data.data
    })
  },
  data() {
    return {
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
      searchData: {
        orderNum: "",
        memberCard: "",
        phone: "",
        carNum: "",
        priceType: null,
        effectTimeStart: "",
        effectTimeEnd: "",
        invalidTimeStart: "",
        invalidTimeEnd: "",
        carNumChangeTimeStart: "",
        carNumChangeTimeEnd: "",
        payType: null,
        payTimeStart: "",
        payTimeEnd: "",
        payStatus: null,
        buildId: null
      },
      searchydguserType: { pageIndex: 1, pageSize: 10, typeName: null, status: 1 },
      YDGUserTypes: [],
      payTypes: [
        {
          value: '1',
          label: '微信公众号支付',
        },
        {
          value: '2',
          label: '支付宝收银台支付',
        },
        {
          value: '3',
          label: '微信APP支付',
        },
        {
          value: '4',
          label: '支付宝APP支付',
        }
      ],
      payStatusAll: [
        {
          value: '0',
          label: '待支付',
        },
        {
          value: '1',
          label: '超时取消',
        },
        {
          value: '2',
          label: '缴费失败',
        },
        {
          value: '3',
          label: '缴费成功',
        }
      ],
      changeTimeRow: null,
      changeTimeDialog: false,
    };
  },
  computed: {
    ...mapGetters(["mallId"]),
    building: function () {
      return BuildMap
    }
  },
  methods: {
    Export() {
      let data = { ...this.searchData }
      let dataList = Object.entries(data)
      let _resResult = dataList.map((item) => {
        if (item[1]) {
          return item[0] + '=' + item[1]
        } else {
          return ''
        }
      })
      _resResult = _resResult.filter((item) => item)
      let parm = _resResult.join('&')
      window.location.href = `${process.env.VUE_APP_LOCAL}api/customv3/YiDiGangMp/downloadPayOrderInfo?${parm}`
    },
    qryInvoicingConfigInfo() {
      this.qryData.mallID = this.mallId;
      qryInvoicingConfig(this.qryData).then(res => {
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
            saveInvoicingConfig(this.dialogForm).then(res => {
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
    qryPayOrderInfoPage: qryPayOrderInfoPage,
    changeTime(row) {
      this.changeTimeRow = row;
      this.changeTimeDialog = true
    },
    savechangeTime() {

      this.$confirm("确定修改订单时间?", "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      }).then(() => {
        changeOrderTime({
          "begin": this.changeTimeRow.effectTimeStr,
          "end": this.changeTimeRow.invalidTimeStr,
          "Id": this.changeTimeRow.id
        }).then(res => {
          if (res.d.data) {
            this.changeTimeDialog = false;
            this.$message.success("修改成功")
          } else {
            this.$message.error(res.d.msg)
          }
        })
      }).catch(() => {
      });
    }
  }
};
</script>
<style scoped></style>
