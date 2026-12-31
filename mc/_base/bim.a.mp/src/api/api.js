import request from '@/utils/request'

//菜单
export function getMenu() {
  return request({
    url: '/home/menu',
    method: 'get',
  })
}
/** 用户信息 */
export function getUserInfo() {
  return request({
    url: '/home/info',
    method: 'get',
  })
}
//元数据
export function getMetadata(source) {
  return request({
    url: '/metadata?source=' + source,
    method: 'get',
  })
}
export function getEvent(eventID, source) {
  return request({
    url: '/metadata/event',
    method: 'get',
    params: { eventID, source },
  })
}

export function getEvents() {
  return request({
    url: '/metadata/events',
    method: 'get',
  })
}
//更新实体
export function UpdateEntity(data) {
  return request({
    url: '/metadata/entity',
    method: 'put',
    data,
  })
}
//更新实体属性
export function UpdateEntityProperty(data) {
  return request({
    url: '/metadata/entityProperty',
    method: 'put',
    data,
  })
}
//更新事件
export function UpdateEvent(data) {
  return request({
    url: '/metadata/event',
    method: 'put',
    data,
  })
}
//更新事件属性
export function UpdateEventProperty(data) {
  return request({
    url: '/metadata/eventProperty',
    method: 'put',
    data,
  })
}
//更新事件分类
export function UpdateEventGroup(data) {
  return request({
    url: '/metadata/eventGroup',
    method: 'put',
    data,
  })
}

//新增事件分类
export function InsertEventGroup(data) {
  return request({
    url: '/metadata/eventGroup',
    method: 'post',
    data,
  })
}

//获取枚举列表
export function getEnums(source) {
  return request({
    url: '/metadata/enums?source=' + source,
    method: 'get',
  })
}

//获取枚举
export function getEnum(type, source) {
  return request({
    url: '/metadata/enum',
    method: 'get',
    params: { type, source },
  })
}

//更新枚举
export function UpdateEnum(data) {
  return request({
    url: '/metadata/enum',
    method: 'put',
    data,
  })
}

//更新枚举值
export function UpdateEnumValue(data) {
  return request({
    url: '/metadata/enumvalue',
    method: 'put',
    data,
  })
}

//新增枚举值
export function InsertEnumValue(data) {
  return request({
    url: '/metadata/enumvalue',
    method: 'post',
    data,
  })
}

//删除枚举值
export function DeleteEnumValue(data) {
  return request({
    url: '/metadata/enumvalue',
    method: 'delete',
    data,
  })
}

//获取模板列表
export function postTemplateList(data) {
  return request({
    url: '/template/list',
    method: 'post',
    data,
  })
}
//提交模板
export function postTemplate(data) {
  return request({
    url: '/template',
    method: 'post',
    data,
  })
}
//获取模板
export function getTemplate(id, data) {
  return request({
    url: '/template/' + id,
    method: 'get',
    data,
  })
}
//更新模板
export function putTemplate(data) {
  return request({
    url: '/template',
    method: 'put',
    data,
  })
}

//删除模板
export function deleteTemplate(id) {
  return request({
    url: '/template/' + id,
    method: 'delete',
  })
}

//启用模板
export function enableTemplate(id) {
  return request({
    url: '/template/enable/' + id,
    method: 'put',
  })
}
//禁用模板
export function disableTemplate(id) {
  return request({
    url: '/template/disable/' + id,
    method: 'put',
  })
}
/** 获取api导入数据记录 **/
export function getApiDataRecords(data) {
  return request({
    url: '/dataCenter/interface/statistic/list',
    method: 'post',
    data: data,
  })
}

/** 获取api导入数据记录 **/
export function exportApiDataRecords(data) {
  return request({
    url: '/dataCenter/interface/statistic/export',
    method: 'post',
    data: data,
  })
}

export function getApiImportEntityTypes() {
  return request({
    url: '/dataCenter/interface/statistic/entityTypes',
    method: 'get',
  })
}

/** 获取api导入数据明细 **/
export function getApiDataDetails(data) {
  return request({
    url: '/dataCenter/interface/details',
    method: 'post',
    data: data,
  })
}
//details/export

export function exportApiDataDetails(data) {
  return request({
    url: '/dataCenter/interface/details/export',
    method: 'post',
    data: data,
  })
}

/** 导出api导入的数据 **/
export function exportOrcaDataByApi(id) {
  return request({
    url: `/dataCenter/interface/export?id=${id}`,
    method: 'get',
  })
}

/** 删除api导入的数据 **/
export function deleteOrcaDataByApi(data) {
  return request({
    url: `/dataCenter/interface`,
    method: 'delete',
    data,
  })
}

/**撤销删除操作 **/
export function restoreOrcaDataByApi(id) {
  return request({
    url: `/dataCenter/interface/restore?id=${id}`,
    method: 'put',
  })
}

export function getApiEventTypes() {
  return request({
    url: '/dataCenter/interface/events',
    method: 'get',
  })
}
/** 
查询可访问的项目
**/
export function getProjectList() {
  return request({
    url: '/project/dropdown',
    method: 'get',
  })
}

/** 
查询所有项目
**/
export function getAllProject() {
  return request({
    url: '/project/list',
    method: 'get',
  })
}

/** 
项目重置 重置项目下拉选项
**/
export function getDestProjects() {
  return request({
    url: '/projectReset/dest/projects',
    method: 'get',
  })
}

/** 
项目重置 来源项目下拉选项
**/
export function getSourceProjects() {
  return request({
    url: '/projectReset/source/projects',
    method: 'get',
  })
}

/** 
获取项目列表 分页
**/
export function getProjects(data) {
  return request({
    url: '/Project/list',
    method: 'post',
    data: data,
  })
}

/** 
新增项目
**/
export function addProject(data) {
  return request({
    url: '/Project',
    method: 'post',
    data: data,
  })
}

/** 
编辑项目
**/
export function editProject(data) {
  return request({
    url: '/project',
    method: 'put',
    data: data,
  })
}

/**集团options */
export function getAllProjectGroupOptions() {
  return request({
    url: '/projectGroup/options',
    method: 'get',
  })
}

//SyncGroupData

/** 开启mp集团数据同步 */
export function syncGroupData(mpgroupId) {
  return request({
    url: '/projectGroup/SyncGroupData?mpgroupId=' + mpgroupId,
    method: 'put',
  })
}

/**项目编辑绑定项目 可选择的项目 */
export function getProjectBindingMallOptions(projectID) {
  return request({
    url: '/project/binding/mall/options?projectID=' + projectID,
    method: 'get',
  })
}

/** 
绑定项目
**/
export function bindMall(data) {
  return request({
    url: '/project/BindMall',
    method: 'post',
    data: data,
  })
}

//更新crm同步方式
export function updateImportSourceMode(data) {
  return request({
    url: '/project/mall/importSourceMode',
    method: 'put',
    data: data,
  })
}

/** 
删除绑定的项目
**/
export function unBindMall(data) {
  return request({
    url: `/project/UnBindMall`,
    method: 'delete',
    data: data,
  })
}

/** 
获取项目
**/
export function getProjectInfo(projectID) {
  return request({
    url: `/Project?projectID=${projectID}`,
    method: 'get',
  })
}

/** 
获取城市
**/
export function getWeatherCitys() {
  return request({
    url: `/home/weatherCitys`,
    method: 'get',
  })
}

/** 
获取项目绑定的项目
**/
export function getBindedMalls(projectID) {
  return request({
    url: `/project/malls?projectID=` + projectID,
    method: 'get',
  })
}

/** 
获取所有MP集团
**/
export function getMpGroups() {
  return request({
    url: `/group/list`,
    method: 'get',
  })
}

/** 
获取所有MP项目
**/
export function getMpMalls() {
  return request({
    url: `/mall/list`,
    method: 'get',
  })
}

/** 
绑定集团项目
**/
export function bindGroup(data) {
  return request({
    url: `/project/bindGroup`,
    method: 'put',
    data,
  })
}

/** 
解绑集团项目
**/
export function unBindGroupMall(projectID) {
  return request({
    url: `/project/UnBindGroup?projectID=${projectID}`,
    method: 'put',
  })
}

/** 
配置标签
**/
export function updateDefaultTag(data) {
  return request({
    url: `/project/defaultTagUpdateSet`,
    method: 'put',
    data,
  })
}

/** 
实时更新
**/
export function putRealtime(data) {
  return request({
    url: `/project/realtime/refresh`,
    method: 'put',
    data,
  })
}

/** 
配置水印
**/
export function setWatermark(projectID) {
  return request({
    url: `/Project/setWatermark?projectID=` + projectID,
    method: 'put',
  })
}

export function thirdTagInvisibleConfigure(data) {
  return request({
    url: `/Project/thridTagPrefixs/invisible`,
    method: 'post',
    data,
  })
}

export function getThirdTagInvisibleConfig(projectID) {
  return request({
    url: `/Project/thridTagPrefixs/invisible?projectID=` + projectID,
    method: 'get',
  })
}

export function getThridTagPrefixs(projectID) {
  return request({
    url: `/Project/thridTagPrefixs?projectID=` + projectID,
    method: 'get',
  })
}
/** 
新增自定义节假日
**/
export function addFestival(data) {
  return request({
    url: `/Festival`,
    method: 'post',
    data,
  })
}

/** 
编辑自定义节假日
**/
export function editFestival(data) {
  return request({
    url: `/Festival`,
    method: 'put',
    data,
  })
}

/** 
项目自定义节假日
**/
export function deleteFestival(id) {
  return request({
    url: `/Festival?id=${id}`,
    method: 'delete',
  })
}

/** 
查询自定义节假日
**/
export function getFestivals(projectID, startYear) {
  return request({
    url: `/Festival?projectID=${projectID}&startYear=${startYear}`,
    method: 'get',
  })
}

/** 
加载dashboardtree
**/
export function getDashboardTree(projectID) {
  return request({
    url: `/projectReset/dashboards?projectID=${projectID}`,
    method: 'get',
  })
}

/** 
数据面板重置
**/
export function dashboardReset(data) {
  return request({
    url: `/projectReset/dashboard/reset`,
    method: 'post',
    data: data,
  })
}

/** 
预设标签重置
**/

export function defaultTagReset(data) {
  return request({
    url: `/projectReset/defaultlabel/reset`,
    method: 'post',
    data: data,
  })
}

/** 
自定義标签重置
**/
export function customTagReset(data) {
  return request({
    url: `/projectReset/customlabel/reset`,
    method: 'post',
    data: data,
  })
}

/** 
用户列表
**/
export function getUserList(data) {
  return request({
    url: `/user/list`,
    method: 'post',
    data: data,
  })
}

/** 
删除用户
**/
export function deleteUser(userID) {
  return request({
    url: `/user?userID=${userID}`,
    method: 'delete',
  })
}

export function getUserFromMp(name) {
  return request({
    url: `/user/search?name=${name}`,
    method: 'get',
  })
}

/** 
用户详情
**/
export function getUserDetail(userID) {
  return request({
    url: `/user?userID=${userID}`,
    method: 'get',
  })
}

/** 
更新用户
**/
export function updateUser(data) {
  return request({
    url: `/user`,
    method: 'put',
    data: data,
  })
}

/** 
新增用户
**/
export function addUser(data) {
  return request({
    url: `/user`,
    method: 'post',
    data: data,
  })
}

/** 
可分配的角色
**/

export function getCanAllocateRoles() {
  return request({
    url: `/user/roles`,
    method: 'get',
  })
}

/** 
所有角色列表
**/
export function getAllRoles() {
  return request({
    url: `/role/list`,
    method: 'get',
  })
}

/** 
删除角色
**/
export function deleteRole(roleID) {
  return request({
    url: `/role?roleID=${roleID}`,
    method: 'delete',
  })
}

/** 
role详情
**/
export function getRole(roleID) {
  return request({
    url: `/role?roleID=${roleID}`,
    method: 'get',
  })
}

/** 
项目对应的角色点
**/
export function getRolePoints(projectID) {
  return request({
    url: `/user/RolePoints?projectID=${projectID}`,
    method: 'get',
  })
}

/** 
更新角色
**/
export function updateRole(data) {
  return request({
    url: `/role`,
    method: 'put',
    data: data,
  })
}

/** 
添加角色
**/
export function addRole(data) {
  return request({
    url: `/role`,
    method: 'post',
    data: data,
  })
}

/** 
登录用户可以分配的数据面板和事件
**/
export function postCanAllocateDashboardAndEvent(data) {
  return request({
    url: `/user/Project/dashboardAndEvent`,
    method: 'post',
    data: data,
  })
}

export function getCustomLabelTree(projectID) {
  return request({
    url: `/projectReset/customlabels?projectID=${projectID}`,
    method: 'get',
  })
}

export function getDefaultGroupTree(projectID) {
  return request({
    url: `/projectReset/defaultlabel/groups?projectID=${projectID}`,
    method: 'get',
  })
}

/**项目重置日志 */
export function getResetLogs(data) {
  return request({
    url: `/projectReset/resetLogs`,
    method: 'post',
    data: data,
  })
}

/**dashboard重置备份 */
export function getDashboardResetBackup(logID) {
  return request({
    url: `/projectReset/dashboard/backup?logID=${logID}`,
    method: 'get',
  })
}
/**CustomTag重置备份 */
export function getCustomTagBackup(logID) {
  return request({
    url: `/projectReset/customlabel/backup?logID=${logID}`,
    method: 'get',
  })
}

/**DefaultTag重置备份 */
export function getDefaultTagBackup(logID) {
  return request({
    url: `/projectReset/defaultlabel/backup?logID=${logID}`,
    method: 'get',
  })
}

export function getReportBackupDetail(logID) {
  return request({
    url: `/projectReset/report/backup?logID=${logID}`,
    method: 'get',
  })
}

/**重置回滚 */
export function rollback(data) {
  return request({
    url: `/projectReset/rollback`,
    method: 'post',
    data,
  })
}

/**获取excel导入数据类型集合 */
export function getExcelImportDataTypes(category) {
  return request({
    url: `/dataCenter/excel/importDataTypes?category=${category}`,
    method: 'get',
  })
}

export function getEntityTypes() {
  return request({
    url: `/dataCenter/excel/entityTypes`,
    method: 'get',
  })
}

export function checkExcelFile(formData) {
  return request({
    url: `/dataCenter/excel/file/check`,
    method: 'post',
    data: formData,
  })
}

/**excelimport 提交数据*/
export function saveFile(data) {
  return request({
    url: `/dataCenter/excel`,
    method: 'post',
    data: data,
  })
}

/** 获取excel导入数据记录 **/
export function getExcelImportFileList(data) {
  return request({
    url: '/dataCenter/excel/list',
    method: 'post',
    data: data,
  })
}

/** 删除excel导入记录 **/
export function deleteExcelImportTask(id) {
  return request({
    url: '/dataCenter/excel?id=' + id,
    method: 'delete',
  })
}

/** 获取excel导入统计数据 **/
export function getExcelImportStatisticList(data) {
  return request({
    url: '/dataCenter/excel/statistic/list',
    method: 'post',
    data: data,
  })
}

/** 导出数据 **/
export function exportExcelData(statisticID) {
  return request({
    url: `/dataCenter/excel/statistic/export?statisticID=${statisticID}`,
    method: 'get',
  })
}

/** 还原数据 **/
export function restoreExcelData(statisticID) {
  return request({
    url: `/dataCenter/excel/statistic/restore?statisticID=${statisticID}`,
    method: 'get',
  })
}

/** 删除导入的数据 **/
export function deleteExcelData(data) {
  return request({
    url: `/dataCenter/excel/statistic`,
    method: 'delete',
    data,
  })
}

/**MP数据统计事件类型 **/
export function getMpImportEvents() {
  return request({
    url: '/dataCenter/mp/Events',
    method: 'get',
  })
}

/**MP数据统计分页集合 **/
export function getMpImportDataStatistics(data) {
  return request({
    url: '/dataCenter/mp/statistics',
    method: 'post',
    data: data,
  })
}

/** 
查询下载中心文件列表
**/
export function getDownTaskList(data) {
  return request({
    url: '/downCenter/list',
    method: 'post',
    data,
  })
}

export function canDownFile() {
  return request({
    url: '/downCenter/isRateLimited',
    method: 'get',
  })
}

/** 
下载中心 审核文件列表
**/
export function getDownTaskAuditList(data) {
  return request({
    url: '/downCenter/audit/list',
    method: 'post',
    data,
  })
}

/** 
审核下载文件
**/
export function auditDownTask(data) {
  return request({
    url: '/downCenter/audit',
    method: 'post',
    data,
  })
}

/** 
查询操作日志列表
**/
export function getBzlogs(data) {
  return request({
    url: '/BzLog/list',
    method: 'post',
    data,
  })
}

/** 
操作日志详情
**/
export function getBzlogDetail(id) {
  return request({
    url: '/BzLog?id=' + id,
    method: 'get',
  })
}

/** 
清除下载中心过期文件
**/
export function clearExpireFile() {
  return request({
    url: '/downCenter/clearExpireFile',
    method: 'get',
  })
}

/**新增集团，可选择的mp集团 **/
export function getMPGroupOptions() {
  return request({
    url: '/ProjectGroup/binding/mpgroup/options',
    method: 'get',
  })
}

/**bim集团列表 */
export function getprojectgrouplist(data) {
  return request({
    url: '/ProjectGroup/list',
    method: 'post',
    data,
  })
}

/**新增集团 */
export function addGroup(data) {
  return request({
    url: '/ProjectGroup',
    method: 'post',
    data,
  })
}

export function syncMpGroupMall(groupID) {
  return request({
    url: '/ProjectGroup/syncmpgroupmall?groupID=' + groupID,
    method: 'put',
  })
}

export function syncMpGroupMallcheck(groupID) {
  return request({
    url: '/ProjectGroup/syncmpgroupmall/check?groupID=' + groupID,
    method: 'post',
  })
}

/**更新集团 */
export function updateGroup(data) {
  return request({
    url: '/ProjectGroup',
    method: 'put',
    data,
  })
}

/**删除集团 */
export function deleteGroup(groupID) {
  return request({
    url: '/ProjectGroup?groupID=' + groupID,
    method: 'delete',
  })
}

/** 获取接口列表 **/
export function getAPIInterface(data) {
  return request({
    url: '/APPID/interfacelist',
    method: 'post',
    data: data,
  })
}

/** 获取appid 接口可接入数据 **/
export function getInterfaceCategories(data) {
  return request({
    url: '/APPID/interface/categories',
    method: 'get',
  })
}

/** 获取所有接口 **/
export function getAllAPIInterface(data) {
  return request({
    url: '/APPID/allinterface',
    method: 'post',
    data: data,
  })
}

/** 编辑接口信息 **/
export function updateAPIInterface(data) {
  return request({
    url: '/APPID/interface',
    method: 'put',
    data: data,
  })
}

export function insertAPIInterface(data) {
  return request({
    url: '/APPID/interface',
    method: 'post',
    data: data,
  })
}

/** 获取appid列表 **/
export function getAPPID(data) {
  return request({
    url: '/APPID/appidlist',
    method: 'post',
    data: data,
  })
}

/** 编辑appid信息 **/
export function updateAPPID(data) {
  return request({
    url: '/APPID/appid',
    method: 'put',
    data: data,
  })
}

export function insertAPPID(data) {
  return request({
    url: '/APPID/appid',
    method: 'post',
    data: data,
  })
}

export function deleteAPPID(id) {
  return request({
    url: `/APPID/appid?id=${id}`,
    method: 'delete',
  })
}

export function getPPTlist(projectID) {
  return request({
    url: `/projectReset/report/presentation?projectID=${projectID}`,
    method: 'get',
  })
}

export function pptReset(data) {
  return request({
    url: `/projectReset/report/reset`,
    method: 'post',
    data: data,
  })
}

export function getProjectmallrelations() {
  return request({
    url: `/project/mall/relations`,
    method: 'get',
  })
}

export function exportuserdashboard(userID) {
  return request({
    url: `/user/export/dashboard/${userID}`,
    method: 'get',
  })
}

export function exportalluserdashboard() {
  return request({
    url: `/user/export/dashboard`,
    method: 'get',
  })
}

export function exportuserpermissions(userID) {
  return request({
    url: `/user/export/permissions/${userID}`,
    method: 'get',
  })
}

export function exportalluserpermissions() {
  return request({
    url: `/user/export/permissions`,
    method: 'get',
  })
}

export function exportrolepoints(roleID) {
  return request({
    url: `/role/export/points/${roleID}`,
    method: 'get',
  })
}

export function exportallrolepoints() {
  return request({
    url: `/role/export/points`,
    method: 'get',
  })
}

export function putProjectEncryptConfig(projectId) {
  return request({
    url: `/project/encrypt?projectId=${projectId}`,
    method: 'put',
  })
}

export function setFileDownloadAudit(projectId) {
  return request({
    url: `/project/filedownloadaudit?projectId=${projectId}`,
    method: 'put',
  })
}

export function setDataExportMode(data) {
  return request({
    url: `/project/dataExportMode`,
    method: 'put',
    data,
  })
}

export function validateTwoFactorPIN(pin) {
  return request({
    url: `/user/twofactorpin/validate?pin=${pin}`,
    method: 'get',
  })
}

export function getautocompletepropertyconfigs(category, source) {
  return request({
    url: `/metadata/autocompletepropertyconfigs?category=${category}&source=${source}`,
    method: 'get',
  })
}

export function autocompletepropertyconfig(data) {
  return request({
    url: `/metadata/autocompletepropertyconfig`,
    method: 'post',
    data: data,
  })
}

/**从mp项目组织架构同步项目 */
export function syncproject() {
  return request({
    url: '/project/queue/synctask',
    method: 'post',
  })
}

export function getProjectSyncTask() {
  return request({
    url: '/project/synctask',
    method: 'get',
  })
}
export function syncautocompleteproperty(data) {
  return request({
    url: `/metadata/autocompleteproperty/sync`,
    method: 'post',
    data: data,
  })
}

export function toggleTagsDataSyncStatus(projectID) {
  return request({
    url: `/Project/toggleTagsDataSyncStatus?projectID=` + projectID,
    method: 'put',
  })
}

export function getUserMalls() {
  return request({
    url: `/dataCenter/interface/malls`,
    method: 'get',
  })
}

export function exportAllpermissions() {
  return request({
    url: `/user/export/permissions`,
    method: 'get',
  })
}

export function exportpermissions(userID) {
  return request({
    url: `/user/export/permissions/` + userID,
    method: 'get',
  })
}

export function exportAlldashboard() {
  return request({
    url: `/user/export/dashboard`,
    method: 'get',
  })
}

export function exportdashboard(userID) {
  return request({
    url: `/user/export/dashboard/` + userID,
    method: 'get',
  })
}

export function exportallrolepoint() {
  return request({
    url: `/role/export/points`,
    method: 'get',
  })
}

export function exportrolepoint(roleID) {
  return request({
    url: `/role/export/points/` + roleID,
    method: 'get',
  })
}

export function getAllPermissionExportTask() {
  return request({
    url: `/user/export/tasks`,
    method: 'get',
  })
}

export function getAllRoleExportTask() {
  return request({
    url: `/role/export/tasks`,
    method: 'get',
  })
}
