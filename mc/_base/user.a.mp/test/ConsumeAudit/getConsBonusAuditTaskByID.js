const page = await browser.getPage("main");

// Mock数据 - 注意：接口返回字段首字母大写
const mockTaskData = {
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
  "Status": 1
};

// 访问审计记录列表页面
await page.goto(
  "http://f.mp-midend-t.mallcoo.net:3000/ConsumeAudit/ConsumeBonusAuditRecordList?taskID=24&mallID=10296",
  {
    waitUntil: "domcontentloaded",
    timeout: 30000,
  },
);

await page.waitForTimeout(3000);

// 检查任务详情是否正确加载（字段首字母大写）
const taskDetailCheck = await page.evaluate(() => {
  const taskName = document.getElementById("spTaskName")?.textContent;
  const taskStatus = document.getElementById("spTaskStatus")?.textContent;
  const taskID = document.getElementById("TaskID")?.value;
  const mallID = document.getElementById("MallID")?.value;

  return {
    taskID,
    mallID,
    taskName,
    taskStatus,
    taskNameLoaded: taskName && taskName !== "-",
    taskStatusLoaded: taskStatus && taskStatus !== "-",
  };
});

console.log("=== 任务详情检查结果 ===");
console.log(JSON.stringify(taskDetailCheck, null, 2));

// 验证接口返回字段格式
console.log("\n=== 验证接口返回字段格式 ===");
console.log("期望字段格式（首字母大写）：Id, MallId, TaskName, TaskStatus, etc.");
console.log("Mock数据示例：", JSON.stringify(mockTaskData, null, 2));

// 检查控制台日志
const logs = await page.getConsoleLogs();
console.log("\n=== 控制台日志 ===");
logs.forEach((log) => {
  if (log.text.includes("消费积分审计")) {
    console.log(log.text);
  }
});

// 测试API调用（如果可用）
try {
  const apiResponse = await page.evaluate(async () => {
    const response = await fetch('/a/user/consumeAudit/getConsBonusAuditTaskByID?id=24&mallID=10296', {
      method: 'POST',
      headers: {
        'Content-Type': 'application/json'
      }
    });
    return await response.json();
  });
  
  console.log("\n=== API响应数据 ===");
  console.log(JSON.stringify(apiResponse, null, 2));
  
  // 验证字段首字母大写
  if (apiResponse && apiResponse.data) {
    const fieldNames = Object.keys(apiResponse.data);
    const allCapitalized = fieldNames.every(name => name[0] === name[0].toUpperCase());
    console.log("\n字段名称：", fieldNames.join(", "));
    console.log("所有字段首字母大写：", allCapitalized ? "✓ 是" : "✗ 否");
  }
} catch (error) {
  console.log("\nAPI调用失败（可能是CORS或网络问题）:", error.message);
  console.log("使用Mock数据进行验证");
}