<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>
          {{ this.$route.meta.title }}
        </h1>
      </div>
      <customTable ref="customTab" v-model="searchData" :SearchFun="getStoredCardList" :ResetFun="resetFun">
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
                <el-form-item label="储值卡类型">
                  <el-select v-model="searchData.cardType" clearable placeholder="类型" style="width: 100%">
                    <el-option v-for="item in cardTypes" :key="item.value" :label="item.label" :value="item.value">
                    </el-option>
                  </el-select>
                </el-form-item>
              </el-col>

              <el-col :span="8">
                <el-form-item label="商户名称：" prop="ShopNameDesc">
                  <div @click="handleSelectShopData()">
                    <el-input v-model="searchData.shopTitles" :readonly="true" placeholder="请选择商户" suffix-icon="el-icon-arrow-down"></el-input>
                  </div>
                </el-form-item>
              </el-col>

            </el-row>
          </el-form>
        </template>

        <template #ActionBtn>
          <el-button plain size="small" @click="gotoEdit()" type="primary">新增储值卡</el-button>
          <el-button plain size="small" @click="showGlobalConfig()" type="primary">分类配置</el-button>
        </template>

        <template #TableContent>
          <el-table-column prop="id" width="60" label="ID"></el-table-column>
          <el-table-column prop="cardActivityNo" width="140" label="卡代码"></el-table-column>
          <el-table-column prop="cardName" width="150" label="卡名称"></el-table-column>
          <el-table-column prop="displayAmount" width="120" label="储值卡面额(元)"></el-table-column>
          <!-- <el-table-column prop="salesAmount" width="120" label="实付(元/积分)"></el-table-column> -->
          <el-table-column prop="cardType" width="120" label="储值卡类型">
            <template slot-scope="{ row }">
              <el-tag effect="plain" :type=" cardTypeCssInit(row.cardType) ">{{
                cardTypeInit(row.cardType)
                }}</el-tag>
            </template>
          </el-table-column>
          <el-table-column prop="useTime" width="160" label="卡有效期">
            <template slot-scope="{ row }">
              <span>{{ row.useStartTime }},<br />{{ row.useEndTime }}</span>
            </template>
          </el-table-column>
          <el-table-column prop="buyTime" width="160" label="购买有效期">
            <template slot-scope="{ row }">
              <span>{{ row.startTime }},<br />{{ row.endTime }}</span>
            </template>
          </el-table-column>
          <el-table-column prop="storeCount" label="库存(张)"></el-table-column>
          <el-table-column prop="cTitle" width="120" label="所属分类"></el-table-column>

          <!-- v-if="row.cardType === 1" -->
          <el-table-column prop="cTitle" width="120" label="适用商户">
            <template slot-scope="{ row }">
              <el-button type="text" size="small"
                @click="gotoDetail(row.id)">{{ (row.shopInfoList != null && row.shopInfoList.length > 0) ?
                  row.shopInfoList.length + "个商户" : "" }}
              </el-button>
            </template>
          </el-table-column>

          <el-table-column prop="rank" label="权重">
            <template slot-scope="{ row }">
              <el-link type="primary" icon="el-icon-edit-outline" @click="dialogEditRankVisible = true;
              editStoredCardRank = row;
                              ">{{ row.rank }}</el-link>
            </template>
          </el-table-column>
          <el-table-column prop="status" label="状态">
            <template slot-scope="{ row }">
              <el-tag :type=" orderStatusCssInit(row.status) ">{{
                orderStatusInit(row.status)
                }}</el-tag>
            </template>
          </el-table-column>
          <el-table-column prop="createTimeStr" width="160" label="操作人">
            <template slot-scope="{ row }">
              <span>{{ row.updator }},<br />{{ row.updateTime }}</span>
            </template>
          </el-table-column>
          <!-- <el-table-column prop="updateTimeStr" width="120" label="修改时间/修改人">
            <template slot-scope="{ row }">
              <span>{{ row.updateTime }},{{ row.updator }}</span>
            </template>
          </el-table-column> -->
          <el-table-column prop="operation" width="110" label="操作" fixed="right">
            <template slot-scope="{ row }">
              <el-button type="text" size="small" @click=" gotoDetail(row.id) ">查看
              </el-button>
              <el-button type="text" size="small" @click=" changeStoredCardStatus(row.id, 1) " v-if=" row.status !== 1 ">上架
              </el-button>
              <el-button type="text" size="small" v-if=" row.status !== 1 " @click=" gotoEdit(row.id) ">编辑
              </el-button>
              <el-button type="text" size="small" v-if=" row.status !== 1 " @click=" changeStoredCardStatus(row.id, -1) ">删除
              </el-button>
              <el-button type="text" size="small" @click=" changeStoredCardStatus(row.id, 2) " v-if=" row.status === 1 ">下架
              </el-button>
            </template>
          </el-table-column>
        </template>
      </customTable>
    </div>

    <!-- 修改权重弹框 -->
    <el-dialog :visible.sync=" dialogEditRankVisible " title="修改权重">
      <el-form :model=" editStoredCardRank " v-loading=" confirmLoading " label-position="right" label-width="180px"
        ref="editStoredCardRank">
        <el-form-item label="标题：" prop="cardName">
          <span>{{ editStoredCardRank.cardName }}</span>
        </el-form-item>

        <el-form-item label="权重：" prop="rank" style="width: 85%">
          <el-input-number v-model=" editStoredCardRank.rank " controls-position="right" :step=" 1 " :step-strictly=" true "
            :controls=" false " :min=" 1 "></el-input-number>
          <!-- <el-input v-if="editCouponInfo.putID == '' || editCouponInfo.putID <= 0" v-model="editCouponInfo.putInCount" type="number"></el-input> -->
        </el-form-item>

        <el-form-item>
          <el-button type="primary" @click=" updateStoredCardRank() ">保存</el-button>
          <el-button @click=" dialogEditRankVisible = false ">取消</el-button>
        </el-form-item>
      </el-form>
    </el-dialog>

    <!-- 编辑分类弹框 -->
    <el-dialog height="800px" v-if=" dialogEditConfigVisible " :visible.sync=" dialogEditConfigVisible " title="编辑分类">
      <el-form label-position="right" label-width="20px" ref="categoryList" v-loading=" confirmConfigLoading ">
        <el-form-item label="">
          <el-button type="primary" size="small" icon="el-icon-plus" @click=" addCategoryList ">添加分类</el-button>
        </el-form-item>
        <el-form-item label="" prop="categoryList">
          <el-table :data=" categoryList " style="width: 100%">
            <el-table-column prop="" width="50px" label="编号">
              <template slot-scope="{ $index }">
                {{ $index + 1 }}
              </template>
            </el-table-column>
            <el-table-column prop="categoryID" label="分类ID"> </el-table-column>
            <el-table-column prop="title" label="标题">
              <template slot-scope="{ row }">
                <el-input v-model=" row.title " placeholder="标题" autocomplete="off" style="width: 90%"></el-input>
              </template>
            </el-table-column>
            <el-table-column prop="IDNum" width="100px" label="位置顺序">
              <template slot-scope="{ $index }">
                <el-button type="primary" icon="el-icon-top" circle :disabled=" $index == 0 "
                  @click=" moveUpFuncItem($index, categoryList) "></el-button>
                <el-button type="primary" icon="el-icon-bottom" circle :disabled=" $index == categoryList.length - 1 "
                  @click=" moveDownFuncItem($index, categoryList) "></el-button>
              </template>
            </el-table-column>
            <el-table-column label="操作" width="120">
              <template slot-scope="{ $index }">
                <el-button type="text" size="small" @click=" categoryList.splice($index, 1) ">删除</el-button>
              </template>
            </el-table-column>
          </el-table>
        </el-form-item>
        <el-form-item>
          <span style="color: darkorange">注意：已保存分类，进行删除操作，分类ID会变更，请谨慎删除！</span>
        </el-form-item>
        <el-form-item>
          <el-button size="small" type="primary" @click=" doSaveConfig() ">保存</el-button>
          <el-button size="small" @click=" dialogEditConfigVisible = false ">取消</el-button>
        </el-form-item>
      </el-form>
    </el-dialog>

<!--    <el-dialog width="30%" title="修改投放量" :visible.sync=" UpPutInCount " append-to-body>-->
<!--      <el-input-number v-model=" UpdatePutInCount "></el-input-number>-->
<!--      <span slot="footer" class="dialog-footer">-->
<!--        <el-button size="small" @click="-->
<!--          UpPutInCount = false;-->
<!--          UpdatePutInCount = 0;-->
<!--        ">取 消</el-button>-->
<!--        <el-button size="small" type="primary" @click=" UpPutInCountClick ">确 定</el-button>-->
<!--      </span>-->
<!--    </el-dialog>-->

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
  GetStoredCardConfigByMallID,
  SaveStoredCardCategoryConfig,
  UpdateStoredCardRank
} from "@/api/jinguanghua-api";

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
      editStoredCardRank: {
        id: 0,
        cardName: "",
        rank: 0
      },
      dialogEditRankVisible: false,
      confirmLoading: false,
      formData: {},
      dialogEditConfigVisible: false,
      confirmConfigLoading: false,
      categoryList: [],
      detailUrl: "",
      updateRow: null,
      UpdatePutInCount: 0,
      UpPutInCount: false,
      searchData: {
        shops: [],
        shopTitles:[],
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
    this.detailUrl = `${process.env.VUE_APP_MHost}a/custom/${this.mallId}/wxhj/serviceDetail?id=`;
  },
  methods: {
    getStoredCardList: GetStoredCardList,
    cardTypeInit(status) {
      if (status == 1) return "积分购买";
      else return "现金购买";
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
                window.location.reload();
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
    // UpPutInCountClick() {
    //   // if (this.updateRow.inventoryCount + this.UpdatePutInCount > this.updateRow.storeOverCount) {
    //   //   this.$message.warning("投放量不能超过可用库存");
    //   //   return;
    //   // }
    //   // debugger;
    //   this.updateRow.inventoryCount += this.UpdatePutInCount;
    //   this.updateRow.updatePutInCount = this.UpdatePutInCount;
    //   this.updateRow.inventory += this.UpdatePutInCount;
    //   // this.updateRow.storeOverCount -= this.UpdatePutInCount;
    //   this.UpPutInCount = false;
    //   this.UpdatePutInCount = 0;
    //   UpdateReceiveItemPutInNum(this.updateRow).then(res => {
    //     if (res.m == 1) {
    //       if (res.d.bizCode == 1) {
    //         this.$message({
    //           message: "更新库存数量成功",
    //           type: "success",
    //           onClose: () => {
    //             // this.getGiftCouponList();
    //             // window.location.reload();
    //             //  this.$router.go(-1);
    //           }
    //         });
    //       } else {
    //         this.$message.error(res.d.msg);
    //       }
    //     } else {
    //       this.$message.error(res.e);
    //     }
    //   });
    // },
    formatImgUrl(path, width, height) {
      return formatImgUrl(path, width, height);
    },
    changeStoredCardStatus(gid, type) {
      var self = this;
      self
        .$confirm(
          "此操作将会" + (type == 1 ? "上架" : type == 2 ? "下架" : "删除") + "该储值卡, 是否确认?",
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
                    // self.getGiftActivityList();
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
    gotoEdit(id) {
      if (id) {
        this.$router.push(`storedCardEdit?mallid=${this.mallId}&id=${id}`);
      } else {
        this.$router.push(`storedCardEdit?mallid=${this.mallId}`);
      }
    },
    gotoDetail(id) {
      if (id) {
        this.$router.push(`storedCardDetail?mallid=${this.mallId}&id=${id}`);
      }
    },
    showGlobalConfig() {
      GetStoredCardConfigByMallID({}).then(res => {
        if (res.m == 1) {
          if (res.d.bizCode == 1) {
            this.categoryList = res.d.data.categoryList != null ? res.d.data.categoryList : [];
            this.dialogEditRankVisible = false;
            this.dialogEditConfigVisible = true;
          } else {
            this.$message.error(res.d.msg);
          }
        } else {
          this.$message.error(res.e);
        }
      });
    },
    doSaveConfig() {
      this.confirmConfigLoading = true;
      SaveStoredCardCategoryConfig({
        MallID: this.mallId,
        categoryList: this.categoryList
      }).then(res => {
        this.confirmConfigLoading = false;
        if (res.m == 1) {
          if (res.d.bizCode == 1) {
            this.$message({
              message: "保存成功",
              type: "success",
              onClose: () => {
                this.dialogEditRankVisible = false;
                this.dialogEditConfigVisible = false;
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
    addCategoryList() {
      this.categoryList.push({
        categoryID: null,
        title: ""
      });
    },
    //排序-上
    moveUpFuncItem(index, modelList) {
      modelList[index] = modelList.splice(index - 1, 1, modelList[index])[0];
    },
    //排序-下
    moveDownFuncItem(index, modelList) {
      modelList[index] = modelList.splice(index + 1, 1, modelList[index])[0];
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

  }
};
</script>
<style lang="scss" scoped></style>
