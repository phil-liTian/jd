<template>
    <div class="app-container">
        <div class="mg-box">
            <div class="mg-tit-bar">
                <h1>{{ this.$route.meta.title }}</h1>
            </div>

            <customTable ref="customTab" v-model="searchData" :SearchFun="searchList">
                <template #SearchContent>
                    <el-form ref="form" label-width="170px" size="large">
                        <el-row>
                            <el-col :span="8">
                                <el-form-item label="分组ID">
                                    <el-input v-model="searchData.groupId" filterable clearable autocomplete="off"
                                        placeholder="请输入分组ID"></el-input>
                                </el-form-item>
                            </el-col>
                            <el-col :span="8">
                                <el-form-item label="状态">
                                    <el-select :style="{ width: '100%' }" v-model="searchData.eventType" clearable
                                        placeholder="请选择">
                                        <el-option label="运行中" value="1">
                                        </el-option>
                                        <el-option label="未运行" value="0">
                                        </el-option>
                                    </el-select>
                                </el-form-item>
                            </el-col>
                            <el-col :span="8">
                                <el-form-item label="事件名称">
                                    <el-input v-model="searchData.eventName" filterable clearable autocomplete="off"
                                        placeholder="请输入事件名称"></el-input>
                                </el-form-item>
                            </el-col>
                        </el-row>
                        <el-row>
                            <el-col :span="8">
                                <el-form-item label="交换机名称">
                                    <el-input v-model="searchData.exChangeName" filterable clearable autocomplete="off"
                                        placeholder="请输入交换机名称"></el-input>
                                </el-form-item>
                            </el-col>
                            <el-col :span="8">
                                <el-form-item label="路由Key">
                                    <el-input v-model="searchData.routeKey" filterable clearable autocomplete="off"
                                        placeholder="请输入路由Key"></el-input>
                                </el-form-item>
                            </el-col>
                            <el-col :span="8">
                                <el-form-item label="队列名称">
                                    <el-input v-model="searchData.queueName" filterable clearable autocomplete="off"
                                        placeholder="请输入队列名称"></el-input>
                                </el-form-item>
                            </el-col>
                        </el-row>
                    </el-form>
                </template>

                <template #ActionBtn>
                    <el-button plain size="small" @click="edit()" type="primary">新增</el-button>
                </template>

                <template #TableContent>
                    <el-table-column prop="GroupId" label="分组ID"></el-table-column>
                    <el-table-column prop="EventId" label="事件ID"></el-table-column>
                    <el-table-column prop="EventName" label="事件名称"></el-table-column>
                    <el-table-column prop="EventType" label="状态">
                        <template slot-scope="{ row }">
                            {{ row.EventType == 1 ? "运行中" : "未运行" }}
                        </template>
                    </el-table-column>
                    <el-table-column prop="ExChangeName" label="交换机名称"></el-table-column>
                    <el-table-column prop="exchangeType" label="交换机类型"></el-table-column>
                    <el-table-column prop="RouteKey" label="路由Key"></el-table-column>
                    <el-table-column prop="QueueName" label="队列名"></el-table-column>
                    <el-table-column prop="ServiceCount" label="服务数量"></el-table-column>
                    <el-table-column prop="Url" label="URL"></el-table-column>
                    <el-table-column width="220" prop="applyTimeStr" label="操作">
                        <template slot-scope="{ row }">
                            <el-button @click="doSubscribeOrCancel(row,0)" type="text" size="small">取消订阅
                            </el-button>
                            <el-button @click="doSubscribeOrCancel(row,1)" type="text" size="small">订阅
                            </el-button>
                            <el-button @click="showEdit = true; formData = row;" type="text" size="small">编辑
                            </el-button>
                            <el-button @click="showExtend = true; formData = row;" type="text" size="small">扩展参数
                            </el-button>

                        </template>
                    </el-table-column>
                </template>
            </customTable>
            <el-dialog :close-on-click-modal="false" title="编辑" :visible.sync="showEdit">
                <el-form label-position="right" label-width="130px" :model="formData">
                    <el-form-item label="分组ID">
                        <el-input :disabled="formData.ID > 0" v-model="formData.GroupId" autocomplete="off"
                            placeholder="请输入分组ID" style="width: 70%"></el-input>
                    </el-form-item>
                    <el-form-item label="事件ID">
                        <el-input :disabled="formData.ID > 0" v-model="formData.EventId" autocomplete="off"
                            placeholder="请输入事件ID" style="width: 70%"></el-input>
                    </el-form-item>
                    <el-form-item label="事件名称">
                        <el-input :disabled="formData.ID > 0" v-model="formData.EventName" autocomplete="off"
                            placeholder="请输入事件名称" style="width: 70%"></el-input>
                    </el-form-item>
                    <el-form-item label="交换机名称">
                        <el-input :disabled="formData.ID > 0" v-model="formData.ExChangeName" autocomplete="off"
                            placeholder="请输入交换机名称" style="width: 70%"></el-input>
                    </el-form-item>
                    <el-form-item label="交换机类型">
                        <el-select :disabled="formData.ID > 0" style="width: 70%" v-model="formData.exchangeType"
                            clearable placeholder="请选择交换机类型">
                            <el-option label="direct" value="direct"></el-option>
                            <el-option label="topic" value="topic"></el-option>
                        </el-select>
                    </el-form-item>
                    <el-form-item label="路由key">
                        <el-input :disabled="formData.ID > 0" v-model="formData.RouteKey" autocomplete="off"
                            placeholder="请输入路由key" style="width: 70%"></el-input>
                    </el-form-item>
                    <el-form-item label="队列名">
                        <el-input :disabled="formData.ID > 0" v-model="formData.QueueName" autocomplete="off"
                            placeholder="请输入队列名" style="width: 70%"></el-input>
                    </el-form-item>
                    <el-form-item label="消息处理Url">
                        <el-input v-model="formData.Url" autocomplete="off" placeholder="请输入消息处理Url" style="width: 70%">
                        </el-input>
                    </el-form-item>
                    <el-form-item label="服务部署数量">
                        <el-input-number style="width: 70%" v-model="formData.ServiceCount" placeholder="请输入服务部署数量"
                            :controls="false" :min="1"></el-input-number>
                    </el-form-item>
                    <el-form-item label="MQ服务地址">
                        <el-input style="width: 70%" v-model="formData.MQConnectionStr" placeholder="MQ服务地址"></el-input>
                    </el-form-item>
                    <el-form-item label="订阅商场">
                        <el-tooltip effect="dark" content="根据消息中的mallid参数进行限制对接口的访问" placement="top">
                            <el-select v-model="formData.execMallids" style="width: 70%" multiple filterable
                                allow-create default-first-option placeholder="请选择订阅商场">
                            </el-select>
                        </el-tooltip>
                    </el-form-item>

                </el-form>

                <div slot="footer" class="dialog-footer">
                    <el-button @click="showEdit = false">取 消</el-button>
                    <el-button type="primary" @click="save()">确 定</el-button>
                </div>
            </el-dialog>

            <el-dialog :close-on-click-modal="false" title="扩展参数" :visible.sync="showExtend">
                <el-button @click="showEditExtend = true; addEditExtend = true; kvmodel={}" type="text" size="small">新增</el-button>
                <el-table :data="formData.extendConfigList" style="width: 100%">
                    <el-table-column prop="key" label="Key">
                    </el-table-column>
                    <el-table-column prop="val" label="Value">
                    </el-table-column>
                    <el-table-column prop="操作" label="操作">
                        <template slot-scope="{ row,$index }">
                            <el-button @click="formData.extendConfigList.splice($index,1)" type="text" size="small">删除
                            </el-button>
                            <el-button @click="showEditExtend = true; addEditExtend = false, kvmodel = row;" type="text"
                                size="small">修改
                            </el-button>

                        </template>
                    </el-table-column>
                </el-table>
                <div slot="footer" class="dialog-footer">
                    <el-button @click="showExtend = false;formData ={}">取 消</el-button>
                    <el-button type="primary" @click="saveEditExtend()">确 定</el-button>
                </div>

                <el-dialog width="40%" title="编辑" :visible.sync="showEditExtend" append-to-body>
                    <el-form label-position="right" label-width="130px" :model="kvmodel">
                        <el-form-item label="Key">
                            <el-input v-model="kvmodel.key" autocomplete="off" placeholder="请输入Key"
                                style="width: 70%"></el-input>
                        </el-form-item>
                        <el-form-item label="Value">
                            <el-input v-model="kvmodel.val" autocomplete="off" placeholder="请输入Value"
                                style="width: 70%"></el-input>
                        </el-form-item>
                    </el-form>
                    <div slot="footer" class="dialog-footer">
                        <el-button type="primary" @click="EditExtend()">确 定</el-button>
                    </div>
                </el-dialog>

            </el-dialog>
        </div>
    </div>
</template>
<script>
import customTable from "@/components/customTableV2";

import { mapGetters } from "vuex";
import { SearchAutoEventConfig, EditEventConfig,SubscribeOrCancel } from "@/api/mqevent-api";


export default {
    components: {
        customTable
        // customDateTime
    },
    data() {
        return {
            formData: {
                EventId: null,
                EventName: null,
                EventType: 0,
                ExChangeName: null,
                GroupId: null,
                ID: 0,
                QueueName: null,
                RouteKey: null,
                Url: null,
                exchangeType: null,
                ServiceCount: 1,
                ExtendConfig:{},
                extendConfigList:[]
            },
            searchData: {
                eventId: null,
                eventName: null,
                exChangeName: null,
                groupId: null,
                queueName: null,
                routeKey: null
            },
            showEdit: false,
            showExtend: false,
            showEditExtend: false,
            addEditExtend: false,
            kvmodel: {}
        };
    },
    methods: {
        searchList: SearchAutoEventConfig,
        edit() {
            this.formData = {
                EventId: null,
                EventName: null,
                EventType: 0,
                ExChangeName: null,
                GroupId: null,
                ID: 0,
                QueueName: null,
                RouteKey: null,
                Url: null,
                exchangeType: null,
                ServiceCount: 1
            };
            this.showEdit = true;
        },
        save(row, status) {
            let data = this.formData;
            if (row) {
                data = row
                data.EventType = status
            }
            if (status === 1) {
                let that = this;
                const h = this.$createElement;
                this.$msgbox({
                    title: '提示',
                    message: h('p', null, [
                        h('span', null, '确定该事件的处理接口为：'),
                        h('p', { style: 'color: red' }, data.Url),
                        h('span', null, '服务部署数量为：' + data.ServiceCount),
                    ]),
                    showCancelButton: true,
                    confirmButtonText: '确定',
                    cancelButtonText: '取消',
                    beforeClose: (action, instance, done) => {
                        if (action === 'confirm') {
                            EditEventConfig(data).then(res => {
                                if (res.d.data) {
                                    that.showEdit = false;
                                    that.$refs.customTab.getList();
                                    that.$message({
                                        message: "保存成功",
                                        type: "success"
                                    });
                                    done();
                                }
                            });
                        } else {
                            done();
                        }
                    }
                }).then(action => {

                });
            } else {
                EditEventConfig(data).then(res => {
                    if (res.d.data) {
                        this.showEdit = false;
                        this.$refs.customTab.getList();
                        this.$message({
                            message: "保存成功",
                            type: "success"
                        });
                    }
                });
            }
        },
        EditExtend() {
            if (this.addEditExtend) {
                this.formData.extendConfigList.push(this.kvmodel)
            }
            this.showEditExtend = false
        },
        saveEditExtend() {
            EditEventConfig(this.formData).then(res => {
                if (res.d.data) {
                    this.showExtend = false;
                    this.$refs.customTab.getList();
                    this.$message({
                        message: "保存成功",
                        type: "success"
                    });
                }
            });
        },
        doSubscribeOrCancel(row,status){
            row.EventType=status
            if (status === 1) {
                let that = this;
                const h = this.$createElement;
                this.$msgbox({
                    title: '提示',
                    message: h('p', null, [
                        h('span', null, '确定该事件的处理接口为：'),
                        h('p', { style: 'color: red' }, row.Url),
                        h('span', null, '服务部署数量为：' + row.ServiceCount),
                    ]),
                    showCancelButton: true,
                    confirmButtonText: '确定',
                    cancelButtonText: '取消',
                    beforeClose: (action, instance, done) => {
                        if (action === 'confirm') {
                            SubscribeOrCancel(row).then(res => {
                                if (res.d.data) {
                                    that.showEdit = false;
                                    that.$refs.customTab.getList();
                                    that.$message({
                                        message: "保存成功",
                                        type: "success"
                                    });
                                    done();
                                }
                            });
                        } else {
                            done();
                        }
                    }
                }).then(action => {

                });
            } else {
                SubscribeOrCancel(row).then(res => {
                    if (res.d.data) {
                        this.showEdit = false;
                        this.$refs.customTab.getList();
                        this.$message({
                            message: "保存成功",
                            type: "success"
                        });
                    }
                });
            }


        }

    }
};
</script>
<style lang="scss" scoped>
.img144 {
    .el-image {
        width: 80px;
        height: 80px;
    }
}
</style>
