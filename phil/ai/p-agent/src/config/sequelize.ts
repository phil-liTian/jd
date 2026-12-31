/*
 * @Author: phil
 * @Date: 2026-01-09 19:50:15
 */
import { Sequelize } from 'sequelize'
import dotenv from 'dotenv'

dotenv.config()

const sequelize = new Sequelize(
  process.env.DB_NAME || 'agent',
  process.env.DB_USER || 'root',
  process.env.DB_PASSWORD || 'Phil@1123',
  {
    host: process.env.DB_HOST || '47.97.58.228',
    port: parseInt(process.env.DB_PORT || '3306'),
    dialect: 'mysql',
    logging: process.env.NODE_ENV === 'development' ? console.log : false,
    pool: {
      max: 10,
      min: 0,
      acquire: 60000,
      idle: 10000
    },
    define: {
      timestamps: true,
      underscored: true,
      paranoid: true
    }
  }
)

export default sequelize