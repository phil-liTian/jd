// 天气现象与图标映射配置
export const weatherIconMap = {
  // 晴天
  '晴': 'icon-a-1qingtian1',
  '晴天': 'icon-a-1qingtian1',
  '晴朗': 'icon-a-1qingtian1',
  
  // 多云
  '多云': 'icon-a-2duoyun1',
  '少云': 'icon-a-2duoyun1',
  '晴转多云': 'icon-a-2duoyun1',
  
  // 阴天
  '阴': 'icon-a-3yintian1',
  '阴天': 'icon-a-3yintian1',
  
  // 雨天
  '小雨': 'icon-a-4xiaoyu',
  '中雨': 'icon-a-5zhongyu1',
  '大雨': 'icon-a-6dayu1',
  '暴雨': 'icon-baoyudaodabaoyu',
  '大暴雨': 'icon-baoyudaodabaoyu',
  '特大暴雨': 'icon-baoyudaodabaoyu',
  '阵雨': 'icon-a-10zhenyu1',
  '雷阵雨': 'icon-a-7leiyu1',
  '雷阵雨伴有冰雹': 'icon-leizhenyubanyoubingbao',
  '冻雨': 'icon-a-18dongyu1',
  '小到中雨': 'icon-a-5zhongyu1',
  '中到大雨': 'icon-a-6dayu1',
  '大到暴雨': 'icon-baoyudaodabaoyu',
  '暴雨到大暴雨': 'icon-baoyudaodabaoyu',
  '大暴雨到特大暴雨': 'icon-baoyudaodabaoyu',
  '雨': 'icon-a-4xiaoyu',
  
  // 雪天
  '小雪': 'icon-a-11xue1',
  '中雪': 'icon-a-13daxue',
  '大雪': 'icon-a-13daxue',
  '暴雪': 'icon-a-13daxue',
  '阵雪': 'icon-a-12zhenxue',
  '雨夹雪': 'icon-a-9zhenyujiaxue',
  '小到中雪': 'icon-a-13daxue',
  '中到大雪': 'icon-a-13daxue',
  '大到暴雪': 'icon-a-13daxue',
  '雪': 'icon-a-11xue1',
  
  // 雾天
  '雾': 'icon-a-14wu1',
  '浓雾': 'icon-a-14wu1',
  '强浓雾': 'icon-a-14wu1',
  '特强浓雾': 'icon-a-14wu1',
  '轻雾': 'icon-a-14wu1',
  '大雾': 'icon-a-14wu1',
  
  // 风
  '大风': 'icon-a-19feng1',
  '微风': 'icon-a-19feng1',
  '台风': 'icon-taifeng',
  '龙卷风': 'icon-longjuanfeng',
  
  // 沙尘天气
  '沙尘暴': 'icon-a-16shachengbao',
  '浮尘': 'icon-a-17fuchen',
  '扬沙': 'icon-a-17fuchen',
  '强沙尘暴': 'icon-a-16shachengbao',
  
  // 特殊天气
  '弱高吹雪': 'icon-a-14wu1',
  '霾': 'icon-a-15mai1',
  '中度霾': 'icon-a-15mai1',
  '重度霾': 'icon-a-15mai1',
  '严重霾': 'icon-a-15mai1'
};

// 获取天气图标
export const getWeatherIcon = (weatherText) => {
  return weatherIconMap[weatherText] || '';
};