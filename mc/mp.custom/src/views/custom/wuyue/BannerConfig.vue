<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <customTable
        ref="customTab"
        v-model="searchData"
        :SearchFun="WYBannerList"
        :hasSearchBtn="false"
      >
        <template #ActionBtn>
          <el-button plain size="small" @click="add()" type="primary">新增</el-button>
        </template>
        <template #TableContent>
          <el-table-column prop="ID" label="ID"></el-table-column>
          <el-table-column prop="ImgPath" label="图片">
            <template slot-scope="{ row }">
              <img :src="formatImgUrl(row.Path, 80, 80)" />
            </template>
          </el-table-column>
          <el-table-column sortable prop="Weight" label="权重"></el-table-column>
          <el-table-column prop="CreateTime" width="280" label="创建时间">
            <template slot-scope="{ row }">
              <span>{{ row.CreateTime }}&nbsp;{{ row.Creator }}</span>
            </template>
          </el-table-column>
          <el-table-column prop="UpdateTime" width="280" label="最后修改">
            <template slot-scope="{ row }">
              <span>{{ row.UpdateTime }}&nbsp;{{ row.Updator }}</span>
            </template>
          </el-table-column>
          <el-table-column prop="operation" label="操作">
            <template slot-scope="{ row }">
              <el-button type="text" size="small" @click="add(row)">编辑</el-button>
              <el-button type="text" size="small" @click="del(row)">删除</el-button>
            </template>
          </el-table-column>
        </template>
      </customTable>
    </div>

    <el-dialog :title="'新增'" :visible.sync="addVisible" width="900px">
      <el-form :model="addModel" :rules="rules" ref="addModel" label-width="100px" class="addModel">
        <el-form-item label="图片">
          <customUpload :height="170" :width="702" :ShowSty={width:351,height:85} fKey="Path" v-model="addModel"></customUpload>
        </el-form-item>
        <el-form-item label="跳转链接">
          <system
            ref="editSys"
            :sysRes="addModel.linkConfig"
            :isEdit="false"
            :mallID="mallId"
            :isSelect="false"
          ></system>
        </el-form-item>
        <el-form-item label="权重">
          <el-input-number v-model="addModel.Weight" controls-position="right"></el-input-number>
        </el-form-item>
      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button type="primary" @click="btnsave">确 认</el-button>
      </div>
    </el-dialog>
  </div>
</template>

<script>
import customTable from "@/components/customTable";
import customUpload from "@/components/customUpload";
import System from "mp.sys";

import { formatImgUrl } from "@/utils";
import { WYBannerList, SaveWYBanner, DelWYBanner } from "@/api/wuyeu-api";
import { GetSysfunctionUrlByObj } from "@/api/mall-api";
import { mapGetters } from "vuex";
export default {
  components: {
    customUpload,
    customTable,
    System
  },
  data() {
    return {
      rules: {},
      addModel: {
        ID: 0,
        Path: null,
        linkConfig: null,
        Weight: 0
      },
      addVisible: false,
      searchData: {
        Title: null,
        SubTitle: null,
        pageInfo: {
          PageIndex: 1,
          PageSize: 10
        }
      }
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  methods: {
    WYBannerList: WYBannerList,
    formatImgUrl(path, width, height) {
      return formatImgUrl(path, width, height);
    },
    btnsave() {
      let that = this;
      that.addModel.linkConfig = that.$refs.editSys.getData();
      that.addModel.linkConfig.MallID = that.mallId;
      GetSysfunctionUrlByObj(that.addModel.linkConfig).then(res => {
        if (res.data) {
          that.addModel.Url = res.data.Url;
        }
        SaveWYBanner(that.addModel).then(res => {
          if (res.d) {
            that.$refs.customTab.getList();
            that.$message.success("保存成功");
            that.addVisible = false;
          }
        });
      });
    },
    add(row) {
      if (row) {
        this.addModel = row;
      } else {
        this.addModel = {
          ID: 0,
          Path: null,
          linkConfig: null,
          Weight: 0
        };
      }
      this.addVisible = true;
    },
    del(row) {
      let then = this;
      then
        .$confirm("是否删除该banner图?", "提示", {
          confirmButtonText: "确定",
          cancelButtonText: "取消",
          type: "warning"
        })
        .then(() => {
          DelWYBanner({ ID: row.ID }).then(res => {
            if (res.d) {
              then.$message({
                type: "success",
                message: "删除成功!"
              });
              this.$refs.customTab.getList();
            }
          });
        })
        .catch(() => {});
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
