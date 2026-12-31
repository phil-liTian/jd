<template>
    <div class="app-container">
        <div class="mg-box">
            <div class="mg-tit-bar">
                <h1>
                    {{ this.$route.meta.title }}
                </h1>
            </div>
            <customTable ref="customTab" v-model="searchData" :SearchFun="getVenueList" :ResetFun="resetFun">
                <template #SearchContent>
                    <el-form ref="form" label-width="170px" size="large">
                        <el-row>
                            <el-col :span="8">
                                <el-form-item label="场馆名称">
                                    <el-input placeholder="场馆名称" v-model="searchData.title" clearable></el-input>
                                </el-form-item>
                            </el-col>
                            <el-col :span="8">
                                <el-form-item label="场馆状态">
                                    <el-select placeholder="场馆状态" v-model="searchData.status" style="width:100%" clearable>
                                        <el-option v-for="item in statusTypes" :key="item.value" :label="item.label"
                                            :value="item.value"></el-option>
                                    </el-select>
                                </el-form-item>
                            </el-col>
                        </el-row>
                    </el-form>
                </template>
                <template #ActionBtn>
                    <el-button plain size="small" @click="gotoEdit()" type="primary">新增场馆</el-button>
                </template>

                <template #TableContent>
                    <el-table-column prop="venueNo" width="120" label="场馆编号"></el-table-column>
                    <el-table-column prop="title" width="200" label="场馆名称"></el-table-column>
                    <el-table-column prop="listImage" width="120" label="场馆图">
                        <template slot-scope="{ row }">
                            <el-image style="width: 80px" :src="formatImgUrl(row.listImage, 0, 0)"></el-image>
                        </template>
                    </el-table-column>
                    <el-table-column prop="timeLimitNear" label="退订时效"></el-table-column>
                    <el-table-column prop="integralRatio" label="单位时间所需积分"></el-table-column>
                    <el-table-column prop="telephone" label="客服电话"></el-table-column>
                    <el-table-column prop="mobile" label="客服手机"></el-table-column>
                    <el-table-column prop="time" label="营业时间">
                        <template slot-scope="{ row }">
                            <span>{{ row.startTime }} - {{ row.endTime }}</span>
                        </template>
                    </el-table-column>
                    <el-table-column prop="status" label="场馆状态">
                        <template slot-scope="{ row }">
                            <el-tag :type="orderStatusCssInit(row.status)">{{ orderStatusStrInit(row.status) }}</el-tag>
                        </template>
                    </el-table-column>
                    <el-table-column prop="operation" width="160" label="操作" fixed="right">
                        <template slot-scope="{ row }">
                            <div v-if="row.status != 1">
                                <el-button type="text" size="small" @click="gotoEdit(row.id)">编辑 </el-button>
                                <el-button type="text" size="small" v-if="row.status != 1"
                                    @click="changeVenueStatus(row.id, 1)">上架
                                </el-button>
                                <el-button type="text" size="small" @click="changeVenueStatus(row.id, -1)">删除 </el-button>
                            </div>
                            <div v-else>
                                <el-button type="text" size="small" @click="changeVenueStatus(row.id, 2)">下架
                                </el-button>
                            </div>
                        </template>
                    </el-table-column>
                </template>
            </customTable>
        </div>
    </div>
</template>

<script>
import customTable from '@/components/customTableV2';
import { mapGetters } from "vuex"
import { formatImgUrl } from "@/utils";

import {
    GetVenueList,
    ChangeVenueStatus
} from "@/api/ifc-api";
export default {
    components: {
        customTable
    },
    data() {
        return {
            searchData: {
                status: null,
                cardName: "",
                startTime: "",
                endTime: ""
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
        }
    },
    computed: {
        ...mapGetters(["mallId"])
    },
    mounted() {

    },
    methods: {
        getVenueList: GetVenueList,
        // formatImgUrl(path, width, height) {
        //     return formatImgUrl(path, width, height);
        // },
        orderStatusCssInit(status) {
            if (status == 1) return "success";
            else return "info";
        },
        orderStatusStrInit(status) {
            if (status == 1) return "已上架";
            else return "已下架";
        },
        changeVenueStatus(vid, type) {
            var self = this;
            self
                .$confirm(
                    "此操作将会" + (type == 1 ? "上架" : type == 2 ? "下架" : "删除") + "该场馆, 是否确认?",
                    "提示",
                    {
                        confirmButtonText: "确定",
                        cancelButtonText: "取消",
                        type: "warning"
                    }
                )
                .then(() => {
                    debugger;
                    ChangeVenueStatus({ id: vid, status: type }).then(response => {
                        if (response.m == 1) {
                            if (response.d.bizCode == 1 && response.d.data) {
                                self.$message({
                                    message: "修改成功",
                                    type: "success",
                                    onClose: () => {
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
                this.$router.push(`venueDetail?mallid=${this.mallId}&id=${id}`);
            } else {
                this.$router.push(`venueDetail?mallid=${this.mallId}`);
            }
        },
        resetFun() {
            this.searchData = {
                title: "",
                status: null
            };
        }
    }
};
</script>
<style lang="scss" scoped></style>