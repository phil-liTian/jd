<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>
          {{ this.$route.meta.title }}
        </h1>
      </div>
      <customTable ref="customTab" v-model="searchData" :SearchFun="getStoredCardList" :ResetFun="resetFun"
        @selection-change="handleSelectionChange">
        <template #SearchContent>
          <el-form ref="form" label-width="170px" size="large">
            <el-row>
              <el-col :span="8">
                <el-form-item label="卡标题">
                  <el-input placeholder="卡标题" v-model="searchData.cardName" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="状态">
                  <el-select v-model="searchData.status" clearable placeholder="状态" style="width: 100%">
                    <el-option v-for="item in statusTypes" :key="item.value" :label="item.label" :value="item.value">
                    </el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="购买有效期">
                  <custom-date-time ref="custombeginEnd" v-model="searchData" beginKey="timeStart"
                    endKey="timeEnd"></custom-date-time>
                </el-form-item>
              </el-col>
            </el-row>

            <el-row>
              <el-col :span="8">
                <el-form-item label="提货卡类型">
                  <el-select v-model="searchData.cardType" clearable placeholder="类型" style="width: 100%">
                    <el-option v-for="item in cardTypes" :key="item.value" :label="item.label" :value="item.value">
                    </el-option>
                  </el-select>
                </el-form-item>
              </el-col>

              <el-col :span="8">
                <el-form-item label="商户名称：" prop="ShopNameDesc">
                  <div @click="handleSelectShopData()">
                    <el-input v-model="searchData.shopTitles" :readonly="true" placeholder="请选择商户"
                      suffix-icon="el-icon-arrow-down"></el-input>
                  </div>
                </el-form-item>
              </el-col>

            </el-row>
          </el-form>
        </template>

        <template #ActionBtn>
          <div v-if="showBatchOperation == -1">
            <el-button plain size="small" v-if="checkPermission('XH_StoreCardEditAdd')" @click="gotoEdit()"
              type="primary">新增提货卡</el-button>
            <el-button plain size="small" v-if="checkPermission('XH_StoreCardEditBatchChangeStatus')" @click="batchOperation(1)" type="primary">批量上架</el-button>
            <el-button plain size="small" v-if="checkPermission('XH_StoreCardEditBatchChangeStatus')" @click="batchOperation(2)" type="primary">批量下架</el-button>
            <el-button plain size="small" v-if="checkPermission('XH_StoreCardConfig')" @click="showGlobalConfig()"
              type="primary">提货卡配置</el-button>
            <el-button plain size="small" v-if="checkPermission('XH_StoreCardExport')" @click="Export()"
              type="primary">提货卡导出</el-button>
            <el-button plain size="small" v-if="checkPermission('XH_StoreCardOrder')" @click="gotoOrderList()"
              type="primary">订单列表</el-button>
          </div>
          <div v-else>
            <el-button size="small" type="primary" plain @click="batchUpdateStatus(showBatchOperation)">{{
              showBatchOperation == 1 ? "批量上架" : "批量下架" }}</el-button>
            <el-button size="small" type="primary" plain @click="batchOperation(-1)">关闭批量操作</el-button>
          </div>
        </template>

        <template #TableContent>
          <el-table-column type="selection" width="55" v-if="showBatchOperation != -1"></el-table-column>
          <el-table-column prop="id" width="60" label="ID"></el-table-column>
          <el-table-column prop="cardActivityNo" width="150" label="卡代码"></el-table-column>
          <el-table-column prop="cardName" width="150" label="卡名称"></el-table-column>
          <el-table-column prop="cardTitle" width="150" label="活动名称"></el-table-column>
          <el-table-column prop="displayAmount" width="115" label="提货卡面额(元)"></el-table-column>
          <el-table-column prop="expansionAmount" width="95" label="赠金(元)"></el-table-column>
          <el-table-column prop="salesAmount" width="95" label="售价(元)"></el-table-column>
          <el-table-column prop="productBinID" width="115" label="卡BIN"></el-table-column>
          <el-table-column prop="cardType" width="120" label="提货卡类型">
            <template slot-scope="{ row }">
              <el-tag effect="plain" :type="cardTypeCssInit(row.cardType)">{{
                cardTypeInit(row.cardType)
              }}</el-tag>
            </template>
          </el-table-column>
          <el-table-column prop="showTime" width="160" label="列表展示时效">
            <template slot-scope="{ row }">
              <span>{{ row.showStartTime }}<br />{{ row.showEndTime }}</span>
            </template>
          </el-table-column>
          <el-table-column prop="buyTime" width="160" label="购买有效期">
            <template slot-scope="{ row }">
              <span>{{ row.startTime }}<br />{{ row.endTime }}</span>
            </template>
          </el-table-column>
          <el-table-column prop="storeCount" width="90" label="库存(张)"></el-table-column>
          <el-table-column prop="salesCount" width="90" label="剩余库存">
            <template slot-scope="{ row }">
              <span>{{ Number(row.storeCount) - Number(row.salesCount) }}</span>
            </template>
          </el-table-column>
          <!-- v-if="row.cardType === 1" -->
          <el-table-column prop="cTitle" width="120" label="适用商户">
            <template slot-scope="{ row }">
              <el-button type="text" size="small" @click="gotoDetail(row.id)">{{ (row.shopInfoList != null &&
                row.shopInfoList.length > 0) ?
                row.shopInfoList.length + "个商户" : "" }}
              </el-button>
            </template>
          </el-table-column>

          <el-table-column prop="rank" label="权重">
            <template slot-scope="{ row }">
              <el-link type="primary" icon="el-icon-edit-outline" @click="dialogEditRankVisible = true;
              editStoredCardRank = row;">{{ row.rank }}</el-link>
            </template>
          </el-table-column>
          <el-table-column prop="status" label="状态">
            <template slot-scope="{ row }">
              <el-tag :type="orderStatusCssInit(row.status)">{{
                orderStatusInit(row.status)
              }}</el-tag>
            </template>
          </el-table-column>
          <el-table-column prop="createTimeStr" width="160" label="最新操作人">
            <template slot-scope="{ row }">
              <span>{{ row.updator }},<br />{{ row.updateTime }}</span>
            </template>
          </el-table-column>
          <el-table-column prop="operation" width="140" label="操作" fixed="right">
            <template slot-scope="{ row }">
              <el-button type="text" size="small" v-if="checkPermission('XH_StoreCardCopy')" @click=" gotoCopy(row.id)">复制
              </el-button>
              <el-button type="text" size="small" v-if="checkPermission('XH_StoreCardEdit')" @click=" gotoDetail(row.id)">查看
              </el-button>
              <el-button type="text" size="small" v-if="checkPermission('XH_StoreCardEditChangeStatus') && row.status !== 1" @click=" changeStoredCardStatus(row.id, 1)">上架
              </el-button>
              <el-button type="text" size="small" v-if="checkPermission('XH_StoreCardEditAdd') && row.status !== 1" @click=" gotoEdit(row.id)">编辑
              </el-button>
              <el-button type="text" size="small" v-if="checkPermission('XH_StoreCardEditChangeStatus') && row.status !== 1" @click=" changeStoredCardStatus(row.id, -1)">删除
              </el-button>
              <el-button type="text" size="small" v-if="checkPermission('XH_StoreCardEditChangeStatus') && row.status === 1" @click=" changeStoredCardStatus(row.id, 2)">下架
              </el-button>
            </template>
          </el-table-column>
        </template>
      </customTable>
    </div>

    <!-- 修改权重弹框 -->
    <el-dialog :visible.sync="dialogEditRankVisible" title="修改权重">
      <el-form :model="editStoredCardRank" v-loading="confirmLoading" label-position="right" label-width="180px"
        ref="editStoredCardRank">
        <el-form-item label="标题：" prop="cardName">
          <span>{{ editStoredCardRank.cardName }}</span>
        </el-form-item>

        <el-form-item label="权重：" prop="rank" style="width: 85%">
          <el-input-number v-model="editStoredCardRank.rank" controls-position="right" :step="1" :step-strictly="true"
            :controls="false" :min="1"></el-input-number>
          <!-- <el-input v-if="editCouponInfo.putID == '' || editCouponInfo.putID <= 0" v-model="editCouponInfo.putInCount" type="number"></el-input> -->
        </el-form-item>

        <el-form-item>
          <el-button type="primary" v-if="checkPermission('XH_StoreCardEditChangeRank')" @click=" updateStoredCardRank()">保存</el-button>
          <el-button @click=" dialogEditRankVisible = false">取消</el-button>
        </el-form-item>
      </el-form>
    </el-dialog>

    <select-shop @OK="SelectShopOk" v-model="selectShop"></select-shop>


  </div>
</template>
<script>
import customTable from "@/components/customTableV2";
import customDateTime from "@/components/customDateTimeV2";
import { formatImgUrl } from "@/utils";
import selectShop from "@/components/selectShop";

import { mapGetters } from "vuex";
import {
  GetStoredCardList,
  ChangeStoredCardStatus,
  CopyStoredCardByID,
  UpdateStoredCardListStatus,
  UpdateStoredCardRank
} from "@/api/xingheCZK-api";

export default {
  components: {
    customTable,
    customDateTime,
    selectShop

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
          label: "已上架"
        },
        {
          value: 2,
          label: "已下架"
        },
        {
          value: 3,
          label: "非下架"
        },
        {
          value: 4,
          label: "非上架"
        }
      ],
      cardTypes: [
        {
          value: 1,
          label: "通用提货卡"
        },
        {
          value: 2,
          label: "品类提货卡"
        }
      ],
      editStoredCardRank: {
        id: 0,
        cardName: "",
        rank: 0
      },
      dialogEditRankVisible: false,
      confirmLoading: false,
      formData: {},
      detailUrl: "",
      updateRow: null,
      UpdatePutInCount: 0,
      UpPutInCount: false,
      showBatchOperation: -1,
      selectTable: [],
      searchData: {
        shops: [],
        shopTitles: [],
        status: null,
        cardType: null,
        cardName: "",
        startTime: "",
        endTime: ""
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
  methods: {
    getStoredCardList: GetStoredCardList,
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
      window.location.href = `${process.env.VUE_APP_LOCAL}api/customv3/XingHe/ExportStoredCardList?${parm}`;
    },
    cardTypeInit(status) {
      if (status == 1) return "通用提货卡";
      else if (status == 2) return "品类提货卡";
      else return "";
    },
    cardTypeCssInit(status) {
      if (status == 1) return "success";
      else return "warning";
    },
    orderStatusInit(status) {
      if (status == 1) return "已上架";
      else return "已下架";
    },
    orderStatusCssInit(status) {
      if (status == 1) return "success";
      else return "info";
    },
    batchUpdateStatus(status) {
      debugger;
      if (this.selectTable == null || this.selectTable.length == 0) {
        this.$message.error("请选择需要批量操作的提货卡");
        return;
      }
      this.$confirm("此操作为批量修改提货卡的状态?", "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      })
        .then(() => {
          UpdateStoredCardListStatus({
            idList: this.selectTable.map(item => item.id),
            status: status
          }).then(res => {
            if (res.m == 1) {
              if (res.d.bizCode == 1 && res.d.data) {
                this.$message({
                  message: "操作成功",
                  type: "success",
                  onClose: () => {
                    // this.getStoredCardList();
                    this.$refs.customTab.getList();
                  }
                });
              } else {
                this.$message.error(res.d.msg);
              }
            } else {
              this.$message.error(res.m);
            }
          });
        })
        .catch(() => { });
    },
    batchOperation(type) {
      this.showBatchOperation = type;
      this.searchData.status = null;
      if (type == 2) {
        this.searchData.status = 3; //上架和未上架
      } else if (type == 1) {
        this.searchData.status = 4; //下架和未上架
      }
      this.$refs.customTab.getList();
    },
    handleSelectionChange(value) {
      this.selectTable = _.cloneDeep(value);
    },
    updateStoredCardRank() {
      UpdateStoredCardRank({
        id: this.editStoredCardRank.id,
        rank: this.editStoredCardRank.rank
      }).then(res => {
        if (res.m == 1) {
          if (res.d.bizCode == 1) {
            this.$message({
              message: "保存成功",
              type: "success",
              onClose: () => {
                // self.getStoredCardList();
                self.$refs.customTab.getList();
                // window.location.reload();
              }
            });
          } else {
            this.$message.error(res.d.msg);
          }
        } else {
          this.$message.error(res.m);
        }
      });
    },
    resetFun() {
      this.searchData = {
        status: null,
        cardType: null,
        shops: [],
        cardName: "",
        startTime: "",
        endTime: ""
      };
    },
    formatImgUrl(path, width, height) {
      return formatImgUrl(path, width, height);
    },
    changeStoredCardStatus(gid, type) {
      var self = this;
      self
        .$confirm(
          "此操作将会" + (type == 1 ? "上架" : type == 2 ? "下架" : "删除") + "该提货卡, 是否确认?",
          "提示",
          {
            confirmButtonText: "确定",
            cancelButtonText: "取消",
            type: "warning"
          }
        )
        .then(() => {
          debugger;
          ChangeStoredCardStatus({ id: gid, status: type }).then(response => {
            if (response.m == 1) {
              if (response.d.bizCode == 1 && response.d.data) {
                self.$message({
                  message: "修改成功",
                  type: "success",
                  onClose: () => {
                    // self.getStoredCardList();
                    self.$refs.customTab.getList();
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
    gotoEdit(id) {
      if (id) {
        window.open(
          `${process.env.VUE_APP_LOCAL}a/custom/xinghe/czk/storedCardEdit?mallid=${this.mallId}&id=${id}`
        );
      } else {
        window.open(
          `${process.env.VUE_APP_LOCAL}a/custom/xinghe/czk/storedCardEdit?mallid=${this.mallId}`
        );
      }
    },
    gotoDetail(id) {
      if (id) {
        window.open(
          `${process.env.VUE_APP_LOCAL}a/custom/xinghe/czk/storedCardDetail?mallid=${this.mallId}&id=${id}`
        );
      }
    },
    showGlobalConfig() {
      window.open(
        `${process.env.VUE_APP_LOCAL}a/custom/xinghe/czk/config?mallid=${this.mallId}`
      );
    },
    gotoOrderList() {
      window.open(
        `${process.env.VUE_APP_LOCAL}a/custom/xinghe/czk/orderList?mallid=${this.mallId}`
      );
    },
    SelectShopOk() {
      this.searchData.shops = [];
      this.searchData.shopTitles = [];
      this.selectShop.SelectShop.forEach(x => {
        this.searchData.shops.push(x.id);
        this.searchData.shopTitles.push(x.name);
      });
    },
    handleSelectShopData() {
      this.selectShop.dialogVisible = true
    },
    gotoCopy(gid) {

      var self = this;
      self
        .$confirm(
          "此操作将会复制该提货卡, 是否确认?",
          "提示",
          {
            confirmButtonText: "确定",
            cancelButtonText: "取消",
            type: "warning"
          }
        )
        .then(() => {
          CopyStoredCardByID({ id: gid }).then(response => {
            if (response.m == 1) {
              debugger;
              if (response.d.bizCode == 1 && response.d.data > 0) {
                self.$message({
                  message: "复制成功",
                  type: "success",
                  onClose: () => {
                    // self.getStoredCardList();
                    self.$refs.customTab.getList();
                  }
                });
                window.open(
                  `${process.env.VUE_APP_LOCAL}a/custom/xinghe/czk/storedCardEdit?mallid=${this.mallId}&id=${response.d.data}`
                );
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

  }
};
</script>
<style lang="scss" scoped></style>