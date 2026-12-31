const { Sequelize } = require('sequelize');
const config = require('./index');

// 创建 Sequelize 实例
const sequelize = new Sequelize(
  config.database.database,
  config.database.username,
  config.database.password,
  {
    host: config.database.host,
    port: config.database.port,
    dialect: config.database.dialect,
    logging: config.database.logging,
    pool: config.database.pool,
    define: {
      timestamps: true,
      underscored: true,
      freezeTableName: true
    },
    // 生产环境严格模式
    benchmark: true,
    validate: true
  }
);

// 测试数据库连接
const testConnection = async () => {
  try {
    await sequelize.authenticate();
    console.log('✅ 数据库连接成功');
  } catch (error) {
    console.log('config.database.hos', config.database);
    
    console.error('❌ 数据库连接失败:', error.message);
  }
};

module.exports = {
  sequelize,
  Sequelize,
  testConnection
};