// 导入模拟微信环境
import "./mock-wechat.js";

// 导入sensors SDK
import sensors from "../../dist/sa-sdk-miniprogram/sa-sdk-miniprogram.es.js";

console.log("sensors imported successfully:", typeof sensors);
console.log("sensors object keys:", Object.keys(sensors));

// 尝试初始化SDK
try {
  sensors.init({
    server_url: "https://example.com/sa",
    show_log: true,
  });
  console.log("sensors initialized successfully");

  // 测试一些基本功能
  console.log("getPresetProperties:", sensors.getPresetProperties());
  console.log("getAnonymousID:", sensors.getAnonymousID());
} catch (error) {
  console.error("Error initializing sensors:", error);
}
