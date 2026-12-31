<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>

      <customTable ref="customTab" v-model="searchData" :SearchFun="getGiftActivityList">
        <template #SearchContent>
          <el-form ref="form" label-width="170px" size="large">
            <el-row>
              <el-col :span="8">
                <el-form-item label="活动名称">
                  <el-input placeholder="活动名称" v-model="searchData.name" clearable></el-input>
                </el-form-item>
              </el-col>

              <el-col :span="8">
                <el-form-item label="活动时间">
                  <custom-date-time
                    ref="custombeginEnd"
                    v-model="searchData"
                    beginKey="timeStart"
                    endKey="timeEnd"
                  ></custom-date-time>
                </el-form-item>
              </el-col>
            </el-row>
          </el-form>
        </template>

        <template #ActionBtn>
          <el-button plain size="small" @click="gotoEdit()" type="primary">新增活动</el-button>
          <el-button plain size="small" @click="gotoExchangeOrder()" type="primary">积分兑换记录</el-button>
        </template>

        <template #TableContent>
          <el-table-column prop="id" label="活动ID"></el-table-column>
          <el-table-column prop="name" label="活动名称"></el-table-column>
          <!-- <el-table-column prop="title" label="活动状态"></el-table-column> -->
          <el-table-column prop="showTimeStr" label="活动时间">
            <template slot-scope="{ row }">
              <span v-html="row.startTimeStr + '<br/>' + row.endTimeStr"></span>
            </template>
          </el-table-column>
          <el-table-column prop="status" label="活动状态">
            <template slot-scope="{ row }">
              <el-button
                type="text"
                size="small"
                @click="changeGiftActivityStatus(row.id, 0)"
                v-if="row.status === 1"
                >已上线
              </el-button>
              <el-button
                type="text"
                size="small"
                @click="changeGiftActivityStatus(row.id, 1)"
                v-if="row.status != 1"
                >已下线
              </el-button>
            </template>
          </el-table-column>
          <!-- <el-table-column prop="bizStatus" width="150" label="状态"></el-table-column> -->
          <el-table-column prop="createTimeStr" label="创建时间/创建人">
            <template slot-scope="{ row }">
              <span>{{ row.createTimeStr }},{{ row.creator }}</span>
            </template>
          </el-table-column>
          <el-table-column prop="updateTimeStr" label="修改时间/修改人">
            <template slot-scope="{ row }">
              <span>{{ row.updateTimeStr }},{{ row.updator }}</span>
            </template>
          </el-table-column>
          <el-table-column prop="operation" label="操作">
            <template slot-scope="{ row }">
              <el-button v-if="row.status !== 1" type="text" size="small" @click="gotoEdit(row.id)"
                >编辑活动
              </el-button>
              <el-button
                v-if="row.status !== 1"
                type="text"
                size="small"
                @click="gotoGiftEdit(row.id)"
                >编辑礼品
              </el-button>
              <el-button
                v-if="row.status == 1"
                type="text"
                size="small"
                @click="gotoGiftExchange(row.id)"
                >客服台兑礼
              </el-button>
              <el-button
                v-if="row.status !== 1"
                type="text"
                size="small"
                @click="changeGiftActivityStatus(row.id, -1)"
                >删除
              </el-button>
              <!-- <el-button type="text" size="small" @click="gotoExchangeOrder(row.id)"
                >积分兑换记录
              </el-button> -->
              <el-button type="text" size="small" @click="clipboard(row.id, $event)"
                >复制活动地址
              </el-button>
            </template>
          </el-table-column>
        </template>
      </customTable>
    </div>
  </div>
</template>

<script>
import customTable from "@/components/customTableV2";
import customDateTime from "@/components/customDateTimeV2";
import handleClipboard from "@/utils/clipboard";

import { mapGetters } from "vuex";
import { ChangeGiftActivityStatus, GetGiftActivityList } from "@/api/dlsdgc-api";

export default {
  components: {
    customTable,
    customDateTime
  },
  data() {
    return {
      searchData: {
        name: "",
        timeStart: "",
        timeEnd: ""
      },
      formData: {}
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  mounted() {},
  methods: {
    getGiftActivityList: GetGiftActivityList,
    changeGiftActivityStatus(aid, status) {
      var self = this;
      self
        .$confirm(
          "此操作将会" +
            (status == 1 ? "上线" : status == 0 ? "下线" : "删除") +
            "该活动, 是否确认?",
          "提示",
          {
            confirmButtonText: "确定",
            cancelButtonText: "取消",
            type: "warning"
          }
        )
        .then(() => {
          ChangeGiftActivityStatus({ id: aid, status: status }).then(response => {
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
                self.$message.error(res.d.msg);
              }
            } else {
              self.$message.error(res.m);
            }
          });
        })
        .catch(() => {});
    },
    gotoEdit(id) {
      if (id) {
        this.$router.push(`giftActivityEdit?mallId=${this.mallId}&id=${id}`);
      } else {
        this.$router.push(`giftActivityEdit?mallId=${this.mallId}`);
      }
    },
    gotoGiftExchange(id) {
      this.$router.push(`giftCouponExchange?mallId=${this.mallId}&id=${id}`);
    },
    gotoGiftEdit(id) {
      this.$router.push(`giftCouponList?mallId=${this.mallId}&id=${id}`);
    },
    gotoExchangeOrder() {
      this.$router.push(`giftExchangeOrderList?mallId=${this.mallId}`);
    },
    clipboard(aid, event) {
      handleClipboard(
        `${process.env.VUE_APP_MHost}v/custom/${this.mallId}/clear-point/exchange/index?id=${aid}`,
        event
      );
    }
  }
};
</script>

<style lang="scss" scoped>
</style>
