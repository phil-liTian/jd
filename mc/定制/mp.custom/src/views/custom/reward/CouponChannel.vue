<template>
    <customLayout>
        <customTable ref="customTab" v-model="searchData" :SearchFun="searchList">
            <template #SearchContent>
                <el-form ref="form" label-width="170px" size="large">
                    <el-row>
                        <el-col :span="8">
                            <el-form-item label="渠道名称">
                                <el-input placeholder="请输入渠道名称" v-model="searchData.channelName" clearable>
                                </el-input> 
                            </el-form-item>
                        </el-col>
                    </el-row>
                </el-form>
            </template>

            <template #ActionBtn>
                <el-button plain size="small" @click="edit()" type="primary">新增</el-button>
            </template>

            <template #TableContent>
                <el-table-column prop="id" width="80" label="ID"></el-table-column>
                <el-table-column prop="channelId" label="渠道id"></el-table-column>
                <el-table-column prop="channelName" label="渠道名称"></el-table-column>
                <el-table-column prop="channelName" label="商场">
                    <template slot-scope="{ row }">
                        <el-popover placement="top-start" width="200" trigger="hover" :content="getMallNames(row)">
                            <span slot="reference">
                                {{ formatEllipsis(getMallNames(row), 10) }}
                            </span>
                        </el-popover>
                    </template>
                </el-table-column>
                <el-table-column prop="id" width="280" label="最后修改人/修改时间">

                    <template slot-scope="{ row }">
                        <span> 【{{ row.updator }}】{{ row.updateTime }} </span>
                    </template>
                </el-table-column>

                <el-table-column prop="applyTimeStr" label="操作">

                    <template slot-scope="{ row }">
                        <el-button @click="edit(row)" type="text" size="small">编辑</el-button>
                    </template>
                </el-table-column>
            </template>
        </customTable>
        <el-dialog width="30%" title="编辑券渠道" :visible.sync="showEdit">
            <el-form label-position="right" label-width="130px" :model="formData">
                <el-form-item label="渠道ID" prop="channelId">
                    <el-input :disabled="formData.id" placeholder="请输入渠道ID" v-model="formData.channelId" clearable>
                    </el-input>
                </el-form-item>
                <el-form-item label="渠道名称" prop="channelName">
                    <el-input placeholder="请输入渠道名称" v-model="formData.channelName" clearable>
                    </el-input>
                </el-form-item>
                <el-form-item label="适用商场" prop="mallIds">
                    <el-select v-model="formData.mallIds" :filter-method="filterMall" clearable filterable
                        style="width: 100%;" multiple placeholder="请选择">
                        <el-option v-for="item in mallList2" :key="item.mallId" :label="item.mallName"
                            :value="item.mallId">
                            {{ item.mallName }}【{{ item.mallId }}】
                        </el-option>
                    </el-select>
                </el-form-item>

            </el-form>
            <div slot="footer" class="dialog-footer">
                <el-button @click="showEdit = false">取 消</el-button>
                <el-button type="primary" @click="save">确 定</el-button>
            </div>
        </el-dialog>
    </customLayout>
</template>

<script>
import customLayout from "@/components/customLayout"
import customTable from "@/components/customTableV2";
import { formatEllipsis } from "@/utils/formatEllipsis";

import { mapGetters } from "vuex";
import { CouponChannelList, SaveCouponChannel } from "@/api/reward";
import { getmallList } from "@/api/common";

export default {
    components: {
        customTable,
        customLayout,
        // selectShop
    },
    data() {
        return {
            formData: {
                channelName: null,
                channelId: null,
                mallIds: []
            },
            searchData: {
                channelName:null
            },
            showEdit: false,
            mallList: [],
            mallListFilterKsy: null
        };
    },
    computed: {
        ...mapGetters(["mallId"]),
        mallList2: function () {
            let query = this.mallListFilterKsy;
            if (query) {
                return this.mallList.filter(x => {
                    return x.mallId == query || x.mallName.indexOf(query) > 0
                })
            }
            return this.mallList;
        }
    },
    mounted() {
        getmallList().then(res => {
            this.mallList = res.d.data
        })
    },
    methods: {
        formatEllipsis: formatEllipsis,
        searchList: CouponChannelList,
        async edit(row) {
            if (row) {
                this.formData = row
            }
            this.showEdit = true
        },

        async save() {
            var res = await SaveCouponChannel(this.formData)
            if (res.m == 1) {
                if (res.d.bizCode == 1) {
                    this.$message.success("保存成功");
                    this.$refs.customTab.getList()
                } else {
                    this.$message.error(res.d.msg)
                }
            } else {
                this.$message.error(res.e)
            }
            this.showEdit = false
        },
        filterMall(query) {
            this.mallListFilterKsy = query;
        },
        getMallNames(row) {
            var malls = this.mallList.filter(x => row.mallIds.some(k => k == x.mallId))
            return malls.map(x => `${x.mallName}【${x.mallId}】`).join("、")
        }
    }
};
</script>
