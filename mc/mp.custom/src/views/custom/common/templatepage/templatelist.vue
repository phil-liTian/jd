configList2<template>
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
                                <el-form-item label="模板名称">
                                    <el-input v-model="searchData.name" filterable clearable autocomplete="off"
                                        placeholder="请输入模板名称"></el-input>
                                </el-form-item>
                            </el-col>
                            <el-col :span="8">
                                <el-form-item label="模板状态">
                                    <el-select clearable :style="{ width: '100%' }" v-model="searchData.status"
                                        placeholder="请选择模板状态">
                                        <el-option v-for="item in status" :key="item.value" :label="item.label"
                                            :value="item.value">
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
                    <el-table-column prop="id" width="100" label="ID"></el-table-column>

                    <el-table-column width="260" prop="name" label="模板名称"></el-table-column>
                    <el-table-column width="100" prop="name" label="模板图片">
                        <template slot-scope="{ row }">
                            <el-image :preview-src-list="[formatImgUrl(row.templateImg)]" v-if="row.templateImg"
                                :src="formatImgUrl(row.templateImg, 100, 100)"></el-image>
                        </template>
                    </el-table-column>
                    <el-table-column width="100" prop="status" label="模板状态">
                        <template slot-scope="{ row }">
                            <span>
                                {{ status.filter(x => x.value == row.status)[0].label }}
                            </span>
                        </template>
                    </el-table-column>
                    <el-table-column width="100" prop="moduleNum" label="模块数量">

                    </el-table-column>
                    <el-table-column width="150" prop="description" label="页面描述">
                        <template slot-scope="{ row }">
                            <el-tooltip effect="dark" :content="row.description" placement="top">
                                <div>
                                    {{ row.description | ellipsis }}
                                </div>
                            </el-tooltip>

                        </template>
                    </el-table-column>
                    <el-table-column prop="applyTimeStr" width="280" label="创建人/创建时间">
                        <template slot-scope="{ row }">
                            <span> {{ row.creator }}<br />{{ row.createTime }} </span>
                        </template>
                    </el-table-column>
                    <el-table-column prop="applyTimeStr" width="280" label="最后修改人/修改时间">
                        <template slot-scope="{ row }">
                            <span> {{ row.updator }}<br />{{ row.updateTime }} </span>
                        </template>
                    </el-table-column>
                    <el-table-column prop="applyTimeStr" label="操作">
                        <template slot-scope="{ row }">
                            <el-button @click="editmodule(row)" type="text" size="small">编辑模块</el-button>
                            <el-button v-if="checkPermission('CustomPagedevConfig')" @click="devConfigClick(row)"
                                type="text" size="small">开发配置</el-button>
                            <el-button type="text" v-show="row.status == 1" @click="Online(row.id)" size="small">上线
                            </el-button>
                            <el-button type="text" v-if="checkPermission('CustomPageUpdate')" @click="add(row)"
                                size="small">编辑
                            </el-button>
                            <el-button type="text" v-if="checkPermission('CustomPageUpdate')" @click="del(row)"
                                size="small">删除
                            </el-button>
                            <el-button type="text" v-if="checkPermission('CustomPageUpdate')" @click="copy(row)"
                                size="small">复制
                            </el-button>
                            <el-button type="text" @click="showLog(row)" size="small">查看日志</el-button>

                        </template>
                    </el-table-column>
                </template>
            </customTable>
            <el-dialog title="编辑模板" :visible.sync="showEdit">
                <el-form label-position="right" label-width="130px" :model="formData">
                    <el-form-item label="模板名称">
                        <el-input v-model="formData.name" autocomplete="off" placeholder="请输入模板名称" style="width: 50%">
                        </el-input>
                    </el-form-item>
                    <el-form-item label="模板编号">
                        <el-input :disabled="formData.id>0&&formData.configNo" v-model="formData.configNo" autocomplete="off" placeholder="请输入模板编号" style="width: 50%">
                        </el-input>
                    </el-form-item>
                    <el-form-item label="使用默认图片">
                        <el-switch  v-model="formData.defaultTemplateImg"></el-switch>
                    </el-form-item>
                    <el-form-item v-if="!formData.defaultTemplateImg" label="模板图" prop="icon">
                        <customUpload :Iconfontsize="48" :check="false" checkTip="请上传高度为60px的图片" :ShowSty="{
                    width: 395,
                    height: 160
                }" fKey="templateImg" v-model="formData"></customUpload>
                    </el-form-item>
                    <el-form-item label="模块数量" prop="moduleNum">
                        <el-input-number style="width: 50%" :controls="false" placeholder="请输入模块数量"
                            v-model="formData.moduleNum" :min="1"></el-input-number>
                    </el-form-item>
                    <el-form-item label="页面描述" prop="description">
                        <el-input type="textarea" :rows="3" style="width: 50%" placeholder="请输入页面描述"
                            v-model="formData.description" :min="1"></el-input>
                    </el-form-item>

                </el-form>

                <div slot="footer" class="dialog-footer">
                    <el-button @click="showEdit = false">取 消</el-button>
                    <el-button type="primary" @click="save">确 定</el-button>
                </div>
            </el-dialog>
            <el-dialog title="开发配置" :visible.sync="showdevConfig">
                <el-form label-position="right" label-width="130px" :model="devConfig">
                    <el-form-item label="更新推送地址">
                        <el-input v-model="devConfig.updatePushUrl" autocomplete="off" placeholder="请输入更新推送地址"
                            style="width: 50%">
                        </el-input>
                    </el-form-item>


                </el-form>

                <div slot="footer" class="dialog-footer">
                    <el-button @click="showdevConfig = false">取 消</el-button>
                    <el-button type="primary" @click="saveDevConfigpage">确 定</el-button>
                </div>
            </el-dialog>
            <el-dialog title="复制模板" :visible.sync="showCopy">
                <el-form label-position="right" label-width="130px" :model="copySource">
                    <el-form-item label="目标商场">
                        <el-select v-model="copySource.targetMallId" multiple filterable allow-create
                            default-first-option placeholder="请选择目标商场">
                        </el-select>
                    </el-form-item>
                </el-form>
                <div slot="footer" class="dialog-footer">
                    <el-button @click="showCopy = false">取 消</el-button>
                    <el-button type="primary" @click="saveCopy">确 定</el-button>
                </div>
            </el-dialog>
            <el-dialog title="操作日志" :visible.sync="showLogs">
                <el-descriptions class="margin-top" :column="1" :colon="false">
                    <el-descriptions-item v-for="item, index in logs" :key="index">
                        {{ item.logId }}
                        【{{ item.operatorTime }}】
                        【{{ item.operatorName }}】
                        {{ item.remarks }}
                        <el-divider v-if="index != logs.length - 1" direction="vertical"></el-divider>
                        <el-button v-if="index != logs.length - 1" type="text" @click="diff(index, item)"
                            size="small">修改内容</el-button>
                        <el-divider v-if="checkPermission('CustomPageUpdate') && index != 0"
                            direction="vertical"></el-divider>
                        <el-button v-if="checkPermission('CustomPageUpdate') && index != 0" type="text"
                            @click="rollback(item)" size="small">退回此版本</el-button>
                    </el-descriptions-item>
                </el-descriptions>
                <el-dialog width="90%" :title="diffTitle" :visible.sync="showdiff" append-to-body>
                    <code-diff class="center" outputFormat="side-by-side" :old-string="oldStr" :new-string="newStr"
                        :context="20000" />
                </el-dialog>
            </el-dialog>
        </div>
    </div>
</template>
<script>
import customTable from "@/components/customTableV2";
import customUpload from "@/components/customUpload";
import { formatImgUrl } from "@/utils";
import CodeDiff from 'vue-code-diff'
import { mapGetters } from "vuex";
import { templateList, saveTemplate, templateOnline, updateTemplate, delTemplate, copyTemplate, saveDevConfig, rollbackTemplate, gettempLogs } from "@/api/custompage-api";

export default {
    components: {
        customTable,
        customUpload,
        CodeDiff
        // customDateTime
    },
    data() {
        return {
            StandardMedal: [],
            formData: {
                id: null,
                moduleNum: null,
                name: null,
                templateImg: null,
                configNo:null
            },
            searchData: {
                name: null,
                status: null
            },
            showEdit: false,
            status: [
                {
                    label: "初始",
                    value: 0
                },
                {
                    label: "草稿",
                    value: 1
                }
                ,
                {
                    label: "上线",
                    value: 2
                }
            ],
            showdevConfig: false,
            devConfig: {
                updatePushUrl: ""
            },
            showCopy: false,
            copySource: {
                id: 0,
                targetMallId: []
            },
            logs: [],
            showLogs: false,
            oldStr: "",
            newStr: "",
            showdiff: false,
            diffTitle: ""
        };
    },
    filters: {
        ellipsis(value) {
            if (!value) return '';
            if (value.length > 10) {
                return value.slice(0, 10) + '...'
            }
            return value
        }
    },
    computed: {
        ...mapGetters(["mallId"])
    },
    mounted() {
        console.info(this.$route.query)
    },
    methods: {
        searchList: templateList,
        formatImgUrl: formatImgUrl,
        add(row) {
            if (row) {
                this.formData = row;
            } else {
                this.formData = {
                    id: null,
                    moduleNum: null,
                    name: null,
                    templateImg: null
                };
            }
            this.showEdit = true;
        },
        del(row) {
            this.$confirm('是否删除该模板, 是否继续?', '提示', {
                confirmButtonText: '确定',
                cancelButtonText: '取消',
                type: 'warning'
            }).then(() => {
                delTemplate({ id: row.id }).then(res => {
                    if (res.d.data) {
                        this.$refs.customTab.getList()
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
        },
        copy(row) {
            this.showCopy = true
            this.copySource.id = row.id
            this.copySource.targetMallId = []
        },
        saveCopy() {
            this.$confirm('确定复制到目标商场?', '提示', {
                confirmButtonText: '确定',
                cancelButtonText: '取消',
                type: 'warning'
            }).then(() => {
                copyTemplate(this.copySource).then(res => {
                    this.showCopy = false
                    if (res.d.data) {
                        this.$message({
                            type: 'success',
                            message: '复制成功!'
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


            console.info(this.copySource)
        },
        editmodule(row) {
            this.$router.push({ path: "/a/custom/common/templatepage/templatemodule", query: { mallId: this.mallId, id: row.id } });
        },
        save() {
            if (this.formData.id > 0) {
                updateTemplate(this.formData).then(res => {
                    if (res.d.data) {
                        this.$message.success("保存成功");
                        this.showEdit = false
                    } else {
                        this.$message.error(res.d.msg)
                    }
                    this.$refs.customTab.getList()
                });
            } else {
                saveTemplate(this.formData).then(res => {
                    if (res.d.data) {
                        this.$message.success("保存成功");
                        this.showEdit = false
                    } else {
                        this.$message.error(res.d.msg)
                    }
                    this.$refs.customTab.getList()
                });
            }
        },
        saveDevConfigpage() {
            saveDevConfig(this.devConfig).then(res => {
                if (res.m == 1 && res.d.data) {
                    this.$message.success("保存成功")
                    this.showdevConfig = false
                    this.$refs.customTab.getList()
                } else {
                    this.$message.error(res.d.msg)
                }
            })
        },
        Online(id) {
            templateOnline({ id: id }).then(res => {
                if (res.d.bizCode == 1 && res.d.data) {
                    this.$message.success("上线成功");
                    this.$refs.customTab.getList()
                } else {
                    this.$message.success(res.d.msg);
                }
            })
        },
        devConfigClick(row) {
            this.showdevConfig = true
            this.devConfig = row.devConfig;
            this.devConfig.id = row.id
        },
        showLog(row) {
            gettempLogs({ id: row.id }).then(res => {
                if (res.m == 1 && res.d.bizCode == 1) {
                    this.logs = res.d.data
                    this.showLogs = true
                }else{
                    this.$message.error(res.e||res.d.msg)
                }
            })
        },
        diff(index, log) {
            this.showdiff = true
            this.diffTitle = `${log.logId}\t${log.operatorTime}\t${log.operatorName}\t${log.remarks}`;
            for (let item of this.logs[index + 1].record.pageModules) {
                for (let temp of item.elementList) {
                    delete temp.metaDatas
                }
            }
            for (let item of this.logs[index].record.pageModules) {
                for (let temp of item.elementList) {
                    delete temp.metaDatas
                }
            }
            this.oldStr = JSON.stringify(this.logs[index + 1].record, null, 4);
            this.newStr = JSON.stringify(this.logs[index].record, null, 4);
        },
        rollback(log) {
            this.$confirm(`确定退回到${log.logId}, 是否继续?`, '提示', {
                confirmButtonText: '确定',
                cancelButtonText: '取消',
                type: 'warning'
            }).then(() => {
                rollbackTemplate({
                    "id": log.record.id,
                    "logId": log.logId
                }).then(res => {
                    if (res.d.data) {
                        this.showdiff = false
                        this.showLogs = false
                        this.$refs.customTab.getList()
                        this.$message({
                            type: 'success',
                            message: '退回成功!'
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
                    message: '已取消退回'
                });
            });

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

.center {
    max-height: 600px;
    overflow-y: auto;
}
</style>
