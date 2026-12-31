<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <customTable ref="customTab" v-model="searchData" :SearchFun="GetBestTradingList">
        <template #SearchContent>
          <el-form ref="form" label-width="170px" size="large">
            <el-row>
              <el-col :span="8">
                <el-form-item label="潮物名称" prop="Title">
                  <el-input v-model="searchData.title" autocomplete="off" maxlength="50"></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="交易地址" prop="Address">
                  <el-input v-model="searchData.address" autocomplete="off" maxlength="50"></el-input>
                </el-form-item>
              </el-col>
            </el-row>
          </el-form>
        </template>
        <template #ActionBtn>
          <el-button plain size="small" @click="add()" type="primary">新增潮物</el-button>
        </template>
        <template #TableContent>
          <el-table-column prop="id" label="ID" width="100"></el-table-column>
          <el-table-column prop="title" label="潮物名称"></el-table-column>
          <el-table-column prop="price" label="价格"></el-table-column>
          <el-table-column prop="image" label="列表图片"
            ><template slot-scope="scope1">
              <img
                :style="{ width: '100px', height: '100px' }"
                :src="formatImgUrl(scope1.row.image, 100, 100)"
              />
            </template>
          </el-table-column>
          <el-table-column prop="detailImage" label="展示图片"
            ><template slot-scope="scope1">
              <img
                :style="{ width: '100px', height: '100px' }"
                :src="formatImgUrl(scope1.row.detailImage, 100, 100)"
              />
            </template>
          </el-table-column>
          <el-table-column prop="address" label="交易地址"></el-table-column>
          <el-table-column prop="rank" width="150" label="权重">
            <template slot-scope="{ row }">
              <el-link
                type="primary"
                icon="el-icon-edit-outline"
                @click="
                  dialogEditBestTradingRankVisible = true;
                  editBestTradingRank = row;
                "
                >{{ row.rank }}</el-link
              >
            </template>
          </el-table-column>

          <el-table-column prop="createTime" label="创建时间/创建人">
            <template slot-scope="{ row }">
              <span>{{ row.createTime }},{{ row.creator }}</span>
            </template>
          </el-table-column>
          <el-table-column prop="updateTime" label="修改时间/修改人">
            <template slot-scope="{ row }">
              <span>{{ row.updateTime }},{{ row.updator }}</span>
            </template>
          </el-table-column>
          <el-table-column prop="operation" label="操作">
            <template slot-scope="{ row }">
              <el-button type="text" icon="el-icon-edit-outline" size="small" @click="add(row)">编辑</el-button>
              <el-button type="text" icon="el-icon-folder-delete" size="small" @click="del(row)">删除</el-button>
            </template>
          </el-table-column>
        </template>
      </customTable>
    </div>

    
    <el-dialog :visible.sync="dialogEditBestTradingRankVisible" title="修改分类权重">
      <el-form
        :model="editBestTradingRank"
        v-loading="confirmLoading"
        label-position="right"
        label-width="180px"
        ref="editBestTradingRank"
      >
        <el-form-item label="标题：" prop="title">
          <span>{{ editBestTradingRank.title }}</span>
        </el-form-item>

        <el-form-item label="权重：" prop="rank" style="width: 85%">
          <el-input-number
            v-model="editBestTradingRank.rank"
            controls-position="right"
            :step="1"
            :step-strictly="true"
            :controls="false"
            :min="1"
          ></el-input-number>
          <!-- <el-input v-if="editCouponInfo.putID == '' || editCouponInfo.putID <= 0" v-model="editCouponInfo.putInCount" type="number"></el-input> -->
        </el-form-item>

        <el-form-item>
          <el-button type="primary" @click="updateBestTradingRank()">保存</el-button>
          <el-button @click="dialogEditBestTradingRankVisible = false">取消</el-button>
        </el-form-item>
      </el-form>
    </el-dialog>

  </div>
</template>

<script>
import customTable from "@/components/customTableV2";
import { GetBestTradingList, DelBestTrading, UpdateBestTradingRank } from "@/api/wy-api";
import { mapGetters } from "vuex";
import { formatImgUrl } from "@/utils";
export default {
  components: {
    customTable
  },
  data() {
    return {
      searchData: {
        title: null,
        address: null
      },
      editBestTradingRank: {
        id: 0,
        title: "",
        rank: 0
      },
      dialogEditBestTradingRankVisible: false,
      confirmLoading: false,
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  methods: {
    formatImgUrl: formatImgUrl,
    GetBestTradingList: GetBestTradingList,
    del(row) {
      let then = this;
      then
        .$confirm("是否删除该潮物?", "提示", {
          confirmButtonText: "确定",
          cancelButtonText: "取消",
          type: "warning"
        })
        .then(() => {
          DelBestTrading({ id: row.id }).then(res => {
            if (res.d) {
              this.$refs.customTab.getList();
            }
          });
        })
        .catch(() => {});
    },
    add(row) {
      if (row) {
        this.$router.push({ name: "BestTradingEdit", query: { mallid: this.mallId, id: row.id } });
      } else {
        this.$router.push({ name: "BestTradingEdit", query: { mallid: this.mallId } });
      }
    },
     updateBestTradingRank() {
      UpdateBestTradingRank({
        id: this.editBestTradingRank.id,
        rank: this.editBestTradingRank.rank
      }).then(res => {
        if (res.m == 1) {
          if (res.d.bizCode == 1) {
            this.dialogEditBestTradingRankVisible = false;
            this.$message({
              message: "保存成功",
              type: "success",
              onClose: () => {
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
    },

  },
  mounted() {}
};
</script>
<style scoped>
.addModel,
.GatherConfig {
  width: 60%;
}
.status {
  font-size: 28px;
  position: relative;
  top: 5px;
}
.status1 {
  color: green;
}
.status0 {
  color: red;
}
</style>
