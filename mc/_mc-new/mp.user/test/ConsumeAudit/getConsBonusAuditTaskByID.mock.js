/**
 * Mock数据：根据ID获取消费积分审计任务详情
 * 接口路径: /consumeAudit/getConsBonusAuditTaskByID
 * 请求方式: POST
 * 
 * 注意：接口返回字段首字母大写
 */

// 成功响应示例
const successResponse = {
  "success": true,
  "data": {
    "Id": 24,
    "MallId": 10296,
    "TaskName": "2026年5月消费积分审计任务",
    "TaskStatus": 1,
    "AuditTargetPercentage": 0.15,
    "ConsBonusCount": 1250,
    "AuditCount": 187,
    "CreateTime": "2026-05-20T09:19:26.610Z",
    "CreatorId": 1001,
    "CreatorName": "张三",
    "Status": 1,
    "BonusStartTime": "2026-01-01T00:00:00Z",
    "BonusEndTime": "2026-05-20T23:59:59Z",
    "ConsumeStartTime": null,
    "ConsumeEndTime": null,
    "MinBonus": 10,
    "MaxBonus": 1000,
    "MinAmount": 0,
    "MaxAmount": 50000,
    "ConsBonusOriginList": [1, 2, 3],
    "ShopIdList": [101, 102, 103, 104, 105],
    "Name": "2026年5月消费积分审计任务"
  }
};

// 任务不存在响应
const notFoundResponse = {
  "success": false,
  "data": null,
  "message": "未找到指定的审计任务"
};

// 参数错误响应
const errorResponse = {
  "success": false,
  "data": null,
  "message": "参数错误：缺少必要参数"
};

module.exports = {
  successResponse,
  notFoundResponse,
  errorResponse
};