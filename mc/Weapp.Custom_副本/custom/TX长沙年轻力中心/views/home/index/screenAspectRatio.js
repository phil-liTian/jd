/**
 * 检测屏幕是否为16:9宽高比
 * @param {number} tolerance - 允许的误差范围，默认为0.05
 * @returns {boolean} 是否为16:9屏幕
 */
function isSixteenByNine(tolerance = 0.05) {
  try {
    // 获取系统信息
    const systemInfo = wx.getSystemInfoSync();
    const { screenWidth, screenHeight } = systemInfo;
    
    // 计算宽高比
    const aspectRatio = screenWidth / screenHeight;
    
    // 16:9的标准比例
    const standardRatio = 16 / 9;
    
    // 计算差值是否在允许范围内
    const difference = Math.abs(aspectRatio - standardRatio);
    
    return difference <= tolerance;
  } catch (error) {
    console.error('获取屏幕信息失败:', error);
    return false;
  }
}

/**
 * 获取屏幕宽高比信息
 * @returns {object} 包含宽高比、宽度和高度的信息对象
 */
function getScreenAspectInfo() {
  try {
    const systemInfo = wx.getSystemInfoSync();
    const { screenWidth, screenHeight } = systemInfo;
    const aspectRatio = screenWidth / screenHeight;
    
    return {
      width: screenWidth,
      height: screenHeight,
      aspectRatio: aspectRatio,
      isSixteenByNine: isSixteenByNine(),
      ratioString: `${screenWidth}:${screenHeight}`
    };
  } catch (error) {
    console.error('获取屏幕信息失败:', error);
    return null;
  }
}

module.exports = {
  isSixteenByNine,
  getScreenAspectInfo
};