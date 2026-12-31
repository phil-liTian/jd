<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <customTable ref="customTab" v-model="searchData" :SearchFun="giftList">
        <template #SearchContent>
          <el-form ref="form" label-width="170px" size="large">
            <el-row>
              <el-col :span="8">
                <el-form-item label="礼品名称">
                  <el-input
                    v-model="searchData.name"
                    filterable
                    clearable
                    autocomplete="off"
                    placeholder="请输入礼品名称"
                  ></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="礼品分类">
                  <el-select
                    v-model="searchData.typeName"
                    style="width: 80%"
                    clearable
                    filterable
                    placeholder="请选择礼品分类"
                  >
                    <el-option v-for="item in giftType" :key="item" :label="item" :value="item">
                    </el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
          </el-form>
        </template>

        <template #ActionBtn>
          <el-button plain size="small" @click="add()" type="primary">新增</el-button>
        </template>
        <template #TableContent>
          <el-table-column prop="id" label="ID"></el-table-column>
          <el-table-column prop="giftId" label="礼品id"> </el-table-column>
          <el-table-column prop="giftName" label="礼品名称"> </el-table-column>
          <el-table-column prop="orderRank" label="礼品权重"> </el-table-column>
          <el-table-column prop="typeName" label="礼品分类"> </el-table-column>
          <el-table-column prop="status" label="状态">
            <template slot-scope="{ row }">
              <el-tag :type="orderStatusCssInit(row.status)">{{
                orderStatusStrInit(row.status)
              }}</el-tag>
            </template>
          </el-table-column>
          <el-table-column prop="Creator" label="操作人">
            <template slot-scope="{ row }"> {{ row.updator }}/{{ row.updateTime }} </template>
          </el-table-column>
          <el-table-column prop="operation" label="操作">
            <template slot-scope="{ row }">
              <el-button type="text" size="small" @click="add(row)">编辑</el-button>
              <el-button type="text" size="small" @click="del(row.id)">删除</el-button>
            </template>
          </el-table-column>
        </template>
      </customTable>
    </div>
    <el-dialog title="新增" :visible.sync="addVisible" width="900px">
      <el-form :model="addModel" ref="addModel" label-width="100px" class="addModel">
        <el-form-item label="选择礼品">
          <el-link type="primary" @click="showdetail174 = true">
            {{ addModel.giftId ? addModel.giftName : "点击选择礼品" }}</el-link
          >
        </el-form-item>
        <el-form-item label="支付积分">
          {{ addModel.payBonus }}
        </el-form-item>
        <el-form-item label="礼品分类">
          {{ addModel.typeName }}
        </el-form-item>
      </el-form>
      <el-dialog width="70%" title="选择礼品" :visible.sync="showdetail174" append-to-body>
        <detail174
          @selectDetailHandle="selectDetailHandle"
          :detailType="174"
          :mallId="'' + mallid"
        ></detail174>
      </el-dialog>
      <div slot="footer" class="dialog-footer">
        <el-button @click="addVisible = false">取 消</el-button>
        <el-button type="primary" @click="btnsave">保存</el-button>
      </div>
    </el-dialog>
  </div>
</template>

<script>
import customTable from "@/components/customTableV2";
import detail174 from "@/components/System/detail174.vue";
import { formatImgUrl } from "@/utils";

import { giftList, saveGift, delGift, giftType } from "@/api/tianhuan-api";
import { mapGetters } from "vuex";
export default {
  mounted: function () {
    giftType({}).then(res => {
      this.giftType = res.d.data;
    });
  },
  components: {
    customTable,
    detail174
  },
  data() {
    return {
      addModel: {
        id: 0,
        giftId: null,
        giftName: null,
        payBonus: null,
        marketPrice: null,
        payMoney: null,
        payType: null,
        typeName: null
      },
      addVisible: false,
      showdetail174: false,
      searchData: {
        name: null
      },
      giftType: []
    };
  },
  computed: {
    ...mapGetters(["mallId"]),
    mallid() {
      return parseInt(this.mallId);
    }
  },
  methods: {
    formatImgUrl: formatImgUrl,
    giftList: giftList,
    orderStatusCssInit(status) {
      switch(status){
        case 1:
          return "success";
        case -1:
          return "danger";
        case 0:
          return "warning";
        case -2:
          return "danger";
        case -3:
          return "";
        case -4:
          return "danger";
      }
    },
    orderStatusStrInit(status) {
      switch(status){
        case 1:
          return "正常";
        case -1:
          return "已删除";
        case 0:
          return "冻结";
        case -2:
          return "过期";
        case -3:
          return "未开始";
        case -4:
          return "已结束";
      }
    },
    btnsave() {
      saveGift(this.addModel).then(res => {
        if (res.d.data) {
          this.$message.success("保存成功");
          this.addVisible = false;
          this.$refs.customTab.getList();
        }
      });
    },
    add(row) {
      this.addModel = {
        id: 0,
        giftId: null,
        giftName: null,
        payBonus: null,
        marketPrice: null,
        payMoney: null,
        payType: null,
        typeName: null
      };
      this.addVisible = true;
      if (row) {
        this.addModel = row;
      }
    },
    del(id) {
      this.$confirm("是否删除礼品?", "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      })
        .then(() => {
          delGift({ id: id }).then(res => {
            if (res.d.data) {
              this.$refs.customTab.getList();
              this.$message({
                type: "success",
                message: "删除成功!"
              });
            } else {
              this.$message.error(res.e);
            }
          });
        })
        .catch(() => {
          this.$message({
            type: "info",
            message: "已取消删除"
          });
        });
    },
    selectDetailHandle(select) {
      console.info(select);
      this.addModel.giftId = select.ID;
      this.addModel.giftName = select.Name;
      this.addModel.payBonus = select.Bonus;
      this.addModel.typeName = select.GiftCategoryName;
      this.showdetail174 = false;
    }
  }
};
</script>
<style scoped>
.addModel,
.GatherConfig {
  width: 60%;
}
</style>
