<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <customTable
        ref="customTab"
        v-model="searchData"
        :SearchFun="componentConfigList"
        :hasSearchBtn="false"
      >
        <template #ActionBtn>
          <el-button plain size="small" @click="add()" type="primary">新增</el-button>
        </template>
        <template #TableContent>
          <el-table-column prop="id" label="ID"></el-table-column>
                        <el-table-column prop="componentType" label="组件类型">
                <template slot-scope="{ row }">
                  {{ ComponentType[row.componentType] }}
                </template>
              </el-table-column>
          <el-table-column prop="titleImg" label="标题图片">
            <template slot-scope="{ row }">
              <img :src="formatImgUrl(row.titleImg, 300, 50)" />
            </template>
          </el-table-column>
          <el-table-column prop="createTime" width="280" label="创建时间">
            <template slot-scope="{ row }">
              <span>{{ row.createTimeStr }}&nbsp;{{ row.creator }}</span>
            </template>
          </el-table-column>
          <el-table-column prop="updateTime" width="280" label="最后修改">
            <template slot-scope="{ row }">
              <span>{{ row.updateTimeStr }}&nbsp;{{ row.updator }}</span>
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

    <el-dialog :title="'新增'" :visible.sync="addVisible" width="800px">
      <el-form :model="addModel" :rules="rules" ref="addModel" label-width="180px" class="addModel">

         <el-form-item label="组件类型" prop="componentType">
          <el-select v-model="addModel.componentType" placeholder="组件类型" style="width: 100%">
            <el-option
              v-for="(item, index) in ComponentType"
              :value="index + ''"
              :key="index"
              :label="item"
            ></el-option>
          </el-select>
        </el-form-item>

        <el-form-item label="标题图片">
          <customUpload
            :height="100"
            :width="600"
            :ShowSty="{ width: 300, height: 50 }"
            :check="false"
            fKey="titleImg"
            v-model="addModel"
          ></customUpload>
           <span
                class="el-upload__tip"
                style="color: #f56c6c; background-color: #fef0f0; padding: 10px; border-radius: 4px"
                >建议上传图片宽度尺寸为600PX*100PX的图片</span
              >
        </el-form-item>
        <!-- <el-form-item label="跳转链接">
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
        </el-form-item> -->
      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button type="primary" @click="btnSave">确 认</el-button>
      </div>
    </el-dialog>
  </div>
</template>

<script>
import customTable from "@/components/customTableV2";
import customUpload from "@/components/customUpload";
// import System from "mp.sys";

import { formatImgUrl } from "@/utils";
import { ComponentConfigList, SaveComponentConfig, DeleteComponentConfig } from "@/api/wy-api";
// import { GetSysfunctionUrlByObj } from "@/api/mall-api";
import { mapGetters } from "vuex";
export default {
  components: {
    customUpload,
    customTable
    // System
  },
  data() {
    return {
      rules: {},
      addModel: {
        id: 0,
        titleImg: null,
        componentType: null
      },
      addVisible: false,
      searchData: {
        pageInfo: {
          PageIndex: 1,
          PageSize: 10
        }
      }, 
      ComponentType: {
        1: "最新活动组件",
        2: "潮圈组件",
        3: "潮品尖货组件",
        4: "潮物交易组件",
        5: "推荐组件"
      },
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  methods: {
    componentConfigList: ComponentConfigList,
    formatImgUrl(path, width, height) {
      return formatImgUrl(path, width, height);
    },
    btnSave() {
      let that = this;
      that.addModel.MallID = that.mallId;
      // GetSysfunctionUrlByObj(that.addModel.linkConfig).then(res => {
      //   if (res.data) {
      //     that.addModel.Url = res.data.Url;
      //   }
      SaveComponentConfig(that.addModel).then(res => {
        if (res.d) {
          that.$refs.customTab.getList();
          that.$message.success("保存成功");
          that.addVisible = false;
        }
      });
      // });
    },
    add(row) {
      if (row) {
        debugger
        this.addModel.id = row.id;
        this.addModel.titleImg = row.titleImg;
        this.addModel.componentType = row.componentType + "";
      } else {
        this.addModel = {
          id: 0,
          titleImg: null,
          componentType: null
        };
      }
      this.addVisible = true;
    },
    del(row) {
      let then = this;
      then
        .$confirm("是否删除该配置?", "提示", {
          confirmButtonText: "确定",
          cancelButtonText: "取消",
          type: "warning"
        })
        .then(() => {
          DeleteComponentConfig({ id: row.id }).then(res => {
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
