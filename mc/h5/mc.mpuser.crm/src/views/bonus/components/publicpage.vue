<template>
  <div class="public-table">
    <div class="m-tabs" :style="{ height: maxHeight }">
      <vuescroll :ops="ops">
        <div class="set-main">
          <el-form :model="formData" label-width="140px">
            <el-row>
              <el-col :span="24">
                <div class="title">
                  <strong>消费基本信息</strong>
                </div>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="10">
                <el-form-item prop="shopName" label="消费商户：">
                  <span>{{ formData.shopName }}</span>
                </el-form-item>
              </el-col>
              <el-col :span="10">
                <el-form-item prop="tradeTime" label="消费时间：">
                  <span>{{ formData.tradeTime }}</span>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="10">
                <el-form-item prop="amount" label="金额：">
                  <span>{{ formData.amount }}</span>
                </el-form-item>
              </el-col>
              <el-col :span="10">
                <el-form-item prop="bonus" label="获得积分：">
                  <span>{{ formData.bonus }}</span>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="10">
                <el-form-item label="剩余可退金额：">
                  <span>{{ formData.realAmount }}</span>
                </el-form-item>
              </el-col>
              <el-col :span="10">
                <el-form-item label="剩余可退积分：">
                  <span>{{ formData.realBonus }}</span>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="10">
                <el-form-item prop="tradeSerialNo" label="交易流水号：">
                  <span>{{ formData.tradeSerialNo }}</span>
                </el-form-item>
              </el-col>
              <el-col :span="10">
                <el-form-item prop="consumeSceneName" label="消费场景：">
                  <span
                    >{{
                      formData.consumeSceneName
                    }}
                  </span>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="10">
                <el-form-item prop="consBonusOrigin" label="录入渠道：">
                  <span>{{
                    formData.consBonusOrigin ? channels[formData.consBonusOrigin] : ""
                  }}</span>
                </el-form-item>
              </el-col>
              <el-col :span="10">
                <el-form-item prop="createTime" label="录入时间：">
                  <span>{{ formData.createTime }}</span>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="10">
                <el-form-item prop="discardStatus" label="消费积分状态：">
                  <span
                    >{{
                      formData.discardStatus && formData.discardStatus == 2
                        ? "已作废"
                        : formData.auditStatus != null
                        ? auditStatus[formData.auditStatus]
                        : ""
                    }}
                  </span>
                </el-form-item>
              </el-col>
              <el-col v-if="formData.discardStatus == 2" :span="10">
                <el-form-item prop="discardTime" label="作废时间：">
                  <span>{{ formData.discardTime }}</span>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col v-if="formData.discardStatus == 2" :span="10">
                <el-form-item prop="discardRemark" label="作废原因：">
                  <span>{{ formData.discardRemark }}</span>
                </el-form-item>
              </el-col>
            </el-row>

            <el-row style="margin-top: 40px">
              <el-col :span="24">
                <div class="title">
                  <strong>会员信息</strong>
                </div>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="10">
                <el-form-item prop="cardNo" label="会员卡号：">
                  <span>{{ formData.cardNo }}</span>
                </el-form-item>
              </el-col>
              <el-col :span="10">
                <el-form-item prop="mobile" label="手机号：">
                  <span>{{ formData.mobile }}</span>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="10">
                <el-form-item prop="cardTitle" label="消费时卡级：">
                  <span>{{ formData.cardTitle }}</span>
                </el-form-item>
              </el-col>
              <el-col :span="10">
                <el-form-item prop="currentCardTitle" label="当前卡级：">
                  <span>{{ formData.currentCardTitle }}</span>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="10">
                <el-form-item prop="userName" label="姓名：">
                  <span>{{ formData.userName }}</span>
                </el-form-item>
              </el-col>
            </el-row>

            <el-tabs v-model="activeName" style="margin-top: 40px">
              <el-tab-pane label="消费详情" name="first">
                <el-row>
                  <el-col :span="24">
                    <el-form-item label="消费总金额：">
                      <span>{{ formData.consumeSkus | consumeSkusFilter }}</span>
                    </el-form-item>
                  </el-col>
                </el-row>
                <el-row>
                  <el-col :span="24">
                    <el-form-item label="商品信息：">
                      <div class="inner-table">
                        <el-table ref="multipleTable" :data="formData.consumeSkus" stripe>
                          <el-table-column prop="goodsName" label="商品名称" />
                          <el-table-column prop="skuNumber" label="SKUID" />
                          <el-table-column prop="goodsType" label="商品类别" />
                          <el-table-column prop="goodsUnitCost" label="单价" />
                          <el-table-column prop="goodsUnit" label="单位" />
                          <el-table-column prop="goodsNumber" label="数量" />
                          <el-table-column prop="goodsTotalPrice" label="原价" />
                          <el-table-column prop="dealWithAmount" label="应付金额" />
                        </el-table>
                      </div>
                    </el-form-item>
                  </el-col>
                </el-row>
                <el-row>
                  <el-col :span="24">
                    <el-form-item label="优惠总金额：">
                      <span>{{ formData.consumePromotions | consumePromotionsFilter }}</span>
                    </el-form-item>
                  </el-col>
                </el-row>
                <el-row>
                  <el-col :span="24">
                    <el-form-item label="优惠信息：">
                      <div class="inner-table">
                        <el-table ref="multipleTable" :data="formData.consumePromotions" stripe>
                          <el-table-column prop="" label="优惠类型">
                            <template slot-scope="{ row }">
                              {{ promotionType[row.promotionType] }}
                            </template>
                          </el-table-column>
                          <el-table-column prop="ruleNo" label="优惠规则编号" />
                          <el-table-column prop="no" label="优惠凭证识别号" />
                          <el-table-column prop="cpDesc" label="优惠说明" />
                          <el-table-column prop="amount" label="优惠金额" />
                        </el-table>
                      </div>
                    </el-form-item>
                  </el-col>
                </el-row>
                <el-row>
                  <el-col :span="24">
                    <el-form-item label="支付总金额：">
                      <span>{{ formData.consumePays | consumePromotionsFilter }}</span>
                    </el-form-item>
                  </el-col>
                </el-row>
                <el-row>
                  <el-col :span="24">
                    <el-form-item label="支付方式：">
                      <div class="inner-table">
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
                    <el-form-item label="购物小票：">
                      <div class="inner-table">
                        <div
                          v-for="(item, index) in formData.consumePhotoList"
                          :key="index"
                          class="image-item"
                        >
                          <el-image
                            style="width: 120px; height: 150px"
                            :src="item"
                            :preview-src-list="[...item]"
                            fit="cover"
                          >
                            <div slot="error" class="image-slot">
                              <i class="el-icon-picture-outline" />
                            </div>
                          </el-image>
                          <div class="center-box">
                            <p :id="`target-${index}`">{{ item }}</p>
                            <p>
                              <el-popover
                                placement="top"
                                width="50"
                                :disabled="disabled"
                                trigger="click"
                                content="复制成功"
                              >
                                <el-button
                                  :id="`copy-${index}`"
                                  slot="reference"
                                  type="text"
                                  data-clipboard-action="copy"
                                  :data-clipboard-target="`#target-${index}`"
                                  @click="copyHandle(index)"
                                >
                                  复制链接
                                </el-button>
                              </el-popover>
                            </p>
                          </div>
                        </div>
                      </div>
                    </el-form-item>
                  </el-col>
                </el-row>
              </el-tab-pane>
              <el-tab-pane label="退货退积分记录" name="second">
                <div
                  v-for="(item, index) in formData.returnBonusHistories"
                  :key="index"
                  class="p2-item"
                >
                  <el-row class="p2-head">
                    <el-col :span="16">
                      <div >
                        <span v-if="item.orderFinishTime">{{ item.orderFinishTime }}，</span>
                        退货退积分金额：¥ {{ item.returnAmount }}，操作人:
                        {{ item.updater }}，操作时间: {{ item.updateTime }}
                      </div>
                    </el-col>
                    <el-col :span="24">
                      <el-form-item label="支付方式：">
                        <div class="inner-table">
                          <el-table ref="multipleTable" :data="item.returnConsumePays" stripe>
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
                  
                  <div class="p2">应扣除消费积分：{{ item.comsumeBonus }}</div>
                  <div class="p2">实际扣除积分：{{ item.realBonus }}</div>
                  <div class="p2">积分差价金额：¥{{ item.bonusAmountDifference }}</div>
                  <div class="p2">备注：{{ item.remark }}</div>
                </div>
              </el-tab-pane>
            </el-tabs>
          </el-form>
        </div>
      </vuescroll>
    </div>
  </div>
</template>

<script>
import { payType, promotionType } from "@/utils/enum";
import vuescroll from "vuescroll";
import ClipboardJS from "clipboard";
export default {
  name: "PublicPage",
  components: {
    vuescroll
  },
  filters: {
    consumeSkusFilter(val) {
      if (!val.length) return "";
      return val.map(m => m.dealWithAmount || 0).reduce((a, b) => a + b);
    },
    consumePromotionsFilter(val) {
      if (!val.length) return "";
      return val.map(m => m.amount || 0).reduce((a, b) => a + b);
    }
  },
  props: ["message", "channels", "auditStatus"],
  data() {
    return {
      activeName: "first",
      ops: {
        vuescroll: {
          mode: "native"
        }
      },
      disabled: true,
      payType,
      promotionType
    };
  },
  computed: {
    formData() {
      if (!this.message) return;
      return this.message;
    },
    maxHeight() {
      const h = document.body.clientHeight || document.documentElement.clientHeight;
      return `${h * 0.7}px`;
    }
  },
  methods: {
    copyHandle(index) {
      const copy = new ClipboardJS(`#copy-${index}`);
      const _this = this;
      copy.on("success", e => {
        _this.disabled = false;
        e.clearSelection();
      });
      setTimeout(() => {
        this.disabled = true;
      }, 1000);
    }
  }
};
</script>

<style lang="scss" scoped>
@import "./index.scss";
</style>
