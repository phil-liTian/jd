<template>
    <div class="app-container">
        <div class="mg-box">
            <div class="mg-tit-bar">
                <h1>{{ this.$route.meta.title }}</h1>
            </div>
            <customTable ref="customTab" v-model="searchData" :SearchFun="THPreferentialList">
                <template #SearchContent>
                    <el-form ref="form" label-width="170px" size="large">
                        <el-row>
                            <el-col :span="8">
                                <el-form-item label="优惠名称">
                                    <el-input v-model="searchData.name" filterable clearable autocomplete="off"
                                        placeholder="请输入优惠名称"></el-input>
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
                    <el-table-column prop="preferentialId" label="优惠Id">
                    </el-table-column>
                    <el-table-column prop="preferentialName" label="优惠">
                    </el-table-column>
                    <el-table-column prop="preferentialImg" label="优惠图片">
                        <template slot-scope="{ row }">
                            <img :src="formatImgUrl(row.preferentialImg, 80, 80)" />
                        </template>
                    </el-table-column>
                    <el-table-column prop="status" label="状态">
                        <template slot-scope="{ row }">
                            <el-tag :type="orderStatusCssInit(row.status)">{{
                            orderStatusStrInit(row.status)
                            }}</el-tag>
                        </template>
                    </el-table-column>
                    <el-table-column prop="Creator" label="操作人">
                        <template slot-scope="{ row }">
                            {{ row.updator }}/{{ row.updateTime }}
                        </template>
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
        <el-dialog :title="addModel.id ? '编辑' : '新增'" :visible.sync="addVisible" width="900px">
            <el-form :model="addModel" ref="addModel" label-width="100px" class="addModel">
                <el-form-item label="选择优惠">
                    <el-link type="primary" @click="showdetail33 = true">
                        {{ addModel.preferentialId ? addModel.preferentialName : "点击选择优惠" }}</el-link>
                </el-form-item>
                <el-form-item v-for="item, index in  cardList" :key="index" :label="item.Title">
                    <el-input-number placeholder="请输入权重" v-model="addModel.cardWeight[item.ID]" :controls="false"
                        :min="0"></el-input-number>
                </el-form-item>
            </el-form>
            <el-dialog width="70%" title="选择优惠" :visible.sync="showdetail33" append-to-body>
                <detail33 @selectDetailHandle="selectDetailHandle" :detailType="33" :mallId="'' + mallid"></detail33>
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
import detail33 from "@/components/System/detail33.vue";
import customUpload from "@/components/customUploadV2";
import { formatImgUrl } from "@/utils";

import { THPreferentialList, savePreferential, delPreferential } from "@/api/tianhuan-api";
import { MemberCardConfig } from "@/api/common";
import { mapGetters } from "vuex";
export default {
    components: {
        customUpload,
        customTable,
        detail33
    },
    data() {
        return {
            addModel: {
                id: 0,
                preferentialId: null,
                preferentialName: null,
                preferentialSubTitle: null,
                cardWeight: {},
                startTime: null,
                endTime: null
            },
            addVisible: false,
            showdetail33: false,
            searchData: {
                name: null
            },
            cardList: []
        };
    },
    mounted: function () {
        let that = this;
        MemberCardConfig({}).then(res => {
            that.cardList = res.d.data
        })
    },
    computed: {
        ...mapGetters(["mallId"]),
        mallid() {
            return parseInt(this.mallId)
        }

    },
    methods: {
        formatImgUrl: formatImgUrl,
        THPreferentialList: THPreferentialList,
        btnsave() {
            savePreferential(this.addModel).then(res => {
                if (res.d.data) {
                    this.$message.success("保存成功");
                    this.addVisible = false
                    this.$refs.customTab.getList();
                }
            })
        },
        add(row) {
            this.addModel = {
                id: 0,
                preferentialId: null,
                preferentialName: null,
                preferentialSubTitle: null,
                cardWeight: {},
                startTime: null,
                endTime: null
            }
            this.addVisible = true
            if (row) {
                this.addModel = row
            }

        },
        del(id) {
            this.$confirm("是否删除优惠?", "提示", {
                confirmButtonText: "确定",
                cancelButtonText: "取消",
                type: "warning"
            })
                .then(() => {
                    delPreferential({ id: id }).then(res => {
                        if (res.d.data) {
                            this.$refs.customTab.getList();
                            this.$message({
                                type: "success",
                                message: "删除成功!"
                            });
                        } else {
                            this.$message.error(res.e);
                        }
                    })
                })
                .catch(() => {
                    this.$message({
                        type: "info",
                        message: "已取消删除"
                    });
                });



        },
        selectDetailHandle(select) {
            debugger
            this.addModel.preferentialId = select.ID
            this.addModel.preferentialName = select.Name
            this.addModel.startTime = select.StartTime
            this.addModel.endTime = select.EndTime
            this.showdetail33 = false
        },
        orderStatusCssInit(status) {
            switch (status) {
                case 1:
                    return "success";
                case -1:
                    return "danger";
                case 0:
                    return "warning";
                case 2:
                    return "";
                case -2:
                    return "danger";
            }
        },
        orderStatusStrInit(status) {
            switch (status) {
                case 1:
                    return "正常";
                case -1:
                    return "已删除";
                case 0:
                    return "冻结";
                case 2:
                    return "即将开始";
                case -2:
                    return "已结束";
            }
        },
    }
};
</script>
<style scoped>
.addModel,
.GatherConfig {
    width: 60%;
}
</style>
