<template>
    <customLayout>
        <el-row tag="p">
            <el-col :offset="3" :span="1">
                商场ID
            </el-col>
            <el-col :span="3">
                <el-input :disabled="mallidEdit" v-model="searchData.MallID" placeholder="商场id">
                    <template v-if="!mallOk" slot="append"><el-button @click="mallOkClick"  icon="el-icon-check" circle></el-button></template>
                </el-input>
            </el-col>
            <el-col :offset="1" :span="3">
                <el-button @click="showChannel = true" type="primary">添加渠道</el-button>
            </el-col>
        </el-row>
        <el-collapse class="collapse_content" :accordion="true">
            <el-collapse-item :name="item.ChannelTypeFullName" v-for="item, index in selectChannel" :key="index">
                <template slot="title">
                    <div class="channelname">{{ item.ChannelName }}
                        <div class="typefullname">【{{ item.ChannelTypeFullName }}】{{ item.ChannelData.Description }}</div>
                    </div>
                </template>
                <div class="content">
                    <el-form>
                        <el-form-item v-for="paramter, pindex in item.ChannelParameter" :key="pindex"
                            :label="item.ChannelData.ChannelParameter[pindex]" label-width="240px">
                            <el-input :placeholder=pindex v-model="item.ChannelParameter[pindex]" clearable>
                            </el-input>
                        </el-form-item>
                        <el-form-item label="选择使用接口" label-width="240px">
                            <div>
                                <el-checkbox :indeterminate="isIndeterminate" v-model="checkAll"
                                    @change="handleCheckAllChange($event, item.ChannelData.Methods, item)">全选</el-checkbox>
                                <div style="margin: 15px 0;"></div>
                                <el-checkbox-group v-model="item.Methods"
                                    @change="handleChange($event, item.ChannelData.Methods)">
                                    <el-checkbox v-for="item, index in item.ChannelData.Methods" :value="index"
                                        :label="index" :key="index">{{ item }}</el-checkbox>
                                </el-checkbox-group>
                            </div>
                        </el-form-item>
                    </el-form>
                    <el-button @click="delconfig(item, index)">删 除</el-button>
                    <el-button type="primary" @click="saveChannel(item)">保 存</el-button>
                </div>
            </el-collapse-item>
        </el-collapse>
        <el-dialog center width="30%" title="选择渠道" :visible.sync="showChannel">
            <el-form>
                <el-form-item label="渠道" label-width="80px">
                    <el-select v-model="Channel" placeholder="请选择">
                        <el-option :disabled="disabledChannel(item)" v-for="item in AllChannel"
                            :key="item.ChannelTypeFullName" :label="item.Name" :value="item.ChannelTypeFullName">
                        </el-option>
                    </el-select>
                </el-form-item>
            </el-form>
            <div slot="footer" class="dialog-footer">
                <el-button @click="showChannel = false">取 消</el-button>
                <el-button type="primary" @click="addChannel">确 定</el-button>
            </div>
        </el-dialog>
    </customLayout>
</template>
<script>
import customLayout from "@/components/customLayout"

import { mapGetters } from "vuex";
import { GetChannelDescriptions, GetMallMethodsConfigs, GetMallMethodsConfig, EditMallMethodsConfig, DelMallMethodsConfig } from "@/api/common"

export default {
    components: {
        customLayout,
    },
    created() {
        GetChannelDescriptions({}).then(res => {
            this.AllChannel = res.d.data
            this.searchData.MallID = this.$route.query.id || 0;
            if (this.searchData.MallID > 0) {
                this.mallOkClick();
            }
        })
    },
    data() {
        return {
            isIndeterminate: true,
            checkAll: false,
            showChannel: false,
            mallOk: false,
            searchData: {
                MallID: null,
                pageIndex: 1,
                pageSize: 2000
            },
            AllChannel: [],
            Channel: null,
            selectChannel: [],
            checkedCities: []
        };
    },
    computed: {
        mallidEdit() {
            return (this.searchData.MallID > 0 ? true : false) && this.mallOk
        }
    },
    methods: {
        mallOkClick() {
            this.mallOk = true;
            GetMallMethodsConfigs(this.searchData).then(res => {
                for (let item of res.d.data.data) {
                    item.ChannelData = this.dataChannel(item.ChannelTypeFullName)
                }
                this.selectChannel = res.d.data.data
            })
        },
        disabledChannel(item) {
            return this.selectChannel.filter(x => x.ChannelTypeFullName == item.ChannelTypeFullName).length > 0
        },
        addChannel() {
            this.showChannel = false
            let data = this.dataChannel(this.Channel)
            let pushData = {
                ChannelName: data.Name,
                ChannelData: data,
                ChannelParameter: { ...data.ChannelParameter },
                ChannelTypeFullName: data.ChannelTypeFullName,
                ID: 0,
                MallID: this.searchData.MallID,
                Methods: [],
                id: 0,
            }
            for (let k in pushData.ChannelParameter) {
                pushData.ChannelParameter[k] = ""
            }
            this.selectChannel.push(pushData)
            this.Channel = null
        },
        dataChannel(ChannelTypeFullName) {
            return this.AllChannel.filter(x => x.ChannelTypeFullName == ChannelTypeFullName)[0]
        },
        saveChannel(item) {
            delete item.ChannelData
            EditMallMethodsConfig(item).then(res => {
                if (res.d.data) {
                    this.$message.success("保存成功")
                } else {
                    this.$message.error(res.d.msg)
                }
                this.mallOkClick()
            })
        },
        handleCheckAllChange(val, methods, data) {
            data.Methods = []
            if (val) {
                for (let item in methods) {
                    data.Methods.push(item)
                }
            }
            this.isIndeterminate = false;
        },
        handleChange(value, methods) {
            let tempMethods = Object.keys(methods)
            let checkedCount = value.length;
            this.checkAll = checkedCount === tempMethods.length;
            this.isIndeterminate = checkedCount > 0 && checkedCount < tempMethods.length;
        },
        delconfig(item, index) {
            if (item.id) {
                this.$confirm('是否删除该配置, 是否继续?', '提示', {
                    confirmButtonText: '确定',
                    cancelButtonText: '取消',
                    type: 'warning'
                }).then(() => {
                    DelMallMethodsConfig({ id: item.id }).then(res => {
                        if (res.d.data) {
                            this.mallOkClick()
                            this.$message({
                                type: 'success',
                                message: '删除成功!'
                            });
                        } else {
                            this.$message({
                                type: 'error',
                                message: res.d.msg
                            });
                        }
                    })
                }).catch(() => {
                    this.$message({
                        type: 'info',
                        message: '已取消删除'
                    });
                });
            } else {
                this.selectChannel.splice(index)
            }

        }
    }
};
</script>
<style lang="scss" scoped >
.channelname {
    font-size: 25px;

    .typefullname {
        font: italic 12px Georgia, serif;
    }
}

.collapse_content {
    margin-left: 60px;

    .content {
        margin-top: 20px;

        .el-input {
            width: 600px;
        }
    }
}
</style>
<style lang="scss" >
.el-collapse-item__header {
    height: 70px !important;
}
</style>
