<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>

      <customTable ref="customTab" v-model="searchData" :SearchFun="getAggregationList">
        <template #SearchContent>
          <el-form ref="form" label-width="170px" size="large">
            <el-row>
              <el-col :span="8">
                <el-form-item label="标题">
                  <el-input placeholder="标题" v-model="searchData.title" clearable></el-input>
                </el-form-item>
              </el-col>
            </el-row>
          </el-form>
        </template>

        <template #ActionBtn>
          <el-button plain size="small" @click="gotoEdit()" type="primary">新增</el-button>
        </template>

        <template #TableContent>
          <el-table-column prop="id" width="100" label="ID"></el-table-column>
          <el-table-column prop="title" label="标题"></el-table-column>
          <el-table-column prop="type" label="类型">
            <template slot-scope="{ row }">
              <template v-for="item in serviceTypes">
                <div v-if="item.value == row.type" :key="item.value">{{ item.label }}</div>
              </template>
            </template>
          </el-table-column>
          <el-table-column prop="rank" width="150" label="权重">
            <template slot-scope="{ row }">
              <el-link
                type="primary"
                icon="el-icon-edit-outline"
                @click="
                  dialogEditServiceRankVisible = true;
                  editServiceInfoRank = row;
                "
                >{{ row.rank }}</el-link
              >
            </template>
          </el-table-column>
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
          <el-table-column prop="operation" width="200" label="操作">
            <template slot-scope="{ row }">
              <el-button type="text" size="small" @click="gotoEdit(row.id)">编辑 </el-button>
              <el-button type="text" size="small" @click="gotoDelete(row.id)">删除 </el-button>
            </template>
          </el-table-column>
        </template>
      </customTable>
    </div>

    <el-dialog :visible.sync="dialogEditServiceRankVisible" title="修改分类权重">
      <el-form
        :model="editServiceInfoRank"
        v-loading="confirmLoading"
        label-position="right"
        label-width="180px"
        ref="editServiceInfoRank"
      >
        <el-form-item label="标题：" prop="title">
          <span>{{ editServiceInfoRank.title }}</span>
        </el-form-item>

        <el-form-item label="权重：" prop="rank" style="width: 85%">
          <el-input-number
            v-model="editServiceInfoRank.rank"
            controls-position="right"
            :step="1"
            :step-strictly="true"
            :controls="false"
            :min="1"
          ></el-input-number>
          <!-- <el-input v-if="editCouponInfo.putID == '' || editCouponInfo.putID <= 0" v-model="editCouponInfo.putInCount" type="number"></el-input> -->
        </el-form-item>

        <el-form-item>
          <el-button type="primary" @click="updateServiceRank()">保存</el-button>
          <el-button @click="dialogEditServiceRankVisible = false">取消</el-button>
        </el-form-item>
      </el-form>
    </el-dialog>
  </div>
</template>


<script>
import customTable from "@/components/customTableV2";

import { mapGetters } from "vuex";
import { GetAggregationList, UpdateServiceRank, DeleteServiceAggregation } from "@/api/hj-api";

export default {
  components: {
    customTable
  },
  data() {
    return {
      serviceTypes: [
        {
          value: 1,
          label: "便民服务"
        },
        {
          value: 2,
          label: "礼品包装"
        },
        {
          value: 3,
          label: "广播服务"
        },
        {
          value: 4,
          label: "失物招领"
        },
        {
          value: 5,
          label: "物品租借"
        },
        {
          value: 6,
          label: "排队"
        },
        {
          value: 7,
          label: "预约"
        },
        {
          value: 8,
          label: "第三方服务"
        },
        {
          value: 9,
          label: "其他服务"
        }
      ],
      editServiceInfoRank: {
        id: 0,
        title: "",
        rank: 0
      },
      dialogEditServiceRankVisible: false,
      confirmLoading: false,
      formData: {},
      searchData: {
        title: ""
      }
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  mounted() {
    // this.GetAggregationList();
    // this.getRentalGlobalConfig();
  },
  methods: {
    getAggregationList: GetAggregationList,
    gotoDelete(rowID) {
      var self = this;

      self
        .$confirm("此操作将会删除该分类, 是否确认?", "提示", {
          confirmButtonText: "确定",
          cancelButtonText: "取消",
          type: "warning"
        })
        .then(() => {
          DeleteServiceAggregation({ id: rowID }).then(response => {
            if (response.m == 1) {
              if (response.d.bizCode == 1 && response.d.data) {
                self.$message({
                  message: "删除成功",
                  type: "success",
                  onClose: () => {
                    this.$refs.customTab.getList();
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
        .catch(() => {});
    },
    updateServiceRank() {
      UpdateServiceRank({
        id: this.editServiceInfoRank.id,
        rank: this.editServiceInfoRank.rank
      }).then(res => {
        if (res.m == 1) {
          if (res.d.bizCode == 1) {
            this.$message({
              message: "保存成功",
              type: "success",
              onClose: () => {}
            });
          } else {
            this.$message.error(res.d.msg);
          }
        } else {
          this.$message.error(res.m);
        }
      });
    },

    gotoEdit(id) {
      if (id) {
        this.$router.push(`aggregateEdit?mallid=${this.mallId}&id=${id}`);
      } else {
        this.$router.push(`aggregateEdit?mallid=${this.mallId}`);
      }
    }
  }
};
</script>
<style lang="scss" scoped>
</style>