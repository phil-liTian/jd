import request from '@/utils/request'

//事件元数据
export function getMetadata() {
  return request({
    url: '/behavior/metadata',
    method: 'get',
  })
}
//事件分析（元数据定义 - 事件明细）
export function getBehaviorMetadataDetail(eventID) {
  return request({
    url: `/behavior/metadata/event/${eventID}`,
    method: 'get',
  })
}

//元数据枚举
export function getMetadataEnums() {
  return request({
    url: '/metadata/enums',
    method: 'get',
  })
}

//获取实体
export function getActors() {
  return request({
    url: '/metadata/actor',
    method: 'get',
  })
}
//时间设置数据
export function getGrouppreset(data) {
  return request({
    url: '/metadata/group/preset',
    method: 'get',
    data: data,
  })
}
//筛选条件
export function getFilterOperator(data) {
  return request({
    url: '/metadata/filter/condition/operator',
    method: 'get',
    data: data,
  })
}

//获取卡片tree
export function getAdvance(data) {
  return request({
    url: '/Advance/metadata',
    method: 'get',
    data: data,
  })
}

//获取列名
export function getAdvanceColumns(id) {
  return request({
    url: '/advance/metadata/' + id,
    method: 'get',
  })
}
//卡片组合 获取新定义
export function getCombinationMetadata(id) {
  return request({
    url: '/combination/metadata/' + id,
    method: 'get',
  })
}

//查询
export function getSearch(params, data) {
  return request({
    url: '/behavior/search',
    data: data,
    params: params,
  })
}
//查询
export function getAdvanceSearch(params, data) {
  return request({
    url: '/advance/search',
    data: data,
    params: params,
  })
}
export function getAdvanceSearch2(code) {
  return request({
    url: '/advance/search/' + code,
    method: 'get',
  })
}

// 明细查询
export function getDetaildataSearch(data) {
  return request({
    url: '/detaildata/search',
    data,
  })
}
// 明细 下载文件列表
export function getAsyncreportList(data) {
  return request({
    url: '/asyncreport/list',
    method: 'post',
    data,
  })
}

// 明细 生成文件
export function getAsyncreportGenerate(id) {
  return request({
    url: '/asyncreport/generate/' + id,
    method: 'post',
  })
}

// 明细 下载文件 下载
export function getDownloadFile(code, dataType) {
  return request({
    url: '/asyncreport/download/' + code + '?dataType=' + dataType,
    method: 'get',
  })
}
// 明细 更新提取码
export function putFilepassword(id) {
  return request({
    url: '/bookmark/filepassword/' + id,
    method: 'put',
  })
}

// 地图
export function getMallMap(data) {
  return request({
    url: '/mall/floor',
    method: 'get',
    params: data,
  })
}
// 菜单
export function getMenuLoad(data) {
  return request({
    url: '/menu',
    method: 'get',
    data: data,
  })
}
// 菜单V3
export function getMenuV3Load() {
  return request({
    url: '/menu/v3',
    method: 'get',
  })
}
//基础信息
export function getHomeInfo(data) {
  return request({
    url: '/home/info',
    method: 'get',
    data: data,
  })
}

// 修改高亮颜色
export function putTheme(data) {
  return request({
    url: '/project/theme',
    method: 'put',
    data: data,
  })
}

// 修改单位
export function putAxisunit(data) {
  return request({
    url: '/project/axisunit',
    method: 'put',
    data: data,
  })
}

// 节假日描述
export function getFestival(data) {
  return request({
    url: '/festival/description/summary',
    method: 'get',
    params: data,
  })
}

//获取书签
export function getBookmark(id) {
  return request({
    url: '/bookmark/' + id,
    method: 'get',
  })
}

//新建书签
export function postBookmark(data) {
  return request({
    url: '/bookmark',
    data,
  })
}

//更新书签
export function putBookmark(data) {
  return request({
    url: '/bookmark',
    method: 'put',
    data,
  })
}

//分群分析 元数据
export function getSegmentMetadata(data) {
  return request({
    url: '/segment/metadata',
    method: 'get',
    data: data,
  })
}
//分群分析 元数据 事件明细
export function getSegmentEventDetail(eventID) {
  return request({
    url: `/segment/metadata/event/${eventID}`,
    method: 'get',
  })
}
//分群分析 元数据 实体明细
export function getSegmentEntityDetail(eventID) {
  return request({
    url: `/segment/metadata/entity/${eventID}`,
    method: 'get',
  })
}

// 标签搭建 元数据
export function getLabelMetadata() {
  return request({
    url: '/label/metadata',
    method: 'get',
  })
}
// 标签搭建 元数据 事件明细
export function getLabelEventMetadataDetail(eventID, singleProject) {
  const url =
    singleProject !== null && singleProject !== undefined
      ? `/label/metadata/event/${eventID}?singleProject=${singleProject}`
      : `/label/metadata/event/${eventID}`
  return request({
    url,
    method: 'get',
  })
}
// 标签搭建 元数据 实体明细
export function getLabelEntityMetadataDetail(entityCode, singleProject) {
  const url =
    singleProject !== null && singleProject !== undefined
      ? `/label/metadata/entity/${entityCode}?singleProject=${singleProject}`
      : `/label/metadata/entity/${entityCode}`
  return request({
    url,
    method: 'get',
  })
}
// 标签搭建 事件偏好属性 元数据
export function getLabelmodelMetadata() {
  return request({
    url: '/labelmodel/metadata',
    method: 'get',
  })
}
// 标签搭建 事件偏好属性 元数据  事件明细
export function getLabelModelEventMetadata(eventID, singleProject) {
  return request({
    url:
      singleProject !== null && singleProject !== undefined
        ? `/labelmodel/metadata/event/${eventID}?singleProject=${singleProject}`
        : `/labelmodel/metadata/event/${eventID}`,
    method: 'get',
  })
}
// 标签搭建 事件偏好属性 元数据  实体明细
export function getLabelModelEntityMetadata(entityCode, singleProject) {
  return request({
    url:
      singleProject !== null && singleProject !== undefined
        ? `/labelmodel/metadata/entity/${entityCode}?singleProject=${singleProject}`
        : `/labelmodel/metadata/entity/${entityCode}`,
    method: 'get',
  })
}

export function getSegmentSearch(params, data) {
  return request({
    url: '/segment/search',
    method: 'post',
    data: data,
    params: params,
  })
}
export function getRFMSearch(params, data) {
  return request({
    url: '/rfm/search',
    method: 'post',
    data: data,
    params: params,
  })
}

//获取书签汇总
export function getBookmarkBadges() {
  return request({
    url: '/bookmark/badge',
    method: 'get',
  })
}

//获取书签列表
export function getBookmarkList(data) {
  return request({
    url: '/bookmark/list',
    method: 'post',
    data,
  })
}

//获取引用的模板
export function getReferencedTemplates() {
  return request({
    url: '/bookmark/template/dropdown',
    method: 'get',
  })
}

//删除书签
export function deleteBookmark(id) {
  return request({
    url: '/bookmark/' + id,
    method: 'delete',
  })
}

//获取标签汇总
export function getLabelBadges() {
  return request({
    url: '/label/badge',
    method: 'get',
  })
}

//获取第三方标签列表
export function getProjectLabels() {
  return request({
    url: '/label/projectLabels',
    method: 'post',
  })
}

//获取自定义标签列表
export function getCustomLabels(criteria, loading) {
  return request({
    url: '/label/customLabels',
    method: 'post',
    data: criteria,
    loading: loading,
  })
}

//获取预设标签列表
export function getDefaultLabels(loading) {
  return request({
    url: '/label/defaultLabels',
    method: 'post',
    loading: loading,
  })
}

//删除标签
export function deleteLabel(id) {
  return request({
    url: '/label/' + id,
    method: 'delete',
  })
}

//实体字段
export function getEntityFields(actor, params) {
  return request({
    url: `/entity/${actor}/fields`,
    method: 'get',
    params,
  })
}
export function updateFields(data) {
  return request({
    url: `/entity/fields`,
    method: 'post',
    data: data,
  })
}
export function updateV2Fields(data) {
  return request({
    url: `/entity/v2/fields`,
    method: 'post',
    data: data,
  })
}

//获取标签
export function getTag(param, data) {
  return request({
    url: '/label/' + param,
    method: 'get',
    data: data,
  })
}

//获取标签历史更新记录
export function getTagHistoryResults(params) {
  return request({
    url: `/label/mirrors`,
    method: 'get',
    params,
  })
}
//history/days

export function getTagHistoryDays(labelID) {
  return request({
    url: `/label/mirror/days?labelID=${labelID}`,
    method: 'get',
  })
}

//新建标签
export function postTag(data) {
  return request({
    url: '/label',
    data: data,
  })
}

//更新标签
export function putTag(data) {
  return request({
    url: '/label',
    method: 'put',
    data: data,
  })
}

//获取用户实体属性
export function postUserProps(data) {
  return request({
    url: '/user/userProps',
    method: 'post',
    data: data,
  })
}

//获取实体列表
export function getEntityList(analysisType, data) {
  return request({
    url: `/entity/${analysisType}/entityList`,
    method: 'post',
    data: data,
  })
}
// 项目展示字段
export function getUserFields(params) {
  return request({
    url: `/user/fields`,
    params: params,
    method: 'get',
  })
}

//获取用户属性明细
export function getUserProperty(params) {
  return request({
    url: `/user/property`,
    params: params,
    method: 'get',
  })
}

//获取用户属性明细（扩展属性）
export function getUserPropertyExtend(params) {
  return request({
    url: `/user/property/extend`,
    params: params,
    method: 'get',
  })
}

//获取用户消费信息
export function getConsumeInfo(params) {
  return request({
    url: `/user/consume`,
    params: params,
    method: 'get',
  })
}

//获取用户卡券数量
export function getCouponCount(params) {
  return request({
    url: `/user/coupon`,
    params: params,
    method: 'get',
  })
}

//获取用户行为事件汇总
export function getBehaviorSummary(params) {
  return request({
    url: `/user/behavior/summary`,
    params: params,
    method: 'get',
  })
}

//获取用户行为事件明细
export function getBehaviorDetail(data) {
  return request({
    url: `/user/behavior/detail`,
    data: data,
    method: 'post',
  })
}

//获取用户行为事件明细（扩展属性）
export function getBehaviorDetailExtend(data) {
  return request({
    url: `/user/behavior/detail/extend`,
    data: data,
    method: 'post',
  })
}

//获取用户标签汇总
export function getLabelSummary(params) {
  return request({
    url: `/user/label/summary`,
    params: params,
    method: 'get',
  })
}

//实体列表导出
export function exportFile(data) {
  return request({
    url: `/entity/export`,
    data: data,
    method: 'post',
  })
}

// 新增标签分类
export function postTagCategory(data) {
  return request({
    url: '/label/category',
    data: data,
    method: 'post',
  })
}

// 修改标签分类
export function putTagCategory(data) {
  return request({
    url: '/label/category',
    data: data,
    method: 'put',
  })
}

// 获取标签分类列表
export function getTagCategoryList(criteria) {
  return request({
    url: '/label/category/list',
    method: 'post',
    data: criteria,
  })
}

// 删除标签分类
export function deleteTagCategory(id) {
  return request({
    url: '/label/category/' + id,
    method: 'delete',
  })
}

//获取引用的模板
export function getTagCategoryDropdown() {
  return request({
    url: '/label/category/dropdown',
    method: 'get',
  })
}

//通过书签id 进行分析模型查询
export function dashboardSearch(data) {
  return request({
    url: '/Dashboard/search',
    method: 'post',
    data: data,
  })
}

// 获取预设标签汇总
export function getDefaultCategorySummaries() {
  return request({
    url: '/label/category/default',
    method: 'get',
  })
}

// 获取预设标签分类名称
export function getDefaultCategoryName(param) {
  return request({
    url: '/label/category/default/' + param,
    method: 'get',
  })
}

/**卡片锁定 */
export function lockBookmark(bookmarkID) {
  return request({
    url: '/Bookmark/lock?bookmarkID=' + bookmarkID,
    method: 'put',
  })
}

//**卡片解锁 */
export function unLockBookmark(bookmarkID) {
  return request({
    url: '/Bookmark/UnLock?bookmarkID=' + bookmarkID,
    method: 'put',
  })
}

//用户快速检索
export function getUserRetrieval(param, data) {
  return request({
    url: '/user/retrieval',
    method: 'get',
    params: param,
    data: data,
  })
}

//偏好分析数据
export function getDashboards(data) {
  return request({
    url: '/Dashboard/consumptionbookmarks',
    method: 'get',
    data: data,
  })
}

//偏好分析
export function getDashboardTrees(data) {
  return request({
    url: '/dashboard/tree',
    method: 'get',
    data: data,
  })
}

//获取Excel打标签文件列表
export function getLabelFileList(criteria) {
  return request({
    url: '/labelfile/list',
    method: 'post',
    data: criteria,
  })
}

//上传Excel打标签文件
export function uploadLabelFile(data) {
  return request({
    url: `/labelfile/upload`,
    method: 'post',
    data: data,
  })
}

//导入Excel打标签文件
export function importLabelFile(data) {
  return request({
    url: `/labelfile/import`,
    method: 'post',
    data: data,
  })
}

//删除Excel打标签文件
export function deleteLabelFile(id) {
  return request({
    url: '/labelfile/delete/' + id,
    method: 'delete',
  })
}

// 获取API ID
export function getApiId(id) {
  return request({
    url: '/bookmark/apiid/' + id,
    method: 'get',
  })
}
//获取项目绑定的项目
export function getProjectMalls() {
  return request({
    url: '/project/malls',
    method: 'get',
  })
}
//获取项目
export function getProjectSingleMalls() {
  return request({
    url: '/project/mall/single/projects',
    method: 'get',
  })
}

// 获取城市天气
export function getCityWeather() {
  return request({
    url: '/project/cityWeather',
    method: 'get',
  })
}
// 获节假日
export function getFestivals() {
  return request({
    url: '/project/festivals',
    method: 'get',
  })
}

//实体列表用户来源分布
export function getEntitySources(data) {
  return request({
    url: `/entity/source`,
    data: data,
    method: 'post',
    loading: true,
  })
}

//全量用户来源分布
export function getUserSourceScatter(data) {
  return request({
    url: `/user/source/scatter`,
    data: data,
    method: 'post',
    loading: false,
  })
}

//实体列表用户来源分布总人数
export function getEntitySourceCount(data) {
  return request({
    url: '/entity/source/count',
    data: data,
    method: 'post',
    loading: true,
  })
}
export function exportBehavior(data) {
  return request({
    url: '/behavior/export',
    method: 'post',
    data,
  })
}

export function exportAttribute(data) {
  return request({
    url: '/attribute/export',
    method: 'post',
    data,
  })
}

export function exportSegment(data) {
  return request({
    url: '/segment/export',
    method: 'post',
    data,
  })
}

export function exportAdvance(data) {
  return request({
    url: '/advance/export',
    method: 'post',
    data,
  })
}

export function exportTemplate(data) {
  return request({
    url: '/template/export',
    method: 'post',
    data,
  })
}

export function dashboardExport(data) {
  return request({
    url: '/dashboard/export',
    method: 'post',
    data,
  })
}

//bzlog list
export function getBzLogList(data) {
  return request({
    url: '/bzlog/list',
    data: data,
    method: 'post',
    loading: true,
  })
}

//获取bzlog
export function getBzLog(id) {
  return request({
    url: '/bzlog?id=' + id,
    method: 'get',
  })
}

//translate
export function translatebzlog(id) {
  return request({
    url: '/bzlog/translate?id=' + id,
    method: 'get',
  })
}

export function getVisitLogs(data) {
  return request({
    url: '/visitLog/list',
    method: 'post',
    data,
  })
}

export function postbzlog(data) {
  return request({
    url: '/bzlog',
    method: 'post',
    data,
  })
}

export function asyncExport(data) {
  return request({
    url: '/asyncExport/upload',
    method: 'post',
    data,
  })
}

export function getdataexportmode() {
  return request({
    url: '/asyncExport/dataexportmode',
    method: 'get',
  })
}
