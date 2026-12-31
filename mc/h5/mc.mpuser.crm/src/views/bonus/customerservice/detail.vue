<template>
  <div class="app-container">
    <div class="pg-box">
      <page-head :name="`积分管理 - ${name}`" :link="-1"></page-head>
      <div class="mmp-m-main pg-con-box">
        <div class="m-tabs">
          <div class="set-main">
            <el-form :model="formData" size="large" label-width="170px" ref="formData">
              <el-row>
                <el-col :span="24">
                  <div class="title secondlevel-title mg-b-10">
                    <strong>会员信息</strong>
                  </div>
                </el-col>
              </el-row>
              <el-row>
                <el-col :span="16">
                  <el-form-item prop="projectName" label="消费项目：">
                    <span>{{ formData.projectName }}</span>
                  </el-form-item>
                </el-col>
              </el-row>
              <el-row>
                <el-col :span="12">
                  <el-form-item prop="account" label="会员手机号/会员卡号：">
                    <span>
                      {{
                      formData.mobile
                      ? formData.mobile
                      : formData.cardNo
                      ? formData.cardNo
                      : ""
                      }}
                    </span>
                  </el-form-item>
                </el-col>
              </el-row>
              <el-row v-show="showMsg">
                <el-col :span="16">
                  <el-form-item prop label>
                    <div class="info">
                      <div class="items" v-for="(item, index) in infos" :key="index">
                        <span class="lab">{{ item.label }}:</span>
                        <span class="val">{{ item.value }}</span>
                      </div>
                    </div>
                  </el-form-item>
                </el-col>
              </el-row>
              <el-row>
                <el-col :span="24">
                  <div class="title secondlevel-title mg-b-10">
                    <strong>消费信息</strong>
                  </div>
                </el-col>
              </el-row>
              <el-row>
                <el-col :span="12">
                  <el-form-item prop="shopName" label="消费商户：">
                    <span>{{ formData.shopName }}</span>
                  </el-form-item>
                </el-col>
              </el-row>
              <el-row>
                <el-col :span="12">
                  <el-form-item prop="amount" label="积分金额：">
                    <span>{{ formData.amount }}</span>
                  </el-form-item>
                </el-col>
              </el-row>
              <el-row>
                <el-col :span="12">
                  <el-form-item prop="tradeTime" label="消费时间：">
                    <span>{{ formData.tradeTime }}</span>
                  </el-form-item>
                </el-col>
              </el-row>
              <el-row>
                <el-col :span="12">
                  <el-form-item prop="serialNo" label="交易流水号：">
                    <span>{{ formData.serialNo }}</span>
                  </el-form-item>
                </el-col>
              </el-row>
              <el-row>
                <el-col :span="12">
                  <el-form-item prop="deviceId" label="POS机号：">
                    <span>{{ formData.deviceId }}</span>
                  </el-form-item>
                </el-col>
              </el-row>
              <el-row>
                  <el-col :span="12">
                    <el-form-item label="支付方式：">
                      <div class="inner-table" style="width:600px !important">
                        <el-table ref="multipleTable" :data="formData.consumePays" stripe>
                          <el-table-column prop="" label="支付方式">
                            <template slot-scope="{ row }">
                              {{ payType[row.payType] }}
                            </template>
                          </el-table-column>
                          <el-table-column prop="amount" label="支付金额" />
                          <el-table-column prop="payNo" label="支付单号" />
                        </el-table>
                      </div>
                    </el-form-item>
                  </el-col>
                </el-row>
              <el-row>
                <el-col :span="24">
                  <div class="title secondlevel-title mg-b-10">
                    <strong>其他</strong>
                  </div>
                </el-col>
              </el-row>
              <el-row>
                <el-col :span="12">
                  <el-form-item prop="remark" label="备注：">
                    <span>{{ formData.remark }}</span>
                  </el-form-item>
                </el-col>
              </el-row>
              <el-row>
                <el-col :span="12">
                  <el-form-item prop="bonus" label="获得积分：">
                    <span>{{ formData.bonus }}</span>
                  </el-form-item>
                </el-col>
              </el-row>
              <el-row>
                <el-col :span="12">
                  <el-form-item prop="createTime" label="录入时间：">
                    <span>{{ formData.createTime }}</span>
                  </el-form-item>
                </el-col>
              </el-row>
              <el-row>
                <el-col :span="12">
                  <el-form-item prop="creater" label="录入人：">
                    <span>{{ formData.creater }}</span>
                  </el-form-item>
                </el-col>
              </el-row>
              <el-row>
                <el-col :span="12">
                  <el-form-item prop="approvedTime" label="处理完成时间：">
                    <span>{{ formData.approvedTime }}</span>
                  </el-form-item>
                </el-col>
              </el-row>
            </el-form>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import { payType } from "@/utils/enum";
import { getBonusDetail } from "@/api/memberpool";
export default {
  name: "customer-service-detail",
  data() {
    return {
      name: "客服台积分详情",
      formData: {
        projectName: "",
        mobile: "",
        cardNo: "",
        shopName: "",
        amount: "",
        tradeTime: "",
        serialNo: "",
        deviceId: "",
        remark: "",
        bonus: "",
        createTime: "",
        creater: "",
        approvedTime: "",
        consumePays:[],
      },
      infos: [
        { label: "用户id", value: "", prop: "userId" },
        { label: "手机号", value: "", prop: "mobile" },
        { label: "会员卡号", value: "", prop: "cardNo" },
        { label: "会员等级", value: "", prop: "title" },
        { label: "可用积分", value: "", prop: "bonus" },
        { label: "开卡时间", value: "", prop: "createTime" },
      ],
      showMsg: false,
      payType
    };
  },
  created() {
    this.getBonusDetail();
  },
  methods: {
    getBonusDetail() {
      getBonusDetail({ id: this.$route.query.id }).then((res) => {
        if (res && res.bizCode == 1) {
          Object.assign(this.formData, res.data);
          if (res.data.member) {
            this.infos.forEach((f) => {
              f.value = res.data.member[f.prop];
            });
            this.showMsg = true;
          }
        }
      });
    },
  },
};
</script>

<style lang="scss" scoped>
.mmp-m-main {
  padding: 10px 20px;
  .m-title {
    display: flex;
    justify-content: space-between;
    strong {
      font-size: 18px;
      line-height: 46px;
    }
  }
  .m-tabs {
    margin-top: 20px;
  }
  .info {
    width: 100%;
    border: 1px solid #dcdfe6;
    border-radius: 4px;
    padding: 10px;
    background: #f5f5f5;
    .items {
      display: inline-block;
      min-width: 50%;
    }
  }
  ::v-deep .el-form-item__content {
    width: 380px;
  }
}
</style>